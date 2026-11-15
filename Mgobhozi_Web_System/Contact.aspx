<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="Mgobhozi_Web_System.Contact" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <section class="split-hero">
            <div class="split-hero-text">
                <span class="eyebrow">Get In Touch</span>
                <h1 id="title">Contact <span class="accent">Us</span></h1>
                <p>
                    Whether you need to speak to your nearest branch, request a quote, or ask
                    about funeral cover, our team is here to help. Reach out by phone, email,
                    or visit a branch near you.
                </p>
            </div>
                <div class="split-hero-photo square-photo">

                        <img src="/images/Branch.png" alt="Mgobhozi branch" />
                  
                </div>
        </section>

       
        <section class="services" style="background: var(--white);">
            <span class="eyebrow">Central Contact</span>
            <h2>Reach our head office</h2>
            <p style="max-width: 640px; color: #4A5568; line-height: 1.7; font-size: 1rem;">
                <strong>Email:</strong>
                <a href="mailto:mgobhozifs@gmail.com">mgobhozifs@gmail.com</a><br />
                <strong>Facebook:</strong>
                <a href="https://www.facebook.com/p/Mgobhozi-Funeral-Services-100063746543287/" target="_blank" rel="noopener">
                    Mgobhozi Funeral Services
                </a>
            </p>
        </section>

 
        <section class="services">
            <span class="eyebrow">Our Branches</span>
            <h2>Find a branch near you</h2>

            <asp:Panel runat="server" ID="SearchPanel" DefaultButton="SearchBtn" CssClass="branch-search">
                <asp:Label runat="server" AssociatedControlID="SearchBox" CssClass="branch-search-label">Search branches</asp:Label>
                <div class="branch-search-row">
                    <asp:TextBox runat="server" ID="SearchBox" CssClass="branch-search-input" MaxLength="50"
                        placeholder="Search by branch name, address, town or province" />
                    <asp:Button runat="server" ID="SearchBtn" Text="Search" CssClass="btn-pill btn-pill-solid"
                        OnClick="SearchBtn_Click" />
                    <asp:Button runat="server" ID="ClearBtn" Text="Clear" CssClass="btn-pill btn-pill-outline"
                        OnClick="ClearBtn_Click" CausesValidation="false" />
                </div>
            </asp:Panel>

            <p class="branch-count"><asp:Literal runat="server" ID="BranchCountText" /></p>

            <asp:PlaceHolder runat="server" ID="BranchErrorPanel" Visible="false">
                <p class="branch-error">We couldn't load the branches right now. Please try again shortly, or contact us by email.</p>
            </asp:PlaceHolder>

            <div class="branch-table-wrap">
                <asp:GridView runat="server" ID="BranchGrid" AutoGenerateColumns="false"
                    CssClass="branch-table" GridLines="None" UseAccessibleHeader="true"
                    AllowPaging="true" PageSize="8" OnPageIndexChanging="BranchGrid_PageIndexChanging"
                    EmptyDataText="No branches match your search."
                    HeaderStyle-CssClass="branch-header" RowStyle-CssClass="branch-row"
                    AlternatingRowStyle-CssClass="branch-row-alt" PagerStyle-CssClass="branch-pager"
                    EmptyDataRowStyle-CssClass="branch-empty">
                    <PagerSettings Mode="Numeric" />
                    <Columns>
                        <asp:TemplateField HeaderText="Branch">
                            <ItemTemplate><strong><%#: Eval("BranchName") %></strong></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Address">
                            <ItemTemplate><%#: Eval("FullAddress") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Suburb">
                            <ItemTemplate><%#: Eval("Suburb") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Province">
                            <ItemTemplate><%#: Eval("Province") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Phone">
                            <ItemTemplate>
                                <a href="tel:<%#: Eval("PhoneNumber") %>"><%#: Eval("PhoneNumber") %></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <p class="branch-note">
                We also serve Msinga, Pomeroy, Weenen, Uitvaal, and Tugela Ferry.
                Contact us via the central email or Facebook for local details.
            </p>
        </section>

        <!-- OPERATING HOURS -->
        <section class="services" style="background: var(--white);">
            <span class="eyebrow">Opening Hours</span>
            <h2>Estcourt &amp; Bergville branches</h2>
            <div class="services-grid">
                <div class="service-card">
                    <h3>Mon – Wed, Fri</h3>
                    <p>08:00 – 16:00</p>
                </div>
                <div class="service-card">
                    <h3>Thursday</h3>
                    <p>08:00 – 16:00<br /><span style="font-size:0.85rem; color:#8896a8;">(Estcourt admin closes earlier)</span></p>
                </div>
                <div class="service-card">
                    <h3>Saturday</h3>
                    <p>08:00 – 13:30 / 14:00</p>
                </div>
                <div class="service-card">
                    <h3>Sunday</h3>
                    <p>Closed</p>
                </div>
            </div>
        </section>

        <!-- MAP -->
        <section class="services" style="background: var(--mist);">
            <span class="eyebrow">Find Us</span>
            <h2>Our branch locations</h2>
            <div class="map-embed-wrapper">
                <iframe
                    src="https://www.google.com/maps?q=28+Albert+Street,+Ladysmith,+South+Africa&output=embed"
                    width="100%"
                    height="100%"
                    style="border:0;"
                    allowfullscreen=""
                    loading="lazy"
                    referrerpolicy="no-referrer-when-downgrade"
                    title="Mgobhozi Funeral Services - Branch Locations">
                </iframe>
            </div>
        </section>
    </main>
</asp:Content>
