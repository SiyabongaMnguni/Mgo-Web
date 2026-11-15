using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class ClaimStatus : Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "DefaultConnection"].ConnectionString;

        private int CurrentMemberId
        {
            get { return MemberSession.MemberID; }
        }

        // ==========================================
        // PAGE LOAD
        // ==========================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentMemberId <= 0)
            {
                Response.Redirect("~/Account/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadClaims(null);
            }
        }

        // ==========================================
        // CLAIM SEARCH
        // ==========================================

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            ErrorPanel.Visible = false;

            string input = ClaimSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                LoadClaims(null);
                return;
            }

            int claimId;

            if (!int.TryParse(input, out claimId) || claimId <= 0)
            {
                ShowError("Please enter a valid numeric Claim ID.");
                return;
            }

            LoadClaims(claimId);
        }

        protected void ClearSearchButton_Click(object sender, EventArgs e)
        {
            ClaimSearch.Text = "";
            ErrorPanel.Visible = false;
            LoadClaims(null);
        }

        // ==========================================
        // LOAD CLAIMS FOR MEMBER
        // ==========================================

        private void LoadClaims(int? claimId)
        {
            try
            {
                // Ownership is checked in SQL through POLICY, so a member
                // cannot retrieve another member's claim by guessing a ClaimID.
                //
                // NOTE: the database column is spelled "DearthCertificateNumber".
                // It is aliased so the page can keep using "DeathCertificateNumber".
                // If you rename the column in SQL, remove the alias spelling here.
                const string sql = @"
                    SELECT
                        c.ClaimID,
                        c.PolicyNumber,
                        c.StaffID,
                        c.DateOfClaim,
                        c.ClaimStatus,
                        c.DearthCertificateNumber AS DeathCertificateNumber,
                        c.AmountClaimed,
                        c.BaseAmount,
                        c.DateOfDearth,
                        c.BeneficiaryID,
                        c.CauseOfDeath,
                        c.RejectionReason,
                        c.RejectionDate,
                        c.PayoutDate,
                        c.PayoutMethod
                    FROM CLAIM c
                    INNER JOIN POLICY p
                        ON c.PolicyNumber = p.PolicyNumber
                    WHERE p.MemberID = @MemberID
                      AND (@ClaimID IS NULL OR c.ClaimID = @ClaimID)
                    ORDER BY
                        c.DateOfClaim DESC,
                        c.ClaimID DESC;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                        CurrentMemberId;

                    cmd.Parameters.Add("@ClaimID", SqlDbType.Int).Value =
                        claimId.HasValue
                            ? (object)claimId.Value
                            : DBNull.Value;

                    DataTable claims = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(claims);
                    }

                    ClaimsRepeater.DataSource = claims;
                    ClaimsRepeater.DataBind();

                    NoClaimsPanel.Visible = claims.Rows.Count == 0;

                    ClaimCountText.Text =
                        claims.Rows.Count == 1
                            ? "1 claim displayed"
                            : claims.Rows.Count + " claims displayed";
                }

                // Summary is always for all of the member's claims,
                // regardless of the search filter.
                LoadClaimSummary();

                ErrorPanel.Visible = false;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Claim loading SQL error: " + ex);

                string message = "Unable to retrieve claim records. Please try again.";
#if DEBUG
                message += " [" + ex.Message + "]";   // visible only in Debug builds
#endif
                ShowError(message);

                ClaimsRepeater.DataSource = null;
                ClaimsRepeater.DataBind();
                NoClaimsPanel.Visible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Claim loading error: " + ex);

                string message = "An unexpected error occurred while loading your claims.";
#if DEBUG
                message += " [" + ex.Message + "]";
