<%@ Page Title="Make a Payment" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.Payment" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <main aria-labelledby="title" class="login-page">
        <h2 id="title" class="login-title">Make a payment.</h2>
        <h4 class="login-subtitle">Review your policy and pay</h4>
        <hr />

        <asp:PlaceHolder runat="server" ID="ErrorPanel" Visible="false">
            <p class="login-error-banner text-danger">
                <asp:Literal runat="server" ID="ErrorMessage" />
            </p>
        </asp:PlaceHolder>

        <!-- Only shown if the member has MORE THAN ONE active policy -->
        <asp:PlaceHolder runat="server" ID="PolicyPickerPanel" Visible="false">
            <div class="login-card register-card">
                <div class="form-grid">
                    <div class="form-field span-2">
                        <asp:Label runat="server" AssociatedControlID="PolicyDropDown" CssClass="login-label">You have more than one active policy — choose which one to pay</asp:Label>
                        <asp:DropDownList runat="server" ID="PolicyDropDown" CssClass="login-input form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="PolicyDropDown_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
        </asp:PlaceHolder>

        <!-- Policy summary + payment — populated automatically, no search needed -->
        <asp:PlaceHolder runat="server" ID="PaymentPanel" Visible="false">
            <div class="login-card register-card">
                <h5 class="form-section-title">Policy details</h5>
                <div class="form-grid">
                    <div class="form-field">
                        <span class="login-label">Policy number</span>
                        <asp:Literal runat="server" ID="PolicyNumberText" />
                    </div>
                    <div class="form-field">
                        <span class="login-label">Policy type</span>
                        <asp:Literal runat="server" ID="PolicyTypeText" />
                    </div>
                    <div class="form-field">
                        <span class="login-label">Status</span>
                        <asp:Literal runat="server" ID="PolicyStatusText" />
                    </div>
                    <div class="form-field">
                        <span class="login-label">Amount due</span>
                        <asp:Literal runat="server" ID="AmountDueText" />
                    </div>
                </div>

                <hr />
                <h5 class="form-section-title">Payment</h5>
                <div class="form-grid">
                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="PaymentMethodDropDown" CssClass="login-label">Payment method</asp:Label>
                        <asp:DropDownList runat="server" ID="PaymentMethodDropDown" CssClass="login-input form-control"
                            AutoPostBack="true" OnSelectedIndexChanged="PaymentMethodDropDown_SelectedIndexChanged">
                            <asp:ListItem Text="Select method" Value="" />
                            <asp:ListItem Text="Credit card" Value="CreditCard" />
                            <asp:ListItem Text="Debit card" Value="DebitCard" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="PaymentMethodDropDown" InitialValue=""
                            CssClass="login-validation" ErrorMessage="Select a payment method." Display="Dynamic" ValidationGroup="pay" />
                    </div>
                </div>

                <asp:PlaceHolder runat="server" ID="CardDetailsPanel" Visible="false">
                    <div class="form-grid">
                        <div class="form-field span-2">
                            <asp:Label runat="server" AssociatedControlID="CardholderName" CssClass="login-label">Cardholder name</asp:Label>
                            <asp:TextBox runat="server" ID="CardholderName" CssClass="login-input form-control" />
                        </div>
                        <div class="form-field span-2">
                            <asp:Label runat="server" AssociatedControlID="CardNumber" CssClass="login-label">Card number</asp:Label>
                            <asp:TextBox runat="server" ID="CardNumber" CssClass="login-input form-control" MaxLength="19" />
                        </div>
                        <div class="form-field">
                            <asp:Label runat="server" AssociatedControlID="CardExpiry" CssClass="login-label">Expiry (MM/YY)</asp:Label>
                            <asp:TextBox runat="server" ID="CardExpiry" CssClass="login-input form-control" MaxLength="5" placeholder="MM/YY" />
                        </div>
                        <div class="form-field">
                            <asp:Label runat="server" AssociatedControlID="CardCVV" CssClass="login-label">CVV</asp:Label>
                            <asp:TextBox runat="server" ID="CardCVV" CssClass="login-input form-control" MaxLength="4" TextMode="Password" />
                        </div>
                    </div>
                </asp:PlaceHolder>

                <div class="beneficiary-actions">
                    <asp:Button runat="server" ID="PayBtn" Text="Confirm payment" CssClass="login-btn btn btn-outline-dark"
                        OnClick="PayBtn_Click" ValidationGroup="pay" CausesValidation="true" />
                </div>
            </div>
        </asp:PlaceHolder>

      <asp:PlaceHolder runat="server" ID="ReceiptPanel" Visible="false">
    <div class="login-card register-card">
        <h5 class="form-section-title">Payment successful</h5>
        <p>Receipt number: <asp:Literal runat="server" ID="ReceiptNumberText" /></p>
        <p>Amount paid: <asp:Literal runat="server" ID="ReceiptAmountText" /></p>
        <p>Reference: <asp:Literal runat="server" ID="ReceiptReferenceText" /></p>
    </div>
</asp:PlaceHolder>
    </main>
</asp:Content>