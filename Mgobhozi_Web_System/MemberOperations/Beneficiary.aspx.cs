using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class Beneficiary : Page
    {
        private const int MaxBeneficiaries = 2;

        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "DefaultConnection"].ConnectionString;

        private int CurrentMemberId
        {
            get { return MemberSession.MemberID; }
        }

        private List<BeneficiaryModel> BeneficiaryList
        {
            get
            {
                return ViewState["BeneficiaryList"]
                    as List<BeneficiaryModel>
                    ?? new List<BeneficiaryModel>();
            }
            set
            {
                ViewState["BeneficiaryList"] = value;
            }
        }

        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            if (CurrentMemberId <= 0)
            {
                ShowError("Please log in to continue.");

                SaveBtn.Visible = false;
                UpdateBtn.Visible = false;
                AddAnotherPanel.Visible = false;
                return;
            }

            try
            {
                // Always load the logged-in member's
                // existing active beneficiaries.
                var existing = LoadMemberBeneficiaries();

                if (existing.Count > MaxBeneficiaries)
                {
                    ShowError(
                        "More than two active beneficiaries " +
                        "were found. Please contact support.");

                    SaveBtn.Visible = false;
                    UpdateBtn.Visible = false;
                    AddAnotherPanel.Visible = false;
                    return;
                }

                if (existing.Count > 0)
                {
                    BeneficiaryList = existing;

                    PageTitleText.Text = "Manage beneficiaries";

                    PageSubtitleText.Text =
                        "View and update your registered beneficiaries";
                }
                else
                {
                    BeneficiaryList =
                        new List<BeneficiaryModel>
                        {
                            new BeneficiaryModel
                            {
                                IsPrimary = true
                            }
                        };

                    PageTitleText.Text = "Add beneficiaries";

                    PageSubtitleText.Text =
                        "Add the people you'd like to nominate";
                }

                BindRepeater();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Beneficiary load error: " + ex);

                string message = "Unable to load beneficiaries.";
#if DEBUG
                message += " [" + ex.Message + "]";
#endif
                ShowError(message);

                SaveBtn.Visible = false;
                UpdateBtn.Visible = false;
                AddAnotherPanel.Visible = false;
            }
        }

        // =====================================================
        // REPEATER AND BUTTON VISIBILITY
        // =====================================================

        private void BindRepeater()
        {
            var list = BeneficiaryList;

            BeneficiaryRepeater.DataSource = list;
            BeneficiaryRepeater.DataBind();

            RefreshActionButtons();
        }

        private void RefreshActionButtons()
        {
            var list = BeneficiaryList;

            bool hasExisting = list.Any(b =>
                !string.IsNullOrWhiteSpace(b.BeneficiaryID));

            bool hasRows = list.Count > 0;

            SaveBtn.Visible = hasRows && !hasExisting;

            UpdateBtn.Visible = hasRows && hasExisting;

            AddAnotherPanel.Visible =
                hasRows && list.Count < MaxBeneficiaries;
        }

        protected void BeneficiaryRepeater_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var model = (BeneficiaryModel)e.Item.DataItem;

            var removeBtn =
                (LinkButton)e.Item.FindControl("RemoveBtn");

            // Existing database records cannot be removed
            // with the temporary form Remove button.
            removeBtn.Visible =
                BeneficiaryList.Count > 1 &&
                string.IsNullOrWhiteSpace(model.BeneficiaryID);

            var priority =
                (DropDownList)e.Item.FindControl("BeneficiaryPriority");

            priority.SelectedValue =
                model.IsPrimary ? "True" : "False";

            var gender =
                (DropDownList)e.Item.FindControl("Gender");

            if (gender.Items.FindByValue(model.Gender ?? "") != null)
            {
                gender.SelectedValue = model.Gender;
            }

            var relationship =
                (DropDownList)e.Item.FindControl("RelationshipToMember");

            if (relationship.Items.FindByValue(
                model.RelationshipToMember ?? "") != null)
            {
                relationship.SelectedValue =
                    model.RelationshipToMember;
            }
        }

        // =====================================================
        // ADD ANOTHER BENEFICIARY
        // =====================================================

        protected void AddAnotherBtn_Click(object sender, EventArgs e)
        {
            if (CurrentMemberId <= 0)
            {
                ShowError("Please log in again.");
                return;
            }

            ReadFormValues();

            var list = BeneficiaryList;

            if (list.Count >= MaxBeneficiaries)
            {
                ShowError("Only two beneficiaries are allowed.");

                BindRepeater();
                return;
            }

            int existingCount =
                GetActiveBeneficiaryCount(CurrentMemberId);

            int newCount = list.Count(b =>
                string.IsNullOrWhiteSpace(b.BeneficiaryID));

            if (existingCount + newCount >= MaxBeneficiaries)
            {
                ShowError(
                    "You have reached the maximum " +
                    "of two beneficiaries.");

                BindRepeater();
                return;
            }

            list.Add(new BeneficiaryModel
            {
                IsPrimary = false
            });

            BeneficiaryList = list;

            BindRepeater();
        }

        // =====================================================
        // REMOVE UNSAVED BENEFICIARY BLOCK
        // =====================================================

        protected void BeneficiaryRepeater_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "RemoveBeneficiary")
                return;

            ReadFormValues();

            int index;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out index))
                return;

            var list = BeneficiaryList;

            if (list.Count <= 1 ||
                index < 0 ||
                index >= list.Count)
                return;

            // Never silently delete a saved record.
            if (!string.IsNullOrWhiteSpace(list[index].BeneficiaryID))
            {
                ShowError(
                    "Existing beneficiaries cannot be " +
                    "removed using this button.");

                BindRepeater();
                return;
            }

            bool removedPrimary = list[index].IsPrimary;

            list.RemoveAt(index);

            if (removedPrimary && list.Count == 1)
            {
                list[0].IsPrimary = true;
            }

            BeneficiaryList = list;

            BindRepeater();
        }

        // =====================================================
        // READ VALUES FROM REPEATER
        // =====================================================

        private void ReadFormValues()
        {
            var list = new List<BeneficiaryModel>();

            foreach (RepeaterItem item in BeneficiaryRepeater.Items)
            {
                var beneficiary = new BeneficiaryModel
                {
                    BeneficiaryID =
                        ((HiddenField)item.FindControl(
                            "BeneficiaryIDField")).Value,

                    FirstName = GetText(item, "FirstName"),

                    LastName = GetText(item, "LastName"),

                    IDNumber = GetText(item, "IDNumber"),

                    DateOfBirth = GetText(item, "DateOfBirth"),

                    Gender = GetSelected(item, "Gender"),

                    RelationshipToMember =
                        GetSelected(item, "RelationshipToMember"),

                    PhoneNumber = GetText(item, "PhoneNumber"),

                    AlternativePhoneNumber =
                        GetText(item, "AlternativePhoneNumber"),

                    EmailAddress = GetText(item, "EmailAddress"),

                    ResidentialAddress =
                        GetText(item, "ResidentialAddress"),

                    IsPrimary =
                        GetSelected(item, "BeneficiaryPriority")
                        == "True"
                };

                list.Add(beneficiary);
            }

            BeneficiaryList = list;
        }

        private static string GetText(RepeaterItem item, string controlId)
        {
            var control = (TextBox)item.FindControl(controlId);

            return control.Text.Trim();
        }

        private static string GetSelected(RepeaterItem item, string controlId)
        {
            var control = (DropDownList)item.FindControl(controlId);

            return control.SelectedValue;
        }

        // =====================================================
        // VALIDATION
        // =====================================================

        private bool ValidateForm()
        {
            var list = BeneficiaryList;

            var errors = new StringBuilder();

            if (list.Count < 1 || list.Count > MaxBeneficiaries)
            {
                ShowError("You must have one or two beneficiaries.");

                return false;
            }

            // The priority resolution is done inside
            // the save transaction, so selecting a new
            // primary can automatically demote the old one.

            var identities =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < list.Count; i++)
            {
                var b = list[i];

                string error;

                string prefix = "Beneficiary " + (i + 1) + ": ";

                if (!ValidationHelper.ValidateName(
                    b.FirstName, "First name", out error))
                {
                    errors.AppendLine(prefix + error);
                }

                if (!ValidationHelper.ValidateName(
                    b.LastName, "Last name", out error))
                {
                    errors.AppendLine(prefix + error);
                }

                DateTime dob;

                bool validDate =
                    DateTime.TryParseExact(
                        b.DateOfBirth,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out dob);

                if (!validDate)
                {
                    errors.AppendLine(prefix + "Invalid date of birth.");
                }
                else if (!BeneficiaryIdentityValidator.Validate(
                    b.IDNumber,
                    b.Gender,
                    dob,
                    out error))
                {
                    errors.AppendLine(prefix + error);
                }

                if (!string.IsNullOrWhiteSpace(b.IDNumber))
                {
                    if (!identities.Add(b.IDNumber))
                    {
                        errors.AppendLine(prefix + "Duplicate ID number.");
                    }
                }

                if (string.IsNullOrWhiteSpace(b.RelationshipToMember))
                {
                    errors.AppendLine(prefix + "Select a relationship.");
                }

                if (!ValidationHelper.ValidateSAPhone(
                    b.PhoneNumber, true, out error))
                {
                    errors.AppendLine(prefix + error);
                }

                if (!ValidationHelper.ValidateSAPhone(
                    b.AlternativePhoneNumber, false, out error))
                {
                    errors.AppendLine(prefix + error);
                }

                if (!string.IsNullOrWhiteSpace(b.EmailAddress))
                {
                    string normalized;

                    if (!ValidationHelper.ValidateEmail(
                        b.EmailAddress, out normalized, out error))
                    {
                        errors.AppendLine(prefix + error);
                    }
                    else
                    {
                        b.EmailAddress = normalized;
                    }
                }

                if (string.IsNullOrWhiteSpace(b.ResidentialAddress))
                {
                    errors.AppendLine(
                        prefix + "Residential address is required.");
                }

                if (b.ResidentialAddress.Length > 255)
                {
                    errors.AppendLine(prefix + "Address is too long.");
                }

                if (b.FirstName.Length > 100 ||
                    b.LastName.Length > 100)
                {
                    errors.AppendLine(prefix + "Name is too long.");
                }

                if (b.RelationshipToMember.Length > 100)
                {
                    errors.AppendLine(prefix + "Relationship is too long.");
                }
            }

            if (errors.Length > 0)
            {
                ShowError(errors.ToString());
                return false;
            }

            return true;
        }

        // =====================================================
        // SAVE / UPDATE BUTTONS
        // =====================================================

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            SaveAllBeneficiaries();
        }

        protected void UpdateBtn_Click(object sender, EventArgs e)
        {
            SaveAllBeneficiaries();
        }

        private void SaveAllBeneficiaries()
        {
            if (CurrentMemberId <= 0)
            {
                ShowError("Please log in again.");
                return;
            }

            ReadFormValues();

            if (!ValidateForm())
                return;

            try
            {
                // The real state in the database BEFORE saving.
                // Used to work out which beneficiaries were added or changed.
                var before = LoadMemberBeneficiaries();

                // Save new beneficiaries and update existing ones.
                SaveBeneficiariesToDatabase(
                    BeneficiaryList,
                    CurrentMemberId);

                // The save is committed at this point.
                // An email problem must never affect it.
                SendBeneficiaryEmails(before, BeneficiaryList);

                // Redirect back to THIS SAME PAGE so the form
                // reloads the latest data from SQL Server.
                Response.Redirect(Request.Url.AbsolutePath, false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Beneficiary save error: " + ex);

                string message =
                    "Unable to save beneficiary details. Please try again.";
#if DEBUG
                message += " [" + ex.Message + "]";   // Debug builds only
#endif
                ShowError(message);
            }
        }

        // =====================================================
        // EMAIL NOTIFICATIONS (to the member only)
        // Uses the existing EmailService methods:
        //   SendBeneficiaryAddedEmail(to, memberName, beneficiaryName, relationship)
        //   SendBeneficiaryUpdatedEmail(to, memberName, beneficiaryName, updatedDate)
        // =====================================================

        private void SendBeneficiaryEmails(
            List<BeneficiaryModel> before,
            List<BeneficiaryModel> after)
        {
            try
            {
                string memberName, memberEmail;

                if (!TryGetMemberContact(out memberName, out memberEmail))
                {
                    System.Diagnostics.Trace.TraceWarning(
                        "Beneficiary email skipped: member " +
                        CurrentMemberId + " has no email address.");
                    return;
                }

                string today = DateTime.Now.ToString(
                    "dd MMM yyyy", CultureInfo.InvariantCulture);

                foreach (var b in after)
                {
                    string fullName = b.FirstName + " " + b.LastName;

                    // New beneficiary (no ID yet before the save)
                    if (string.IsNullOrWhiteSpace(b.BeneficiaryID))
                    {
                        bool sent = HelperClasses.EmailService.SendBeneficiaryAddedEmail(
                            memberEmail,
                            memberName,
                            fullName,
                            b.RelationshipToMember);

                        if (!sent)
                        {
                            System.Diagnostics.Trace.TraceWarning(
                                "Beneficiary added email failed: " +
                                HelperClasses.EmailService.LastError);
                        }

                        continue;
                    }

                
                    var old = before.FirstOrDefault(
                        x => x.BeneficiaryID == b.BeneficiaryID);

                    if (old != null && HasChanged(old, b))
                    {
                        bool sent = HelperClasses.EmailService.SendBeneficiaryUpdatedEmail(
                            memberEmail,
                            memberName,
                            fullName,
                            today);

                        if (!sent)
                        {
                            System.Diagnostics.Trace.TraceWarning(
                                "Beneficiary updated email failed: " +
                                HelperClasses.EmailService.LastError);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Beneficiary email error: " + ex);
            }
        }

        private static bool HasChanged(BeneficiaryModel a, BeneficiaryModel b)
        {
            return !Same(a.FirstName, b.FirstName)
                || !Same(a.LastName, b.LastName)
                || !Same(a.IDNumber, b.IDNumber)
                || !Same(a.DateOfBirth, b.DateOfBirth)
                || !Same(a.Gender, b.Gender)
                || !Same(a.RelationshipToMember, b.RelationshipToMember)
                || !Same(a.PhoneNumber, b.PhoneNumber)
                || !Same(a.AlternativePhoneNumber, b.AlternativePhoneNumber)
                || !Same(a.EmailAddress, b.EmailAddress)
                || !Same(a.ResidentialAddress, b.ResidentialAddress)
                || a.IsPrimary != b.IsPrimary;
        }

        private static bool Same(string x, string y)
        {
            return string.Equals(
                (x ?? "").Trim(),
                (y ?? "").Trim(),
                StringComparison.OrdinalIgnoreCase);
        }

        private bool TryGetMemberContact(out string name, out string email)
        {
            name = null;
            email = null;

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                "SELECT FirstName, LastName, EmailAddress " +
                "FROM MEMBER WHERE MemberID = @MemberID", conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    CurrentMemberId;

                conn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read() || r["EmailAddress"] == DBNull.Value)
                        return false;

                    name = r["FirstName"] + " " + r["LastName"];
                    email = r["EmailAddress"].ToString();

                    return !string.IsNullOrWhiteSpace(email);
                }
            }
        }

        // =====================================================
        // LOAD ALL REGISTERED BENEFICIARIES
        // =====================================================

        private List<BeneficiaryModel> LoadMemberBeneficiaries()
        {
            var list = new List<BeneficiaryModel>();

            const string sql = @"
                SELECT
                    b.BeneficiaryID,
                    b.FirstName,
                    b.LastName,
                    b.IDNumber,
                    b.DateOfBirth,
                    b.Gender,
                    mb.RelationshipToMember,
                    b.PhoneNumber,
                    b.AlternativePhoneNumber,
                    b.EmailAddress,
                    b.ResidentialAddress,
                    mb.IsPrimaryBeneficiary
                FROM BENEFICIARY b
                INNER JOIN MEMBERBENEFICIARY mb
                    ON b.BeneficiaryID = mb.BeneficiaryID
                WHERE mb.MemberID = @MemberID
                  AND mb.IsActive = 1
                ORDER BY
                    mb.IsPrimaryBeneficiary DESC,
                    b.BeneficiaryID ASC;";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    CurrentMemberId;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new BeneficiaryModel
                        {
                            BeneficiaryID =
                                reader["BeneficiaryID"].ToString(),

                            FirstName =
                                reader["FirstName"].ToString(),

                            LastName =
                                reader["LastName"].ToString(),

                            IDNumber =
                                reader["IDNumber"].ToString(),

                            DateOfBirth =
                                reader["DateOfBirth"] == DBNull.Value
                                ? ""
                                : Convert.ToDateTime(
                                    reader["DateOfBirth"])
                                    .ToString("yyyy-MM-dd"),

                            Gender =
                                reader["Gender"].ToString(),

                            RelationshipToMember =
                                reader["RelationshipToMember"].ToString(),

                            PhoneNumber =
                                reader["PhoneNumber"].ToString(),

                            AlternativePhoneNumber =
                                reader["AlternativePhoneNumber"].ToString(),

                            EmailAddress =
                                reader["EmailAddress"].ToString(),

                            ResidentialAddress =
                                reader["ResidentialAddress"].ToString(),

                            IsPrimary =
                                Convert.ToBoolean(
                                    reader["IsPrimaryBeneficiary"])
                        });
                    }
                }
            }

            return list;
        }

        // =====================================================
        // COUNT ACTIVE BENEFICIARIES
        // =====================================================

        private int GetActiveBeneficiaryCount(int memberId)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT COUNT(*)
                FROM MEMBERBENEFICIARY
                WHERE MemberID = @MemberID
                  AND IsActive = 1;",
                conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    memberId;

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // =====================================================
        // COMMON SQL PARAMETERS
        // =====================================================

        private static object NullableText(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }

        private static void AddBeneficiaryParameters(
            SqlCommand cmd,
            BeneficiaryModel b)
        {
            cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 100)
                .Value = b.FirstName;

            cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 100)
                .Value = b.LastName;

            cmd.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 20)
                .Value = b.PhoneNumber;

            cmd.Parameters.Add("@EmailAddress", SqlDbType.VarChar, 255)
                .Value = NullableText(b.EmailAddress);

            cmd.Parameters.Add("@Gender", SqlDbType.VarChar, 10)
                .Value = b.Gender;

            cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date)
                .Value = DateTime.ParseExact(
                    b.DateOfBirth,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);

            cmd.Parameters.Add("@IDNumber", SqlDbType.VarChar, 20)
                .Value = b.IDNumber;

            cmd.Parameters.Add("@RelationshipToMember", SqlDbType.VarChar, 100)
                .Value = b.RelationshipToMember;

            cmd.Parameters.Add("@AlternativePhoneNumber", SqlDbType.VarChar, 20)
                .Value = NullableText(b.AlternativePhoneNumber);

            cmd.Parameters.Add("@ResidentialAddress", SqlDbType.VarChar, 255)
                .Value = b.ResidentialAddress;
        }

        // =====================================================
        // DATABASE TRANSACTION
        // INSERT NEW + UPDATE EXISTING + SWITCH PRIORITY
        // =====================================================

        private void SaveBeneficiariesToDatabase(
            List<BeneficiaryModel> beneficiaries,
            int memberId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (var tx = conn.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    try
                    {
                        // Lock this member's row so two
                        // simultaneous requests for the same
                        // member cannot both add beneficiaries.
                        using (var lockCmd = new SqlCommand(@"
                            SELECT MemberID
                            FROM MEMBER WITH (UPDLOCK, HOLDLOCK)
                            WHERE MemberID = @MemberID;",
                            conn, tx))
                        {
                            lockCmd.Parameters.Add(
                                "@MemberID", SqlDbType.Int).Value = memberId;

                            if (lockCmd.ExecuteScalar() == null)
                            {
                                throw new InvalidOperationException(
                                    "Member record not found.");
                            }
                        }

                        var existing =
                            GetExistingLinks(conn, tx, memberId);

                        if (existing.Count > MaxBeneficiaries)
                        {
                            throw new InvalidOperationException(
                                "More than two active beneficiaries " +
                                "already exist for this member.");
                        }

                        var postedIds = new HashSet<int>();

                        int newRecords = 0;

                        // Check that all posted saved IDs
                        // belong to the current member.
                        foreach (var b in beneficiaries)
                        {
                            int id;

                            if (string.IsNullOrWhiteSpace(b.BeneficiaryID))
                            {
                                newRecords++;
                                continue;
                            }

                            if (!int.TryParse(b.BeneficiaryID, out id))
                            {
                                throw new InvalidOperationException(
                                    "Invalid beneficiary ID.");
                            }

                            if (!postedIds.Add(id))
                            {
                                throw new InvalidOperationException(
                                    "Duplicate beneficiary record.");
                            }

                            if (!existing.Any(x => x.BeneficiaryID == id))
                            {
                                throw new UnauthorizedAccessException(
                                    "Beneficiary does not belong " +
                                    "to this member.");
                            }
                        }

                        // Prevent silently dropping an
                        // existing beneficiary from the form.
                        if (postedIds.Count != existing.Count)
                        {
                            throw new InvalidOperationException(
                                "The beneficiary list changed. " +
                                "Please reload the page.");
                        }

                        if (existing.Count + newRecords > MaxBeneficiaries)
                        {
                            throw new InvalidOperationException(
                                "Only two active beneficiaries " +
                                "are allowed.");
                        }

                        // Verify no duplicate identity is
                        // registered within the member's
                        // existing beneficiary records.
                        foreach (var b in beneficiaries)
                        {
                            int excludedId = 0;

                            int.TryParse(b.BeneficiaryID, out excludedId);

                            CheckDuplicateIdentity(
                                conn, tx, memberId, b.IDNumber, excludedId);
                        }

                        var savedRecords = new List<SavedBeneficiary>();

                        foreach (var b in beneficiaries)
                        {
                            int beneficiaryId;

                            if (string.IsNullOrWhiteSpace(b.BeneficiaryID))
                            {
                                beneficiaryId =
                                    InsertBeneficiary(conn, tx, b);

                                InsertMemberLink(
                                    conn, tx,
                                    memberId,
                                    beneficiaryId,
                                    b.RelationshipToMember);
                            }
                            else
                            {
                                beneficiaryId =
                                    Convert.ToInt32(b.BeneficiaryID);

                                UpdateBeneficiary(
                                    conn, tx,
                                    memberId,
                                    beneficiaryId,
                                    b);
                            }

                            savedRecords.Add(
                                new SavedBeneficiary
                                {
                                    BeneficiaryID = beneficiaryId,
                                    SelectedPrimary = b.IsPrimary,
                                    WasPrimary = existing.Any(x =>
                                        x.BeneficiaryID == beneficiaryId &&
                                        x.IsPrimary)
                                });
                        }

                        int primaryId =
                            ResolvePrimaryBeneficiary(savedRecords);

                        SetPrimaryBeneficiary(
                            conn, tx, memberId, primaryId);

                        // Verify database state before commit.
                        int finalCount;
                        int primaryCount;

                        using (var cmd = new SqlCommand(@"
                            SELECT
                                COUNT(*) AS TotalCount,
                                COALESCE(SUM(
                                    CASE
                                        WHEN IsPrimaryBeneficiary = 1
                                        THEN 1 ELSE 0
                                    END), 0) AS PrimaryCount
                            FROM MEMBERBENEFICIARY
                            WHERE MemberID = @MemberID
                              AND IsActive = 1;",
                            conn, tx))
                        {
                            cmd.Parameters.Add(
                                "@MemberID", SqlDbType.Int).Value = memberId;

                            using (var reader = cmd.ExecuteReader())
                            {
                                reader.Read();

                                finalCount =
                                    Convert.ToInt32(reader["TotalCount"]);

                                primaryCount =
                                    Convert.ToInt32(reader["PrimaryCount"]);
                            }
                        }

                        if (finalCount < 1 ||
                            finalCount > MaxBeneficiaries ||
                            primaryCount != 1)
                        {
                            throw new InvalidOperationException(
                                "Beneficiary priority or count " +
                                "validation failed.");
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
        }

        // =====================================================
        // READ EXISTING ACTIVE LINKS IN TRANSACTION
        // =====================================================

        private List<ExistingLink> GetExistingLinks(
            SqlConnection conn,
            SqlTransaction tx,
            int memberId)
        {
            var list = new List<ExistingLink>();

            using (var cmd = new SqlCommand(@"
                SELECT
                    BeneficiaryID,
                    IsPrimaryBeneficiary
                FROM MEMBERBENEFICIARY
                    WITH (UPDLOCK, HOLDLOCK)
                WHERE MemberID = @MemberID
                  AND IsActive = 1;",
                conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    memberId;

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ExistingLink
                        {
                            BeneficiaryID =
                                Convert.ToInt32(reader["BeneficiaryID"]),

                            IsPrimary =
                                Convert.ToBoolean(
                                    reader["IsPrimaryBeneficiary"])
                        });
                    }
                }
            }

            return list;
        }

        // =====================================================
        // CHECK DUPLICATE ID NUMBER
        // =====================================================

        private void CheckDuplicateIdentity(
            SqlConnection conn,
            SqlTransaction tx,
            int memberId,
            string idNumber,
            int excludeBeneficiaryId)
        {
            using (var cmd = new SqlCommand(@"
                SELECT COUNT(*)
                FROM BENEFICIARY b
                INNER JOIN MEMBERBENEFICIARY mb
                    ON mb.BeneficiaryID = b.BeneficiaryID
                WHERE mb.MemberID = @MemberID
                  AND mb.IsActive = 1
                  AND b.IDNumber = @IDNumber
                  AND b.BeneficiaryID <> @ExcludedID;",
                conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    memberId;

                cmd.Parameters.Add("@IDNumber", SqlDbType.VarChar, 20)
                    .Value = idNumber;

                cmd.Parameters.Add("@ExcludedID", SqlDbType.Int)
                    .Value = excludeBeneficiaryId;

                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                {
                    throw new InvalidOperationException(
                        "A beneficiary with this ID number " +
                        "is already registered.");
                }
            }
        }

        // =====================================================
        // INSERT BENEFICIARY
        // =====================================================

        private int InsertBeneficiary(
            SqlConnection conn,
            SqlTransaction tx,
            BeneficiaryModel b)
        {
            const string sql = @"
                INSERT INTO BENEFICIARY
                (
                    FirstName,
                    LastName,
                    PhoneNumber,
                    EmailAddress,
                    Gender,
                    DateOfBirth,
                    IDNumber,
                    RelationshipToMember,
                    AlternativePhoneNumber,
                    BeneficiaryStatus,
                    ResidentialAddress,
                    DateAdded,
                    LifeStatus
                )
                VALUES
                (
                    @FirstName,
                    @LastName,
                    @PhoneNumber,
                    @EmailAddress,
                    @Gender,
                    @DateOfBirth,
                    @IDNumber,
                    @RelationshipToMember,
                    @AlternativePhoneNumber,
                    'Pending',
                    @ResidentialAddress,
                    @DateAdded,
                    'Alive'
                );

                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                AddBeneficiaryParameters(cmd, b);

                cmd.Parameters.Add("@DateAdded", SqlDbType.Date)
                    .Value = DateTime.Today;

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // =====================================================
        // INSERT MEMBER-BENEFICIARY LINK
        // =====================================================

        private void InsertMemberLink(
            SqlConnection conn,
            SqlTransaction tx,
            int memberId,
            int beneficiaryId,
            string relationship)
        {
            const string sql = @"
                INSERT INTO MEMBERBENEFICIARY
                (
                    MemberID,
                    BeneficiaryID,
                    RelationshipToMember,
                    StartDate,
                    IsPrimaryBeneficiary,
                    IsActive
                )
                VALUES
                (
                    @MemberID,
                    @BeneficiaryID,
                    @RelationshipToMember,
                    @StartDate,
                    0,
                    1
                );";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    memberId;

                cmd.Parameters.Add("@BeneficiaryID", SqlDbType.Int).Value =
                    beneficiaryId;

                cmd.Parameters.Add(
                    "@RelationshipToMember", SqlDbType.VarChar, 100)
                    .Value = relationship;

                cmd.Parameters.Add("@StartDate", SqlDbType.Date)
                    .Value = DateTime.Today;

                cmd.ExecuteNonQuery();
            }
        }

        // =====================================================
        // UPDATE EXISTING BENEFICIARY
        // =====================================================

        private void UpdateBeneficiary(
            SqlConnection conn,
            SqlTransaction tx,
            int memberId,
            int beneficiaryId,
            BeneficiaryModel b)
        {
            const string sql = @"
                UPDATE b
                SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    PhoneNumber = @PhoneNumber,
                    EmailAddress = @EmailAddress,
                    Gender = @Gender,
                    DateOfBirth = @DateOfBirth,
                    IDNumber = @IDNumber,
                    RelationshipToMember =
                        @RelationshipToMember,
                    AlternativePhoneNumber =
                        @AlternativePhoneNumber,
                    ResidentialAddress =
                        @ResidentialAddress
                FROM BENEFICIARY b
                INNER JOIN MEMBERBENEFICIARY mb
                    ON mb.BeneficiaryID = b.BeneficiaryID
                WHERE b.BeneficiaryID = @BeneficiaryID
                  AND mb.MemberID = @MemberID
                  AND mb.IsActive = 1;";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                AddBeneficiaryParameters(cmd, b);

                cmd.Parameters.Add("@BeneficiaryID", SqlDbType.Int).Value =
                    beneficiaryId;

                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    memberId;

                if (cmd.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Unable to update existing beneficiary.");
                }
            }

            // Keep the relationship in the link table
            // synchronized with the beneficiary record.
            using (var cmd = new SqlCommand(@"
                UPDATE MEMBERBENEFICIARY
                SET RelationshipToMember =
                    @RelationshipToMember
                WHERE MemberID = @MemberID
                  AND BeneficiaryID = @BeneficiaryID
                  AND IsActive = 1;",
                conn, tx))
            {
                cmd.Parameters.Add(
                    "@RelationshipToMember", SqlDbType.VarChar, 100)
                    .Value = b.RelationshipToMember;

                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    memberId;

                cmd.Parameters.Add("@BeneficiaryID", SqlDbType.Int).Value =
                    beneficiaryId;

                if (cmd.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Unable to update beneficiary relationship.");
                }
            }
        }

        // =====================================================
        // CHOOSE THE PRIMARY BENEFICIARY
        // =====================================================

        private int ResolvePrimaryBeneficiary(
            List<SavedBeneficiary> records)
        {
            if (records.Count == 0)
            {
                throw new InvalidOperationException(
                    "No beneficiaries were provided.");
            }

            if (records.Count == 1)
            {
                return records[0].BeneficiaryID;
            }

            var selected = records
                .Where(x => x.SelectedPrimary)
                .ToList();

            if (selected.Count == 1)
            {
                return selected[0].BeneficiaryID;
            }

            if (selected.Count == 2)
            {
                // The previous primary was left selected,
                // but the member promoted the secondary.
                var promoted = selected
                    .Where(x => !x.WasPrimary)
                    .ToList();

                if (promoted.Count == 1)
                {
                    return promoted[0].BeneficiaryID;
                }

                throw new InvalidOperationException(
                    "Please select only one primary beneficiary.");
            }

            // Neither is selected as primary.
            // If the previous primary was demoted,
            // automatically promote the other.
            var previousPrimary = records
                .FirstOrDefault(x => x.WasPrimary);

            if (previousPrimary != null)
            {
                var other = records.First(
                    x => x.BeneficiaryID !=
                    previousPrimary.BeneficiaryID);

                return other.BeneficiaryID;
            }

            throw new InvalidOperationException(
                "Please select a primary beneficiary.");
        }

        // =====================================================
        // SWITCH PRIMARY / SECONDARY IN DATABASE
        // =====================================================

        private void SetPrimaryBeneficiary(
            SqlConnection conn,
            SqlTransaction tx,
            int memberId,
            int primaryId)
        {
            const string sql = @"
                UPDATE MEMBERBENEFICIARY
                SET IsPrimaryBeneficiary =
                    CASE
                        WHEN BeneficiaryID = @PrimaryID
                        THEN 1
                        ELSE 0
                    END
                WHERE MemberID = @MemberID
                  AND IsActive = 1;";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@PrimaryID", SqlDbType.Int).Value =
                    primaryId;

                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    memberId;

                cmd.ExecuteNonQuery();
            }
        }

        // =====================================================
        // ERROR DISPLAY
        // =====================================================

        private void ShowError(string message)
        {
            ErrorPanel.Visible = true;

            ErrorMessage.Text =
                HttpUtility.HtmlEncode(message)
                    .Replace("\r\n", "<br/>")
                    .Replace("\n", "<br/>");
        }

        // =====================================================
        // INTERNAL MODELS
        // =====================================================

        private sealed class ExistingLink
        {
            public int BeneficiaryID { get; set; }
            public bool IsPrimary { get; set; }
        }

        private sealed class SavedBeneficiary
        {
            public int BeneficiaryID { get; set; }
            public bool SelectedPrimary { get; set; }
            public bool WasPrimary { get; set; }
        }
    }

    // =========================================================
    // BENEFICIARY MODEL
    // =========================================================

    [Serializable]
    public class BeneficiaryModel
    {
        public string BeneficiaryID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string IDNumber { get; set; }

        public string DateOfBirth { get; set; }

        public string Gender { get; set; }

        public string RelationshipToMember { get; set; }

        public string PhoneNumber { get; set; }

        public string AlternativePhoneNumber { get; set; }

        public string EmailAddress { get; set; }

        public string ResidentialAddress { get; set; }

        public bool IsPrimary { get; set; }
    }
}