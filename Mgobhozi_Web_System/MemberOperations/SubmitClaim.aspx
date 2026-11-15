<%@ Page Title="Submit a Claim" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="SubmitClaim.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.SubmitClaim" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <section class="dashboard-section">
        <div class="dashboard-header">
            <span class="eyebrow">Claims</span>
            <h2>Submit a Claim</h2>
            <p>This form is for claiming on behalf of a registered dependent who has passed away.</p>
        </div>

        <asp:PlaceHolder runat="server" ID="ErrorPanel" Visible="false">
            <p class="login-error-banner text-danger"><asp:Literal runat="server" ID="ErrorMessage" /></p>
        </asp:PlaceHolder>

        <div class="dashboard-card" style="max-width:640px;">

            <asp:MultiView runat="server" ID="ClaimWizard" ActiveViewIndex="0">

                <!-- STEP 1: Eligibility -->
                <asp:View runat="server" ID="StepEligibility">
                    <h4>Step 1 of 4 — Policy Eligibility</h4>
                    <ul class="dashboard-card-meta">
                        <li><asp:Literal runat="server" ID="ChkPolicyStatus" /></li>
                        <li><asp:Literal runat="server" ID="ChkWaitingPeriod" /></li>
                        <li><asp:Literal runat="server" ID="ChkOpenClaim" /></li>
                        <li><asp:Literal runat="server" ID="ChkPayments" /></li>
                    </ul>
                    <asp:Button runat="server" ID="BtnStep1Next" Text="Continue" CssClass="btn-pill btn-pill-solid" OnClick="BtnStep1Next_Click" />
                </asp:View>

                <!-- STEP 2: Select dependent -->
                <asp:View runat="server" ID="StepDependent">
                    <h4>Step 2 of 4 — Select Dependent</h4>
                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="DependentList" CssClass="login-label">Which dependent has passed away?</asp:Label>
                        <asp:DropDownList runat="server" ID="DependentList" CssClass="login-input form-control" />
                    </div>
                    <asp:Button runat="server" ID="BtnStep2Next" Text="Continue" CssClass="btn-pill btn-pill-solid" OnClick="BtnStep2Next_Click" />
                </asp:View>

                <!-- STEP 3: Death details -->
                <asp:View runat="server" ID="StepDetails">
                    <h4>Step 3 of 4 — Death Details</h4>

                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="DateOfDeath" CssClass="login-label">Date of death</asp:Label>
                        <asp:TextBox runat="server" ID="DateOfDeath" TextMode="Date" CssClass="login-input form-control" />
                    </div>

                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="CauseOfDeath" CssClass="login-label">Cause of death</asp:Label>
                        <asp:DropDownList runat="server" ID="CauseOfDeath" CssClass="login-input form-control">
                            <asp:ListItem Text="-- Select cause --" Value="" />
                            <asp:ListItem Text="Natural death" Value="Natural death" />
                            <asp:ListItem Text="Accidental death" Value="Accidental death" />
                            <asp:ListItem Text="Illness" Value="Illness" />
                            <asp:ListItem Text="Other" Value="Other" />
                        </asp:DropDownList>
                    </div>

                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="DeathCertNumber" CssClass="login-label">Death certificate number</asp:Label>
                        <asp:TextBox runat="server" ID="DeathCertNumber" CssClass="login-input form-control" placeholder="BI-5/YYYY/NNNNNNNNN" />
                        <span style="font-size:0.8rem;color:#4A5568;">Format: BI-5/2024/000123456</span>
                    </div>

                    <div class="form-field">
                        <asp:Label runat="server" AssociatedControlID="PayMethod" CssClass="login-label">Preferred payout method</asp:Label>
                        <asp:DropDownList runat="server" ID="PayMethod" CssClass="login-input form-control">
                            <asp:ListItem Text="-- Select method --" Value="" />
                            <asp:ListItem Text="EFT" Value="EFT" />
                            <asp:ListItem Text="Cash" Value="Cash" />
                            <asp:ListItem Text="Cheque" Value="Cheque" />
                        </asp:DropDownList>
                    </div>

                    <asp:Button runat="server" ID="BtnStep3Next" Text="Review Claim" CssClass="btn-pill btn-pill-solid" OnClick="BtnStep3Next_Click" />
                </asp:View>

                <!-- STEP 4: Review & submit -->
                <asp:View runat="server" ID="StepReview">
                    <h4>Step 4 of 4 — Review &amp; Submit</h4>
                    <ul class="dashboard-card-meta">
                        <li><strong>Dependent:</strong> <asp:Literal runat="server" ID="ReviewDependent" /></li>
                        <li><strong>Date of death:</strong> <asp:Literal runat="server" ID="ReviewDate" /></li>
                        <li><strong>Cause:</strong> <asp:Literal runat="server" ID="ReviewCause" /></li>
                        <li><strong>Death cert. no.:</strong> <asp:Literal runat="server" ID="ReviewCert" /></li>
                        <li><strong>Payout method:</strong> <asp:Literal runat="server" ID="ReviewMethod" /></li>
                        <li><strong>Estimated claim amount:</strong> R<asp:Literal runat="server" ID="ReviewAmount" /></li>
                    </ul>
                    <p style="font-size:0.85rem;color:#4A5568;">This claim will be submitted with status <strong>Pending</strong> and reviewed by our staff. You'll receive an email confirmation shortly.</p>
                    <asp:Button runat="server" ID="BtnSubmitClaim" Text="Submit Claim" CssClass="btn-pill btn-pill-solid" OnClick="BtnSubmitClaim_Click" />
                </asp:View>

                <!-- STEP 5: Done -->
                <asp:View runat="server" ID="StepDone">
                    <h4>Claim Submitted</h4>
                    <p>Your claim (<strong>CLM-<asp:Literal runat="server" ID="NewClaimIdLiteral" /></strong>) has been submitted and is now under review.</p>
                    <a href="MemberDashboard.aspx" class="btn-pill btn-pill-outline">Back to Dashboard</a>
                </asp:View>

            </asp:MultiView>
        </div>
    </section>
</asp:Content>
