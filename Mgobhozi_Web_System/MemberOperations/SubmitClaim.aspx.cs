using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class SubmitClaim : Page
    {
        private int _memberId;
        private int _policyNumber;
        private decimal _coverAmount;     
        private decimal _dependentCoverCap; 
        private DateTime _policyStartDate;
        private string _connStr;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            _memberId = Convert.ToInt32(Session["UserId"]);
            _connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            if (!IsPostBack)
            {
                RunEligibilityChecks();
            }
        }

        private void RunEligibilityChecks()
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string policyQuery = @"
                    SELECT TOP 1 PolicyNumber, Status, StartDate, TotalAmount
                    FROM POLICY
                    WHERE MemberID = @MemberId
                    ORDER BY StartDate DESC";

                using (SqlCommand cmd = new SqlCommand(policyQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberId", _memberId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowError("No policy found on your account. Please find or register for one the availble policies.");
                            BtnStep1Next.Enabled = false;
                            return;
                        }

                        _policyNumber = Convert.ToInt32(reader["PolicyNumber"]);
                        _policyStartDate = Convert.ToDateTime(reader["StartDate"]);
                        _coverAmount = Convert.ToDecimal(reader["TotalAmount"]);
                        _dependentCoverCap = _coverAmount * 0.7m;

                        string status = reader["Status"].ToString();
                        bool policyOk = status.Equals("Active", StringComparison.OrdinalIgnoreCase);
                        ChkPolicyStatus.Text = policyOk
                            ? "[OK] Policy status: Active"
                            : "[X] Policy status: " + status + " — must be Active to claim.";

                        int months = ((DateTime.Today.Year - _policyStartDate.Year) * 12) + DateTime.Today.Month - _policyStartDate.Month;
                        bool waitingOk = months >= 6;
                        ChkWaitingPeriod.Text = waitingOk
                            ? "[OK] Waiting period satisfied (" + months + " months active)"
                            : "[X] Waiting period not satisfied — only " + months + " month(s) active (minimum 6 required).";

                        ViewState["PolicyOk"] = policyOk;
                        ViewState["WaitingOk"] = waitingOk;
                        ViewState["PolicyNumber"] = _policyNumber;
                        ViewState["CoverAmount"] = _coverAmount;
                        ViewState["PolicyStartDate"] = _policyStartDate;
                    }
                }
                string claimQuery = "SELECT COUNT(*) FROM CLAIM WHERE PolicyNumber = @PolicyNumber AND ClaimStatus IN ('Pending', 'Under review')";
                bool noOpenClaim;
                using (SqlCommand cmd = new SqlCommand(claimQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@PolicyNumber", _policyNumber);
                    int openClaims = (int)cmd.ExecuteScalar();
                    noOpenClaim = openClaims == 0;
                    ChkOpenClaim.Text = noOpenClaim
                        ? "[OK] No existing open claim on this policy"
                        : "[X] An open claim already exists on this policy. Only one active claim is permitted.";
                }
                ViewState["NoOpenClaim"] = noOpenClaim;
                string paymentQuery = "SELECT COUNT(*) FROM PAYMENT WHERE PolicyNumber = @PolicyNumber AND PaymentStatus = 'Overdue'";
                bool paymentsOk;
                using (SqlCommand cmd = new SqlCommand(paymentQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@PolicyNumber", _policyNumber);
                    int overdueCount = (int)cmd.ExecuteScalar();
                    paymentsOk = overdueCount == 0;
                    ChkPayments.Text = paymentsOk
                        ? "[OK] No overdue payments on this policy"
                        : "[!] Overdue payments found — this may reduce your claim amount.";
                }
                ViewState["PaymentsOk"] = paymentsOk;

                bool allPass = (bool)ViewState["PolicyOk"] && (bool)ViewState["WaitingOk"] && noOpenClaim;
                BtnStep1Next.Enabled = allPass;
            }
        }

        protected void BtnStep1Next_Click(object sender, EventArgs e)
        {
            LoadDependents();
            ClaimWizard.ActiveViewIndex = 1;
        }
        private void LoadDependents()
        {
            DependentList.Items.Clear();
            DependentList.Items.Add(new ListItem("-- Select dependent --", ""));

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT d.DependentID, d.FirstName, d.LastName, md.RelationshipToMember
                  FROM DEPENDENT d
                  JOIN MEMBERDEPENDENT md ON d.DependentID = md.DependentID
                  WHERE md.MemberID = @MemberId AND md.IsActive = 1", conn))
            {
                cmd.Parameters.AddWithValue("@MemberId", _memberId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string label = reader["FirstName"] + " " + reader["LastName"] + " (" + reader["RelationshipToMember"] + ")";
                        DependentList.Items.Add(new ListItem(label, reader["DependentID"].ToString()));
                    }
                }
            }
        }

        protected void BtnStep2Next_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(DependentList.SelectedValue))
            {
                ShowError("Please select a dependent.");
                return;
            }
            ClaimWizard.ActiveViewIndex = 2;
        }

       
        protected void BtnStep3Next_Click(object sender, EventArgs e)
        {
            DateTime dod;
            if (!DateTime.TryParse(DateOfDeath.Text, out dod) || dod.Date > DateTime.Today)
            {
                ShowError("Please enter a valid date of death (cannot be in the future).");
                return;
            }

            if (string.IsNullOrEmpty(CauseOfDeath.SelectedValue))
            {
                ShowError("Please select a cause of death.");
                return;
            }

            if (!ValidateDeathCertificateNumber(DeathCertNumber.Text))
            {
                ShowError("Invalid death certificate number. Expected format: BI-5/YYYY/NNNNNNNNN");
                return;
            }

            if (string.IsNullOrEmpty(PayMethod.SelectedValue))
            {
                ShowError("Please select a payout method.");
                return;
            }

         
            _policyNumber = (int)ViewState["PolicyNumber"];
            _coverAmount = (decimal)ViewState["CoverAmount"];
            _policyStartDate = (DateTime)ViewState["PolicyStartDate"];
            _dependentCoverCap = _coverAmount * 0.7m;

            decimal totalOwing = CalculateTotalOwing();
            decimal claimAmount = totalOwing > 0
                ? (_dependentCoverCap - totalOwing) - 0.1m * _dependentCoverCap
                : _dependentCoverCap;

            if (claimAmount < 0) claimAmount = 0;

            ViewState["ClaimAmount"] = claimAmount;
            ViewState["DateOfDeath"] = dod;
            ViewState["CauseOfDeath"] = CauseOfDeath.SelectedValue;
            ViewState["DeathCert"] = DeathCertNumber.Text.Trim().ToUpper();
            ViewState["PayMethod"] = PayMethod.SelectedValue;

            ReviewDependent.Text = DependentList.SelectedItem.Text;
            ReviewDate.Text = dod.ToString("dd MMM yyyy");
            ReviewCause.Text = CauseOfDeath.SelectedValue;
            ReviewCert.Text = DeathCertNumber.Text.Trim().ToUpper();
            ReviewMethod.Text = PayMethod.SelectedValue;
            ReviewAmount.Text = claimAmount.ToString("N2");

            ClaimWizard.ActiveViewIndex = 3;
        }

        private decimal CalculateTotalOwing()
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                int numPayments;
                decimal standardPrice;

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM PAYMENT WHERE PolicyNumber = @PolicyNumber", conn))
                {
                    cmd.Parameters.AddWithValue("@PolicyNumber", _policyNumber);
                    numPayments = (int)cmd.ExecuteScalar();
                }

                using (SqlCommand cmd = new SqlCommand("SELECT StandardPrice FROM POLICY WHERE PolicyNumber = @PolicyNumber", conn))
                {
                    cmd.Parameters.AddWithValue("@PolicyNumber", _policyNumber);
                    standardPrice = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                int monthsActive = ((DateTime.Now.Year - _policyStartDate.Year) * 12) + DateTime.Now.Month - _policyStartDate.Month;
                decimal owing = (monthsActive - numPayments) * standardPrice;
                return owing > 0 ? owing : 0;
            }
        }

        private bool ValidateDeathCertificateNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            value = value.Trim().ToUpper();
            var match = System.Text.RegularExpressions.Regex.Match(value, @"^BI-5/(\d{4})/(\d{9})$");
            if (!match.Success) return false;
            int year = int.Parse(match.Groups[1].Value);
            if (year < 1900 || year > DateTime.Now.Year) return false;
            long seq = long.Parse(match.Groups[2].Value);
            return seq != 0;
        }

    
        protected void BtnSubmitClaim_Click(object sender, EventArgs e)
        {
            int dependentId = int.Parse(DependentList.SelectedValue);
            DateTime dod = (DateTime)ViewState["DateOfDeath"];
            string cause = ViewState["CauseOfDeath"].ToString();
            string cert = ViewState["DeathCert"].ToString();
            string payMethod = ViewState["PayMethod"].ToString();
            decimal claimAmount = (decimal)ViewState["ClaimAmount"];
            decimal coverAmount = (decimal)ViewState["CoverAmount"];
            string method = PayMethod.SelectedValue.ToString();

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();

                // Fraud flag check — mirrors desktop ConfirmFraudCheck (informational only here,
                // since there's no staff to prompt; the flag is recorded for staff to see on review)
                int daysSincePolicyStart = (DateTime.Today - _policyStartDate).Days;
                bool fraudFlag = daysSincePolicyStart < 180;

                string insertQuery = @"
                    INSERT INTO CLAIM
                        (PolicyNumber, StaffID, DateOfClaim, ClaimStatus, DearthCertificateNumber,
                         AmountClaimed, BaseAmount, DateOfDearth, BeneficiaryID, CauseOfDeath,PayoutMethod)
                    VALUES
                        (@PolicyNumber, 2001, @DateOfClaim, @ClaimStatus, @DeathCert,
                         @AmountClaimed, @BaseAmount, @DateOfDeath, @DependentId, @CauseOfDeath ,@PayoutMethod);
                    SELECT SCOPE_IDENTITY();";

                int newClaimId;
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@PolicyNumber", _policyNumber);
                    cmd.Parameters.AddWithValue("@DateOfClaim", DateTime.Now.Date);
                    cmd.Parameters.AddWithValue("@ClaimStatus", fraudFlag ? "Pending - Flagged" : "Pending");
                    cmd.Parameters.AddWithValue("@DeathCert", cert);
                    cmd.Parameters.AddWithValue("@AmountClaimed", claimAmount);
                    cmd.Parameters.AddWithValue("@BaseAmount", coverAmount);
                    cmd.Parameters.AddWithValue("@DateOfDeath", dod);
                    cmd.Parameters.AddWithValue("@DependentId", dependentId);
                    cmd.Parameters.AddWithValue("@CauseOfDeath", cause);
                    cmd.Parameters.AddWithValue("@PayoutMethod", method);

                    newClaimId = Convert.ToInt32(cmd.ExecuteScalar());
                }

         
                string emailQuery = "SELECT FirstName, EmailAddress FROM MEMBER WHERE MemberID = @MemberId";
                using (SqlCommand cmd = new SqlCommand(emailQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberId", _memberId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string firstName = reader["FirstName"].ToString();
                            string email = reader["EmailAddress"].ToString();
                            HelperClasses.EmailService.SendClaimSubmittedEmail(email, firstName, "CLM-" + newClaimId, DateTime.Now.ToString("dd MMM yyyy"));
                        }
                    }
                }

                NewClaimIdLiteral.Text = newClaimId.ToString();
            }
            ClaimWizard.ActiveViewIndex = 4;
        }
        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorPanel.Visible = true;
        }
    }
}