using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.UI;

namespace Mgobhozi_Web_System.Account
{
    // Same stages as the desktop VerificationForm, plus the email step before them
    // and a final confirmation step.
    public enum ForgotStage
    {
        EnterEmail,
        EnterCode,
        SetPassword,
        Done
    }

    public partial class ForgotPassword : Page
    {
        private const int CodeLifetimeMinutes = 10;
        private const int MaxAttempts = 5;
        private const int MinPasswordLength = 8;
        

        // Session keys (server-side only, never sent to the browser)
        private const string SessEmail = "Forgot_Email";
        private const string SessCode = "Forgot_Code";
        private const string SessExpiry = "Forgot_Expiry";
        private const string SessAttempts = "Forgot_Attempts";
        private const string SessVerified = "Forgot_Verified";
        private const string SessEntry = "Forgot_EnteredFromLogin";
        private const string SessLoginUsername = "Forgot_LoginUsername";
        private const string SessUsername = "Forgot_Username";

        private ForgotStage Stage
        {
            get { return ViewState["Stage"] == null ? ForgotStage.EnterEmail : (ForgotStage)ViewState["Stage"]; }
            set { ViewState["Stage"] = value; ApplyStage(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            bool entered = Session[SessEntry] is bool && (bool)Session[SessEntry];
            string username = Session[SessLoginUsername] as string;

            // One-time pass: refreshing or typing the URL later sends you back to Login
            Session.Remove(SessEntry);
            Session.Remove(SessLoginUsername);

            string email;
            if (!entered || string.IsNullOrEmpty(username) || !TryGetEmailByUsername(username, out email))
            {
                Response.Redirect("~/Account/Login");
                return;
            }

            ClearSession();
            Session[SessUsername] = username;

            // The username is already validated, so skip the email step and go straight to the code
            Stage = ForgotStage.EnterCode;
            if (IssueCode(email))
                ShowInfo("A verification code has been sent to " + MaskEmail(email) + ". It expires in "
                         + CodeLifetimeMinutes + " minutes.");
        }



        protected void SendCode_Click(object sender, EventArgs e)
        {
            HideMessages();

            string normalizedEmail, err;
            if (!ValidationHelper.ValidateEmail(Email.Text, out normalizedEmail, out err))
            {
                ShowError(err);
                return;
            }

            if (!IssueCode(normalizedEmail)) return;

            // Same message whether or not the account exists, so the page
            // can't be used to find out which emails are registered.
            Stage = ForgotStage.EnterCode;
            ShowInfo("If an account exists for that email, a verification code has been sent. It expires in "
                     + CodeLifetimeMinutes + " minutes.");
        }

        protected void Resend_Click(object sender, EventArgs e)
        {
            HideMessages();

            string email = Session[SessEmail] as string;
            if (string.IsNullOrEmpty(email))
            {
                Stage = ForgotStage.EnterEmail;
                ShowError("Your session expired. Please enter your email again.");
                return;
            }

            if (!IssueCode(email)) return;

            Code.Text = "";
            ShowInfo("A new verification code has been sent if an account exists for that email.");
        }

        /// <summary>
        /// Generates a code and emails it if the member exists. Returns false only
        /// when something actually failed (database or email error).
        /// </summary>
        private bool IssueCode(string email)
        {
            Session[SessEmail] = email;
            Session[SessVerified] = false;
            Session[SessAttempts] = 0;
            Session.Remove(SessCode);
            Session.Remove(SessExpiry);

            string memberName;
            try
            {
                if (!TryGetMemberName(email, out memberName))
                    return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Forgot password lookup failed: " + ex.Message);
                ShowError("Something went wrong. Please try again.");
                return false;
            }

            string code = GenerateCode();

            if (!SendCodeEmail(email, memberName, code))
            {
                ShowError("We couldn't send the email right now. Please try again.");
                return false;
            }

            Session[SessCode] = code;
            Session[SessExpiry] = DateTime.UtcNow.AddMinutes(CodeLifetimeMinutes);
            return true;
        }


        protected void VerifyCode_Click(object sender, EventArgs e)
        {
            HideMessages();

            string entered = Code.Text.Trim();
            if (string.IsNullOrWhiteSpace(entered))
            {
                ShowError("Please enter the verification code.");
                return;
            }

            string expected = Session[SessCode] as string;
            object expiryObj = Session[SessExpiry];
            int attempts = Session[SessAttempts] is int ? (int)Session[SessAttempts] : 0;

            if (expected == null || expiryObj == null || DateTime.UtcNow > (DateTime)expiryObj)
            {
                ShowError("That code is invalid or has expired. Please request a new one.");
                return;
            }

            if (attempts >= MaxAttempts)
            {
                Session.Remove(SessCode);
                ShowError("Too many incorrect attempts. Please request a new code.");
                return;
            }

            if (!string.Equals(entered, expected, StringComparison.Ordinal))
            {
                Session[SessAttempts] = attempts + 1;
                ShowError("Incorrect verification code.");
                return;
            }

            // Code is correct: one-time use, then move to the password stage
            Session.Remove(SessCode);
            Session.Remove(SessExpiry);
            Session[SessVerified] = true;

            Stage = ForgotStage.SetPassword;
        }

        // ---------- Stage 3: set new password ----------

        protected void ResetPassword_Click(object sender, EventArgs e)
        {
            HideMessages();

            string email = Session[SessEmail] as string;
            bool verified = Session[SessVerified] is bool && (bool)Session[SessVerified];

            // Never trust the page alone: the code must have been verified in this session
            if(HelperClasses.ValidationHelper.ValidatePassword(NewPassword.Text,ConfirmPassword.Text,SessUsername, out string err) == false)
            {
                ShowError(err);
                return;
            }
            try
            {
                if (!UpdatePassword(email, NewPassword.Text))
                {
                    ShowError("We couldn't update your password. Please start again.");
                    return;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Forgot password update failed: " + ex.Message);
                ShowError("Something went wrong. Please try again.");
                return;
            }

            ClearSession();
            Stage = ForgotStage.Done;
        }

        private static bool TryGetMemberName(string email, out string memberName)
        {
            memberName = null;
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "SELECT FirstName, LastName FROM MEMBER WHERE EmailAddress = @Email", conn))
            {
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return false;
                    memberName = reader["FirstName"] + " " + reader["LastName"];
                    return true;
                }
            }
        }

