using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class MemberStatus : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!MemberSession.IsLoggedIn)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadEverything();
            }
        }

        private void LoadEverything()
        {
            int memberId = MemberSession.MemberID;

            var member = GetMember(memberId);
            if (member == null)
            {
                ShowError("We couldn't find your member record.");
                return;
            }

            var policy = GetPolicy(memberId);
            if (policy == null)
            {
                ShowError("No policy found linked to your account.");
                return;
            }

            PopulateMember(member);
            PopulatePolicy(policy);

            int missedPayments = CountMissedPayments(memberId, policy.StartDate, policy.StandardPrice);
            decimal totalPaid = GetTotalPaid(memberId);
            decimal totalOwing = missedPayments > 0
                ? (missedPayments * policy.StandardPrice) + (0.1m * (missedPayments * policy.StandardPrice))
                : 0m;

            TotalPaidText.Text = totalPaid.ToString("C");
            PremiumText.Text = policy.StandardPrice.ToString("C");
            BalanceText.Text = totalOwing.ToString("C");

            ApplyRiskMeter(missedPayments);
            ApplyStatusPill(missedPayments);
            ApplyWarningBanner(missedPayments);

            BindPaymentHistory(memberId);
            BindDependents(memberId);
            BindBeneficiaries(memberId);

            ContentPanel.Visible = true;
        }

        // ── Data access ─────────────────────────────────────────────────────

        private MemberRecord GetMember(int memberId)
        {
            const string query = @"
                SELECT FirstName, LastName, IDNumber, PhoneNumber,
                       StreetNumber, StreetName, Surburb, City
                FROM MEMBER
                WHERE MemberID = @MemberID";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new MemberRecord
                    {
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        IDNumber = reader["IDNumber"].ToString(),
                        Phone = reader["PhoneNumber"].ToString(),
                        Address = $"{reader["StreetNumber"]} {reader["StreetName"]}, {reader["Surburb"]}, {reader["City"]}"
                    };
                }
            }
        }

        private PolicyRecord GetPolicy(int memberId)
        {
            const string query = @"
                SELECT p.PolicyNumber, p.Status, p.StartDate, p.ExiryDate, p.Category,
                       p.StandardPrice, pt.PolicyName
                FROM POLICY p
                JOIN POLICYTYPE pt ON p.PolicyTypeID = pt.PolicyTypeID
                WHERE p.MemberID = @MemberID
                ORDER BY p.PolicyNumber DESC"; // most recent policy if more than one

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new PolicyRecord
                    {
                        PolicyNumber = (int)reader["PolicyNumber"],
                        Status = reader["Status"].ToString(),
                        StartDate = (DateTime)reader["StartDate"],
                        ExpiryDate = reader["ExiryDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ExiryDate"],
                        Category = reader["Category"].ToString(),
                        StandardPrice = (decimal)reader["StandardPrice"],
                        PolicyTypeName = reader["PolicyName"].ToString()
                    };
                }
            }
        }

        private decimal GetTotalPaid(int memberId)
        {
            const string query = @"SELECT ISNULL(SUM(AmountPaid), 0) FROM PAYMENT WHERE MemberID = @MemberID";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private int CountMissedPayments(int memberId, DateTime startDate, decimal standardPrice)
        {
            const string query = @"SELECT COUNT(*) FROM PAYMENT WHERE MemberID = @MemberID";

            int numPayments;
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                conn.Open();
                numPayments = (int)cmd.ExecuteScalar();
            }

            int monthsSinceStart = ((DateTime.Now.Year - startDate.Year) * 12)
                                     + DateTime.Now.Month - startDate.Month;

            int missed = monthsSinceStart - numPayments;
            return missed < 0 ? 0 : missed;
        }

        // ── Presentation ────────────────────────────────────────────────────

        private void PopulateMember(MemberRecord m)
        {
            FullNameText.Text = $"{m.FirstName} {m.LastName}";
            MemberIdText.Text = MemberSession.MemberID.ToString();
            IdNumberText.Text = m.IDNumber;
            PhoneText.Text = m.Phone;
            AddressText.Text = m.Address;
        }

        private void PopulatePolicy(PolicyRecord p)
        {
            PolicyNumberText.Text = p.PolicyNumber.ToString();
            PolicyTypeText.Text = p.PolicyTypeName;
            CategoryText.Text = p.Category;
            PolicyStatusText.Text = p.Status;
            StartDateText.Text = p.StartDate.ToString("dd MMM yyyy");
            ExpiryDateText.Text = p.ExpiryDate.HasValue ? p.ExpiryDate.Value.ToString("dd MMM yyyy") : "No fixed expiry";
        }

        private void ApplyRiskMeter(int missed)
        {
            int riskPct = Math.Min((missed * 100) / 3, 100);
            riskMeterFill.Style["width"] = riskPct + "%";

            string riskLabel = missed == 0 ? "Low — 0%" :
                                missed == 1 ? "Medium — 33%" :
                                missed == 2 ? "High — 67%" :
                                              "Terminated — 100%";

            string riskColor = missed == 0 ? "#16a34a" :
                                missed == 1 ? "#d97706" :
                                              "#dc2626";

            riskMeterFill.Style["background"] = riskColor;
            RiskValueText.Text = riskLabel;
            MissedCountText.Text = missed + " missed payment(s)";
        }

        private void ApplyStatusPill(int missed)
        {
            string text, fg, bg;

            if (missed == 0) { text = "✔ Active"; fg = "#16a34a"; bg = "#f0fdf4"; }
            else if (missed == 1) { text = "⚠ Warning"; fg = "#d97706"; bg = "#fffbeb"; }
            else if (missed == 2) { text = "⚠ At risk"; fg = "#d97706"; bg = "#fffbeb"; }
            else { text = "✖ Terminated"; fg = "#dc2626"; bg = "#fef2f2"; }

            StatusPillText.Text = $"<span class=\"status-pill\" style=\"color:{fg};background:{bg};\">{text}</span>";
        }

        private void ApplyWarningBanner(int missed)
        {
            string message, fg, bg;

            if (missed == 0)
            {
                message = "All payments are up to date. Your policy is in good standing.";
                fg = "#166534"; bg = "#f0fdf4";
            }
            else if (missed == 1)
            {
                message = "1 missed payment detected. Please settle it to avoid further action.";
                fg = "#92400e"; bg = "#fffbeb";
            }
            else if (missed == 2)
            {
                message = "2 consecutive missed payments — your policy will be terminated after a 3rd missed payment.";
                fg = "#92400e"; bg = "#fffbeb";
            }
            else
            {
                message = "Your policy has been terminated due to 3 or more consecutive missed payments. Please contact us.";
                fg = "#991b1b"; bg = "#fef2f2";
            }

            WarningBannerText.Text = message;
            warningBanner.Style["color"] = fg;
            warningBanner.Style["background"] = bg;
        }

        private void BindPaymentHistory(int memberId)
        {
            const string query = @"
                SELECT PaymentPeriod, AmountPaid, PaymentStatus
                FROM PAYMENT
                WHERE MemberID = @MemberID
                ORDER BY PaymentPeriod DESC";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                conn.Open();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    gvPayments.DataSource = dt;
                    gvPayments.DataBind();
                }
            }
        }

        // NOTE: assumes DEPENDENT has FirstName, LastName, RelationshipToMember, MemberID.
        // Adjust column names here if your schema differs.
        private void BindDependents(int memberId)
        {
            const string query = @"
        SELECT (d.FirstName + ' ' + d.LastName) AS FullName, md.RelationshipToMember
        FROM DEPENDENT d
        JOIN MEMBERDEPENDENT md ON d.DependentID = md.DependentID
        WHERE md.MemberID = @MemberID AND md.IsActive = 1";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                conn.Open();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    gvDependents.DataSource = dt;
                    gvDependents.DataBind();
                    DepCountText.Text = $"· {dt.Rows.Count} registered";
                }
            }
        }

        // NOTE: assumes BENEFICIARY links to MEMBER via MEMBERBENEFICIARY, matching desktop code.
        // Adjust join/columns here if your schema differs.
        private void BindBeneficiaries(int memberId)
        {
            const string query = @"
                SELECT (b.FirstName + ' ' + b.LastName) AS FullName, mb.RelationshipToMember
                FROM BENEFICIARY b
                JOIN MEMBERBENEFICIARY mb ON b.BeneficiaryID = mb.BeneficiaryID
                WHERE mb.MemberID = @MemberID AND mb.IsActive = 1";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                conn.Open();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    gvBeneficiaries.DataSource = dt;
                    gvBeneficiaries.DataBind();
                }
            }
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorPanel.Visible = true;
            ContentPanel.Visible = false;
        }

        private class MemberRecord
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string IDNumber { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
        }

        private class PolicyRecord
        {
            public int PolicyNumber { get; set; }
            public string Status { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public string Category { get; set; }
            public decimal StandardPrice { get; set; }
            public string PolicyTypeName { get; set; }
        }
    }
}