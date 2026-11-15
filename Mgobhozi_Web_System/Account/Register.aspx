<%@ Page Title="Register"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="Mgobhozi_Web_System.Account.Register" %>

<asp:Content
    ID="BodyContent"
    runat="server"
    ContentPlaceHolderID="MainContent">

    <main class="login-page">

        <h2 class="login-title">Register.</h2>

        <div class="login-card register-card">

            <h4 class="login-subtitle">
                Create your member account
            </h4>

            <p class="registration-intro">
                Complete your personal, contact and address
                information to register with Mgobhozi
                Funeral Services.
            </p>

            <p class="registration-help">
                Registered at one of our branches?
                <asp:HyperLink runat="server"
                    NavigateUrl="~/Account/Activate.aspx"
                    Text="Activate your online access" />
                instead of creating a new account.
            </p>

            <hr />

            <asp:PlaceHolder
                ID="ErrorPanel"
                runat="server"
                Visible="false">

                <div class="login-error-banner text-danger"
                     role="alert">

                    <asp:Literal
                        ID="ErrorMessage"
                        runat="server" />

                    <br />
                    <asp:HyperLink
                        ID="ActivateHint"
                        runat="server"
                        NavigateUrl="~/Account/Activate.aspx"
                        Visible="false"
                        Text="Registered at a branch? Activate your online access here." />

                </div>
            </asp:PlaceHolder>

            <!-- ACCOUNT DETAILS -->
            <h5 class="form-section-title">
                Account details
            </h5>

            <div class="form-grid">

                <div class="form-field span-2">
                    <asp:Label runat="server"
                        AssociatedControlID="Username"
                        CssClass="login-label">
                        Username *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="Username"
                        CssClass="login-input form-control"
                        MaxLength="20"
                        autocomplete="username"
                        placeholder="Choose a username" />

                    <small class="registration-help">
                        3–20 characters. Letters, numbers
                        and underscores only.
                    </small>
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="Password"
                        CssClass="login-label">
                        Password *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="Password"
                        TextMode="Password"
                        CssClass="login-input form-control"
                        MaxLength="18"
                        autocomplete="new-password" />

                    <small class="registration-help">
                        8–18 characters with uppercase,
                        lowercase, number and special character.
                    </small>
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="ConfirmPassword"
                        CssClass="login-label">
                        Confirm password *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="ConfirmPassword"
                        TextMode="Password"
                        CssClass="login-input form-control"
                        MaxLength="18"
                        autocomplete="new-password" />
                </div>

            </div>

            <!-- PERSONAL DETAILS -->
            <h5 class="form-section-title">
                Personal details
            </h5>

            <div class="form-grid beneficiary-block registration-identity-block">

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="FirstName"
                        CssClass="login-label">
                        First name *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="FirstName"
                        CssClass="login-input form-control"
                        MaxLength="50"
                        autocomplete="given-name" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="LastName"
                        CssClass="login-label">
                        Last name *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="LastName"
                        CssClass="login-input form-control"
                        MaxLength="50"
                        autocomplete="family-name" />
                </div>

                <div class="form-field span-2">
                    <asp:Label runat="server"
                        AssociatedControlID="IDNumber"
                        CssClass="login-label">
                        South African ID number *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="IDNumber"
                        CssClass="login-input form-control"
                        MaxLength="13"
                        inputmode="numeric"
                        autocomplete="off"
                        data-beneficiary-id="true"
                        data-digits-only="13"
                        placeholder="13-digit ID number" />

                    <small class="registration-help">
                        Your date of birth and ID-encoded
                        gender will be filled automatically.
                    </small>
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="DateOfBirth"
                        CssClass="login-label">
                        Date of birth *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="DateOfBirth"
                        TextMode="Date"
                        CssClass="login-input form-control"
                        data-beneficiary-dob="true" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="Gender"
                        CssClass="login-label">
                        Gender *
                    </asp:Label>

                    <asp:DropDownList runat="server"
                        ID="Gender"
                        CssClass="login-input form-control"
                        data-beneficiary-gender="true">

                        <asp:ListItem Text="Select gender" Value="" />
                        <asp:ListItem Text="Female" Value="Female" />
                        <asp:ListItem Text="Male" Value="Male" />
                        <asp:ListItem Text="Other" Value="Other" />
                        <asp:ListItem Text="Prefer not to say"
                            Value="Prefer not to say" />

                    </asp:DropDownList>
                </div>

                <div class="form-field span-2">
                    <p class="beneficiary-validation-message"
                       role="alert"
                       aria-live="polite"></p>
                </div>

                <div class="form-field span-2">
                    <asp:Label runat="server"
                        AssociatedControlID="Email"
                        CssClass="login-label">
                        Email address *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="Email"
                        TextMode="Email"
                        CssClass="login-input form-control"
                        MaxLength="254"
                        autocomplete="email"
                        placeholder="example@email.com" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="MaritalStatus"
                        CssClass="login-label">
                        Marital status *
                    </asp:Label>

                    <asp:DropDownList runat="server"
                        ID="MaritalStatus"
                        CssClass="login-input form-control">

                        <asp:ListItem Text="Select status" Value="" />
                        <asp:ListItem Text="Single" Value="Single" />
                        <asp:ListItem Text="Married" Value="Married" />
                        <asp:ListItem Text="Divorced" Value="Divorced" />
                        <asp:ListItem Text="Widowed" Value="Widowed" />

                    </asp:DropDownList>
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="Occupation"
                        CssClass="login-label">
                        Employment status *
                    </asp:Label>

                    <asp:DropDownList runat="server"
                        ID="Occupation"
                        CssClass="login-input form-control">

                        <asp:ListItem Text="Select status" Value="" />
                        <asp:ListItem Text="Employed" Value="Employed" />
                        <asp:ListItem Text="Self Employed" Value="Self Employed" />

                    </asp:DropDownList>
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="CreditScore"
                        CssClass="login-label">
                        Credit score *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="CreditScore"
                        CssClass="login-input form-control"
                        inputmode="numeric"
                        MaxLength="4"
                        data-digits-only="4"
                        placeholder="Enter your credit score" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="AmountEarned"
                        CssClass="login-label">
                        Monthly income (R) *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="AmountEarned"
                        CssClass="login-input form-control"
                        inputmode="decimal"
                        data-money-input="true"
                        placeholder="e.g. 7500.00" />
                </div>

            </div>

            <!-- CONTACT DETAILS -->
            <h5 class="form-section-title">
                Contact details
            </h5>

            <div class="form-grid">

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="PhoneNumber"
                        CssClass="login-label">
                        Phone number *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="PhoneNumber"
                        TextMode="Phone"
                        CssClass="login-input form-control"
                        MaxLength="10"
                        inputmode="tel"
                        data-digits-only="10"
                        autocomplete="tel"
                        placeholder="0XXXXXXXXX" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="AlternativePhoneNumber"
                        CssClass="login-label">
                        Alternative phone (optional)
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="AlternativePhoneNumber"
                        TextMode="Phone"
                        CssClass="login-input form-control"
                        MaxLength="10"
                        inputmode="tel"
                        data-digits-only="10"
                        placeholder="0XXXXXXXXX" />
                </div>

            </div>

            <!-- ADDRESS -->
            <h5 class="form-section-title">
                Residential address
            </h5>

            <div class="form-grid">

                <asp:UpdatePanel runat="server"
                    ID="AddressPanel"
                    UpdateMode="Conditional"
                    ChildrenAsTriggers="true">

                    <ContentTemplate>

                        <div class="registration-location-grid">

                            <div class="form-field">
                                <asp:Label runat="server"
                                    AssociatedControlID="ProvinceDropDown"
                                    CssClass="login-label">
                                    Province *
                                </asp:Label>

                                <asp:DropDownList runat="server"
                                    ID="ProvinceDropDown"
                                    CssClass="login-input form-control"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ProvinceDropDown_SelectedIndexChanged">

                                    <asp:ListItem Text="Select province" Value="" />
                                    <asp:ListItem Text="Eastern Cape" Value="Eastern Cape" />
                                    <asp:ListItem Text="Free State" Value="Free State" />
                                    <asp:ListItem Text="Gauteng" Value="Gauteng" />
                                    <asp:ListItem Text="KwaZulu-Natal" Value="KwaZulu-Natal" />
                                    <asp:ListItem Text="Limpopo" Value="Limpopo" />
                                    <asp:ListItem Text="Mpumalanga" Value="Mpumalanga" />
                                    <asp:ListItem Text="North West" Value="North West" />
                                    <asp:ListItem Text="Northern Cape" Value="Northern Cape" />
                                    <asp:ListItem Text="Western Cape" Value="Western Cape" />

                                </asp:DropDownList>
                            </div>

                            <div class="form-field">
                                <asp:Label runat="server"
                                    AssociatedControlID="CityDropDown"
                                    CssClass="login-label">
                                    City *
                                </asp:Label>

                                <asp:DropDownList runat="server"
                                    ID="CityDropDown"
                                    CssClass="login-input form-control"
                                    AutoPostBack="true"
                                    Enabled="false"
                                    OnSelectedIndexChanged="CityDropDown_SelectedIndexChanged">

                                    <asp:ListItem Text="Select a province first" Value="" />

                                </asp:DropDownList>
                            </div>

                            <div class="form-field">
                                <asp:Label runat="server"
                                    AssociatedControlID="SuburbDropDown"
                                    CssClass="login-label">
                                    Suburb *
                                </asp:Label>

                                <asp:DropDownList runat="server"
                                    ID="SuburbDropDown"
                                    CssClass="login-input form-control"
                                    Enabled="false">

                                    <asp:ListItem Text="Select a city first" Value="" />

                                </asp:DropDownList>
                            </div>

                        </div>

                    </ContentTemplate>

                </asp:UpdatePanel>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="PostalCode"
                        CssClass="login-label">
                        Postal code *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="PostalCode"
                        CssClass="login-input form-control"
                        MaxLength="4"
                        inputmode="numeric"
                        data-digits-only="4"
                        placeholder="4 digits" />
                </div>

                <div class="form-field span-2">
                    <asp:Label runat="server"
                        AssociatedControlID="StreetName"
                        CssClass="login-label">
                        Street name *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="StreetName"
                        CssClass="login-input form-control"
                        MaxLength="100"
                        autocomplete="address-line1" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="StreetNumber"
                        CssClass="login-label">
                        Street number *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="StreetNumber"
                        CssClass="login-input form-control"
                        inputmode="numeric"
                        data-digits-only="9"
                        MaxLength="9" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server"
                        AssociatedControlID="HouseNumber"
                        CssClass="login-label">
                        House number *
                    </asp:Label>

                    <asp:TextBox runat="server"
                        ID="HouseNumber"
                        CssClass="login-input form-control"
                        inputmode="numeric"
                        data-digits-only="9"
                        MaxLength="9" />
                </div>
            </div>

            <div class="registration-actions">
                <asp:Button
                    ID="CreateUserButton"
                    runat="server"
                    Text="Register"
                    CssClass="login-btn btn btn-outline-dark"
                    CausesValidation="false"
                    OnClick="CreateUser_Click" />
            </div>

        </div>

    </main>

    <!-- EXISTING SHARED ID / DOB / GENDER VALIDATION -->
    <script src='<%= ResolveUrl("~/Scripts/beneficiary-identity.js") %>'></script>

</asp:Content>