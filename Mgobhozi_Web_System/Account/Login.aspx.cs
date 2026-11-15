using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace Mgobhozi_Web_System.Account
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            RegisterHyperLink.NavigateUrl = "Register";
            var returnUrl = HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]);
            if (!String.IsNullOrEmpty(returnUrl))
            {
                RegisterHyperLink.NavigateUrl += "?ReturnUrl=" + returnUrl;
            }
        }


        protected void RequestOtp_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            string enteredUsername = Username.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (TryAuthenticate(conn,
                    "SELECT MemberID AS Id, Username, FirstName, LastName, EmailAddress, Password FROM MEMBER WHERE Username = @Username",
                    enteredUsername, isStaff: false))
                {
                    return;
                }

                if (TryAuthenticate(conn,
                    "SELECT StaffID AS Id, Username, Role, StaffName, LastName, EmailAddress AS EmailAddress, Password FROM STAFF WHERE Username = @Username",
                    enteredUsername, isStaff: true))
                {
                    return;
                }
            }

            ShowError("Invalid username or password.");
        }

        private bool TryAuthenticate(SqlConnection conn, string query, string enteredUsername, bool isStaff)
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", enteredUsername);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedHash = reader["Password"].ToString();

                        // Verify() internally catches decryption failures and returns false,
                        // so a corrupted/invalid stored password can never crash the login page —
                        // it's just treated as "wrong password" like any other mismatch.
                        if (!PasswordHelper.Verify(Password.Text.Trim(), storedHash))
                        {
                            return false; // wrong password — let caller try the other table
                        }

                        int id = Convert.ToInt32(reader["Id"]);
                        string email = reader["EmailAddress"].ToString();
                        string lastName = reader["LastName"].ToString();
                        string firstOrStaffName = isStaff ? reader["StaffName"].ToString() : reader["FirstName"].ToString();
                        string role = isStaff ? reader["Role"].ToString() : null;

                        // Generate 6-digit OTP
                        string otp = new Random().Next(100000, 999999).ToString();

                        Session["Pending_Id"] = id;
                        Session["Pending_Username"] = enteredUsername;
                        Session["Pending_IsStaff"] = isStaff;
                        Session["Pending_FirstName"] = firstOrStaffName;
                        Session["Pending_LastName"] = lastName;
                        Session["Pending_Email"] = email;
                        Session["Pending_Role"] = role;
                        Session["Pending_Otp"] = otp;
                        Session["Pending_OtpExpiry"] = DateTime.Now.AddMinutes(5);
                        Session["Pending_RememberMe"] = RememberMe.Checked;

                        bool sent = HelperClasses.EmailService.SendLoginOtpEmail(email, firstOrStaffName, otp);

                        if (!sent)
                        {
                            ShowError("Could not send OTP email. Please try again shortly.");
                            return true;
                        }

                        CredentialsPanel.Visible = false;
                        OtpPanel.Visible = true;
                        RegisterHyperLink.Visible = false;
                        ForgotHyperLink.Visible = false;
                        ShowInfo("An OTP has been sent to your email. It will expire in 5 minutes.");
                        return true;
                    }
                }
            }
            return false;
        }

        protected void VerifyOtp_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (Session["Pending_Otp"] == null)
            {
                ShowError("Your session expired. Please log in again.");
                //ResetToStep1();
                return;
            }

            DateTime expiry = (DateTime)Session["Pending_OtpExpiry"];
            if (DateTime.Now > expiry)
            {
                ShowError("This OTP has expired. Please request a new one.");
                ResetToStep1();
                return;
            }

            if (OtpCode.Text.Trim() != Session["Pending_Otp"].ToString())
            {
                ShowError("Incorrect OTP. Please try again.");
                return;
            }

           
            int id = (int)Session["Pending_Id"];
            string enteredUsername = Session["Pending_Username"].ToString();
            bool isStaff = (bool)Session["Pending_IsStaff"];
            bool rememberMe = (bool)Session["Pending_RememberMe"];
            string firstName = Session["Pending_FirstName"].ToString();
            string lastName = Session["Pending_LastName"].ToString();
            string email = Session["Pending_Email"].ToString();
            string role = Session["Pending_Role"] as string;

            FormsAuthentication.SetAuthCookie(enteredUsername, rememberMe);
            Session["UserId"] = id;

            if (isStaff)
            {
     
                StaffSession.SignIn(id, firstName, lastName, enteredUsername, role);
            }
            else
            {
                MemberSession.SignIn(id, firstName, lastName, email, enteredUsername);
            }

            Session.Remove("Pending_Id");
            Session.Remove("Pending_Username");
            Session.Remove("Pending_IsStaff");
            Session.Remove("Pending_FirstName");
            Session.Remove("Pending_LastName");
            Session.Remove("Pending_Email");
            Session.Remove("Pending_Role");
            Session.Remove("Pending_Otp");
            Session.Remove("Pending_OtpExpiry");
            Session.Remove("Pending_RememberMe");

            string returnUrl = Request.QueryString["ReturnUrl"];
            if (!String.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/") && !returnUrl.StartsWith("//"))
            {
                Response.Redirect(returnUrl);
            }
            else if (isStaff)
            {
                Response.Redirect("~/ManagerOperations/ManagerBoard.aspx");
            }
            else
            {
                Response.Redirect("~/MemberOperations/MemberDashboard.aspx");
            }
        }

        protected void ResendOtp_Click(object sender, EventArgs e)
        {
            ShowError("For security, please re-enter your username and password and click Request OTP again.");
            ResetToStep1();
        }

        private void ResetToStep1()
        {
            CredentialsPanel.Visible = true;
            OtpPanel.Visible = false;
            RegisterHyperLink.Visible = true;
            ForgotHyperLink.Visible = true;
        }
        protected void ForgotLink_Click(object sender, EventArgs e)
        {
            string username = Username.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                ShowError("Please enter your username first, then click Forgot your password.");
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            bool exists;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM MEMBER WHERE Username = @Username", conn))
            {
                cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username;
                conn.Open();
                exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }

            if (!exists)
            {
                ShowError("No account was found with that username.");
                return;
            }

            Session["Forgot_EnteredFromLogin"] = true;
            Session["Forgot_LoginUsername"] = username;
            Response.Redirect("~/Account/Forgot");
        }
        private void ShowError(string message)
        {
            FailureText.Text = message;
            ErrorMessage.Visible = true;
            InfoMessage.Visible = false;
        }

        private void ShowInfo(string message)
        {
            InfoText.Text = message;
            InfoMessage.Visible = true;
            ErrorMessage.Visible = false;
        }
    }
}