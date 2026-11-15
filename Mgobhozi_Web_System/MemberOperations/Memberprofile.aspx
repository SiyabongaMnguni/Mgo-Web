<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="MemberProfile.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.MemberProfile" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <main aria-labelledby="title" class="login-page">
        <h2 id="title" class="login-title">My profile.</h2>
        <h4 class="login-subtitle">View and update your personal details</h4>
        <hr />

        <asp:PlaceHolder runat="server" ID="ErrorPanel" Visible="false">
            <p class="login-error-banner text-danger">
                <asp:Literal runat="server" ID="ErrorMessage" />
            </p>
        </asp:PlaceHolder>

        <asp:PlaceHolder runat="server" ID="SuccessPanel" Visible="false">
            <p class="login-success-banner">
                Your details were updated successfully.
            </p>
        </asp:PlaceHolder>

        <div class="beneficiary-actions" style="margin-bottom: 1.5rem;">
            <asp:HyperLink runat="server" ID="ViewStatusLink" CssClass="login-btn btn btn-outline-dark" NavigateUrl="~/MemberOperations/MemberStatus.aspx">View my status</asp:HyperLink>
        </div>

        <!-- READ-ONLY: identity / system-managed fields -->
        <div class="login-card register-card">
            <h5 class="form-section-title">Account details <span class="login-subtitle-inline">(not editable — contact support to change)</span></h5>
            <div class="form-grid">
                <div class="form-field">
                    <span class="login-label">Member ID</span>
                    <asp:Literal runat="server" ID="MemberIdText" />
                </div>
                <div class="form-field">
                    <span class="login-label">ID number</span>
                    <asp:Literal runat="server" ID="IdNumberText" />
                </div>
                <div class="form-field">
                    <span class="login-label">Date of birth</span>
                    <asp:Literal runat="server" ID="DateOfBirthText" />
                </div>
                <div class="form-field">
                    <span class="login-label">Gender</span>
                    <asp:Literal runat="server" ID="GenderText" />
                </div>
                <div class="form-field">
                    <span class="login-label">Date joined</span>
                    <asp:Literal runat="server" ID="DateJoinedText" />
                </div>
                <div class="form-field">
                    <span class="login-label">Membership status</span>
                    <asp:Literal runat="server" ID="MembershipStatusText" />
                </div>
                <div class="form-field">
                    <span class="login-label">Credit score</span>
                    <asp:Literal runat="server" ID="CreditScoreText" />
                </div>
                <div class="form-field">
                    <span class="login-label">Last updated</span>
                    <asp:Literal runat="server" ID="DateUpdatedText" />
                </div>
            </div>
        </div>

        <!-- EDITABLE: contact, address, employment -->
        <div class="login-card register-card">
            <h5 class="form-section-title">Contact details</h5>
            <div class="form-grid">
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="FirstNameInput" CssClass="login-label">First name</asp:Label>
                    <asp:TextBox runat="server" ID="FirstNameInput" CssClass="login-input form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="FirstNameInput"
                        CssClass="login-validation" ErrorMessage="First name is required." Display="Dynamic" ValidationGroup="profile" />
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="LastNameInput" CssClass="login-label">Last name</asp:Label>
                    <asp:TextBox runat="server" ID="LastNameInput" CssClass="login-input form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="LastNameInput"
                        CssClass="login-validation" ErrorMessage="Last name is required." Display="Dynamic" ValidationGroup="profile" />
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="PhoneInput" CssClass="login-label">Phone number</asp:Label>
                    <asp:TextBox runat="server" ID="PhoneInput" TextMode="Phone" MaxLength="12" placeholder="082 123 4567"
                        CssClass="login-input form-control phone-mask" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="PhoneInput"
                        CssClass="login-validation" ErrorMessage="Phone number is required." Display="Dynamic" ValidationGroup="profile" />
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="AltPhoneInput" CssClass="login-label">Alternative phone (optional)</asp:Label>
                    <asp:TextBox runat="server" ID="AltPhoneInput" TextMode="Phone" MaxLength="12" placeholder="082 123 4567"
                        CssClass="login-input form-control phone-mask" />
                </div>
                <div class="form-field span-2">
                    <asp:Label runat="server" AssociatedControlID="EmailInput" CssClass="login-label">Email address</asp:Label>
                    <asp:TextBox runat="server" ID="EmailInput" CssClass="login-input form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="EmailInput"
                        CssClass="login-validation" ErrorMessage="Email address is required." Display="Dynamic" ValidationGroup="profile" />
                </div>
            </div>
        </div>

        <div class="login-card register-card">
            <h5 class="form-section-title">Address</h5>
            <div class="form-grid">
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="ProvinceDropDown" CssClass="login-label">Province</asp:Label>
                    <asp:DropDownList runat="server" ID="ProvinceDropDown" CssClass="login-input form-control"
                        AutoPostBack="true" CausesValidation="false" OnSelectedIndexChanged="ProvinceDropDown_SelectedIndexChanged">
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
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ProvinceDropDown" InitialValue=""
                        CssClass="login-validation" ErrorMessage="Select a province." Display="Dynamic" ValidationGroup="profile" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="CityDropDown" CssClass="login-label">City</asp:Label>
                    <asp:DropDownList runat="server" ID="CityDropDown" CssClass="login-input form-control"
                        AutoPostBack="true" CausesValidation="false" Enabled="false" OnSelectedIndexChanged="CityDropDown_SelectedIndexChanged">
                        <asp:ListItem Text="Select a province first" Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="CityDropDown" InitialValue=""
                        CssClass="login-validation" ErrorMessage="Select a city." Display="Dynamic" ValidationGroup="profile" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="SuburbDropDown" CssClass="login-label">Suburb</asp:Label>
                    <asp:DropDownList runat="server" ID="SuburbDropDown" CssClass="login-input form-control" Enabled="false">
                        <asp:ListItem Text="Select a city first" Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="SuburbDropDown" InitialValue=""
                        CssClass="login-validation" ErrorMessage="Select a suburb." Display="Dynamic" ValidationGroup="profile" />
                </div>

                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="StreetNameInput" CssClass="login-label">Street name</asp:Label>
                    <asp:TextBox runat="server" ID="StreetNameInput" CssClass="login-input form-control" />
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="StreetNumberInput" CssClass="login-label">Street number</asp:Label>
                    <asp:TextBox runat="server" ID="StreetNumberInput" TextMode="Number" min="1" step="1"
                        CssClass="login-input form-control positive-int" />
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="HouseNumberInput" CssClass="login-label">House number</asp:Label>
                    <asp:TextBox runat="server" ID="HouseNumberInput" TextMode="Number" min="1" step="1"
                        CssClass="login-input form-control positive-int" />
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="PostalCodeInput" CssClass="login-label">Postal code</asp:Label>
                    <asp:TextBox runat="server" ID="PostalCodeInput" MaxLength="4" CssClass="login-input form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="PostalCodeInput"
                        CssClass="login-validation" ErrorMessage="Postal code is required." Display="Dynamic" ValidationGroup="profile" />
                </div>
            </div>
        </div>

        <div class="login-card register-card">
            <h5 class="form-section-title">Employment &amp; marital status</h5>
            <div class="form-grid">
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="MaritalStatusDropDown" CssClass="login-label">Marital status</asp:Label>
                    <asp:DropDownList runat="server" ID="MaritalStatusDropDown" CssClass="login-input form-control">
                        <asp:ListItem Text="Select" Value="" />
                        <asp:ListItem Text="Single" Value="Single" />
                        <asp:ListItem Text="Married" Value="Married" />
                        <asp:ListItem Text="Divorced" Value="Divorced" />
                        <asp:ListItem Text="Widowed" Value="Widowed" />
                    </asp:DropDownList>
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="OccupationDropDown" CssClass="login-label">Occupation</asp:Label>
                    <asp:DropDownList runat="server" ID="OccupationDropDown" CssClass="login-input form-control">
                        <asp:ListItem Text="Select occupation" Value="" />
                        <asp:ListItem Text="Employed" Value="Employed" />
                        <asp:ListItem Text="Self Employed" Value="Self Employed" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="OccupationDropDown" InitialValue=""
                        CssClass="login-validation" ErrorMessage="Select an occupation." Display="Dynamic" ValidationGroup="profile" />
                </div>
                <div class="form-field">
                    <asp:Label runat="server" AssociatedControlID="IncomeInput" CssClass="login-label">Monthly income (R)</asp:Label>
                    <asp:TextBox runat="server" ID="IncomeInput" TextMode="Number" min="500" CssClass="login-input form-control" />
                </div>
            </div>
        </div>

        <div class="beneficiary-actions">
            <asp:Button runat="server" ID="SaveBtn" Text="Save changes" CssClass="login-btn btn btn-outline-dark"
                OnClick="SaveBtn_Click" ValidationGroup="profile" CausesValidation="true" />
        </div>
    </main>

    <script>
        (function () {
            // Phone mask: digits only, formatted as 082 123 4567
            function formatPhone(value) {
                var d = value.replace(/\D/g, '').slice(0, 10);
                if (d.length > 6) return d.slice(0, 3) + ' ' + d.slice(3, 6) + ' ' + d.slice(6);
                if (d.length > 3) return d.slice(0, 3) + ' ' + d.slice(3);
                return d;
            }

            document.querySelectorAll('.phone-mask').forEach(function (el) {
                el.setAttribute('inputmode', 'numeric');
                el.value = formatPhone(el.value); // formats the saved number on load
                el.addEventListener('input', function () {
                    el.value = formatPhone(el.value);
                });
            });

            // Positive whole numbers only: no minus, plus, decimal or exponent
            document.querySelectorAll('.positive-int').forEach(function (el) {
                el.addEventListener('keydown', function (e) {
                    if (['-', '+', '.', ',', 'e', 'E'].indexOf(e.key) !== -1) e.preventDefault();
                });
                el.addEventListener('input', function () {
                    var cleaned = el.value.replace(/\D/g, '').replace(/^0+/, '');
                    if (el.value !== cleaned) el.value = cleaned;
                });
            });
        })();
    </script>
</asp:Content>
