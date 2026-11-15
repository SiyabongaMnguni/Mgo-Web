<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Mgobhozi_Web_System.Account.Login" Async="true" %>
<%@ Register Src="~/Account/OpenAuthProviders.ascx" TagPrefix="uc" TagName="OpenAuthProviders" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <main aria-labelledby="title" class="login-page">
        <h2 id="title" class="login-title"><%: Title %>.</h2>
        <div class="col-md-8 login-card">
            <section id="loginForm">
                <div class="row">
                    <h4 class="login-subtitle">Use a local account to log in.</h4>
                    <hr />

                    <asp:PlaceHolder runat="server" ID="ErrorMessage" Visible="false">
                        <p class="login-error-banner text-danger">
                            <asp:Literal runat="server" ID="FailureText" />
                        </p>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder runat="server" ID="InfoMessage" Visible="false">
                        <p class="login-info-banner">
                            <asp:Literal runat="server" ID="InfoText" />
                        </p>
                    </asp:PlaceHolder>

                    <!-- STEP 1: Username + Password -->
                    <asp:PlaceHolder runat="server" ID="CredentialsPanel">
                        <div class="row login-field">
                            <asp:Label runat="server" AssociatedControlID="Username" CssClass="login-label col-md-2 col-form-label">Username</asp:Label>
                            <div class="col-md-10">
                                <asp:TextBox runat="server" ID="Username" CssClass="login-input form-control" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="Username"
                                    CssClass="login-validation text-danger" ErrorMessage="The username field is required."
                                    Display="Dynamic" ValidationGroup="Credentials" />
                            </div>
                        </div>

                        <div class="row login-field">
                            <asp:Label runat="server" AssociatedControlID="Password" CssClass="login-label col-md-2 col-form-label">Password</asp:Label>
                            <div class="col-md-10">
                                <div class="password-wrapper">
                                    <asp:TextBox runat="server" ID="Password" TextMode="Password" CssClass="login-input form-control" />
                                    <button type="button" id="togglePassword" class="password-toggle-btn" aria-label="Show password">👁</button>
                                </div>
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="Password"
                                    CssClass="login-validation text-danger" ErrorMessage="The password field is required."
                                    Display="Dynamic" ValidationGroup="Credentials" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="offset-md-2 col-md-10">
                                <div class="checkbox login-remember-row">
                                    <asp:CheckBox runat="server" ID="RememberMe" CssClass="login-checkbox" />
                                    <asp:Label runat="server" AssociatedControlID="RememberMe" CssClass="login-remember-label">Remember me?</asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-offset-md-2 col-md-10">
                                <asp:Button runat="server" ID="RequestOtpButton" OnClick="RequestOtp_Click" Text="Request OTP"
                                    CssClass="login-btn btn btn-outline-dark" ValidationGroup="Credentials" />
                            </div>
                        </div>
                    </asp:PlaceHolder>

                    <!-- STEP 2: OTP verification (hidden until requested) -->
                    <asp:PlaceHolder runat="server" ID="OtpPanel" Visible="false">
                        <div class="row login-field">
                            <asp:Label runat="server" AssociatedControlID="OtpCode" CssClass="login-label col-md-2 col-form-label">OTP code</asp:Label>
                            <div class="col-md-10">
                                <asp:TextBox runat="server" ID="OtpCode" CssClass="login-input form-control" MaxLength="6" placeholder="6-digit code" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="OtpCode"
                                    CssClass="login-validation text-danger" ErrorMessage="Please enter the OTP sent to your email."
                                    Display="Dynamic" ValidationGroup="Otp" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-offset-md-2 col-md-10">
                                <asp:Button runat="server" ID="VerifyOtpButton" OnClick="VerifyOtp_Click" Text="Verify &amp; Log In"
                                    CssClass="login-btn btn btn-outline-dark" ValidationGroup="Otp" />
                                <asp:LinkButton runat="server" ID="ResendOtpButton" OnClick="ResendOtp_Click"
                                    CssClass="login-link" CausesValidation="false">Resend code</asp:LinkButton>
                            </div>
                        </div>
                    </asp:PlaceHolder>
                </div>

                <p>
                    <asp:HyperLink runat="server" ID="RegisterHyperLink" ViewStateMode="Disabled" CssClass="login-link">Register as a new user</asp:HyperLink>
                </p>
                            <asp:HyperLink runat="server" NavigateUrl="~/Account/Activate.aspx"
                Text="Registered at a branch? Activate your online access" />
                            <p>
                   <asp:LinkButton runat="server" ID="ForgotHyperLink" OnClick="ForgotLink_Click" CausesValidatio="false" CssClass="login-link">Forgot your password?</asp:LinkButton>
                </p>

            </section>
        </div>
        <div class="col-md-4 login-social">
            <section id="socialLoginForm">
                <uc:OpenAuthProviders runat="server" ID="OpenAuthLogin" />
            </section>
        </div>
    </main>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var toggleBtn = document.getElementById('togglePassword');
            var passwordField = document.getElementById('<%= Password.ClientID %>');

            if (toggleBtn && passwordField) {
                toggleBtn.addEventListener('click', function () {
                    var isPassword = passwordField.getAttribute('type') === 'password';
                    passwordField.setAttribute('type', isPassword ? 'text' : 'password');
                    toggleBtn.innerHTML = isPassword
                        ? '<img src="/images/eyeClose.png" alt="Hide password" width="20" height="20" />'
                        : '<img src="/images/eyeOpen.png" alt="Show password" width="20" height="20" />';
                    toggleBtn.setAttribute('aria-label', isPassword ? 'Hide password' : 'Show password');
                });
            }
        });
    </script>
</asp:Content>