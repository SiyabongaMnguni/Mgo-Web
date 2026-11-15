<%@ Page Title="My Dashboard" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="MemberDashboard.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.MemberDashboard" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <section class="dashboard-section">
        <div class="dashboard-header">
            <span class="eyebrow">Member Dashboard</span>
            <h2>Welcome back, <asp:Literal runat="server" ID="MemberNameLiteral" />.</h2>
            <p>Here's an overview of your policy, payments, and claims.</p>
        </div>

        <div class="carousel-row">
           
            <button id="dashPrevArrow" type="button" class="carousel-arrow" aria-label="Previous">&#8592;</button>
            <div class="carousel-viewport" id="dashViewport">
                <div class="carousel-track dashboard-track" id="dashTrack">
                    <!-- Member card -->
                    <div class="dashboard-card">
                        <h4>Member Card</h4>
                        <p class="dashboard-card-main">Your QR card for branch visits.</p>
                        <ul class="dashboard-card-meta">
                            <li>Show it on your phone and staff find your policy in seconds.</li>
                        </ul>
                        <a href="MemberCard.aspx" class="btn-pill btn-pill-solid">View my card</a>
                    </div>
                                        <!-- Policy Summary -->
                    <div class="dashboard-card">
                        <h4>My Policy</h4>
                        <p class="dashboard-card-main"><asp:Literal runat="server" ID="PolicyNameLiteral" /></p>
                        <ul class="dashboard-card-meta">
                            <li><strong>Cover amount:</strong> R<asp:Literal runat="server" ID="CoverAmountLiteral" /></li>
                            <li><strong>Monthly premium:</strong> R<asp:Literal runat="server" ID="PremiumLiteral" /></li>
                        </ul>
                        <a href="Policy.aspx" class="btn-pill btn-pill-outline">View / Register Plan</a>
                    </div>

                    <!-- Payment Status -->
                    <div class="dashboard-card">
                        <h4>Payment Status</h4>
                        <p class="dashboard-card-main"><asp:Literal runat="server" ID="PaymentStatusLiteral" /></p>
                        <ul class="dashboard-card-meta">
                            <li><strong>Last payment:</strong> <asp:Literal runat="server" ID="LastPaymentDateLiteral" /></li>
                            <li><strong>Next due:</strong> <asp:Literal runat="server" ID="NextDueDateLiteral" /></li>
                        </ul>
                        <a href="Payment.aspx" class="btn-pill btn-pill-solid">Make a Payment</a>
                        <a href="PaymentHistory.aspx" class="dashboard-link">View payment history &rarr;</a>
                    </div>

                    <!-- Claim Status -->
                    <div class="dashboard-card">
                        <h4>Claim Status</h4>
                        <p class="dashboard-card-main"><asp:Literal runat="server" ID="ClaimStatusLiteral" /></p>
                        <ul class="dashboard-card-meta">
                            <li><strong>Last submitted:</strong> <asp:Literal runat="server" ID="LastClaimDateLiteral" /></li>
                        </ul>
                        <a href="SubmitClaim.aspx" class="btn-pill btn-pill-outline">Submit a Claim</a>

                        <a href="ClaimStatus.aspx" class="dashboard-link">View claim details &rarr;</a>
                    </div>

                    <!-- Profile -->
                    <div class="dashboard-card">
                        <h4>My Profile</h4>
                        <p class="dashboard-card-main">Keep your details up to date.</p>
                        <a href="Memberprofile.aspx" class="btn-pill btn-pill-outline">Update Profile</a>
                    </div>

                    <!-- Beneficiaries -->
                    <div class="dashboard-card">
                        <h4>Beneficiaries</h4>
                        <p class="dashboard-card-main"><asp:Literal runat="server" ID="BeneficiaryCountLiteral" /> added</p>
                        <ul class="dashboard-card-meta">
                            <li>People who will receive your policy payout.</li>
                        </ul>
                        <a href="Beneficiary.aspx" class="btn-pill btn-pill-solid">Manage Beneficiaries</a>
                    </div>

                    <!-- Dependents -->
                    <div class="dashboard-card">
                        <h4>Dependents</h4>
                        <p class="dashboard-card-main"><asp:Literal runat="server" ID="DependentCountLiteral" /> added</p>
                        <ul class="dashboard-card-meta">
                            <li>Family members covered under your plan.</li>
                        </ul>
                        <a href="Dependent.aspx" class="btn-pill btn-pill-solid">Manage Dependents</a>
                    </div>

                </div>
            </div>

           <button id="dashNextArrow" type="button" class="carousel-arrow" aria-label="Next">&#8594;</button>
        </div>
    </section>

    <script>
        (function () {
            var track = document.getElementById('dashTrack');
            var viewport = document.getElementById('dashViewport');
            var prevBtn = document.getElementById('dashPrevArrow');
            var nextBtn = document.getElementById('dashNextArrow');
            var index = 0;

            function cardStep() {
                var card = track.children[0];
                var gap = parseFloat(getComputedStyle(track).gap) || 28;
                return card.getBoundingClientRect().width + gap;
            }

            function maxIndex() {
                var step = cardStep();
                return Math.max(0, Math.ceil((track.scrollWidth - viewport.clientWidth) / step));
            }

            function update() {
                var step = cardStep();
                index = Math.min(index, maxIndex());
                track.style.transform = 'translateX(-' + (index * step) + 'px)';
                prevBtn.disabled = index === 0;
                nextBtn.disabled = index >= maxIndex();
            }

            nextBtn.addEventListener('click', function () { index++; update(); });
            prevBtn.addEventListener('click', function () { index--; update(); });
            window.addEventListener('resize', update);
            update();
        })();
    </script>
</asp:Content>