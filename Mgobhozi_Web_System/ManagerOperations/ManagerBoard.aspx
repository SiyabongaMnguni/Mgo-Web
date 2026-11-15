<%@ Page Title="Manager Dashboard" Language="C#" MasterPageFile="~/MemberMaster.Master"
    AutoEventWireup="true" CodeBehind="ManagerBoard.aspx.cs"
    Inherits="Mgobhozi_Web_System.ManagerOperations.ManagerBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="manager-section">

        <div class="manager-header">
            <span class="eyebrow">Manager Dashboard</span>
            <h2>Welcome back, <asp:Label ID="lblManagerName" runat="server" />.</h2>
            <p>Review business reports and export them.</p>
        </div>

        <div class="report-tabs" id="reportTabs">
            <asp:Repeater ID="rptTabs" runat="server">
                <ItemTemplate>
                    <button type="button"
                            class='report-tab <%# Container.ItemIndex == 0 ? "active" : "" %>'
                            data-index="<%# Container.ItemIndex %>"
                            data-name="<%# Server.HtmlEncode(Eval("Name").ToString()) %>"
                            data-url="<%# Server.HtmlEncode(Eval("Url").ToString()) %>">
                        <%# Server.HtmlEncode(Eval("Name").ToString()) %>
                    </button>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <div class="report-toolbar">
            <h3 id="reportTitle" class="report-title"></h3>
            <div class="report-actions">
                <button type="button" class="btn-pill btn-pill-outline" onclick="refreshReport()">Refresh</button>
                <button type="button" class="btn-pill btn-pill-outline" onclick="fullscreenReport()">Full Screen</button>
                <button type="button" class="btn-pill btn-pill-outline" onclick="window.print()">Print / Save as PDF</button>
                <asp:Button ID="btnSummaryPdf" runat="server" Text="Download Summary PDF"
                    CssClass="btn-pill" OnClick="btnSummaryPdf_Click" />
            </div>
        </div>

        <div class="report-frame-wrap" id="reportFrameWrap">
            <iframe id="reportFrame" title="Report" frameborder="0" allowfullscreen="true"></iframe>
        </div>

        <asp:HiddenField ID="hfReportIndex" runat="server" ClientIDMode="Static" Value="0" />

    </section>

    <script type="text/javascript">
        var tabs = document.querySelectorAll('.report-tab');
        var frame = document.getElementById('reportFrame');
        var title = document.getElementById('reportTitle');
        var hfIndex = document.getElementById('hfReportIndex');

        function loadReport(tab) {
            tabs.forEach(function (t) { t.classList.remove('active'); });
            tab.classList.add('active');
            frame.src = tab.getAttribute('data-url');
            title.textContent = tab.getAttribute('data-name');
            hfIndex.value = tab.getAttribute('data-index');
        }

        tabs.forEach(function (t) {
            t.addEventListener('click', function () { loadReport(t); });
        });

        function refreshReport() { frame.src = frame.src; }

        function fullscreenReport() {
            var el = document.getElementById('reportFrameWrap');
            if (el.requestFullscreen) el.requestFullscreen();
        }

        if (tabs.length > 0) {
            var saved = parseInt(hfIndex.value || '0', 10);
            loadReport(tabs[saved] || tabs[0]);
        }
    </script>

</asp:Content>