#endif
                ShowError(message);

                ClaimsRepeater.DataSource = null;
                ClaimsRepeater.DataBind();
                NoClaimsPanel.Visible = false;
            }
        }

        // ==========================================
        // LOAD CLAIM SUMMARY COUNTS
        // ==========================================

        private void LoadClaimSummary()
        {
            const string sql = @"
                SELECT
                    COUNT(*) AS TotalClaims,

                    COALESCE(SUM(
                        CASE
                            WHEN LOWER(LTRIM(RTRIM(c.ClaimStatus))) IN
                                ('pending', 'under review', 'processing',
                                 'in progress', 'submitted')
                            THEN 1 ELSE 0
                        END), 0) AS PendingClaims,

                    COALESCE(SUM(
                        CASE
                            WHEN LOWER(LTRIM(RTRIM(c.ClaimStatus))) IN
                                ('approved', 'paid', 'paid out')
                            THEN 1 ELSE 0
                        END), 0) AS ApprovedClaims

                FROM CLAIM c
                INNER JOIN POLICY p
                    ON c.PolicyNumber = p.PolicyNumber
                WHERE p.MemberID = @MemberID;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value =
                    CurrentMemberId;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        TotalClaimsText.Text = reader["TotalClaims"].ToString();
                        PendingClaimsText.Text = reader["PendingClaims"].ToString();
                        ApprovedClaimsText.Text = reader["ApprovedClaims"].ToString();
                    }
                }
            }
        }

        // ==========================================
        // DATE FORMATTING
        // ==========================================

        protected string FormatDate(object value)
        {
            if (value == null || value == DBNull.Value)
                return "Not yet recorded";

            if (value is DateTime)
            {
                return ((DateTime)value).ToString(
                    "dd MMMM yyyy", CultureInfo.InvariantCulture);
            }

            DateTime date;

            if (DateTime.TryParse(Convert.ToString(value),
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture);
            }

            return "Not available";
        }

        // ==========================================
        // MONEY FORMATTING
        // ==========================================

        protected string FormatMoney(object value)
        {
            if (value == null || value == DBNull.Value)
                return "Not available";

            decimal amount;

            if (value is decimal)
            {
                amount = (decimal)value;
            }
            else if (!decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture),
                         NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                return "Not available";
            }

            return "R " + amount.ToString("N2", CultureInfo.GetCultureInfo("en-ZA"));
        }

        // ==========================================
        // NULL / EMPTY FIELD HANDLING
        // ==========================================

        protected string DisplayValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return "Not yet recorded";

            string text = Convert.ToString(value).Trim();

            return string.IsNullOrWhiteSpace(text)
                ? "Not yet recorded"
                : text;
        }

        // ==========================================
        // STATUS CSS CLASS
        // ==========================================

        protected string GetStatusCss(object value)
        {
            switch (NormalizeStatus(value))
            {
                case "approved":
                    return "claim-status-badge claim-status-approved";

                case "paid":
                case "paid out":
                    return "claim-status-badge claim-status-paid";

                case "rejected":
                case "declined":
                    return "claim-status-badge claim-status-rejected";

                case "pending":
                case "submitted":
                case "under review":
                case "processing":
                case "in progress":
                    return "claim-status-badge claim-status-pending";

                default:
                    return "claim-status-badge claim-status-unknown";
            }
        }

        // ==========================================
        // STATUS EXPLANATION
        // ==========================================

        protected string GetStatusDescription(object value)
        {
            switch (NormalizeStatus(value))
            {
                case "submitted":
                    return "Your claim has been submitted and is awaiting further processing.";

                case "pending":
                    return "Your claim is pending. A final decision has not yet been recorded.";

                case "under review":
                    return "Your claim is currently under review.";

                case "processing":
                case "in progress":
                    return "Your claim is being processed. Please check this page for updated information.";

                case "approved":
                    return "Your claim has been approved. Check the payout section for any recorded payment details.";

                case "paid":
                case "paid out":
                    return "Your claim is recorded as paid. Check the payout section for the payout date and method.";

                case "rejected":
                case "declined":
                    return "Your claim has been declined. Review the decision section for any recorded explanation.";

                default:
                    return "The current status shown above is the status stored for this claim. " +
                           "Contact the office if you need clarification.";
            }
        }

        private string NormalizeStatus(object value)
        {
            return value == null || value == DBNull.Value
                ? ""
                : Convert.ToString(value).Trim().ToLowerInvariant();
        }

        // ==========================================
        // ERROR DISPLAY
        // ==========================================

        private void ShowError(string message)
        {
            ErrorMessage.Text = HttpUtility.HtmlEncode(message);
            ErrorPanel.Visible = true;
        }
    }
}