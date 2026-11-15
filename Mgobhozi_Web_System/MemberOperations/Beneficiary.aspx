
<%@ Page Title="Manage Beneficiaries"
    Language="C#"
    MasterPageFile="~/MemberMaster.Master"
    AutoEventWireup="true"
    CodeBehind="Beneficiary.aspx.cs"
    Inherits="Mgobhozi_Web_System.MemberOperations.Beneficiary" %>

<asp:Content
    ID="BodyContent"
    runat="server"
    ContentPlaceHolderID="MainContent">

    <main class="login-page">

        <h2 class="login-title">
            <asp:Literal
                ID="PageTitleText"
                runat="server"
                Text="Manage beneficiaries" />
        </h2>

        <div class="login-card register-card beneficiary-form-card">

            <h4 class="login-subtitle">
                <asp:Literal
                    ID="PageSubtitleText"
                    runat="server"
                    Text="Manage your registered beneficiaries" />
            </h4>

            <p class="beneficiary-intro">
                You may register a maximum of two active
                beneficiaries. One will be your primary
                beneficiary and the other your secondary
                beneficiary.
            </p>

            <hr />

            <!-- ERROR MESSAGES -->
            <asp:PlaceHolder
                ID="ErrorPanel"
                runat="server"
                Visible="false">

                <div class="login-error-banner text-danger"
                     role="alert">

                    <asp:Literal
                        ID="ErrorMessage"
                        runat="server" />

                </div>

            </asp:PlaceHolder>

            <!-- EXISTING AND NEW BENEFICIARIES -->
            <asp:Repeater
                ID="BeneficiaryRepeater"
                runat="server"
                OnItemDataBound="BeneficiaryRepeater_ItemDataBound"
                OnItemCommand="BeneficiaryRepeater_ItemCommand">

                <ItemTemplate>

                    <div class="beneficiary-block">

                        <div class="beneficiary-block-header">

                            <h5 class="form-section-title">
                                Beneficiary
                                <%# Container.ItemIndex + 1 %>
                            </h5>

                            <asp:LinkButton
                                ID="RemoveBtn"
                                runat="server"
                                CssClass="beneficiary-remove"
                                CommandName="RemoveBeneficiary"
                                CommandArgument='<%# Container.ItemIndex %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('Remove this unsaved beneficiary from the form?');">
                                Remove
                            </asp:LinkButton>

                        </div>

                        <!-- EXISTING DATABASE ID -->
                        <asp:HiddenField
                            ID="BeneficiaryIDField"
                            runat="server"
                            Value='<%# Eval("BeneficiaryID") %>' />

                        <div class="form-grid">

                            <!-- FIRST NAME -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="FirstName"
                                    CssClass="login-label">
                                    First name *
                                </asp:Label>

                                <asp:TextBox
                                    ID="FirstName"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    MaxLength="100"
                                    Text='<%# Eval("FirstName") %>' />

                            </div>

                            <!-- LAST NAME -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="LastName"
                                    CssClass="login-label">
                                    Last name *
                                </asp:Label>

                                <asp:TextBox
                                    ID="LastName"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    MaxLength="100"
                                    Text='<%# Eval("LastName") %>' />

                            </div>

                            <!-- SA ID NUMBER -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="IDNumber"
                                    CssClass="login-label">
                                    South African ID number *
                                </asp:Label>

                                <asp:TextBox
                                    ID="IDNumber"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    MaxLength="13"
                                    Text='<%# Eval("IDNumber") %>'
                                    data-beneficiary-id="true" />

                                <small class="beneficiary-help">
                                    Enter a valid 13-digit South African
                                    ID number to automatically populate
                                    the date of birth and ID gender.
                                </small>

                            </div>

                            <!-- DATE OF BIRTH -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="DateOfBirth"
                                    CssClass="login-label">
                                    Date of birth *
                                </asp:Label>

                                <asp:TextBox
                                    ID="DateOfBirth"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="login-input form-control"
                                    Text='<%# Eval("DateOfBirth") %>'
                                    data-beneficiary-dob="true" />

                            </div>

                            <!-- GENDER -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="Gender"
                                    CssClass="login-label">
                                    Gender *
                                </asp:Label>

                                <asp:DropDownList
                                    ID="Gender"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    data-beneficiary-gender="true">

                                    <asp:ListItem
                                        Text="Select gender"
                                        Value="" />

                                    <asp:ListItem
                                        Text="Female"
                                        Value="Female" />

                                    <asp:ListItem
                                        Text="Male"
                                        Value="Male" />

                                    <asp:ListItem
                                        Text="Other"
                                        Value="Other" />

                                </asp:DropDownList>

                            </div>

                            <!-- RELATIONSHIP -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="RelationshipToMember"
                                    CssClass="login-label">
                                    Relationship to member *
                                </asp:Label>

                                <asp:DropDownList
                                    ID="RelationshipToMember"
                                    runat="server"
                                    CssClass="login-input form-control">

                                    <asp:ListItem
                                        Text="Select relationship"
                                        Value="" />

                                    <asp:ListItem
                                        Text="Spouse"
                                        Value="Spouse" />

                                    <asp:ListItem
                                        Text="Child"
                                        Value="Child" />

                                    <asp:ListItem
                                        Text="Parent"
                                        Value="Parent" />

                                    <asp:ListItem
                                        Text="Sibling"
                                        Value="Sibling" />

                                    <asp:ListItem
                                        Text="Other"
                                        Value="Other" />

                                </asp:DropDownList>

                            </div>

                            <!-- BENEFICIARY PRIORITY -->
                            <div class="form-field span-2 beneficiary-priority-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="BeneficiaryPriority"
                                    CssClass="login-label">
                                    Beneficiary priority *
                                </asp:Label>

                                <asp:DropDownList
                                    ID="BeneficiaryPriority"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    data-beneficiary-priority="true">

                                    <asp:ListItem
                                        Text="Primary beneficiary"
                                        Value="True" />

                                    <asp:ListItem
                                        Text="Secondary beneficiary"
                                        Value="False" />

                                </asp:DropDownList>

                                <small class="beneficiary-help">
                                    Selecting Primary will automatically
                                    change the other beneficiary to
                                    Secondary when you save.
                                </small>

                            </div>

                            <!-- PHONE NUMBER -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="PhoneNumber"
                                    CssClass="login-label">
                                    Phone number *
                                </asp:Label>

                                <asp:TextBox
                                    ID="PhoneNumber"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    MaxLength="20"
                                    Text='<%# Eval("PhoneNumber") %>' />

                            </div>

                            <!-- ALTERNATIVE PHONE -->
                            <div class="form-field">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="AlternativePhoneNumber"
                                    CssClass="login-label">
                                    Alternative phone
                                </asp:Label>

                                <asp:TextBox
                                    ID="AlternativePhoneNumber"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    MaxLength="20"
                                    Text='<%# Eval("AlternativePhoneNumber") %>' />

                            </div>

                            <!-- EMAIL -->
                            <div class="form-field span-2">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="EmailAddress"
                                    CssClass="login-label">
                                    Email address (optional)
                                </asp:Label>

                                <asp:TextBox
                                    ID="EmailAddress"
                                    runat="server"
                                    TextMode="Email"
                                    CssClass="login-input form-control"
                                    MaxLength="255"
                                    Text='<%# Eval("EmailAddress") %>' />

                            </div>

                            <!-- RESIDENTIAL ADDRESS -->
                            <div class="form-field span-2">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="ResidentialAddress"
                                    CssClass="login-label">
                                    Residential address *
                                </asp:Label>

                                <asp:TextBox
                                    ID="ResidentialAddress"
                                    runat="server"
                                    CssClass="login-input form-control"
                                    MaxLength="255"
                                    Text='<%# Eval("ResidentialAddress") %>' />

                            </div>

                        </div>

                        <!-- CLIENT-SIDE VALIDATION -->
                        <p class="beneficiary-validation-message"
                           role="alert"
                           aria-live="polite"></p>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

            <!-- ADD ANOTHER BENEFICIARY -->
            <asp:PlaceHolder
                ID="AddAnotherPanel"
                runat="server">

                <asp:LinkButton
                    ID="AddAnotherBtn"
                    runat="server"
                    CssClass="login-link add-another-link"
                    OnClick="AddAnotherBtn_Click"
                    CausesValidation="false">
                    + Add another beneficiary
                </asp:LinkButton>

            </asp:PlaceHolder>

            <!-- FORM ACTIONS -->
            <div class="beneficiary-actions">

                <asp:Button
                    ID="SaveBtn"
                    runat="server"
                    Text="Save beneficiaries"
                    CssClass="login-btn btn btn-outline-dark"
                    OnClick="SaveBtn_Click"
                    CausesValidation="false"
                    Visible="false" />

                <asp:Button
                    ID="UpdateBtn"
                    runat="server"
                    Text="Save beneficiary changes"
                    CssClass="login-btn btn btn-outline-dark"
                    OnClick="UpdateBtn_Click"
                    CausesValidation="false"
                    Visible="false" />

            </div>

        </div>

    </main>

    <!-- EXISTING IDENTITY VALIDATION SCRIPT -->
    <script src='<%= ResolveUrl("~/Scripts/beneficiary-identity.js") %>'></script>

    <!-- PRIORITY SELECTION SYNCHRONIZATION -->
    <script type="text/javascript">
        (function () {
            "use strict";

            document.addEventListener("change", function (event) {
                var changed = event.target;

                if (!changed.matches(
                    '[data-beneficiary-priority="true"]'
                )) {
                    return;
                }

                var priorities = document.querySelectorAll(
                    '[data-beneficiary-priority="true"]'
                );

                if (priorities.length < 2) {
                    // The only beneficiary must remain primary.
                    changed.value = "True";
                    return;
                }

                if (changed.value === "True") {
                    priorities.forEach(function (dropdown) {
                        if (dropdown !== changed) {
                            dropdown.value = "False";
                        }
                    });
                } else {
                    // If this beneficiary becomes secondary,
                    // automatically promote the other one.
                    priorities.forEach(function (dropdown) {
                        if (dropdown !== changed) {
                            dropdown.value = "True";
                        }
                    });
                }
            });
        })();
    </script>

</asp:Content>
