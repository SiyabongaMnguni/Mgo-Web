using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Mgobhozi_Web_System.MemberOperations
{
    public partial class PaymentHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int memberId = MemberSession.MemberID;

                if (int.TryParse(Request.QueryString["MemberID"], out memberId))
                {
                    LoadPaymentHistory(memberId);
                }
                else if (Session["MemberID"] != null && int.TryParse(Session["MemberID"].ToString(), out memberId))
                {
                    LoadPaymentHistory(memberId);
                }
                else
                {
                    lblMessage.Text = "No member specified.";
                    lblMessage.Visible = true;
                }
            }
        }

        private void LoadPaymentHistory(int memberId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            const string query = @"
                SELECT PaymentID, PolicyNumber, PaymentDate, AmountPaid, PatmentMethod,
                       PaymentReferenceNumber, ReceiptNumber, PaymentStatus, PremiumAmount,
                       BalanceAmount, DueDate, LatePaymentPenalty
                FROM PAYMENT
                WHERE MemberID = @MemberID
                ORDER BY PaymentDate DESC;";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;

                try
                {
                    conn.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvPaymentHistory.DataSource = dt;
                        gvPaymentHistory.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Unable to load payment history: " + ex.Message;
                    lblMessage.Visible = true;
                }
            }
        }
    }
}