using Mgobhozi_Funeral_Services_Manangment_System;
using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class MemberCard : Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!MemberSession.IsLoggedIn)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            // The card carries a signed member ID, so don't let browsers or proxies keep a copy
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                LoadCard();
            }
        }

        private void LoadCard()
        {
            // The member always comes from the login session. The page takes nothing
            // from the URL, so nobody can ask for another member's card.
            //
            // The card identifies the MEMBER, so it still works when the member changes plan.
            // A card is only shown while the member has an ACTIVE policy.
            // CardVersion is the column the desktop app checks to reject old cards.
            const string query = @"
                SELECT TOP 1 m.FirstName, m.LastName, m.DateJoined, m.CardVersion,
                             p.PolicyNumber, pt.PolicyName
                FROM MEMBER m
                LEFT JOIN POLICY p ON p.MemberID = m.MemberID AND p.Status = 'Active'
                LEFT JOIN POLICYTYPE pt ON pt.PolicyTypeID = p.PolicyTypeID
                WHERE m.MemberID = @MemberID
                ORDER BY p.StartDate DESC";

            int memberId = MemberSession.MemberID;
            int cardVersion = 1;
            string fullName = "";
            string planText = "";
            string policyText = "";
            DateTime joined = DateTime.Today;
            bool found = false;
            bool hasActivePolicy = false;

            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            fullName = (reader["FirstName"] + " " + reader["LastName"]).Trim();
                            joined = Convert.ToDateTime(reader["DateJoined"]);

                            // A missing version counts as 1. The scanner rejects 0 or less.
                            if (reader["CardVersion"] != DBNull.Value)
                                cardVersion = Convert.ToInt32(reader["CardVersion"]);

                            if (reader["PolicyNumber"] != DBNull.Value)
                            {
                                hasActivePolicy = true;
                                policyText = Convert.ToInt32(reader["PolicyNumber"]).ToString();
                                planText = reader["PolicyName"].ToString();
                            }
                        }
                    }
                }

                if (!found)
                {
                    ErrorMessage.Text = "We couldn't find your member record. Please contact a branch.";
                    ErrorPanel.Visible = true;
                    return;
                }

                // No active policy: show only the "take out a policy" message.
                // No QR code is generated, so there is nothing to download or print.
                if (!hasActivePolicy)
                {
                    CardPanel.Visible = false;
                    NoPolicyPanel.Visible = true;
                    return;
                }

                // Signed text, e.g. MGOB|M|12|1|A1B2C3D4. It holds no personal details.
                string payload = QrPayLoad.BuildMember(memberId, cardVersion);
                string dataUri = QrHelper.ToDataUri(payload);

                QrImageLiteral.Text =
                    "<img class=\"member-card-qr\" alt=\"Member QR code\" src=\"" + dataUri + "\" />";
                DownloadLinkLiteral.Text =
                    "<a class=\"btn-pill btn-pill-solid\" download=\"mgobhozi-member-card.png\" href=\"" +
                    dataUri + "\">Download QR</a>";

                MemberNameLiteral.Text = HttpUtility.HtmlEncode(fullName);
                PlanNameLiteral.Text = HttpUtility.HtmlEncode(planText);
                PolicyNumberLiteral.Text = policyText;
                SinceLiteral.Text = joined.ToString("MMM yyyy");

                CardPanel.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("MemberCard load failed: " + ex.Message);
                ErrorMessage.Text = "We couldn't load your member card. Please try again shortly.";
                ErrorPanel.Visible = true;
            }
        }
    }
}