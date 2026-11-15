
<%@ Page Title="My Dependents"
    Language="C#"
    MasterPageFile="~/MemberMaster.Master"
    AutoEventWireup="true"
    CodeBehind="Dependent.aspx.cs"
    Inherits="Mgobhozi_Web_System.MemberOperations.Dependent" %>

<asp:Content
    ID="BodyContent"
    runat="server"
    ContentPlaceHolderID="MainContent">

    <section class="dashboard-section">

        <!-- PAGE HEADER -->
        <div class="dashboard-header">

            <span class="eyebrow">
                Dependents
            </span>

            <h2>My Dependents</h2>

            <p>
                Add and manage the family members
                covered under your funeral policy.
            </p>

        </div>

        <!-- ERROR MESSAGE -->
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

        <!-- SUCCESS MESSAGE -->
        <asp:PlaceHolder
            ID="SuccessPanel"
            runat="server"
            Visible="false">

            <div class="login-info-banner"
                 role="status">

                <asp:Literal
                    ID="SuccessMessage"
                    runat="server" />

            </div>

        </asp:PlaceHolder>

        <!-- POLICY DEPENDENT INFORMATION -->
        <div class="dependent-policy-info">

            <h4>Dependent cover information</h4>

            <p>
                The number of dependents you can register
                depends on your current funeral policy.
                Each dependent's cover is calculated
                according to your policy's cover rules.
            </p>

            <p class="dependent-policy-note">
                <strong>Please note:</strong>
                You cannot register more dependents
                than the maximum allowed by your
                current policy type.
            </p>
            <p class="dependent-policy-note">
                <strong>Dependents registered:</strong>
                <asp:Literal
                    ID="DependentCountText"
                    runat="server"
                    Text="Checking policy limits..." />
            </p>

        </div>

        <!-- REGISTERED DEPENDENTS -->
        <div class="dependent-section-heading">

            <h3>Registered dependents</h3>

            <p>
                View, edit or remove family members
                currently linked to your policy.
            </p>

        </div>

        <div class="dashboard-grid dependent-grid">

            <asp:Repeater
                ID="DependentsRepeater"
                runat="server">

                <ItemTemplate>

                    <div class="dashboard-card dependent-card">

                        <h4>
                            <%#: Eval("RelationshipToMember") %>
                        </h4>

                        <p class="dashboard-card-main">
                            <%#: Eval("FirstName") %>
                            <%#: Eval("LastName") %>
                        </p>

                        <ul class="dashboard-card-meta">

                            <li>
                                <strong>Date of birth:</strong>
                                <%#: Eval("DateOfBirth", "{0:dd MMM yyyy}") %>
                            </li>

                            <li>
                                <strong>ID number:</strong>
                                <%#: Eval("IDNumber") %>
                            </li>

                            <li>
                                <strong>Cover amount:</strong>
                                R<%#: Eval("DependentCoverAmount", "{0:N2}") %>
                            </li>

                            <li>
                                <strong>Life status:</strong>
                                <%#: Eval("LifeStatus") %>
                            </li>

                        </ul>

                        <!-- EDIT DEPENDENT -->
                        <asp:LinkButton
                            runat="server"
                            ID="EditDependentButton"
                            CssClass="btn-pill btn-pill-outline"
                            CommandArgument='<%# Eval("MemberDependentID") %>'
                            OnClick="EditDependent_Click"
                            CausesValidation="false">

                            Edit dependent

                        </asp:LinkButton>

                        <!-- REMOVE DEPENDENT -->
                        <asp:LinkButton
                            runat="server"
                            ID="RemoveDependentButton"
                            CssClass="dashboard-link dependent-remove"
                            CommandArgument='<%# Eval("MemberDependentID") %>'
                            OnClick="RemoveDependent_Click"
                            CausesValidation="false"
                            OnClientClick="return confirm('Are you sure you want to remove this dependent from your policy?');">

                            Remove dependent

                        </asp:LinkButton>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

            <!-- EMPTY STATE -->
            <asp:PlaceHolder
                ID="NoDependentsPanel"
                runat="server"
                Visible="false">

                <div class="dashboard-card dependent-empty-card">

                    <h4>No dependents registered</h4>

                    <p class="dashboard-card-main">
                        Add your first dependent
                    </p>

                    <p>
                        Complete the registration form
                        below to add a family member
                        to your funeral policy.
                    </p>

                </div>

            </asp:PlaceHolder>

        </div>

        <!-- ADD / EDIT DEPENDENT FORM -->
        <div class="dashboard-card dependent-form-card">

            <div class="dependent-form-heading">

                <h4>
                    <asp:Literal
                        ID="FormTitle"
                        runat="server"
                        Text="Add a Dependent" />
                </h4>

                <p>
                    Enter the dependent's personal details.
                    Fields marked with * are required.
                </p>

            </div>

            <hr />

            <!-- EDITING IDENTIFIERS -->
            <asp:HiddenField
                ID="EditingMemberDependentId"
                runat="server"
                Value="0" />

            <asp:HiddenField
                ID="EditingDependentId"
                runat="server"
                Value="0" />

            <!-- The beneficiary-block class allows
                 the shared identity JavaScript to
                 locate the dependent form. -->

            <div class="form-grid beneficiary-block dependent-form-grid">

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
                        MaxLength="100" />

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
                        MaxLength="100" />

                </div>

                <!-- RELATIONSHIP -->
                <div class="form-field">

                    <asp:Label
                        runat="server"
                        AssociatedControlID="Relationship"
                        CssClass="login-label">

                        Relationship to you *

                    </asp:Label>

                    <asp:DropDownList
                        ID="Relationship"
                        runat="server"
                        CssClass="login-input form-control">

                        <asp:ListItem
                            Text="-- Select relationship --"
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

                <!-- ID NUMBER -->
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
                        data-beneficiary-id="true" />

                    <small class="dependent-field-help">

                        Enter a valid 13-digit SA ID.
                        The birth date and ID-encoded
                        gender will populate automatically.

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
                        data-beneficiary-dob="true" />

                    <small class="dependent-field-help">
                        Must match the date encoded
                        in the ID number.
                    </small>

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

                <!-- PHONE NUMBER -->
                <div class="form-field span-2">

                    <asp:Label
                        runat="server"
                        AssociatedControlID="PhoneNumber"
                        CssClass="login-label">

                        Phone number (optional)

                    </asp:Label>

                    <asp:TextBox
                        ID="PhoneNumber"
                        runat="server"
                        CssClass="login-input form-control"
                        MaxLength="20"
                        TextMode="Phone" />

                    <small class="dependent-field-help">
                        Enter a valid South African
                        phone number if available.
                    </small>

                </div>

                <!-- ID VALIDATION FEEDBACK -->
                <div class="form-field span-2">

                    <p class="beneficiary-validation-message"
                       role="alert"
                       aria-live="polite"></p>

                </div>

            </div>

            <!-- FORM ACTIONS -->
            <div class="dependent-form-actions">

                <asp:Button
                    ID="SaveButton"
                    runat="server"
                    Text="Add Dependent"
                    CssClass="btn-pill btn-pill-solid"
                    OnClick="SaveButton_Click"
                    CausesValidation="false" />

                <asp:Button
                    ID="CancelEditButton"
                    runat="server"
                    Text="Cancel editing"
                    CssClass="btn-pill btn-pill-outline"
                    OnClick="CancelEditButton_Click"
                    CausesValidation="false"
                    Visible="false" />

            </div>

        </div>

    </section>

    <!-- SHARED SOUTH AFRICAN ID VALIDATION -->
    <script src='<%= ResolveUrl("~/Scripts/beneficiary-identity.js") %>'></script>

</asp:Content>
