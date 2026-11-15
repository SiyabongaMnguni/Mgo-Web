using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net;
using System.Net.Http;
using System.Text;

namespace Mgobhozi_Web_System.HelperClasses
{
    public class EmailService
    {
        // Must exactly match a sender verified in Brevo
        private const string SenderEmail = "mnguninhlakanipho482@gmail.com";
        private const string SenderName = "Mgobhozi Funeral Services";

        // Reads "BrevoKey" first, falls back to the old "SendGridKey" setting name
        private static readonly string BrevoKey =
            System.Configuration.ConfigurationManager.AppSettings["BrevoKey"]
            ?? System.Configuration.ConfigurationManager.AppSettings["SendGridKey"];

        private static readonly HttpClient Http = new HttpClient();

        public static string LastError { get; private set; }

        public static bool SendEmail(string toEmail, string subject, string body)
        {
            return SendEmail(toEmail, subject, body, null, null);
        }

        public static bool SendEmail(string toEmail, string subject, string body,
                                     byte[] attachment, string attachmentName)
        {
            try
            {
                if (string.IsNullOrEmpty(BrevoKey))
                {
                    LastError = "BrevoKey is NULL or EMPTY - web.config isn't being read.";
                    return false;
                }

                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                var payload = new JObject
                {
                    ["sender"] = new JObject { ["name"] = SenderName, ["email"] = SenderEmail },
                    ["to"] = new JArray(new JObject { ["email"] = toEmail }),
                    ["subject"] = subject,
                    ["htmlContent"] = body
                };

                if (attachment != null && attachment.Length > 0)
                {
                    payload["attachment"] = new JArray(new JObject
                    {
                        ["name"] = attachmentName ?? "attachment.png",
                        ["content"] = Convert.ToBase64String(attachment)
                    });
                }

                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email");
                request.Headers.Add("api-key", BrevoKey);
                request.Headers.Add("accept", "application/json");
                request.Content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");

                var response = Http.SendAsync(request).ConfigureAwait(false).GetAwaiter().GetResult();

                if (response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK)
                    return true;

                string respBody = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
                LastError = "Brevo Error - Status: " + response.StatusCode + " | Detail: " + respBody;
                return false;
            }
            catch (Exception ex)
            {
                LastError = "Email Error: " + ex.Message +
                    (ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "");
                return false;
            }
        }

        private static string Header(string subtitle) => $@"
            <div style='background:#0d1b2a; padding:20px 28px;'>
                <h2 style='color:white; margin:0; font-family:Segoe UI,Arial,sans-serif;'>
                    Mgobhozi Funeral Services
                </h2>
                <p style='color:#5b9bd5; margin:4px 0 0; font-family:Segoe UI,Arial,sans-serif;
                           font-size:13px;'>{subtitle}</p>
            </div>";

        private static string Footer() => @"
            <div style='background:#0d1b2a; padding:12px 28px; margin-top:24px;'>
                <p style='color:#5b9bd5; font-size:11px; margin:0;
                           font-family:Segoe UI,Arial,sans-serif;'>
                    This is an automated message from Mgobhozi Funeral Services.
                    Please do not reply to this email.
                </p>
            </div>";

        private static string InfoBox(string label, string value) => $@"
            <div style='background:#f0f4fa; border-left:4px solid #1565C0;
                        padding:14px 16px; margin:16px 0; border-radius:4px;'>
                <p style='margin:0; font-family:Segoe UI,Arial,sans-serif;'>
                    <strong>{label}:</strong> {value}
                </p>
            </div>";

        private static string Body(string content) => $@"
            <html>
            <body style='margin:0; padding:0; background:#f5f7fa;'>
            <div style='max-width:620px; margin:0 auto; background:#ffffff;'>
                {content}
                {Footer()}
            </div>
            </body>
            </html>";

        private static string Greeting(string memberName) =>
            $"<p style='font-family:Segoe UI,Arial,sans-serif;'>Dear <strong>{memberName}</strong>,</p>";

        private static string Regards() => @"
            <br/>
            <p style='font-family:Segoe UI,Arial,sans-serif;'>Kind regards,<br/>
            <strong>Mgobhozi Funeral Services Team</strong></p>";

