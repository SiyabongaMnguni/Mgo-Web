<%@ Page Title="Activate online access" Language="C#"
    MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Activate.aspx.cs"
    Inherits="Mgobhozi_Web_System.Account.Activate" %>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <main class="login-page">
        <h2 class="login-title">Activate.</h2>

        <div class="login-card register-card">
            <h4 class="login-subtitle">Activate your online access</h4>
            <p class="registration-intro">
                Registered at one of our branches? Create your username and
                password here to use your existing membership online.
            </p>
            <hr />

            <asp:PlaceHolder ID="MessagePanel" runat="server" Visible="false">
                <div class="login-error-banner text-danger" role="alert">
                    <asp:Literal ID="MessageText" runat="server" />
                </div>
            </asp:PlaceHolder>

            <!-- STEP 1 -->
            <asp:Panel ID="Step1Panel" runat="server">
                <div class="form-grid">
                    <div class="form-field span-2">
                        <asp:Label runat="server" AssociatedControlID="IdentifierText"
                            CssClass="login-label">SA ID number or Member ID *</asp:Label>
                        <asp:TextBox ID="IdentifierText" runat="server"
                            CssClass="login-input form-control"
                            MaxLength="13" inputmode="numeric" autocomplete="off" />
                    </div>
                </div>
                <div class="registration-actions">
                    <asp:Button ID="SendCodeBtn" runat="server" Text="Send verification code"
                        CssClass="login-btn btn btn-outline-dark"
                        CausesValidation="false" OnClick="SendCodeBtn_Click" />
                </div>
            </asp:Panel>

            <!-- STEP 2 -->
            <asp:Panel ID="Step2Panel" runat="server" Visible="false">
                <p class="registration-intro"><asp:Literal ID="SentToText" runat="server" /></p>
                <div class="form-grid">
                    <div class="form-field span-2">
                        <asp:Label runat="server" AssociatedControlID="OtpText"
                            CssClass="login-label">6-digit code *</asp:Label>
                        <asp:TextBox ID="OtpText" runat="server"
                            CssClass="login-input form-control"
                            MaxLength="6" inputmode="numeric" autocomplete="one-time-code" />
                    </div>
                </div>
                <div class="registration-actions">
                    <asp:Button ID="VerifyBtn" runat="server" Text="Verify"
                        CssClass="login-btn btn btn-outline-dark"
                        CausesValidation="false" OnClick="VerifyBtn_Click" />
                    <asp:Button ID="ResendBtn" runat="server" Text="Resend code"
                        CssClass="login-btn btn btn-outline-dark"
                        CausesValidation="false" OnClick="ResendBtn_Click" />
                </div>
            </asp:Panel>

            <!-- STEP 3 -->
            <asp:Panel ID="Step3Panel" runat="server" Visible="false">
                <div class="form-grid">
                    <div class="form-field span-2">
                        <asp:Label runat="server" AssociatedControlID="UsernameText"
                            CssClass="login-label">Username *</asp:Label>
                        <asp:TextBox ID="UsernameText" runat="server"
                            CssClass="login-input form-control"
                            MaxLength="20" autocomplete="username" />
                        <small class="registration-help">
                            3–20 characters. Letters, numbers and underscores only.
                        </small>
                    </div>
                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="PasswordText"
                            CssClass="login-label">Password *</asp:Label>
                        <asp:TextBox ID="PasswordText" runat="server" TextMode="Password"
                            CssClass="login-input form-control"
                            MaxLength="18" autocomplete="new-password" />
                        <small class="registration-help">
                            8–18 characters with uppercase, lowercase, number and special character.
                        </small>
                    </div>
                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="ConfirmText"
                            CssClass="login-label">Confirm password *</asp:Label>
                        <asp:TextBox ID="ConfirmText" runat="server" TextMode="Password"
                            CssClass="login-input form-control"
                            MaxLength="18" autocomplete="new-password" />
                    </div>
                </div>
                <div class="registration-actions">
                    <asp:Button ID="CreateBtn" runat="server" Text="Create my login"
                        CssClass="login-btn btn btn-outline-dark"
                        CausesValidation="false" OnClick="CreateBtn_Click" />
                </div>
            </asp:Panel>

            <p class="registration-help">
                <asp:HyperLink runat="server" NavigateUrl="~/Account/Login.aspx"
                    Text="Back to login" />
            </p>
        </div>
    </main>

</asp:Content>