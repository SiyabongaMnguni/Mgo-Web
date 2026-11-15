<%@ Page Title="My Member Card" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="MemberCard.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.MemberCard" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <section class="dashboard-section">
        <div class="dashboard-header">
            <span class="eyebrow">Member card</span>
            <h2>My Member Card</h2>
            <p>Show this card at any Mgobhozi branch. Our staff scan the code to find your policy.</p>
        </div>

        <asp:PlaceHolder runat="server" ID="ErrorPanel" Visible="false">
            <p class="login-error-banner text-danger"><asp:Literal runat="server" ID="ErrorMessage" /></p>
        </asp:PlaceHolder>

        <!-- No active policy yet -->
        <asp:PlaceHolder runat="server" ID="NoPolicyPanel" Visible="false">
            <div class="dashboard-card" style="max-width:520px; min-height:0;">
                <h4>No active policy</h4>
                <p class="dashboard-card-main">Your card appears once you have an active policy.</p>
                <a href="Policy.aspx" class="btn-pill btn-pill-solid">Take out a policy</a>
            </div>
        </asp:PlaceHolder>

        <!-- The card -->
        <asp:PlaceHolder runat="server" ID="CardPanel" Visible="false">
            <div class="member-card-wrap">

                <div class="member-card" id="memberCard">
                    <div class="member-card-head">
                        <span class="member-card-brand">Mgobhozi Funeral Services</span>
                        <span class="member-card-tag">Member card</span>
                    </div>

                    <div class="member-card-body">
                        <asp:Literal runat="server" ID="QrImageLiteral" />

                        <div class="member-card-details">
                            <p class="member-card-name"><asp:Literal runat="server" ID="MemberNameLiteral" /></p>
                            <p class="member-card-plan"><asp:Literal runat="server" ID="PlanNameLiteral" /></p>

                            <p class="member-card-label">Policy number</p>
                            <p class="member-card-number"><asp:Literal runat="server" ID="PolicyNumberLiteral" /></p>

                            <p class="member-card-since">Member since <asp:Literal runat="server" ID="SinceLiteral" /></p>
                        </div>
                    </div>
                </div>

                <div class="member-card-actions">
                    <asp:Literal runat="server" ID="DownloadLinkLiteral" />
                    <button type="button" class="btn-pill btn-pill-outline" onclick="window.print();">Print card</button>
                </div>

                <p class="member-card-note">
                    If the code won't scan, our staff can look you up by your ID number or policy number.
                    Your card stays valid if you change plan. If you lose your phone or card, tell a branch
                    so they can replace it.
                </p>

            </div>
        </asp:PlaceHolder>
    </section>
</asp:Content>
