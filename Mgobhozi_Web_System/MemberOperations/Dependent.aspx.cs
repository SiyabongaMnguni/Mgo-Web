using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class Dependent : Page
    {
        private int _memberId;
        private string _connStr;

        // Existing business rule from your desktop system.
        private const decimal DependentCoverFraction = 0.70m;

        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            _memberId = MemberSession.MemberID;

            _connStr =
                ConfigurationManager.ConnectionStrings[
                    "DefaultConnection"].ConnectionString;

            if (_memberId <= 0)
            {
                Response.Redirect("~/Account/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                try
                {
                    ResetForm();
                    LoadDependents();

                    // The limit text is optional: a problem here
                    // must not stop the page from loading.
                    try
                    {
                        LoadDependentLimit();
                    }
                    catch (Exception limitEx)
                    {
                        System.Diagnostics.Trace.TraceWarning(
                            "Dependent limit not loaded: " + limitEx.Message);
                    }

                    string result = Request.QueryString["result"];

                    if (result == "added")
                    {
                        ShowSuccess("Dependent added successfully.");
                    }
                    else if (result == "updated")
                    {
                        ShowSuccess("Dependent details updated successfully.");
                    }
                    else if (result == "removed")
                    {
                        ShowSuccess("Dependent removed from your policy.");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(
                        "Dependent page load error: " + ex);

                    ShowError(
                        "Unable to load dependent information. " +
                        "Please try again.");
                }
            }
        }

        // =====================================================
        // LOAD DEPENDENTS
        // =====================================================

        private void LoadDependents()
        {
            const string sql = @"
                SELECT
                    md.MemberDependentID,
                    d.DependentID,
                    d.FirstName,
                    d.LastName,
                    md.RelationshipToMember,
                    d.DateOfBirth,
                    d.IDNumber,
                    d.PhoneNumber,
                    d.Gender,
                    d.LifeStatus,
                    md.DependentCoverAmount
                FROM MEMBERDEPENDENT md
                INNER JOIN DEPENDENT d
                    ON md.DependentID = d.DependentID
                WHERE md.MemberID = @MemberID
                  AND md.IsActive = 1
                ORDER BY md.AddedDate DESC,
                         md.MemberDependentID DESC;";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                DataTable dt = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                DependentsRepeater.DataSource = dt;
                DependentsRepeater.DataBind();

                NoDependentsPanel.Visible = dt.Rows.Count == 0;
            }
        }

        // =====================================================
        // SHOW "X OF Y ALLOWED"
        // =====================================================

        private void LoadDependentLimit()
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                var rules = GetPolicyRules(conn, null);

                using (var cmd = new SqlCommand(@"
                    SELECT COUNT(*)
                    FROM MEMBERDEPENDENT
                    WHERE MemberID = @MemberID
                      AND IsActive = 1;", conn))
                {
                    cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    DependentCountText.Text =
                        count + " of " + rules.MaximumDependents +
                        " allowed (" +
                        Math.Max(0, rules.MaximumDependents - count) +
                        " remaining)";
                }
            }
        }

        // =====================================================
        // GET ACTIVE DEPENDENT COUNT
        // =====================================================

        private int GetActiveDependentCount(SqlConnection conn, SqlTransaction tx)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM MEMBERDEPENDENT
                WHERE MemberID = @MemberID
                  AND IsActive = 1;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // =====================================================
        // GET MAXIMUM DEPENDENTS FROM POLICYTYPE
        // =====================================================

        private PolicyDependentRules GetPolicyRules(
            SqlConnection conn,
            SqlTransaction tx)
        {
            const string sql = @"
                SELECT TOP (1)
                    p.PolicyNumber,
                    pt.MaximumDependents,
                    p.TotalAmount
                FROM POLICY p
                INNER JOIN POLICYTYPE pt
                    ON p.PolicyTypeID = pt.PolicyTypeID
                WHERE p.MemberID = @MemberID
                  AND p.Status = 'Active'
                ORDER BY p.StartDate DESC,
                         p.PolicyNumber DESC;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            "No active policy was found for " +
                            "your membership.");
                    }

                    if (reader["MaximumDependents"] == DBNull.Value)
                    {
                        throw new InvalidOperationException(
                            "Your policy does not have a " +
                            "configured dependent limit. " +
                            "Please contact support.");
                    }

                    int maximum = Convert.ToInt32(reader["MaximumDependents"]);

                    if (maximum < 0)
                    {
                        throw new InvalidOperationException(
                            "Invalid policy dependent limit.");
                    }

                    decimal mainCover = 0m;

                    if (reader["TotalAmount"] != DBNull.Value)
                    {
                        mainCover = Convert.ToDecimal(reader["TotalAmount"]);
                    }

                    return new PolicyDependentRules
                    {
                        PolicyNumber = Convert.ToInt32(reader["PolicyNumber"]),
                        MaximumDependents = maximum,
                        MainCoverAmount = mainCover
                    };
                }
            }
        }

        // =====================================================
        // VALIDATE DEPENDENT FORM
        // =====================================================

        private bool ValidateDependentForm(out DateTime dob)
        {
            dob = DateTime.MinValue;

            string error;

            if (!ValidationHelper.ValidateName(
                FirstName.Text, "First name", out error))
            {
                ShowError(error);
                return false;
            }

            if (!ValidationHelper.ValidateName(
                LastName.Text, "Last name", out error))
            {
                ShowError(error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Relationship.SelectedValue))
            {
                ShowError("Please select the dependent's relationship.");
                return false;
            }

            if (!DateTime.TryParseExact(
                DateOfBirth.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dob))
            {
                ShowError("Please enter a valid date of birth.");
                return false;
            }

            if (dob.Date > DateTime.Today)
            {
                ShowError("Date of birth cannot be in the future.");
                return false;
            }

            // Shared SA ID validation used for beneficiaries.
            if (!BeneficiaryIdentityValidator.Validate(
                IDNumber.Text.Trim(),
                Gender.SelectedValue,
                dob,
                out error))
            {
                ShowError(error);
                return false;
            }

            if (!ValidationHelper.ValidateSAPhone(
                PhoneNumber.Text, false, out error))
            {
                ShowError(error);
                return false;
            }

            return true;
        }

        // =====================================================
        // SAVE BUTTON: INSERT OR UPDATE
        // =====================================================

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (_memberId <= 0)
            {
                ShowError("Please log in again.");
                return;
            }

            DateTime dob;

            if (!ValidateDependentForm(out dob))
                return;

            int memberDependentId;
            int dependentId;

            if (!int.TryParse(EditingMemberDependentId.Value, out memberDependentId))
            {
                memberDependentId = 0;
            }

            if (!int.TryParse(EditingDependentId.Value, out dependentId))
            {
                dependentId = 0;
            }

            if ((dependentId == 0) != (memberDependentId == 0))
            {
                ShowError("Invalid edit information. Please reload the form.");
                return;
            }

            bool isUpdate = dependentId > 0;

            string dependentName =
                FirstName.Text.Trim() + " " + LastName.Text.Trim();

            // The saved values BEFORE an edit, used to decide
            // whether an "updated" email is needed.
            DependentSnapshot before = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();

                    using (SqlTransaction tx =
                        conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            // Lock the member record to serialize
                            // dependent changes for the same member.
                            LockMember(conn, tx);

                            if (isUpdate)
                            {
                                // Editing must not use an extra slot.
                                VerifyDependentOwnership(
                                    conn, tx, dependentId, memberDependentId);
                            }

                            // Load the current active policy.
                            var rules = GetPolicyRules(conn, tx);

                            if (!isUpdate)
                            {
                                int activeCount = GetActiveDependentCount(conn, tx);

                                if (activeCount >= rules.MaximumDependents)
                                {
                                    throw new InvalidOperationException(
                                        "Your policy allows a maximum of " +
                                        rules.MaximumDependents +
                                        " active dependent(s). " +
                                        "You cannot add another.");
                                }
                            }

                            CheckDuplicateDependent(
                                conn, tx, IDNumber.Text.Trim(), dependentId);

                            if (isUpdate)
                            {
                                // Snapshot BEFORE the update runs
                                before = GetSnapshot(conn, tx, memberDependentId);

                                UpdateDependent(
                                    conn, tx, dependentId, memberDependentId, dob);
                            }
                            else
                            {
                                decimal dependentCover =
                                    Math.Round(
                                        rules.MainCoverAmount * DependentCoverFraction,
                                        2);

                                InsertDependent(conn, tx, dob, dependentCover);
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                // Email only after a successful commit.
                // Email errors must not undo saved data.
                try
                {
                    if (!isUpdate)
                    {
                        SendDependentEmail(
                            "added", dependentName, Relationship.SelectedValue);
                    }
                    else if (HasDependentChanged(before, dob))
                    {
                        SendDependentEmail(
                            "updated", dependentName, Relationship.SelectedValue);
                    }
                }
                catch (Exception emailEx)
                {
                    System.Diagnostics.Trace.TraceError(
                        "Dependent notification failed: " + emailEx);
                }

                // Refresh the same page after saving (Post/Redirect/Get).
                RefreshPage(isUpdate ? "updated" : "added");
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("You do not have permission to edit this dependent.");
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Dependent SQL error: " + ex);

                ShowError("Unable to save the dependent. Please try again.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Dependent save error: " + ex);

                ShowError("An unexpected error occurred while saving.");
            }
        }

        // =====================================================
        // LOCK MEMBER RECORD
        // =====================================================

        private void LockMember(SqlConnection conn, SqlTransaction tx)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT MemberID
                FROM MEMBER WITH (UPDLOCK, HOLDLOCK)
                WHERE MemberID = @MemberID;",
                conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                if (cmd.ExecuteScalar() == null)
                {
                    throw new InvalidOperationException(
                        "Member record not found.");
                }
            }
        }

        // =====================================================
        // VERIFY OWNERSHIP BEFORE EDITING
        // =====================================================

        private void VerifyDependentOwnership(
            SqlConnection conn,
            SqlTransaction tx,
            int dependentId,
            int memberDependentId)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT COUNT(*)
                FROM MEMBERDEPENDENT
                WHERE MemberDependentID = @MemberDependentID
                  AND DependentID = @DependentID
                  AND MemberID = @MemberID
                  AND IsActive = 1;",
                conn, tx))
            {
                cmd.Parameters.Add("@MemberDependentID", SqlDbType.Int)
                    .Value = memberDependentId;

                cmd.Parameters.Add("@DependentID", SqlDbType.Int)
                    .Value = dependentId;

                cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                    .Value = _memberId;

                if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                {
                    throw new UnauthorizedAccessException(
                        "Dependent does not belong to member.");
                }
            }
        }

        // =====================================================
        // PREVENT DUPLICATE DEPENDENTS
        // =====================================================

        private void CheckDuplicateDependent(
            SqlConnection conn,
            SqlTransaction tx,
            string idNumber,
            int excludeDependentId)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM DEPENDENT d
                INNER JOIN MEMBERDEPENDENT md
                    ON md.DependentID = d.DependentID
                WHERE md.MemberID = @MemberID
                  AND md.IsActive = 1
                  AND d.IDNumber = @IDNumber
                  AND d.DependentID <> @ExcludeID;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                cmd.Parameters.Add("@IDNumber", SqlDbType.VarChar, 20)
                    .Value = idNumber;

                cmd.Parameters.Add("@ExcludeID", SqlDbType.Int)
                    .Value = excludeDependentId;

                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                {
                    throw new InvalidOperationException(
                        "This dependent is already registered " +
                        "under your membership.");
                }
            }
        }

        // =====================================================
        // INSERT DEPENDENT
        // =====================================================

        private void InsertDependent(
            SqlConnection conn,
            SqlTransaction tx,
            DateTime dob,
            decimal coverAmount)
        {
            const string insertSql = @"
                INSERT INTO DEPENDENT
                (
                    FirstName,
                    LastName,
                    RelationshipToMember,
                    DateOfBirth,
                    IDNumber,
                    PhoneNumber,
                    LifeStatus,
                    IsActive,
                    Gender,
                    DateCovered
                )
                VALUES
                (
                    @FirstName,
                    @LastName,
                    @Relationship,
                    @DateOfBirth,
                    @IDNumber,
                    @PhoneNumber,
                    'Alive',
                    1,
                    @Gender,
                    @DateCovered
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int newDependentId;

            using (SqlCommand cmd = new SqlCommand(insertSql, conn, tx))
            {
                AddDependentParameters(cmd, dob);

                cmd.Parameters.Add("@DateCovered", SqlDbType.Date)
                    .Value = DateTime.Today;

                newDependentId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            const string linkSql = @"
                INSERT INTO MEMBERDEPENDENT
                (
                    MemberID,
                    DependentID,
                    RelationshipToMember,
                    AddedDate,
                    DependentCoverAmount,
                    IsActive
                )
                VALUES
                (
                    @MemberID,
                    @DependentID,
                    @Relationship,
                    @AddedDate,
                    @CoverAmount,
                    1
                );";

            using (SqlCommand cmd = new SqlCommand(linkSql, conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                cmd.Parameters.Add("@DependentID", SqlDbType.Int)
                    .Value = newDependentId;

                cmd.Parameters.Add("@Relationship", SqlDbType.VarChar, 100)
                    .Value = Relationship.SelectedValue;

                cmd.Parameters.Add("@AddedDate", SqlDbType.Date)
                    .Value = DateTime.Today;

                cmd.Parameters.Add("@CoverAmount", SqlDbType.Decimal)
                    .Value = coverAmount;

                cmd.Parameters["@CoverAmount"].Precision = 18;
                cmd.Parameters["@CoverAmount"].Scale = 2;

                if (cmd.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Unable to link dependent to member.");
                }
            }
        }

        // =====================================================
        // UPDATE DEPENDENT
        // =====================================================

        private void UpdateDependent(
            SqlConnection conn,
            SqlTransaction tx,
            int dependentId,
            int memberDependentId,
            DateTime dob)
        {
            const string sql = @"
                UPDATE d
                SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    RelationshipToMember = @Relationship,
                    DateOfBirth = @DateOfBirth,
                    IDNumber = @IDNumber,
                    PhoneNumber = @PhoneNumber,
                    Gender = @Gender,
                    DateUpdatedAt = @UpdatedAt
                FROM DEPENDENT d
                INNER JOIN MEMBERDEPENDENT md
                    ON md.DependentID = d.DependentID
                WHERE d.DependentID = @DependentID
                  AND md.MemberDependentID = @MemberDependentID
                  AND md.MemberID = @MemberID
                  AND md.IsActive = 1;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                AddDependentParameters(cmd, dob);

                cmd.Parameters.Add("@UpdatedAt", SqlDbType.DateTime)
                    .Value = DateTime.Now;

                cmd.Parameters.Add("@DependentID", SqlDbType.Int)
                    .Value = dependentId;

                cmd.Parameters.Add("@MemberDependentID", SqlDbType.Int)
                    .Value = memberDependentId;

                cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                    .Value = _memberId;

                if (cmd.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Unable to update dependent record.");
                }
            }

            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE MEMBERDEPENDENT
                SET
                    RelationshipToMember = @Relationship,
                    UpdatedAt = @UpdatedAt
                WHERE MemberDependentID = @MemberDependentID
                  AND DependentID = @DependentID
                  AND MemberID = @MemberID
                  AND IsActive = 1;",
                conn, tx))
            {
                cmd.Parameters.Add("@Relationship", SqlDbType.VarChar, 100)
                    .Value = Relationship.SelectedValue;

                cmd.Parameters.Add("@UpdatedAt", SqlDbType.DateTime)
                    .Value = DateTime.Now;

                cmd.Parameters.Add("@MemberDependentID", SqlDbType.Int)
                    .Value = memberDependentId;

                cmd.Parameters.Add("@DependentID", SqlDbType.Int)
                    .Value = dependentId;

                cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                    .Value = _memberId;

                if (cmd.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Unable to update dependent relationship.");
                }
            }
        }

        // =====================================================
        // SHARED FORM PARAMETERS
        // =====================================================

        private void AddDependentParameters(SqlCommand cmd, DateTime dob)
        {
            cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 100)
                .Value = FirstName.Text.Trim();

            cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 100)
                .Value = LastName.Text.Trim();

            cmd.Parameters.Add("@Relationship", SqlDbType.VarChar, 100)
                .Value = Relationship.SelectedValue;

            cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date)
                .Value = dob.Date;

            cmd.Parameters.Add("@IDNumber", SqlDbType.VarChar, 20)
                .Value = IDNumber.Text.Trim();

            cmd.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 20)
                .Value = string.IsNullOrWhiteSpace(PhoneNumber.Text)
                    ? (object)DBNull.Value
                    : PhoneNumber.Text.Trim();

            cmd.Parameters.Add("@Gender", SqlDbType.VarChar, 10)
                .Value = Gender.SelectedValue;
        }

        // =====================================================
        // EDIT DEPENDENT
        // =====================================================

        protected void EditDependent_Click(object sender, EventArgs e)
        {
            var button = sender as LinkButton;

            int memberDependentId;

            if (button == null ||
                !int.TryParse(button.CommandArgument, out memberDependentId))
            {
                ShowError("Invalid dependent selection.");
                return;
            }

            const string sql = @"
                SELECT
                    md.MemberDependentID,
                    d.DependentID,
                    d.FirstName,
                    d.LastName,
                    md.RelationshipToMember,
                    d.DateOfBirth,
                    d.IDNumber,
                    d.PhoneNumber,
                    d.Gender
                FROM MEMBERDEPENDENT md
                INNER JOIN DEPENDENT d
                    ON md.DependentID = d.DependentID
                WHERE md.MemberDependentID = @ID
                  AND md.MemberID = @MemberID
                  AND md.IsActive = 1;";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int)
                        .Value = memberDependentId;

                    cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                        .Value = _memberId;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowError("Dependent not found or access denied.");
                            return;
                        }

                        EditingMemberDependentId.Value =
                            reader["MemberDependentID"].ToString();

                        EditingDependentId.Value =
                            reader["DependentID"].ToString();

                        FirstName.Text = reader["FirstName"].ToString();

                        LastName.Text = reader["LastName"].ToString();

                        string relationship =
                            reader["RelationshipToMember"].ToString();

                        if (Relationship.Items.FindByValue(relationship) != null)
                        {
                            Relationship.SelectedValue = relationship;
                        }

                        DateOfBirth.Text =
                            Convert.ToDateTime(reader["DateOfBirth"])
                                .ToString("yyyy-MM-dd");

                        IDNumber.Text = reader["IDNumber"].ToString();

                        PhoneNumber.Text =
                            reader["PhoneNumber"] == DBNull.Value
                                ? ""
                                : reader["PhoneNumber"].ToString();

                        string gender =
                            reader["Gender"] == DBNull.Value
                                ? ""
                                : reader["Gender"].ToString();

                        if (Gender.Items.FindByValue(gender) != null)
                        {
                            Gender.SelectedValue = gender;
                        }

                        FormTitle.Text = "Edit Dependent";

                        SaveButton.Text = "Save Changes";

                        CancelEditButton.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Dependent edit load error: " + ex);

                ShowError("Unable to load dependent details.");
            }
        }

        // =====================================================
        // CANCEL EDIT
        // =====================================================

        protected void CancelEditButton_Click(object sender, EventArgs e)
        {
            ResetForm();

            ErrorPanel.Visible = false;
            SuccessPanel.Visible = false;
        }

        // =====================================================
        // REMOVE DEPENDENT
        // =====================================================

        protected void RemoveDependent_Click(object sender, EventArgs e)
        {
            var button = sender as LinkButton;

            int memberDependentId;

            if (button == null ||
                !int.TryParse(button.CommandArgument, out memberDependentId))
            {
                ShowError("Invalid dependent selection.");
                return;
            }

            string removedName = "";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();

                    using (SqlTransaction tx =
                        conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            LockMember(conn, tx);

                            // Read the name BEFORE the record is deactivated
                            var snap = GetSnapshot(conn, tx, memberDependentId);

                            if (snap == null)
                            {
                                throw new InvalidOperationException(
                                    "Dependent not found or already removed.");
                            }

                            removedName = snap.FirstName + " " + snap.LastName;

                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE MEMBERDEPENDENT
                                SET
                                    IsActive = 0,
                                    RemovedDate = @RemovedDate,
                                    UpdatedAt = @UpdatedAt
                                WHERE MemberDependentID = @ID
                                  AND MemberID = @MemberID
                                  AND IsActive = 1;",
                                conn, tx))
                            {
                                cmd.Parameters.Add("@RemovedDate", SqlDbType.Date)
                                    .Value = DateTime.Today;

                                cmd.Parameters.Add("@UpdatedAt", SqlDbType.DateTime)
                                    .Value = DateTime.Now;

                                cmd.Parameters.Add("@ID", SqlDbType.Int)
                                    .Value = memberDependentId;

                                cmd.Parameters.Add("@MemberID", SqlDbType.Int)
                                    .Value = _memberId;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException(
                                        "Dependent not found or already removed.");
                                }
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                // Email only after a successful commit
                try
                {
                    SendDependentEmail("removed", removedName, "");
                }
                catch (Exception emailEx)
                {
                    System.Diagnostics.Trace.TraceError(
                        "Dependent removal email failed: " + emailEx);
                }

                RefreshPage("removed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Dependent removal error: " + ex);

                ShowError("Unable to remove the dependent.");
            }
        }

        // =====================================================
        // SNAPSHOT OF A SAVED DEPENDENT (for change detection)
        // =====================================================

        private sealed class DependentSnapshot
        {
            public string FirstName;
            public string LastName;
            public string Relationship;
            public string DateOfBirth;
            public string IDNumber;
            public string PhoneNumber;
            public string Gender;
        }

        private DependentSnapshot GetSnapshot(
            SqlConnection conn,
            SqlTransaction tx,
            int memberDependentId)
        {
            const string sql = @"
                SELECT d.FirstName, d.LastName, md.RelationshipToMember,
                       d.DateOfBirth, d.IDNumber, d.PhoneNumber, d.Gender
                FROM MEMBERDEPENDENT md
                INNER JOIN DEPENDENT d ON md.DependentID = d.DependentID
                WHERE md.MemberDependentID = @ID
                  AND md.MemberID = @MemberID
                  AND md.IsActive = 1;";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = memberDependentId;
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;

                    return new DependentSnapshot
                    {
                        FirstName = r["FirstName"].ToString(),
                        LastName = r["LastName"].ToString(),
                        Relationship = r["RelationshipToMember"].ToString(),
                        DateOfBirth = r["DateOfBirth"] == DBNull.Value
                            ? ""
                            : Convert.ToDateTime(r["DateOfBirth"]).ToString("yyyy-MM-dd"),
                        IDNumber = r["IDNumber"].ToString(),
                        PhoneNumber = r["PhoneNumber"] == DBNull.Value
                            ? "" : r["PhoneNumber"].ToString(),
                        Gender = r["Gender"] == DBNull.Value
                            ? "" : r["Gender"].ToString()
                    };
                }
            }
        }

        private bool HasDependentChanged(DependentSnapshot old, DateTime newDob)
        {
            if (old == null) return true;

            return !Same(old.FirstName, FirstName.Text)
                || !Same(old.LastName, LastName.Text)
                || !Same(old.Relationship, Relationship.SelectedValue)
                || !Same(old.DateOfBirth, newDob.ToString("yyyy-MM-dd"))
                || !Same(old.IDNumber, IDNumber.Text)
                || !Same(old.PhoneNumber, PhoneNumber.Text)
                || !Same(old.Gender, Gender.SelectedValue);
        }

        private static bool Same(string a, string b)
        {
            return string.Equals(
                (a ?? "").Trim(),
                (b ?? "").Trim(),
                StringComparison.OrdinalIgnoreCase);
        }

        // =====================================================
        // EMAIL NOTIFICATIONS (to the member)
        // kind: "added", "updated" or "removed"
        // =====================================================

        private void SendDependentEmail(
            string kind,
            string dependentName,
            string relationship)
        {
            string memberName, email;

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "SELECT FirstName, EmailAddress FROM MEMBER " +
                "WHERE MemberID = @MemberID", conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = _memberId;

                conn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;

                    memberName = r["FirstName"].ToString();

                    email = r["EmailAddress"] == DBNull.Value
                        ? ""
                        : r["EmailAddress"].ToString();
                }
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                System.Diagnostics.Trace.TraceWarning(
                    "Dependent email skipped: member " + _memberId +
                    " has no email address.");
                return;
            }

            string today = DateTime.Now.ToString(
                "dd MMM yyyy", CultureInfo.InvariantCulture);

            bool sent;

            switch (kind)
            {
                case "added":
                    sent = HelperClasses.EmailService.SendDependentAddedEmail(
                        email, memberName, dependentName, relationship);
                    break;

                case "updated":
                    sent = HelperClasses.EmailService.SendDependentUpdatedEmail(
                        email, memberName, dependentName, today);
                    break;

                default:
                    sent = HelperClasses.EmailService.SendDependentRemovedEmail(
                        email, memberName, dependentName, today);
                    break;
            }

            if (!sent)
            {
                System.Diagnostics.Trace.TraceWarning(
                    "Dependent " + kind + " email failed: " +
                    HelperClasses.EmailService.LastError);
            }
        }

        // =====================================================
        // RESET FORM
        // =====================================================

        private void ResetForm()
        {
            EditingMemberDependentId.Value = "0";
            EditingDependentId.Value = "0";

            FirstName.Text = "";
            LastName.Text = "";

            Relationship.SelectedIndex = 0;

            DateOfBirth.Text = "";
            IDNumber.Text = "";
            PhoneNumber.Text = "";

            Gender.SelectedIndex = 0;

            FormTitle.Text = "Add a Dependent";

            SaveButton.Text = "Add Dependent";

            CancelEditButton.Visible = false;
        }

        // =====================================================
        // REFRESH THE SAME PAGE (Post/Redirect/Get)
        // =====================================================

        private void RefreshPage(string result)
        {
            string url =
                Request.Url.AbsolutePath +
                "?result=" +
                HttpUtility.UrlEncode(result);

            Response.Redirect(url, false);

            Context.ApplicationInstance.CompleteRequest();
        }

        // =====================================================
        // MESSAGES
        // =====================================================

        private void ShowError(string message)
        {
            ErrorMessage.Text = HttpUtility.HtmlEncode(message);

            ErrorPanel.Visible = true;
            SuccessPanel.Visible = false;
        }

        private void ShowSuccess(string message)
        {
            SuccessMessage.Text = HttpUtility.HtmlEncode(message);

            SuccessPanel.Visible = true;
            ErrorPanel.Visible = false;
        }

        // =====================================================
        // POLICY RULES MODEL
        // =====================================================

        private sealed class PolicyDependentRules
        {
            public int PolicyNumber { get; set; }

            public int MaximumDependents { get; set; }

            public decimal MainCoverAmount { get; set; }
        }
    }
}