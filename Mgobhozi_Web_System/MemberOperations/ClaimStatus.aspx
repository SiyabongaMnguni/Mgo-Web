
<%@ Page Title="My Claim Status"
    Language="C#"
    MasterPageFile="~/MemberMaster.Master"
    AutoEventWireup="true"
    CodeBehind="ClaimStatus.aspx.cs"
    Inherits="Mgobhozi_Web_System.MemberOperations.ClaimStatus" %>

<asp:Content
    ID="BodyContent"
    runat="server"
    ContentPlaceHolderID="MainContent">

    <section class="dashboard-section claim-status-page">

        <!-- PAGE HEADING -->
        <div class="dashboard-header claim-page-header">

            <span class="eyebrow">Claims management</span>

            <h2>My Claim Status</h2>

            <p>
                View the progress of your funeral claims,
                financial information, decisions and
                payout details.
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

        <!-- CLAIM SEARCH -->
        <div class="claim-search-panel">

            <div class="claim-search-heading">
                <h3>Find your claim</h3>
                <p>
                    Search by Claim ID or view all
                    the claims linked to your policies.
                </p>
            </div>

            <div class="claim-search-fields">

                <div class="form-field claim-search-input-wrap">

                    <asp:Label
                        runat="server"
                        AssociatedControlID="ClaimSearch"
                        CssClass="login-label">
                        Claim ID
                    </asp:Label>

                    <asp:TextBox
                        ID="ClaimSearch"
                        runat="server"
                        CssClass="login-input form-control"
                        placeholder="Enter claim number"
                        MaxLength="10" />

                </div>

                <asp:Button
                    ID="SearchButton"
                    runat="server"
                    Text="Search claim"
                    CssClass="btn-pill btn-pill-solid"
                    OnClick="SearchButton_Click"
                    CausesValidation="false" />

                <asp:Button
                    ID="ClearSearchButton"
                    runat="server"
                    Text="View all"
                    CssClass="btn-pill btn-pill-outline"
                    OnClick="ClearSearchButton_Click"
                    CausesValidation="false" />

            </div>

        </div>

        <!-- CLAIM SUMMARY -->
        <div class="claim-summary-grid">

            <div class="claim-summary-card">

                <span class="claim-summary-label">
                    Total claims
                </span>

                <span class="claim-summary-number">
                <asp:Literal ID="TotalClaimsText"
                    runat="server" Text="0" />
            </span>

                <small>Claims linked to your membership</small>

            </div>

            <div class="claim-summary-card">

                <span class="claim-summary-label">
                    Claims under review
                </span>

                <asp:Literal
                    ID="PendingClaimsText"
                    runat="server"
                    Text="0" />

                <small>Pending or being processed</small>

            </div>

            <div class="claim-summary-card">

                <span class="claim-summary-label">
                    Approved or paid
                </span>
                <span class="claim-summary-number">
                <asp:Literal
                    ID="ApprovedClaimsText"
                    runat="server"
                    Text="0" />
                    </span>
                <small>Claims with positive decisions</small>

            </div>

        </div>

        <!-- SECTION HEADER -->
        <div class="claim-list-header">

            <div>
                <h3>My submitted claims</h3>
                <p>
                    Each record includes the latest status
                    currently stored in the system.
                </p>
            </div>

            <asp:Literal
                ID="ClaimCountText"
                runat="server" />

        </div>

        <!-- EMPTY STATE -->
        <asp:PlaceHolder
            ID="NoClaimsPanel"
            runat="server"
            Visible="false">

            <div class="claim-empty-state">

                <h3>No claims found</h3>

                <p>
                    There are no matching claims
                    available for your membership.
                    If you searched for a specific
                    claim, try viewing all claims.
                </p>

            </div>

        </asp:PlaceHolder>

        <!-- CLAIM RECORDS -->
        <asp:Repeater
            ID="ClaimsRepeater"
            runat="server">

            <ItemTemplate>

                <article class="claim-detail-card">

                    <!-- CLAIM HEADER -->
                    <div class="claim-detail-header">

                        <div class="claim-heading-left">

                            <span class="claim-heading-caption">
                                FUNERAL CLAIM
                            </span>

                            <h3>
                                Claim #<%#: Eval("ClaimID") %>
                            </h3>

                            <p>
                                Policy number:
                                <strong>
                                    <%#: Eval("PolicyNumber") %>
                                </strong>
                            </p>

                        </div>

                        <span class='<%# GetStatusCss(Eval("ClaimStatus")) %>'>
                            <%#: DisplayValue(Eval("ClaimStatus")) %>
                        </span>

                    </div>

                    <!-- CLAIM STATUS EXPLANATION -->
                    <div class="claim-progress-panel">

                        <h4>Current claim status</h4>

                        <p class="claim-current-status">
                            <%#: DisplayValue(Eval("ClaimStatus")) %>
                        </p>

                        <p class="claim-status-description">
                            <%#: GetStatusDescription(Eval("ClaimStatus")) %>
                        </p>

                        <div class="claim-status-date">
                            <strong>Submitted on:</strong>
                            <%#: FormatDate(Eval("DateOfClaim")) %>
                        </div>

                    </div>

                    <!-- FINANCIAL SUMMARY -->
                    <div class="claim-financial-grid">

                        <div class="claim-amount-card">

                            <span>Amount claimed</span>

                            <strong>
                                <%#: FormatMoney(Eval("AmountClaimed")) %>
                            </strong>

                        </div>

                        <div class="claim-amount-card">

                            <span>Base amount</span>

                            <strong>
                                <%#: FormatMoney(Eval("BaseAmount")) %>
                            </strong>

                        </div>

                    </div>

                    <!-- CLAIM IDENTIFICATION -->
                    <div class="claim-detail-section">

                        <h4>Claim information</h4>

                        <div class="claim-info-grid">

                            <div class="claim-info-item">
                                <span>Claim ID</span>
                                <strong>
                                    <%#: Eval("ClaimID") %>
                                </strong>
                            </div>

                            <div class="claim-info-item">
                                <span>Policy number</span>
                                <strong>
                                    <%#: Eval("PolicyNumber") %>
                                </strong>
                            </div>

                            <div class="claim-info-item">
                                <span>Date of claim</span>
                                <strong>
                                    <%#: FormatDate(Eval("DateOfClaim")) %>
                                </strong>
                            </div>

                            <div class="claim-info-item">
                                <span>Claim status</span>
                                <strong>
                                    <%#: DisplayValue(Eval("ClaimStatus")) %>
                                </strong>
                            </div>

                            <div class="claim-info-item">
                                <span>Staff member ID</span>
                                <strong>
                                    <%#: DisplayValue(Eval("StaffID")) %>
                                </strong>
                            </div>

                            <div class="claim-info-item">
                                <span>Death certificate number</span>
                                <strong>
                                    <%#: DisplayValue(Eval("DeathCertificateNumber")) %>
                                </strong>
                            </div>

                        </div>
                    </div>
                    <div class="claim-detail-section">

                        <h4>Deceased and beneficiary details</h4>

                        <div class="claim-info-grid">

                            <div class="claim-info-item">

                                <span>Date of death</span>

                                <strong>
                                    <%#: FormatDate(Eval("DateOfDearth")) %>
                                </strong>

                            </div>

                            <div class="claim-info-item">

                                <span>Beneficiary ID</span>

                                <strong>
                                    <%#: DisplayValue(Eval("BeneficiaryID")) %>
                                </strong>

                            </div>

                            <div class="claim-info-item claim-full-width">

                                <span>Cause of death</span>

                                <strong class="claim-long-text">
                                    <%#: DisplayValue(Eval("CauseOfDeath")) %>
                                </strong>

                            </div>

                        </div>

                    </div>

                    <!-- REJECTION INFORMATION -->
                    <div class="claim-detail-section">

                        <h4>Claim decision information</h4>

                        <div class="claim-info-grid">

                            <div class="claim-info-item">

                                <span>Rejection date</span>

                                <strong>
                                    <%#: FormatDate(Eval("RejectionDate")) %>
                                </strong>

                            </div>

                            <div class="claim-info-item claim-full-width">

                                <span>Rejection reason</span>

                                <strong class="claim-long-text">
                                    <%#: DisplayValue(Eval("RejectionReason")) %>
                                </strong>

                            </div>

                        </div>

                        <p class="claim-information-note">
                            A rejection reason and rejection
                            date will be shown if those details
                            are recorded against the claim.
                        </p>

                    </div>

                    <!-- PAYOUT INFORMATION -->
                    <div class="claim-detail-section">

                        <h4>Payout information</h4>

                        <div class="claim-info-grid">

                            <div class="claim-info-item">

                                <span>Payout date</span>

                                <strong>
                                    <%#: FormatDate(Eval("PayoutDate")) %>
                                </strong>

                            </div>

                            <div class="claim-info-item">

                                <span>Payout method</span>

                                <strong>
                                    <%#: DisplayValue(Eval("PayoutMethod")) %>
                                </strong>

                            </div>

                        </div>

                    </div>

                    <!-- CLAIM FOOTER -->
                    <div class="claim-detail-footer">

                        <p>
                            Claim information is displayed
                            from your registered policy records.
                        </p>

                        <span>
                            Reference:
                            CLM-<%#: Eval("ClaimID") %>
                        </span>

                    </div>

                </article>

            </ItemTemplate>

        </asp:Repeater>

        <!-- GENERAL INFORMATION -->
        <div class="claim-help-panel">

            <h4>Need assistance with a claim?</h4>

            <p>
                If your claim is under review, rejected,
                or awaiting payment, contact the funeral
                services office and quote your Claim ID
                and Policy Number.
            </p>

        </div>

    </section>

</asp:Content>

