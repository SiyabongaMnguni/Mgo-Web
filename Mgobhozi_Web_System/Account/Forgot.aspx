<%@ Page Title="Forgot password" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Forgot.aspx.cs" Inherits="Mgobhozi_Web_System.Account.ForgotPassword" Async="true" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <main aria-labelledby="title" class="login-page">
        <h2 id="title" class="login-title">Forgot password.</h2>
        <div class="login-card">

            <asp:PlaceHolder runat="server" ID="ErrorPanel" Visible="false">
                <p class="login-error-banner text-danger">
                    <asp:Literal runat="server" ID="ErrorMessage" />
                </p>
            </asp:PlaceHolder>

            <asp:PlaceHolder runat="server" ID="InfoPanel" Visible="false">
                <p class="login-info-banner">
                    <asp:Literal runat="server" ID="InfoMessage" />
                </p>
            </asp:PlaceHolder>

            <!-- STAGE 1: ENTER EMAIL -->
            <asp:Panel runat="server" ID="EmailPanel">
                <h4 class="login-subtitle">Enter the email address linked to your account</h4>
                <hr />
                <asp:Label runat="server" AssociatedControlID="Email" CssClass="login-label">Email</asp:Label>
                <asp:TextBox runat="server" ID="Email" TextMode="Email" CssClass="login-input form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Email" CssClass="login-validation"
                    Display="Dynamic" ErrorMessage="Email is required." />

                <asp:Button runat="server" ID="SendCodeButton" OnClick="SendCode_Click" Text="Send verification code"
                    CssClass="login-btn btn btn-outline-dark" />
            </asp:Panel>

            <!-- STAGE 2: ENTER CODE -->
            <asp:Panel runat="server" ID="CodePanel" Visible="false">
                <h4 class="login-subtitle">Enter the verification code sent to your email</h4>
                <hr />
                <asp:Label runat="server" AssociatedControlID="Code" CssClass="login-label">Verification code</asp:Label>
                <asp:TextBox runat="server" ID="Code" CssClass="login-input form-control" MaxLength="6"
                    autocomplete="one-time-code" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Code" CssClass="login-validation"
                    Display="Dynamic" ErrorMessage="Please enter the verification code." />

                <asp:Button runat="server" ID="VerifyButton" OnClick="VerifyCode_Click" Text="Verify code"
                    CssClass="login-btn btn btn-outline-dark" />

                <div class="forgot-links">
                    <asp:LinkButton runat="server" ID="ResendLink" OnClick="Resend_Click" CausesValidation="false"
                        CssClass="forgot-link" Text="Resend code" />
                </div>
            </asp:Panel>

          
            <asp:Panel runat="server" ID="PasswordPanel" Visible="false">
                <h4 class="login-subtitle">Set a new password for your account</h4>
                <hr />
                <asp:Label runat="server" AssociatedControlID="NewPassword" CssClass="login-label">New password</asp:Label>
                <asp:TextBox runat="server" ID="NewPassword" TextMode="Password" CssClass="login-input form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="NewPassword" CssClass="login-validation"
                    Display="Dynamic" ErrorMessage="New password is required." />

                <asp:Label runat="server" AssociatedControlID="ConfirmPassword" CssClass="login-label">Confirm password</asp:Label>
                <asp:TextBox runat="server" ID="ConfirmPassword" TextMode="Password" CssClass="login-input form-control" />
                <asp:CompareValidator runat="server" ControlToValidate="ConfirmPassword" ControlToCompare="NewPassword"
                    CssClass="login-validation" Display="Dynamic" ErrorMessage="Passwords do not match." />

                <asp:Button runat="server" ID="ResetButton" OnClick="ResetPassword_Click" Text="Reset password"
                    CssClass="login-btn btn btn-outline-dark" />
            </asp:Panel>

            <!-- STAGE 4: DONE -->
            <asp:Panel runat="server" ID="DonePanel" Visible="false">
                <h4 class="login-subtitle">Password updated</h4>
                <hr />
                <p class="login-info-banner">Your password has been reset. You can now log in with your new password.</p>
                <asp:HyperLink runat="server" NavigateUrl="~/Account/Login.aspx" CssClass="login-btn btn btn-outline-dark"
                    Text="Go to log in" />
            </asp:Panel>

            <asp:Panel runat="server" ID="BackPanel" CssClass="forgot-links">
                <asp:HyperLink runat="server" NavigateUrl="~/Account/Login.aspx" CssClass="forgot-link" Text="Back to log in" />
            </asp:Panel>

        </div>
    </main>
</asp:Content>
