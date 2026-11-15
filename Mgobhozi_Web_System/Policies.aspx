<%@ Page Title="Our Policies" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Policies.aspx.cs" Inherits="Mgobhozi_Web_System.Policies" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <section class="page-banner" style="background-image:url('<%= ResolveUrl("~/images/family.png") %>')">
        <div class="page-banner-inner">
            <span class="eyebrow">Funeral Plans</span>
            <h1>Compare our funeral plans</h1>
            <p>
                Planning ahead protects the people you love from unnecessary stress and cost during a
                difficult time. With affordable plans starting from R80 per month, Mgobhozi Funeral
                Services makes it easy to find the right cover for your family.
            </p>
        </div>
    </section>

    <section class="policies-section">
        <div class="policies-header">
            <h2>Choose the cover that fits your family</h2>
            <p>Plans update automatically as new options are added.</p>
        </div>
        <div class="policies-grid">
            <asp:Repeater runat="server" ID="PoliciesRepeater">

                <ItemTemplate>
                    <div class="policy-card">
                        <h3><%# Eval("PolicyName") %></h3>
                        <p class="policy-desc"><%# Eval("PolicyTypeDescription") %></p>

                        <div class="policy-price">
                            <span class="policy-price-label">from</span>
                            <span class="policy-price-amount">R<%# Eval("PolicyPrice", "{0:N0}") %></span>
                            <span class="policy-price-period">per month</span>
                        </div>

                        <ul class="policy-meta">
                            <li><strong>Max cover:</strong> R<%# Eval("CoverAmount", "{0:N0}") %></li>
                            <li><strong>Max dependents:</strong> <%# Eval("MaximumDependents") %></li>
                        </ul>

                        <a class="btn-pill btn-pill-solid policy-cta" href='<%# "Register.aspx?policyId=" + Eval("PolicyTypeID") %>'>Get This Plan</a>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>
</asp:Content>
