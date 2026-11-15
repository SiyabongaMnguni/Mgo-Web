<%@ Page Title="Take out a Policy" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="Policy.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.Policy" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <main aria-labelledby="title" class="login-page">
        <h2 id="title" class="login-title"><asp:Literal runat="server" ID="PageHeading" Text="Take out a policy." /></h2>
        <h4 class="login-subtitle"><asp:Literal runat="server" ID="PageSubheading" Text="Choose a policy type and confirm your cover" /></h4>
        <hr />

        <asp:PlaceHolder runat="server" ID="ErrorPanel" Visible="false">
            <p class="login-error-banner text-danger"><asp:Literal runat="server" ID="ErrorMessage" /></p>
        </asp:PlaceHolder>

        <asp:PlaceHolder runat="server" ID="CurrentPolicyPanel" Visible="false">
            <p class="login-info-banner">
                You currently have <strong><asp:Literal runat="server" ID="CurrentPolicyNameLiteral" /></strong>
                (R<asp:Literal runat="server" ID="CurrentPolicyPriceLiteral" />/month).
                Selecting and confirming a different plan below will switch you to the new plan
                and close your current one.
            </p>
        </asp:PlaceHolder>

        <div class="policy-page-layout">

            <!-- Main form -->
            <div class="login-card register-card">
                <div class="form-grid">
                    <div class="form-field span-2">
                        <asp:Label runat="server" AssociatedControlID="PolicyTypeDropDown" CssClass="login-label">Policy type</asp:Label>
                        <asp:DropDownList runat="server" ID="PolicyTypeDropDown" CssClass="login-input form-control"
                            AutoPostBack="true" CausesValidation="false"
                            OnSelectedIndexChanged="PolicyTypeDropDown_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="PolicyTypeDropDown" InitialValue=""
                            CssClass="login-validation" ErrorMessage="Please select a policy type." Display="Dynamic" />
                    </div>

                    <div class="form-field span-2">
                        <asp:Label runat="server" CssClass="login-label">Description</asp:Label>
                        <asp:Literal runat="server" ID="PolicyTypeDescriptionText" />
                    </div>

                    <div class="form-field">
                        <asp:Label runat="server" CssClass="login-label">Price</asp:Label>
                        <asp:Literal runat="server" ID="PolicyPriceText" />
                    </div>

                    <div class="form-field">
                        <asp:Label runat="server" CssClass="login-label">Cover amount</asp:Label>
                        <asp:Literal runat="server" ID="CoverAmountText" />
                    </div>

                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="StartDate" CssClass="login-label">Start date</asp:Label>
                        <asp:TextBox runat="server" ID="StartDate" TextMode="Date" CssClass="login-input form-control" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="StartDate"
                            CssClass="login-validation" ErrorMessage="Start date is required." Display="Dynamic" />
                    </div>

                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="CategoryDropDown" CssClass="login-label">Category</asp:Label>
                        <asp:DropDownList runat="server" ID="CategoryDropDown" CssClass="login-input form-control"
                            AutoPostBack="true" CausesValidation="false"
                            OnSelectedIndexChanged="CategoryDropDown_SelectedIndexChanged">
                            <asp:ListItem Text="Select category" Value="" />
                            <asp:ListItem Text="Individual" Value="Individual" />
                            <asp:ListItem Text="Family" Value="Family" />
                            <asp:ListItem Text="Group" Value="Group" />
                            <asp:ListItem Text="Corporate" Value="Corporate" />
                            <asp:ListItem Text="Senior" Value="Senior" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="CategoryDropDown" InitialValue=""
                            CssClass="login-validation" ErrorMessage="Category is required." Display="Dynamic" />
                    </div>

                    <div class="form-field span-2">
                        <asp:Literal runat="server" ID="CategoryNoteText" />
                    </div>

                    <div class="form-field span-2">
                        <asp:Label runat="server" AssociatedControlID="TermsText" CssClass="login-label">Terms and conditions</asp:Label>
                        <asp:TextBox runat="server" ID="TermsText" TextMode="MultiLine" Rows="8" ReadOnly="true"
                            CssClass="login-input form-control" />
                    </div>

                    <div class="form-field span-2">
                        <asp:CheckBox runat="server" ID="AcceptTermsCheckBox" Text="I accept the terms and conditions" />
                        <asp:CustomValidator runat="server" ID="AcceptTermsValidator" CssClass="login-validation"
                            ErrorMessage="You must accept the terms and conditions." Display="Dynamic"
                            OnServerValidate="AcceptTermsValidator_ServerValidate" />
                    </div>
                </div>

                <div class="beneficiary-actions">
                    <asp:Button runat="server" ID="RegisterBtn" Text="Register policy" CssClass="login-btn btn btn-outline-dark" OnClick="RegisterBtn_Click" />
                </div>
            </div>

            <!-- Recommendations sidebar -->
            <aside class="policy-recommend-panel">
                <h4>Recommended for you</h4>
                <p class="policy-recommend-note"><asp:Literal runat="server" ID="RecommendationNote" /></p>

                <asp:Repeater runat="server" ID="RecommendedPolicies" OnItemCommand="RecommendedPolicies_ItemCommand">
                    <ItemTemplate>
                        <div class="policy-recommend-card">
                            <h5><%# Eval("PolicyName") %></h5>
                            <p class="policy-recommend-price">R<%# Eval("PolicyPrice", "{0:N0}") %>/month</p>
                            <p class="policy-recommend-cover">Cover: R<%# Eval("CoverAmount", "{0:N0}") %></p>
                            <asp:LinkButton runat="server" CssClass="btn-pill btn-pill-outline" CausesValidation="false"
                                CommandName="SelectPolicy" CommandArgument='<%# Eval("PolicyTypeID") %>'>Select this plan</asp:LinkButton>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </aside>

        </div>
    </main>
</asp:Content>
