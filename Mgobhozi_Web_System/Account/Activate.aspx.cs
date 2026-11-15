using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace Mgobhozi_Web_System.Account
{
    public partial class Activate : Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        private const int OtpValidMinutes = 10;
        private const int MaxVerifyAttempts = 5;
        private const int ResendCooldownSeconds = 60;
        private const int MaxCodeRequestsPerHour = 5;
        private const int VerifiedValidMinutes = 15;

        // Everything security-related stays in server-side session
        private const string K_MemberId = "Act_MemberId";
        private const string K_Email = "Act_Email";
        private const string K_OtpHash = "Act_OtpHash";
        private const string K_OtpSalt = "Act_OtpSalt";
        private const string K_Expiry = "Act_Expiry";
        private const string K_Attempts = "Act_Attempts";
        private const string K_LastSent = "Act_LastSent";
        private const string K_Verified = "Act_Verified";
        private const string K_VerifiedAt = "Act_VerifiedAt";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) ShowStep(1);
        }

        // ───────────────────────── STEP 1: find membership ─────────────────────────
        protected void SendCodeBtn_Click(object sender, EventArgs e)
        {
            MessagePanel.Visible = false;
            ClearActivationSession();

            string input = IdentifierText.Text.Trim();
            if (!Regex.IsMatch(input, @"^\d{1,13}$"))
            {
                Show("Please enter a valid ID number or Member ID.");
                return;
            }

            if (!AllowRequest("act-ip:" + Request.UserHostAddress))
            {
                Show("Too many requests. Please try again later.");
                return;
            }

            int memberId; string email; bool alreadyActivated;
            bool found = LookupMember(input, out memberId, out email, out alreadyActivated);

            if (found && !alreadyActivated && !string.IsNullOrWhiteSpace(email))
            {
                if (!AllowRequest("act-member:" + memberId))
                {
                    Show("Too many requests. Please try again later.");
                    return;
                }
                IssueAndSendCode(memberId, email);
            }

            // Same message whether or not the member exists
            SentToText.Text = "If we found a membership that needs activating, a 6-digit code " +
                              "was sent to the email address we have on file. It is valid for " +
                              OtpValidMinutes + " minutes.";
            ShowStep(2);
        }

        private bool LookupMember(string input, out int memberId, out string email, out bool alreadyActivated)
        {
            memberId = 0; email = null; alreadyActivated = false;

            const string sql = @"
                SELECT TOP 1 MemberID, EmailAddress, Username
                FROM MEMBER
                WHERE IDNumber = @Input
                   OR (LEN(@Input) < 13 AND CAST(MemberID AS varchar(20)) = @Input)";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Input", SqlDbType.VarChar, 20).Value = input;
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return false;
                    memberId = Convert.ToInt32(r["MemberID"]);
                    email = r["EmailAddress"] == DBNull.Value ? null : r["EmailAddress"].ToString();
                    alreadyActivated = r["Username"] != DBNull.Value &&
                                       !string.IsNullOrWhiteSpace(r["Username"].ToString());
                    return true;
                }
            }
        }

        private void IssueAndSendCode(int memberId, string email)
        {
            string otp = GenerateOtp();
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(salt);

            Session[K_MemberId] = memberId;
            Session[K_Email] = email;
            Session[K_OtpSalt] = salt;
            Session[K_OtpHash] = HashOtp(otp, salt);   // the code itself is never stored
            Session[K_Expiry] = DateTime.UtcNow.AddMinutes(OtpValidMinutes);
            Session[K_Attempts] = 0;
            Session[K_LastSent] = DateTime.UtcNow;
            Session.Remove(K_Verified);

            try
            {
                HelperClasses.EmailService.SendOtpEmail(email, otp, OtpValidMinutes);
             
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("OTP email failed: " + ex.Message);
            }
        }

        // ───────────────────────── STEP 2: verify code ─────────────────────────
        protected void VerifyBtn_Click(object sender, EventArgs e)
        {
            MessagePanel.Visible = false;

            if (Session[K_OtpHash] == null || Session[K_MemberId] == null)
            {
                Show("That code is not valid. Please request a new one.");
                return;
            }

            if ((DateTime)Session[K_Expiry] < DateTime.UtcNow)
            {
                ClearActivationSession();
                Show("That code has expired. Please start again.");
                ShowStep(1);
                return;
            }

            int attempts = (int)Session[K_Attempts];
            if (attempts >= MaxVerifyAttempts)
            {
                ClearActivationSession();
                Show("Too many incorrect attempts. Please start again.");
                ShowStep(1);
                return;
            }

            byte[] expected = (byte[])Session[K_OtpHash];
            byte[] actual = HashOtp(OtpText.Text.Trim(), (byte[])Session[K_OtpSalt]);

            if (!ConstantTimeEquals(expected, actual))
            {
                Session[K_Attempts] = attempts + 1;
                Show("Incorrect code. Attempts left: " + (MaxVerifyAttempts - attempts - 1));
                return;
            }

            // Success: the code is single-use
            Session.Remove(K_OtpHash);
            Session.Remove(K_OtpSalt);
            Session[K_Verified] = true;
            Session[K_VerifiedAt] = DateTime.UtcNow;
            ShowStep(3);
        }

        protected void ResendBtn_Click(object sender, EventArgs e)
        {
            MessagePanel.Visible = false;

            if (Session[K_MemberId] == null)
            {
                Show("If a code can be sent, it has been sent.");
                return;
            }

            if ((DateTime.UtcNow - (DateTime)Session[K_LastSent]).TotalSeconds < ResendCooldownSeconds)
            {
                Show("Please wait a minute before requesting another code.");
                return;
            }

            int memberId = (int)Session[K_MemberId];
            if (!AllowRequest("act-member:" + memberId) ||
                !AllowRequest("act-ip:" + Request.UserHostAddress))
            {
                Show("Too many requests. Please try again later.");
                return;
            }

            IssueAndSendCode(memberId, (string)Session[K_Email]);
            Show("A new code has been sent.");
        }

        // ───────────────────────── STEP 3: create login ─────────────────────────
        protected void CreateBtn_Click(object sender, EventArgs e)
        {
            MessagePanel.Visible = false;

            // Re-check on the server. Never trust which panel is showing.
            if (Session[K_Verified] == null || Session[K_MemberId] == null ||
                (DateTime.UtcNow - (DateTime)Session[K_VerifiedAt]).TotalMinutes > VerifiedValidMinutes)
            {
                ClearActivationSession();
                Show("Your verification has expired. Please start again.");
                ShowStep(1);
                return;
            }

            string username = UsernameText.Text.Trim();
            string password = PasswordText.Text;
            string error;

            // Same rules as the Register page
            if (!Regex.IsMatch(username, @"^[A-Za-z0-9_]{3,20}$"))
            {
                Show("Username must be 3–20 characters: letters, numbers and underscores only.");
                ShowStep(3);
                return;
            }

            if (!ValidationHelper.ValidatePassword(password, ConfirmText.Text, username, out error))
            {
                Show(error);
                ShowStep(3);
                return;
            }

            int memberId = (int)Session[K_MemberId];

            // Only succeeds if this member has no username yet
            const string sql = @"
                UPDATE MEMBER
                SET Username = @Username, [Password] = @Password
                WHERE MemberID = @MemberID AND (Username IS NULL OR Username = '')";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username;
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar, 255).Value =
                        PasswordHelper.Encrypt(password);
                    cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                    conn.Open();

                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        ClearActivationSession();
                        Show("This membership already has an online login.");
                        ShowStep(1);
                        return;
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                Show("That username is already taken. Please choose another.");
                ShowStep(3);
                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Activation error: " + ex);
                Show("We couldn't complete activation. Please try again.");
                ShowStep(3);
                return;
            }

            ClearActivationSession();
            Response.Redirect("~/Account/Login.aspx?activated=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // ───────────────────────── helpers ─────────────────────────
        private static string GenerateOtp()
        {
            byte[] b = new byte[4];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(b);
            return (BitConverter.ToUInt32(b, 0) % 1000000).ToString("D6");
        }

        private static byte[] HashOtp(string otp, byte[] salt)
        {
            using (var h = new HMACSHA256(salt))
                return h.ComputeHash(Encoding.UTF8.GetBytes(otp ?? ""));
        }

        private static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        // Per-key hourly counter in server memory (single-server only)
        private bool AllowRequest(string key)
        {
            int count = HttpRuntime.Cache[key] is int ? (int)HttpRuntime.Cache[key] : 0;
            if (count >= MaxCodeRequestsPerHour) return false;
            HttpRuntime.Cache.Insert(key, count + 1, null,
                DateTime.UtcNow.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration);
            return true;
        }

        private void ClearActivationSession()
        {
            foreach (string k in new[] { K_MemberId, K_Email, K_OtpHash, K_OtpSalt, K_Expiry,
                                         K_Attempts, K_LastSent, K_Verified, K_VerifiedAt })
                Session.Remove(k);
        }

        private void ShowStep(int step)
        {
            Step1Panel.Visible = step == 1;
            Step2Panel.Visible = step == 2;
            Step3Panel.Visible = step == 3;
        }

        private void Show(string message)
        {
            MessageText.Text = HttpUtility.HtmlEncode(message)
                .Replace("\r\n", "<br/>").Replace("\n", "<br/>");
            MessagePanel.Visible = true;
        }
    }
}