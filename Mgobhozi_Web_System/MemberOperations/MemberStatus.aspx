<%@ Page Title="My Status" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="MemberStatus.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.MemberStatus" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <main aria-labelledby="title" class="dashboard-section">
        <div class="dashboard-header">
            <h2 id="title">My status</h2>
            <p>A live view of your policy, payments, and risk standing.</p>
        </div>

        <asp:PlaceHolder runat="server" ID="ErrorPanel" Visible="false">
            <p class="login-error-banner text-danger">
                <asp:Literal runat="server" ID="ErrorMessage" />
            </p>
        </asp:PlaceHolder>

        <asp:PlaceHolder runat="server" ID="ContentPanel" Visible="false">

            <!-- Status pill + warning banner -->
            <div class="status-pill-row">
                <asp:Literal runat="server" ID="StatusPillText" />
            </div>
            <div id="warningBanner" runat="server" class="warning-banner">
                <asp:Literal runat="server" ID="WarningBannerText" />
            </div>

            <!-- Member + policy summary cards -->
            <div class="dashboard-grid">
                <div class="dashboard-card">
                    <h4>Member details</h4>
                    <ul class="dashboard-card-meta">
                        <li><strong>Name:</strong> <asp:Literal runat="server" ID="FullNameText" /></li>
                        <li><strong>Member ID:</strong> <asp:Literal runat="server" ID="MemberIdText" /></li>
                        <li><strong>ID number:</strong> <asp:Literal runat="server" ID="IdNumberText" /></li>
                        <li><strong>Phone:</strong> <asp:Literal runat="server" ID="PhoneText" /></li>
                        <li><strong>Address:</strong> <asp:Literal runat="server" ID="AddressText" /></li>
                    </ul>
                </div>

                <div class="dashboard-card">
                    <h4>Policy details</h4>
                    <ul class="dashboard-card-meta">
                        <li><strong>Policy number:</strong> <asp:Literal runat="server" ID="PolicyNumberText" /></li>
                        <li><strong>Policy type:</strong> <asp:Literal runat="server" ID="PolicyTypeText" /></li>
                        <li><strong>Category:</strong> <asp:Literal runat="server" ID="CategoryText" /></li>
                        <li><strong>Status:</strong> <asp:Literal runat="server" ID="PolicyStatusText" /></li>
                        <li><strong>Start date:</strong> <asp:Literal runat="server" ID="StartDateText" /></li>
                        <li><strong>Expiry date:</strong> <asp:Literal runat="server" ID="ExpiryDateText" /></li>
                    </ul>
                </div>

                <div class="dashboard-card">
                    <h4>Payment metrics</h4>
                    <ul class="dashboard-card-meta">
                        <li><strong>Total paid:</strong> <asp:Literal runat="server" ID="TotalPaidText" /></li>
                        <li><strong>Monthly premium:</strong> <asp:Literal runat="server" ID="PremiumText" /></li>
                        <li><strong>Outstanding balance:</strong> <asp:Literal runat="server" ID="BalanceText" /></li>
                    </ul>
                </div>

                <div class="dashboard-card">
                    <h4>Risk standing</h4>
                    <div class="risk-meter-track">
                        <div id="riskMeterFill" runat="server" class="risk-meter-fill"></div>
                    </div>
                    <p class="dashboard-card-main"><asp:Literal runat="server" ID="RiskValueText" /></p>
                    <p><asp:Literal runat="server" ID="MissedCountText" /></p>
                </div>
            </div>

            <!-- Quick actions -->
            <div class="quick-actions-row">
                <asp:HyperLink runat="server" ID="MakePaymentLink" CssClass="login-btn btn btn-outline-dark" NavigateUrl="~/MemberOperations/Payment.aspx">Make a payment</asp:HyperLink>
                <asp:HyperLink runat="server" ID="ViewHistoryLink" CssClass="login-btn btn btn-outline-dark" NavigateUrl="~/MemberOperations/PaymentHistory.aspx">View payment history</asp:HyperLink>
                <asp:HyperLink runat="server" ID="SubmitClaimLink" CssClass="login-btn btn btn-outline-dark" NavigateUrl="~/MemberOperations/ClaimSubmission.aspx">Submit a claim</asp:HyperLink>
            </div>

            <!-- Payment history table -->
            <div class="login-card register-card">
                <h5 class="form-section-title">Payment history</h5>
                <div class="payment-history-table-wrap">
                    <asp:GridView ID="gvPayments" runat="server" CssClass="payment-history-table"
                        AutoGenerateColumns="false" GridLines="None"
                        EmptyDataText="No payment records found.">
                        <Columns>
                            <asp:BoundField DataField="PaymentPeriod" HeaderText="Period" DataFormatString="{0:MMM yyyy}" HtmlEncode="false" />
                            <asp:BoundField DataField="AmountPaid" HeaderText="Amount" DataFormatString="{0:C}" HtmlEncode="false" />
                            <asp:BoundField DataField="PaymentStatus" HeaderText="Status" />
                        </Columns>
                        <HeaderStyle CssClass="ph-header" />
                        <RowStyle CssClass="ph-row" />
                        <AlternatingRowStyle CssClass="ph-row-alt" />
                        <EmptyDataRowStyle CssClass="ph-empty" />
                    </asp:GridView>
                </div>
            </div>

            <!-- Dependents -->
            <div class="login-card register-card">
                <h5 class="form-section-title">Dependents <asp:Literal runat="server" ID="DepCountText" /></h5>
                <asp:GridView ID="gvDependents" runat="server" CssClass="payment-history-table"
                    AutoGenerateColumns="false" GridLines="None"
                    EmptyDataText="No dependents registered.">
                    <Columns>
                        <asp:BoundField DataField="FullName" HeaderText="Name" />
                        <asp:BoundField DataField="RelationshipToMember" HeaderText="Relationship" />
                    </Columns>
                    <HeaderStyle CssClass="ph-header" />
                    <RowStyle CssClass="ph-row" />
                    <AlternatingRowStyle CssClass="ph-row-alt" />
                    <EmptyDataRowStyle CssClass="ph-empty" />
                </asp:GridView>
            </div>

            <!-- Beneficiaries -->
            <div class="login-card register-card">
                <h5 class="form-section-title">Beneficiaries</h5>
                <asp:GridView ID="gvBeneficiaries" runat="server" CssClass="payment-history-table"
                    AutoGenerateColumns="false" GridLines="None"
                    EmptyDataText="No beneficiaries registered.">
                    <Columns>
                        <asp:BoundField DataField="FullName" HeaderText="Name" />
                        <asp:BoundField DataField="RelationshipToMember" HeaderText="Relationship" />
                    </Columns>
                    <HeaderStyle CssClass="ph-header" />
                    <RowStyle CssClass="ph-row" />
                    <AlternatingRowStyle CssClass="ph-row-alt" />
                    <EmptyDataRowStyle CssClass="ph-empty" />
                </asp:GridView>
            </div>

        </asp:PlaceHolder>
    </main>
</asp:Content>