        // ---------------------------------------------------------------------
        // WELCOME EMAIL (member card optional)
        // ---------------------------------------------------------------------
        public static bool SendWelcomeEmail(string toEmail, string memberName, string policyNumber,
            string policy, string dateJoined, byte[] cardPng = null)
        {
            string subject = "Welcome to Mgobhozi Funeral Services";

            string cardNote = cardPng == null ? "" : @"
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                Your <strong>member card</strong> is attached to this email. Save the image on
                your phone and show it at the branch when you make a payment or an enquiry.
                Please keep it private and do not share it with anyone.
            </p>";

            string content = Header("Member Registration Confirmation")
                + $@"<div style='padding:24px;'>
            {Greeting(memberName)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                Welcome to <strong>Mgobhozi Funeral Services</strong>.
                Your membership has been successfully registered. Below are your
                policy details — please keep this email for your records.
            </p>

            {InfoBox("Policy Number", policyNumber)}
            {InfoBox("Policy Type", policy)}
            {InfoBox("Date Joined", dateJoined)}

            {cardNote}

            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                <strong>What you need to know:</strong>
            </p>
            <ul style='font-family:Segoe UI,Arial,sans-serif; line-height:1.6;'>
                <li>Your policy number is required for any claim, payment query, or
                    correspondence with us — please quote it every time.</li>
                <li>There is usually a waiting period of 6 months before claims can be made on a
                    new policy. Contact your branch to confirm the waiting period
                    that applies to your policy type.</li>
                <li>Keep your monthly premiums up to date — a lapsed policy may
                    affect your cover and any claim submitted.</li>
                <li>Make sure your nominated beneficiaries and their contact
                    details are correct and up to date at your branch.</li>
                <li>Keep your ID document, proof of address, and this confirmation
                    email somewhere safe — they'll be needed when a claim is filed.</li>
            </ul>

            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                If any of your details are incorrect, or if you have questions about
                your cover, premiums, or how to claim, please contact your nearest
                branch as soon as possible.
            </p>
            {Regards()}
        </div>";
            return SendEmail(toEmail, subject, Body(content), cardPng, "MemberCard.png");
        }

        // ---------------------------------------------------------------------
        // Standalone "here is your member card" email (re-issue, resend)
        // ---------------------------------------------------------------------
        public static bool SendMemberCardEmail(string toEmail, string memberName, byte[] cardPng)
        {
            if (cardPng == null || cardPng.Length == 0)
            {
                LastError = "No card image was supplied, so the email was not sent.";
                return false;
            }

            string subject = "Your Member Card — Mgobhozi Funeral Services";
            string content = Header("Member Card")
                + $@"<div style='padding:24px;'>
            {Greeting(memberName)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                Please find your <strong>member card</strong> attached to this email.
                Save the image on your phone and show it at the branch when you
                make a payment, an enquiry, or a claim.
            </p>
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                <strong>Keep it private.</strong> Do not share this card with anyone.
                If you believe someone else has a copy, contact your nearest branch
                so we can cancel it and issue a new one.
            </p>
            {Regards()}
        </div>";
            return SendEmail(toEmail, subject, Body(content), cardPng, "MemberCard.png");
        }

        public static bool SendSuspiciousLoginEmail(string toEmail, string staffName, string username, DateTime attemptTime)
        {
            string subject = "Security Alert: Suspicious Login Attempts";
            string content = Header("Security Notification")
                + $@"<div style='padding:24px;'>
            {Greeting(staffName)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                We detected multiple failed login attempts using your account
                credentials on the Mgobhozi Funeral Services Management System.
            </p>
            {InfoBox("Username", username)}
            {InfoBox("Time", attemptTime.ToString("yyyy-MM-dd HH:mm:ss"))}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                If this was not you, please contact your system administrator
                or manager immediately.
            </p>
            {Regards()}
        </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendMemberUpdatedEmail(string toEmail, string memberName, string updatedDate)
        {
            string subject = "Your Membership Details Have Been Updated";
            string content = Header("Member Details Update Notification")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        We would like to inform you that your membership details
                        have been successfully updated on our system.
                    </p>
                    {InfoBox("Date Updated", updatedDate)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        If you did not request this change or believe this is an
                        error, please contact your nearest branch immediately.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendBeneficiaryAddedEmail(
            string toEmail, string memberName,
            string beneficiaryName, string relationship)
        {
            string subject = "Beneficiary Added to Your Policy";
            string content = Header("Beneficiary Registration Confirmation")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        A new beneficiary has been added to your policy.
                    </p>
                    {InfoBox("Beneficiary Name", beneficiaryName)}
                    {InfoBox("Relationship", relationship)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        If you did not authorise this addition, please contact
                        your nearest branch immediately.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendBeneficiaryUpdatedEmail(
            string toEmail, string memberName,
            string beneficiaryName, string updatedDate)
        {
            string subject = "Beneficiary Details Updated";
            string content = Header("Beneficiary Update Notification")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        The details of your beneficiary have been updated on our system.
                    </p>
                    {InfoBox("Beneficiary", beneficiaryName)}
                    {InfoBox("Date Updated", updatedDate)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        If you did not request this change, please contact your
                        nearest branch immediately.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendDependentAddedEmail(
            string toEmail, string memberName,
            string dependentName, string relationship)
        {
            string subject = "Dependent Added to Your Policy";
            string content = Header("Dependent Registration Confirmation")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        A new dependent has been added to your policy.
                    </p>
                    {InfoBox("Dependent Name", dependentName)}
                    {InfoBox("Relationship", relationship)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        If you did not authorise this addition, please contact
                        your nearest branch immediately.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendDependentUpdatedEmail(
            string toEmail, string memberName,
            string dependentName, string updatedDate)
        {
            string subject = "Dependent Details Updated";
            string content = Header("Dependent Update Notification")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        The details of your dependent have been updated on our system.
                    </p>
                    {InfoBox("Dependent", dependentName)}
                    {InfoBox("Date Updated", updatedDate)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        If you did not request this change, please contact your
                        nearest branch immediately.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendPolicyTypeChangedEmail(
            string toEmail, string memberName,
            string policyName, string newPrice,
            string newCoverAmount, string effectiveDate)
        {
            string subject = "Important: Your Policy Has Been Updated";
            string content = Header("Policy Update Notification")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        We would like to inform you that your registered policy
                        type has been updated. Please review the details below.
                    </p>
                    {InfoBox("Policy Name", policyName)}
                    {InfoBox("New Monthly Premium", "R " + newPrice)}
                    {InfoBox("Cover Amount", "R " + newCoverAmount)}
                    {InfoBox("Effective Date", effectiveDate)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        If you have any questions about these changes, please
                        contact your nearest branch.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendPaymentReceivedEmail(
            string toEmail, string memberName,
            string amount, string paymentDate, string reference)
        {
            string subject = "Payment Received — Mgobhozi Funeral Services";
            string content = Header("Payment Confirmation")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        We have successfully received your payment. Thank you.
                    </p>
                    {InfoBox("Amount Paid", "R " + amount)}
                    {InfoBox("Payment Date", paymentDate)}
                    {InfoBox("Reference", reference)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        Please keep this confirmation for your records.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendClaimSubmittedEmail(
            string toEmail, string memberName,
            string claimNumber, string claimDate)
        {
            string subject = "Claim Submitted — Mgobhozi Funeral Services";
            string content = Header("Claim Submission Confirmation")
                + $@"<div style='padding:24px;'>
                    {Greeting(memberName)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        Your claim has been successfully submitted and is now
                        being processed by our team.
                    </p>
                    {InfoBox("Claim Number", claimNumber)}
                    {InfoBox("Date Submitted", claimDate)}
                    <p style='font-family:Segoe UI,Arial,sans-serif;'>
                        Our team will be in contact with you shortly.
                        If you have any questions, please contact your nearest branch.
                    </p>
                    {Regards()}
                </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendStaffAddedEmail(
            string toEmail, string staffName,
            string staffID, string role, string tempPassword)
        {
            string subject = "Welcome to Mgobhozi Funeral Services — Staff Account Created";
            string content = Header("Staff Account Registration")
                + $@"<div style='padding:24px;'>
                {Greeting(staffName)}
                <p style='font-family:Segoe UI,Arial,sans-serif;'>
                Your staff account has been successfully created on the
                Mgobhozi Funeral Services Management System.
                Please find your login details below.
            </p>
            {InfoBox("Staff ID", staffID)}
            {InfoBox("Role", role)}
            {InfoBox("Temporary Password", tempPassword)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                Please log in and change your password immediately.
                If you did not expect this email, please contact your
                system administrator immediately.
            </p>
            {Regards()}
        </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendStaffUpdatedEmail(
            string toEmail, string staffName,
            string staffID, string updatedDate)
        {
            string subject = "Your Staff Account Details Have Been Updated";
            string content = Header("Staff Account Update Notification")
                + $@"<div style='padding:24px;'>
            {Greeting(staffName)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                We would like to inform you that your staff account details
                have been updated on the Mgobhozi Funeral Services
                Management System.
            </p>
            {InfoBox("Staff ID", staffID)}
            {InfoBox("Date Updated", updatedDate)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                If you did not request this change or believe this is an
                error, please contact your system administrator immediately.
            </p>
            {Regards()}
        </div>";
            return SendEmail(toEmail, subject, Body(content));
        }
        public static void SendOtpEmail(string toEmail, string otp, int validMinutes)
        {
            string subject = "Your Mgobhozi verification code";
            string body =
                "<p>Your verification code is:</p>" +
                "<h2 style='letter-spacing:4px'>" + otp + "</h2>" +
                "<p>It is valid for " + validMinutes + " minutes. " +
                "If you did not request this, please ignore this email.</p>";

            // ADJUST: send it the same way your other EmailService methods do
            // (same SmtpClient, credentials and From address)
            SendEmail(toEmail, subject, body);
        }
        public static bool SendDependentRemovedEmail(
    string toEmail, string memberName,
    string dependentName, string removedDate)
        {
            string subject = "Dependent Removed from Your Policy";
            string content = Header("Dependent Removal Notification")
                + $@"<div style='padding:24px;'>
            {Greeting(memberName)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                A dependent has been removed from your policy and is no longer covered.
            </p>
            {InfoBox("Dependent", dependentName)}
            {InfoBox("Date Removed", removedDate)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                If you did not request this change, please contact your
                nearest branch immediately.
            </p>
            {Regards()}
        </div>";
            return SendEmail(toEmail, subject, Body(content));
        }
        public static bool SendPasswordResetEmail(
            string toEmail, string staffName, string resetCode)
        {
            string subject = "Password Reset Verification Code";
            string content = Header("Password Reset Request")
                + $@"<div style='padding:24px;'>
            {Greeting(staffName)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                We received a request to reset your password for the
                Mgobhozi Funeral Services Management System. Use the
                verification code below to proceed.
            </p>
            {InfoBox("Verification Code", resetCode)}
            <p style='font-family:Segoe UI,Arial,sans-serif;'>
                This code will expire shortly. If you did not request a
                password reset, please ignore this email or contact your
                system administrator immediately.
            </p>
            {Regards()}
        </div>";
            return SendEmail(toEmail, subject, Body(content));
        }

        public static bool SendLoginOtpEmail(
            string toEmail, string memberName, string otpCode)
        {
            string subject = "Your Login Verification Code";
            string content = Header("Login Verification")
                + $@"<div style='padding:24px;'>
    {Greeting(memberName)}
    <p style='font-family:Segoe UI,Arial,sans-serif;'>
        We received a request to log in to your Mgobhozi Funeral
        Services account. Use the verification code below to
        complete your login.
    </p>
    {InfoBox("Verification Code", otpCode)}
    <p style='font-family:Segoe UI,Arial,sans-serif;'>
        This code will expire in 5 minutes. If you did not attempt
        to log in, please contact your nearest branch immediately.
    </p>
    {Regards()}
</div>";
            return SendEmail(toEmail, subject, Body(content));
        }
    }
}