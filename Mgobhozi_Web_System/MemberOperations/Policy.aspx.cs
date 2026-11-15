using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class Policy : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // How much of monthly income we consider a "comfortable" premium ceiling
        private const decimal AffordabilityFraction = 0.10m; // 10% of income

        private int? _currentPolicyNumber = null;
        private int? _currentPolicyTypeId = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!MemberSession.IsLoggedIn)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }
            StartDate.Attributes["min"] = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

            if (!IsPostBack)
            {
                StartDate.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"); // Default to tomorrow
                LoadCurrentPolicy();
                BindPolicyTypes();
                BindRecommendations();
            }
        }


        private void LoadCurrentPolicy()
        {
            const string query = @"
                SELECT TOP 1 p.PolicyNumber, p.PolicyTypeID, pt.PolicyName, pt.PolicyPrice
                FROM POLICY p
                JOIN POLICYTYPE pt ON p.PolicyTypeID = pt.PolicyTypeID
                WHERE p.MemberID = @MemberID AND p.Status = 'Active'
                ORDER BY p.StartDate DESC";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = MemberSession.MemberID;
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _currentPolicyNumber = Convert.ToInt32(reader["PolicyNumber"]);
                        _currentPolicyTypeId = Convert.ToInt32(reader["PolicyTypeID"]);

                        CurrentPolicyPanel.Visible = true;
                        CurrentPolicyNameLiteral.Text = reader["PolicyName"].ToString();
                        CurrentPolicyPriceLiteral.Text = Convert.ToDecimal(reader["PolicyPrice"]).ToString("N0");

                        PageHeading.Text = "Update your policy.";
                        PageSubheading.Text = "Switch to a different plan or review your current cover";
                        RegisterBtn.Text = "Switch to this plan";
                    }
                }
            }
        }

        private void BindPolicyTypes()
        {
            const string query = @"
                SELECT PolicyTypeID, PolicyName, PolicyPrice, CoverAmount, PolicyTypeDescription
                FROM POLICYTYPE
                WHERE IsActive = 1
                ORDER BY PolicyName";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    PolicyTypeDropDown.DataSource = table;
                    PolicyTypeDropDown.DataTextField = "PolicyName";
                    PolicyTypeDropDown.DataValueField = "PolicyTypeID";
                    PolicyTypeDropDown.DataBind();
                    PolicyTypeDropDown.Items.Insert(0, new ListItem("Select a policy type", ""));
                }
            }
        }

        // ---------- Income-based recommendation engine ----------
        private void BindRecommendations()
        {
            decimal income = GetMemberIncome();
            decimal budget = income * AffordabilityFraction;

            var affordable = GetPolicyTypesWithinBudget(budget);

            if (affordable.Count > 0)
            {
                RecommendationNote.Text = "Based on your income, these plans fit comfortably within roughly 10% of your monthly earnings.";
                RecommendedPolicies.DataSource = affordable;
            }
            else
            {
                // Fallback: no plan fits comfortably — show the 3 cheapest instead
                RecommendationNote.Text = "These are our most affordable plans currently available.";
                RecommendedPolicies.DataSource = GetCheapestPolicyTypes(3);
            }

            RecommendedPolicies.DataBind();
        }

        private decimal GetMemberIncome()
        {
            const string query = "SELECT Income FROM MEMBER WHERE MemberID = @MemberID";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = MemberSession.MemberID;
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0m;
            }
        }

        private List<PolicyTypeDetails> GetPolicyTypesWithinBudget(decimal budget)
        {
            var results = new List<PolicyTypeDetails>();

            const string query = @"
                SELECT TOP 3 PolicyTypeID, PolicyName, PolicyPrice, CoverAmount, PolicyTypeDescription
                FROM POLICYTYPE
                WHERE IsActive = 1 AND PolicyPrice <= @Budget
                ORDER BY CoverAmount DESC"; // best cover within what they can afford

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Budget", SqlDbType.Decimal).Value = budget;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(ReadPolicyTypeDetails(reader));
                    }
                }
            }
            return results;
        }

        private List<PolicyTypeDetails> GetCheapestPolicyTypes(int count)
        {
            var results = new List<PolicyTypeDetails>();

            string query = @"
                SELECT TOP (@Count) PolicyTypeID, PolicyName, PolicyPrice, CoverAmount, PolicyTypeDescription
                FROM POLICYTYPE
                WHERE IsActive = 1
                ORDER BY PolicyPrice ASC";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Count", SqlDbType.Int).Value = count;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(ReadPolicyTypeDetails(reader));
                    }
                }
            }
            return results;
        }

        private PolicyTypeDetails ReadPolicyTypeDetails(SqlDataReader reader)
        {
            return new PolicyTypeDetails
            {
                PolicyTypeID = (int)reader["PolicyTypeID"],
                PolicyName = reader["PolicyName"].ToString(),
                PolicyPrice = (decimal)reader["PolicyPrice"],
                CoverAmount = (decimal)reader["CoverAmount"],
                PolicyTypeDescription = reader["PolicyTypeDescription"].ToString()
            };
        }

        // ---------- Selecting a plan / category ----------

        protected void RecommendedPolicies_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "SelectPolicy") return;

            int policyTypeId;
            if (!int.TryParse(e.CommandArgument.ToString(), out policyTypeId)) return;

            var details = GetPolicyTypeDetails(policyTypeId);
            if (details == null)
            {
                ShowError("That plan is no longer available.");
                return;
            }

            // Select the plan, and auto-select the category that fits it
            SelectIfExists(PolicyTypeDropDown, policyTypeId.ToString());
            SelectIfExists(CategoryDropDown, CategoryHelper.SuggestCategory(details.PolicyName));

            RefreshSummary();
        }

        protected void PolicyTypeDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSummary();
        }

        protected void CategoryDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSummary();
        }

        private static void SelectIfExists(DropDownList list, string value)
        {
            var match = list.Items.FindByValue(value ?? "");
            if (match != null)
            {
                list.ClearSelection();
                match.Selected = true;
            }
        }

        /// <summary>
        /// One place that updates everything the member sees: description, price and cover
        /// (adjusted for the chosen category), the adjustment note, and the category terms.
        /// </summary>
        private void RefreshSummary()
        {
            string category = CategoryDropDown.SelectedValue;

            // Terms depend only on the category
            TermsText.Text = CategoryHelper.GetTerms(category);

            if (string.IsNullOrEmpty(PolicyTypeDropDown.SelectedValue))
            {
                PolicyTypeDescriptionText.Text = "";
                PolicyPriceText.Text = "";
                CoverAmountText.Text = "";
                CategoryNoteText.Text = "";
                return;
            }

            var details = GetPolicyTypeDetails(int.Parse(PolicyTypeDropDown.SelectedValue));
            if (details == null)
            {
                PolicyTypeDescriptionText.Text = "";
                PolicyPriceText.Text = "";
                CoverAmountText.Text = "";
                CategoryNoteText.Text = "";
                return;
            }

            PolicyTypeDescriptionText.Text = details.PolicyTypeDescription;

            if (CategoryHelper.IsValidCategory(category))
            {
                decimal priceMult, coverMult;
                CategoryHelper.GetMultipliers(category, out priceMult, out coverMult);

                PolicyPriceText.Text = CategoryHelper.AdjustPrice(details.PolicyPrice, category).ToString("C");
                CoverAmountText.Text = CategoryHelper.AdjustCover(details.CoverAmount, category).ToString("C");
                CategoryNoteText.Text = string.Format(CultureInfo.InvariantCulture,
                    "{0} category applied: price ×{1:0.00}, cover ×{2:0.00}", category, priceMult, coverMult);
            }
            else
            {
                PolicyPriceText.Text = details.PolicyPrice.ToString("C");
                CoverAmountText.Text = details.CoverAmount.ToString("C");
                CategoryNoteText.Text = "";
            }
        }

        private PolicyTypeDetails GetPolicyTypeDetails(int policyTypeId)
        {
            const string query = @"
                SELECT PolicyTypeID, PolicyName, PolicyPrice, CoverAmount, PolicyTypeDescription, MaximumDependents
                FROM POLICYTYPE
                WHERE PolicyTypeID = @PolicyTypeID AND IsActive = 1";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@PolicyTypeID", SqlDbType.Int).Value = policyTypeId;
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new PolicyTypeDetails
                        {
                            PolicyTypeID = (int)reader["PolicyTypeID"],
                            PolicyName = reader["PolicyName"].ToString(),
                            PolicyPrice = (decimal)reader["PolicyPrice"],
                            CoverAmount = (decimal)reader["CoverAmount"],
                            PolicyTypeDescription = reader["PolicyTypeDescription"].ToString(),
                            MaximumDependents = (int)reader["MaximumDependents"]
                        };
                    }
                }
            }
            return null;
        }

        protected void AcceptTermsValidator_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = AcceptTermsCheckBox.Checked;
        }

        protected void RegisterBtn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (string.IsNullOrEmpty(PolicyTypeDropDown.SelectedValue))
            {
                ShowError("Please select a policy type.");
                return;
            }

            string category = CategoryDropDown.SelectedValue;
            if (!CategoryHelper.IsValidCategory(category))
            {
                ShowError("Please select a category.");
                return;
            }

            DateTime startDate;
            if (!DateTime.TryParseExact(StartDate.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out startDate))
            {
                ShowError("Please enter a valid start date.");
                return;
            }

            if (startDate.Date <= DateTime.Today)
            {
                ShowError("Start date must be from tomorrow onwards.");
                return;
            }

            int policyTypeId = int.Parse(PolicyTypeDropDown.SelectedValue);

            var details = GetPolicyTypeDetails(policyTypeId);
            if (details == null)
            {
                ShowError("The selected policy type is no longer available.");
                return;
            }

            // Category effect is calculated here on the server, never taken from the page
            decimal adjustedPrice = CategoryHelper.AdjustPrice(details.PolicyPrice, category);
            decimal adjustedCover = CategoryHelper.AdjustCover(details.CoverAmount, category);
            string terms = CategoryHelper.GetTerms(category);

            // Re-check current active policy server-side (don't trust page state)
            LoadCurrentPolicy();

            if (_currentPolicyTypeId.HasValue && _currentPolicyTypeId.Value == policyTypeId)
            {
                ShowError("You are already registered on this plan.");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        //If switching plans, deactivate the existing one first
                        if (_currentPolicyNumber.HasValue)
                        {
                            DeactivatePolicy(conn, tx, _currentPolicyNumber.Value);
                        }

                        InsertPolicy(conn, tx,
                            memberId: MemberSession.MemberID,
                            policyTypeId: policyTypeId,
                            totalAmount: adjustedCover,
                            status: "Active",
                            startDate: startDate,
                            expiryDate: startDate.AddYears(1),
                            policyDescription: details.PolicyTypeDescription,
                            termsAndConditions: terms,
                            standardPrice: adjustedPrice,
                            category: category
                        );

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }

                bool wasSwitch = _currentPolicyNumber.HasValue;

                // The policy is already saved at this point, so an email or card problem
                // must never stop the member reaching the dashboard.
                try
                {
                    SendPolicyEmail(details, adjustedPrice, adjustedCover, wasSwitch);
                }
                catch (Exception emailEx)
                {
                    System.Diagnostics.Debug.WriteLine("Policy email failed: " + emailEx.Message);
                }

                Response.Redirect("~/MemberOperations/MemberDashBoard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowError("We couldn't register this policy. " + ex.Message);
            }
        }

        private void DeactivatePolicy(SqlConnection conn, SqlTransaction tx, int policyNumber)
        {
            const string query = "UPDATE POLICY SET Status = 'Inactive' WHERE PolicyNumber = @PolicyNumber";
            using (var cmd = new SqlCommand(query, conn, tx))
            {
                cmd.Parameters.Add("@PolicyNumber", SqlDbType.Int).Value = policyNumber;
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertPolicy(SqlConnection conn, SqlTransaction tx, int memberId, int policyTypeId, decimal totalAmount, string status,
            DateTime startDate, DateTime expiryDate, string policyDescription, string termsAndConditions,
            decimal standardPrice, string category)
        {
            const string query = @"
                INSERT INTO POLICY
                    (MemberID, PolicyTypeID, TotalAmount, Status, StartDate, ExiryDate,
                     PolicyDescription, [Terms&Condition], StandardPrice, Category)
                VALUES
                    (@MemberID, @PolicyTypeID, @TotalAmount, @Status, @StartDate, @ExiryDate,
                     @PolicyDescription, @TermsAndCondition, @StandardPrice, @Category)";

            using (var cmd = new SqlCommand(query, conn, tx))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                cmd.Parameters.Add("@PolicyTypeID", SqlDbType.Int).Value = policyTypeId;
                cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = totalAmount;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = status;
                cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate;
                cmd.Parameters.Add("@ExiryDate", SqlDbType.Date).Value = expiryDate;
                cmd.Parameters.Add("@PolicyDescription", SqlDbType.VarChar, 50).Value = Truncate(policyDescription, 50);

                // Full category terms (the desktop app saves these in full too).
                // If your column is narrower than the text, widen it - see the note I gave you.
                cmd.Parameters.Add("@TermsAndCondition", SqlDbType.VarChar, -1).Value = termsAndConditions ?? "";

                cmd.Parameters.Add("@StandardPrice", SqlDbType.Decimal).Value = standardPrice;
                cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = category;

                cmd.ExecuteNonQuery();
            }
        }

        private void SendPolicyEmail(PolicyTypeDetails details, decimal price, decimal cover, bool wasSwitch)
        {
            // ADJUST: "Surname" must match the column name in your MEMBER table
            const string query = "SELECT FirstName, LastName, EmailAddress FROM MEMBER WHERE MemberID = @MemberID";

            string firstName, fullName, email;

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = MemberSession.MemberID;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return;

                    firstName = reader["FirstName"].ToString();
                    fullName = firstName + " " + reader["LastName"].ToString();
                    email = reader["EmailAddress"].ToString();
                }
            }   

            if (wasSwitch)
            {
                // The card holds the member ID, so the existing card still works after a plan change
                HelperClasses.EmailService.SendPolicyTypeChangedEmail(
                    email, firstName, details.PolicyName,
                    price.ToString("N0"), cover.ToString("N0"),
                    DateTime.Now.ToString("dd MMM yyyy"));
                return;
            }

            // First policy: generate the member card and attach it to the welcome email
            byte[] cardPng = null;
            try
            {
                cardPng = MemberCardGenerator.CreatePng(MemberSession.MemberID, fullName, GetCardVersion());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Card generation failed: " + ex.Message);
            }

            bool sent = HelperClasses.EmailService.SendWelcomeEmail(
                email, firstName, "PENDING", details.PolicyName,
                DateTime.Now.ToString("dd MMM yyyy"), cardPng);

            if (!sent)
                System.Diagnostics.Debug.WriteLine("Welcome email failed: " + HelperClasses.EmailService.LastError);
        }

        // ADJUST: return the same card version the desktop app uses for this member.
        // 1 matches the example in the desktop MemberCardGenerator. A wrong version
        // makes the desktop scanner reject the QR code.
        private int GetCardVersion()
        {
            return 1;
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorPanel.Visible = true;
        }

        private class PolicyTypeDetails
        {
            public int PolicyTypeID { get; set; }
            public string PolicyName { get; set; }
            public decimal PolicyPrice { get; set; }
            public decimal CoverAmount { get; set; }
            public string PolicyTypeDescription { get; set; }
            public int MaximumDependents { get; set; }
        }
    }
}