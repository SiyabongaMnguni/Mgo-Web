<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="Mgobhozi_Web_System.About" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">

        <!-- ABOUT HERO -->
        <section class="split-hero">
            <div class="split-hero-text">
                <span class="eyebrow">About Us</span>
                <h1 id="title">Our <span class="accent">Story</span></h1>
                <p>
                    Mgobhozi Funeral Services was founded in 2011 by Mr. Mgobhozi, driven by his
                    brothers' influence and his own determination to build something lasting for
                    the community. What began as one man's ambition has grown into a trusted
                    family business serving communities across KwaZulu-Natal.
                </p>
            </div>
            <div class="split-hero-photo">
                <img src="/images/Founder.png" alt="Mgobhozi Funeral Services founder" />
            </div>
        </section>

        <!-- HISTORY TIMELINE -->
        <section class="services">
            <span class="eyebrow">Our Journey</span>
            <h2>A story built on trust</h2>

            <div class="services-grid">
                <div class="service-card">
                    <h3>2011</h3>
                    <p>
                        Mr. Mgobhozi founded Mgobhozi Funeral Services at the age of 33,
                        motivated by his brothers and a personal drive to succeed and serve
                        his community with dignity and care.
                    </p>
                </div>

                <div class="service-card">
                    <h3>2013</h3>
                    <p>
                        On 1 October 2013, the company opened its first branch in Weenen —
                        marking the beginning of what would become a growing, family-run
                        network of funeral service branches.
                    </p>
                </div>

                <div class="service-card">
                    <h3>Today</h3>
                    <p>
                        <!-- TODO: insert current milestones here, e.g. number of branches,
                             communities served, years of combined service -->
                        Mgobhozi Funeral Services continues to grow across Ladysmith, Msinga,
                        Estcourt, Bergville, Pomeroy, and surrounding communities — remaining
                        a proudly family-run business.
                    </p>
                </div>
            </div>
        </section>

        <!-- MISSION / VALUES -->
        <section class="services" style="background: var(--white);">
            <span class="eyebrow">What Drives Us</span>
            <h2>Our mission</h2>
            <p style="max-width: 640px; color: #4A5568; line-height: 1.7; font-size: 1rem;">
                <!-- TODO: insert your actual mission/values statement here -->
                We exist to give every family the dignity, respect, and support they deserve
                during life's most difficult moments — treating each family we serve as our own.
            </p>
        </section>

        <!-- STATS BAND (reuse existing homepage style) -->
        <section class="stats-band">
            <div>
                <div class="stat-number">2011</div>
                <div class="stat-label">Founded</div>
            </div>
            <div>
                <div class="stat-number">11 </div>
                <div class="stat-label">Branches</div>
            </div>
            <div>
                <div class="stat-number">100%</div>
                <div class="stat-label">Family owned</div>
            </div>
        </section>
        <!-- LOCATION MAP -->
        <section class="services" style="background: var(--white);">
            <span class="eyebrow">Find Us</span>
            <h2>Visit our branch</h2>
            <p style="max-width: 640px; color: #4A5568; line-height: 1.6; margin-bottom: 2rem;">
                28 Albert Street, Ladysmith, KwaZulu-Natal, South Africa
            </p>

            <div class="map-embed-wrapper">
                <iframe
                    src="https://www.google.com/maps?q=28+Albert+Street,+Ladysmith,+South+Africa&output=embed"
                    width="80%"
                    height="100%"
                    style="border:0;"
                    allowfullscreen=""
                    loading="lazy"
                    referrerpolicy="no-referrer-when-downgrade"
                    title="Mgobhozi Funeral Services - Ladysmith Branch">
                </iframe>
            </div>
        </section>
    </main>
</asp:Content>
