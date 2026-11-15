<%@ Page Title="Mgobhozi Funeral Services" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Mgobhozi_Web_System._Default" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- HERO -->
    <section class="hero" id="hero" aria-label="Welcome">
        <div class="hero-slide active" style="background-image:url('<%= ResolveUrl("~/images/background.png") %>')"></div>
        <div class="hero-slide" style="background-image:url('<%= ResolveUrl("~/images/funeral.jpg") %>')"></div>
        <div class="hero-slide" style="background-image:url('<%= ResolveUrl("~/images/family.png") %>')"></div>

        <div class="hero-inner">
            <div class="hero-content">
                <span class="eyebrow">Mgobhozi Funeral Services</span>
                <h1>Cover <span class="accent">a celebration of life</span></h1>
                <p>For over a generation, families across our communities have trusted us to honour their loved ones with respect, care and quiet strength.</p>
                <div class="hero-actions">
                    <a href="Policies.aspx" class="btn-pill btn-pill-solid">View our policies</a>
                    <a href="Account/Register.aspx" class="btn-pill btn-pill-outline">Become a member</a>
                </div>
            </div>
        </div>
        <div class="hero-dots" id="heroDots"></div>
    </section>

    <!-- TRUST STRIP -->
    <section class="trust-strip" aria-label="Why families choose us">
        <div class="trust-item"><div class="trust-icon">&#10003;</div><div><strong>Affordable plans</strong><span>Simple monthly premiums</span></div></div>
        <div class="trust-item"><div class="trust-icon">&#9825;</div><div><strong>Dignified service</strong><span>Care at every step</span></div></div>
        <div class="trust-item"><div class="trust-icon">&#9873;</div><div><strong>Branches near you</strong><span>Support in person</span></div></div>
        <div class="trust-item"><div class="trust-icon">&#9742;</div><div><strong>Online claims</strong><span>Submit and track anytime</span></div></div>
    </section>

<section class="services">
    <span class="eyebrow">How we can help</span>
    <h2>Support for every step</h2>

    <div class="carousel-row">
        <button id="prevArrow" class="carousel-arrow" aria-label="Previous">&#8592;</button>

        <div class="carousel-viewport" id="carouselViewport">
            <div class="carousel-track" id="carouselTrack">

                <div class="service-card">
                    <img src="images/policy.png" alt="Policies" class="rect-placeholder" />
                    <h3>Policies</h3>
                    <p>Browse our funeral cover options and find the plan that protects your family's peace of mind.</p>
                    <a href="~/Policies.aspx" runat="server">View policies &rarr;</a>
                </div>

                <div class="service-card">
                    <img src="images/claim.png" alt="Make a claim" class="rect-placeholder" />
                    <h3>Make a claim</h3>
                    <p>Members can submit a claim directly online. Our team will guide you through every step that follows.</p>
                    <a href="Account/Login.aspx">Log in to claim &rarr;</a>
                </div>

                <div class="service-card">
                    <img src="images/Branch.png.png" alt="Find a branch" class="rect-placeholder" />
                    <h3>Find a branch</h3>
                    <p>Visit one of our branches in person for support, enquiries, or in-person payments.</p>
                    <a href="Contact.aspx">Branch locations &rarr;</a>
                </div>

                <div class="service-card">
                    <img src="images/payment.png" alt="Make a payment" class="rect-placeholder" />
                    <h3>Make a payment</h3>
                    <p>Members can make policy payments online, wherever they are.</p>
                    <a href="Account/Login.aspx">Log in to pay &rarr;</a>
                </div>

            </div>
        </div>

        <button id="nextArrow" class="carousel-arrow" aria-label="Next">&#8594;</button>
    </div>
</section>

<script>
    (function () {
        var track = document.getElementById('carouselTrack');
        var viewport = document.getElementById('carouselViewport');
        var prevBtn = document.getElementById('prevArrow');
        var nextBtn = document.getElementById('nextArrow');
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
    <!-- STATS -->
    <section class="stats-band">
        <div>
            <div class="stat-number">20+</div>
            <div class="stat-label">Years of service</div>
        </div>
        <div>
            <div class="stat-number">More than 1,000</div>
            <div class="stat-label">Families supported</div>
        </div>
        <div>
            <div class="stat-number">24/7</div>
            <div class="stat-label">Claims support</div>
        </div>
    </section>

</asp:Content>
