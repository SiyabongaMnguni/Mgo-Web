using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class Payment : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        private const string ReceiptSessionKey = "Payment_Receipt";

        private int FoundPolicyNumber
        {
            get => ViewState["FoundPolicyNumber"] is int id ? id : 0;
            set => ViewState["FoundPolicyNumber"] = value;
        }

        private decimal FoundAmountDue
        {
            get => ViewState["FoundAmountDue"] is decimal amt ? amt : 0m;
            set => ViewState["FoundAmountDue"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!MemberSession.IsLoggedIn)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Coming back from a successful payment (Post/Redirect/Get)
                if (Request.QueryString["paid"] == "1" &&
                    Session[ReceiptSessionKey] is string[] receipt)
                {
                    Session.Remove(ReceiptSessionKey);

                    PaymentPanel.Visible = false;
                    PolicyPickerPanel.Visible = false;
                    ErrorPanel.Visible = false;
                    ReceiptPanel.Visible = true;
                    ReceiptNumberText.Text = receipt[0];
                    ReceiptAmountText.Text = receipt[1];

                    // Optional: only shows if Payment.aspx has a Literal with this ID
                    var refLabel = ReceiptPanel.FindControl("ReceiptReferenceText") as Literal;
                    if (refLabel != null && receipt.Length > 2)
                        refLabel.Text = HttpUtility.HtmlEncode(receipt[2]);

                    return;
                }

                LoadMemberPolicies();
            }
        }

        private void LoadMemberPolicies()
        {
            var policies = GetActivePoliciesForMember(MemberSession.MemberID);

            if (policies.Count == 0)
            {
                ShowError("You don't have any active policies linked to your account.");
                PolicyPickerPanel.Visible = false;
                PaymentPanel.Visible = false;
                return;
            }

            if (policies.Count == 1)
            {
                // Only one policy: skip the picker entirely, go straight to payment.
                PolicyPickerPanel.Visible = false;
                DisplayPolicy(policies[0]);
                PaymentPanel.Visible = true;
            }
            else
            {
                // More than one: let the member choose which of THEIR policies to pay.
                PolicyPickerPanel.Visible = true;
                PolicyDropDown.DataSource = policies;
                PolicyDropDown.DataTextField = "DisplayText";
                PolicyDropDown.DataValueField = "PolicyNumber";
                PolicyDropDown.DataBind();

                DisplayPolicy(policies[0]);
                PaymentPanel.Visible = true;
            }
        }

        protected void PolicyDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedPolicyNumber = int.Parse(PolicyDropDown.SelectedValue);
            var policies = GetActivePoliciesForMember(MemberSession.MemberID);
            var selected = policies.Find(p => p.PolicyNumber == selectedPolicyNumber);

            if (selected != null)
            {
                DisplayPolicy(selected);
                PaymentPanel.Visible = true;
                ReceiptPanel.Visible = false;
                ErrorPanel.Visible = false;
            }
        }

        private void DisplayPolicy(PolicySearchResult policy)
        {
            FoundPolicyNumber = policy.PolicyNumber;
            FoundAmountDue = policy.StandardPrice;

            PolicyNumberText.Text = policy.PolicyNumber.ToString();
            PolicyTypeText.Text = policy.PolicyName;
            PolicyStatusText.Text = policy.Status;
            AmountDueText.Text = policy.StandardPrice.ToString("C");
        }

        // Returns every ACTIVE policy belonging to the logged-in member. No search input needed.
        private List<PolicySearchResult> GetActivePoliciesForMember(int memberId)
        {
            var results = new List<PolicySearchResult>();

            const string query = @"
                SELECT p.PolicyNumber, p.Status, p.StandardPrice, pt.PolicyName
                FROM POLICY p
                JOIN POLICYTYPE pt ON p.PolicyTypeID = pt.PolicyTypeID
                WHERE p.MemberID = @MemberID
                  AND p.Status = 'Active'
                ORDER BY p.PolicyNumber";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new PolicySearchResult
                        {
                            PolicyNumber = (int)reader["PolicyNumber"],
                            Status = reader["Status"].ToString(),
                            StandardPrice = (decimal)reader["StandardPrice"],
                            PolicyName = reader["PolicyName"].ToString()
                        });
                    }
                }
            }
            return results;
        }

        protected void PaymentMethodDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCard = PaymentMethodDropDown.SelectedValue == "CreditCard"
                       || PaymentMethodDropDown.SelectedValue == "DebitCard";
            CardDetailsPanel.Visible = isCard;
        }

        protected void PayBtn_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            if (FoundPolicyNumber == 0)
            {
                ShowError("No policy is selected. Please refresh the page and try again.");
                return;
            }

            string method = PaymentMethodDropDown.SelectedValue;
            bool isCard = method == "CreditCard" || method == "DebitCard";

            if (isCard)
            {
                string cardErr;
                if (!ValidateCardDetails(CardholderName.Text, CardNumber.Text, CardExpiry.Text, CardCVV.Text, out cardErr))
                {
                    ShowError(cardErr);
                    return;
                }
            }

            PaymentResult paid;

            try
            {
                paid = InsertPayment(
                    policyNumber: FoundPolicyNumber,
                    memberId: MemberSession.MemberID,
                    amountPaid: FoundAmountDue,
                    method: method);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Payment error: " + ex);

                string message = "We couldn't process this payment. Please try again.";
#if DEBUG
                message += " [" + ex.Message + "]";
#endif
                ShowError(message);
                return;
            }

            // The payment is saved. An email problem must never affect it.
            try
            {
                SendPaymentEmail(paid.ReceiptNumber, paid.Reference, FoundAmountDue);
            }
            catch (Exception emailEx)
            {
                System.Diagnostics.Trace.TraceError("Payment email error: " + emailEx);
            }

            // Show the receipt on a normal GET page (Post/Redirect/Get),
            // so Back and Refresh can never repeat the payment.
            Session[ReceiptSessionKey] = new[]
            {
                paid.ReceiptNumber.ToString(),
                FoundAmountDue.ToString("C"),
                paid.Reference
            };

            Response.Redirect(Request.Url.AbsolutePath + "?paid=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // Emails the payment confirmation to the member.
        private void SendPaymentEmail(int receiptNumber, string reference, decimal amount)
        {
            string memberName, email;

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                "SELECT FirstName, LastName, EmailAddress FROM MEMBER WHERE MemberID = @MemberID", conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = MemberSession.MemberID;
                conn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;

                    memberName = r["FirstName"] + " " + r["LastName"];
                    email = r["EmailAddress"] == DBNull.Value ? "" : r["EmailAddress"].ToString();
                }
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                System.Diagnostics.Trace.TraceWarning(
                    "Payment email skipped: member " + MemberSession.MemberID + " has no email address.");
                return;
            }

            bool sent = HelperClasses.EmailService.SendPaymentReceivedEmail(
                email,
                memberName,
                amount.ToString("N2", CultureInfo.InvariantCulture),
                DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                reference);

            if (!sent)
            {
                System.Diagnostics.Trace.TraceWarning(
                    "Payment email failed: " + HelperClasses.EmailService.LastError);
            }
        }

        // Basic prototype-only card checks, NOT real payment validation.
        private bool ValidateCardDetails(string name, string number, string expiry, string cvv, out string error)
        {
            error = "";
            string digitsOnly = Regex.Replace(number ?? "", @"\D", "");

            if (string.IsNullOrWhiteSpace(name))
            {
                error = "Cardholder name is required.";
                return false;
            }

            if (digitsOnly.Length < 13 || digitsOnly.Length > 19 || !PassesLuhnCheck(digitsOnly))
            {
                error = "Card number is invalid.";
                return false;
            }

            var expiryMatch = Regex.Match(expiry ?? "", @"^(0[1-9]|1[0-2])\/(\d{2})$");
            if (!expiryMatch.Success)
            {
                error = "Expiry date must be in MM/YY format.";
                return false;
            }

            int expMonth = int.Parse(expiryMatch.Groups[1].Value);
            int expYear = 2000 + int.Parse(expiryMatch.Groups[2].Value);
            var expiryDate = new DateTime(expYear, expMonth, 1).AddMonths(1).AddDays(-1);
            if (expiryDate < DateTime.Today)
            {
                error = "Card has expired.";
                return false;
            }

            if (!Regex.IsMatch(cvv ?? "", @"^\d{3,4}$"))
            {
                error = "CVV must be 3 or 4 digits.";
                return false;
            }

            return true;
        }

        private static bool PassesLuhnCheck(string digits)
        {
            int sum = 0;
            bool alternate = false;
            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int n = digits[i] - '0';
                if (alternate)
                {
                    n *= 2;
                    if (n > 9) n -= 9;
                }
                sum += n;
                alternate = !alternate;
            }
            return sum % 10 == 0;
        }

        private sealed class PaymentResult
        {
            public int ReceiptNumber;
            public string Reference;
        }

        // Saves the payment with a unique reference and returns both numbers.
        private PaymentResult InsertPayment(int policyNumber, int memberId, decimal amountPaid, string method)
        {
            // NOTE: PAYMENT.StaffID does not allow nulls in the current schema, but this is a
            // member self-service payment with no staff involved. 2001 is a placeholder staff ID
            // and must exist in STAFF. Consider making StaffID nullable instead.
            const string query = @"
                INSERT INTO PAYMENT
                    (PolicyNumber, StaffID, MemberID, AmountPaid, PaymentDate, PatmentMethod,
                     PaymentReferenceNumber, ReceiptNumber, PaymentStatus, PremiumPerMonth, BalanceAmount,
                     DueDate, LatePaymentPenalty, CapturedBy, CreatedAt, UpdatedAt, PremiumAmount)
                VALUES
                    (@PolicyNumber, @StaffID, @MemberID, @AmountPaid, @PaymentDate, @PatmentMethod,
                     @PaymentReferenceNumber, @ReceiptNumber, @PaymentStatus, @PremiumPerMonth, @BalanceAmount,
                     @DueDate, @LatePaymentPenalty, @CapturedBy, @CreatedAt, @UpdatedAt, @PremiumAmount)";

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // A few attempts in case another payment grabs the same reference first
                for (int attempt = 1; attempt <= 5; attempt++)
                {
                    string reference = GeneratePaymentReference(conn);
                    int receipt = GenerateReceiptNumber();

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@PolicyNumber", SqlDbType.Int).Value = policyNumber;
                        cmd.Parameters.Add("@StaffID", SqlDbType.Int).Value = 2001;
                        cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                        cmd.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = amountPaid;
                        cmd.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = DateTime.Today;
                        cmd.Parameters.Add("@PatmentMethod", SqlDbType.VarChar, 50).Value = method;
                        cmd.Parameters.Add("@PaymentReferenceNumber", SqlDbType.VarChar, 50).Value = reference;
                        cmd.Parameters.Add("@ReceiptNumber", SqlDbType.Int).Value = receipt;
                        cmd.Parameters.Add("@PaymentStatus", SqlDbType.VarChar, 50).Value = "Paid";
                        cmd.Parameters.Add("@PremiumPerMonth", SqlDbType.Decimal).Value = 0m;
                        cmd.Parameters.Add("@BalanceAmount", SqlDbType.Decimal).Value = 0m; // full amount paid, no balance
                        cmd.Parameters.Add("@DueDate", SqlDbType.Date).Value = DateTime.Today;
                        cmd.Parameters.Add("@LatePaymentPenalty", SqlDbType.Decimal).Value = 0m;
                        cmd.Parameters.Add("@CapturedBy", SqlDbType.VarChar, 50).Value = "Member Self-Service";
                        cmd.Parameters.Add("@CreatedAt", SqlDbType.Date).Value = DateTime.Today;
                        cmd.Parameters.Add("@UpdatedAt", SqlDbType.Date).Value = DateTime.Today;
                        cmd.Parameters.Add("@PremiumAmount", SqlDbType.Decimal).Value = amountPaid;

                        try
                        {
                            cmd.ExecuteNonQuery();
                            return new PaymentResult { ReceiptNumber = receipt, Reference = reference };
                        }
                        catch (SqlException ex) when ((ex.Number == 2601 || ex.Number == 2627) && attempt < 5)
                        {
                            // Duplicate reference (or receipt): loop and generate new ones
                        }
                    }
                }
            }

            throw new InvalidOperationException("Could not generate a unique payment reference.");
        }

        private static string GeneratePaymentReference(SqlConnection conn)
        {
            string prefix = "MGO-PAY-" + DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-";

            for (int i = 0; i < 20; i++)
            {
                string candidate = prefix + RandomFourDigits();

                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM PAYMENT WHERE PaymentReferenceNumber = @Ref", conn))
                {
                    cmd.Parameters.Add("@Ref", SqlDbType.VarChar, 50).Value = candidate;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        return candidate;
                }
            }

         
            return prefix + RandomFourDigits() + RandomFourDigits();
        }

        private static string RandomFourDigits()
        {
            byte[] b = new byte[4];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(b);
            return (BitConverter.ToUInt32(b, 0) % 9000 + 1000).ToString(CultureInfo.InvariantCulture);
        }

        private static int GenerateReceiptNumber()
        {
          
            return int.Parse(DateTime.Now.ToString("yyMMddHHmmss").Substring(0, 9));
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = HttpUtility.HtmlEncode(message);
            ErrorPanel.Visible = true;
        }

        private class PolicySearchResult
        {
            public int PolicyNumber { get; set; }
            public string Status { get; set; }
            public decimal StandardPrice { get; set; }
            public string PolicyName { get; set; }

            public string DisplayText => $"{PolicyName} — Policy #{PolicyNumber}";
        }
    }
}