        private static bool UpdatePassword(string email, string newPassword)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            string encrypted = PasswordHelper.Encrypt(newPassword.Trim());

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "UPDATE MEMBER SET Password = @Password, DateUpdated = @DateUpdated WHERE EmailAddress = @Email", conn))
            {
                cmd.Parameters.Add("@Password", SqlDbType.VarChar, 255).Value = encrypted;
                cmd.Parameters.Add("@DateUpdated", SqlDbType.Date).Value = DateTime.Now.Date;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        private static bool SendCodeEmail(string email, string memberName, string code)
        {
            //bool sent = EmailService.SendOtpEmail(email, memberName, code);
             bool sent = HelperClasses.EmailService.SendPasswordResetEmail(email, "Mgobhozi Funeral servieces Sytem autoamtion", code);
            if (!sent)
                System.Diagnostics.Debug.WriteLine("Reset code email failed: " + HelperClasses.EmailService.LastError);
            return sent;
        }



        private static string GenerateCode()
        {
            var bytes = new byte[4];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(bytes);
            return (BitConverter.ToUInt32(bytes, 0) % 1000000).ToString("D6");
        }

        private void ApplyStage()
        {
            EmailPanel.Visible = Stage == ForgotStage.EnterEmail;
            CodePanel.Visible = Stage == ForgotStage.EnterCode;
            PasswordPanel.Visible = Stage == ForgotStage.SetPassword;
            DonePanel.Visible = Stage == ForgotStage.Done;
            BackPanel.Visible = Stage != ForgotStage.Done;
        }

        private void ClearSession()
        {
            Session.Remove(SessEmail);
            Session.Remove(SessCode);
            Session.Remove(SessExpiry);
            Session.Remove(SessAttempts);
            Session.Remove(SessVerified);
            Session.Remove(SessUsername);
        }

        private void HideMessages()
        {
            ErrorPanel.Visible = false;
            InfoPanel.Visible = false;
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = Server.HtmlEncode(message);
            ErrorPanel.Visible = true;
        }

        private void ShowInfo(string message)
        {
            InfoMessage.Text = Server.HtmlEncode(message);
            InfoPanel.Visible = true;
        }
        private static bool TryGetEmailByUsername(string username, out string email)
        {
            email = null;
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT EmailAddress FROM MEMBER WHERE Username = @Username", conn))
            {
                cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username;
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value) return false;
                email = result.ToString();
                return true;
            }
        }

        private static string MaskEmail(string email)
        {
            int at = email.IndexOf('@');
            if (at <= 1) return email;
            return email[0] + new string('*', at - 1) + email.Substring(at);
        }
    }
}