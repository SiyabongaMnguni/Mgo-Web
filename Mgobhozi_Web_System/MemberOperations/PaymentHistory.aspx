<%@ Page Title="Payment History" Language="C#" MasterPageFile="~/MemberMaster.Master" AutoEventWireup="true" CodeBehind="PaymentHistory.aspx.cs" Inherits="Mgobhozi_Web_System.MemberOperations.PaymentHistory" %>
<%@ Import Namespace="Mgobhozi_Web_System.HelperClasses" %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">

    <style>
        /* ===== Payment history: search and print ===== */
        .ph-tools { margin: 0 0 1rem; max-width: 900px; }
        .ph-search-label { display: block; font-size: 0.78rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.05em; color: var(--steel-blue); margin-bottom: 0.4rem; }
        .ph-tools-row { display: flex; gap: 0.75rem; flex-wrap: wrap; align-items: center; }
        .ph-search-input { flex: 1 1 280px; padding: 0.7rem 1rem; border: 1px solid #D5DEE8; border-radius: 999px; font-size: 0.95rem; background: var(--white); }
        .ph-search-input:focus { outline: 2px solid var(--steel-blue); border-color: transparent; }
        .ph-count { margin: 0.6rem 0 0; font-size: 0.88rem; color: #4A5568; min-height: 1.2rem; }
        .ph-print-title { display: none; }

        @media print {
            .member-topbar, .back-bar, .ph-tools, .dashboard-header { display: none !important; }
            body { background: #fff; }
            .dashboard-section { padding: 0; background: #fff; }

            .ph-print-title { display: block; margin-bottom: 1rem; }
            .ph-print-title h2 { margin: 0; font-size: 1.4rem; }
            .ph-print-title p { margin: 0.25rem 0 0; font-size: 0.85rem; color: #333; }

            .payment-history-table-wrap { box-shadow: none; padding: 0; overflow: visible; }
            .payment-history-table { font-size: 0.7rem; }
            .ph-header th, .ph-row td, .ph-row-alt td { padding: 0.4rem 0.5rem; white-space: normal; }
            .ph-header th, .ph-row-alt { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
            tr { page-break-inside: avoid; }
        }
    </style>

    <main aria-labelledby="title" class="dashboard-section">
        <div class="dashboard-header">
            <h2 id="title">Payment History</h2>
            <p>Full record of payments made for this membership.</p>
        </div>

        <!-- Search and print (filters the rows already on the page) -->
        <div class="ph-tools">
            <label for="phSearch" class="ph-search-label">Search payments</label>
            <div class="ph-tools-row">
                <input id="phSearch" type="search" class="ph-search-input" autocomplete="off"
                       placeholder="Search by payment ID, policy, date, method, receipt or status" />
                <button type="button" id="phClear" class="btn-pill btn-pill-outline">Clear</button>
                <button type="button" id="phPrint" class="btn-pill btn-pill-solid">Print</button>
            </div>
            <p id="phCount" class="ph-count" aria-live="polite"></p>
        </div>

        <!-- Only visible when printing -->
        <div class="ph-print-title">
            <h2>Mgobhozi Funeral Services: Payment history</h2>
            <p>Member number: <%: MemberSession.MemberID %> &nbsp;|&nbsp; Printed on <span id="phPrintDate"></span></p>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="payment-history-empty" Visible="false"></asp:Label>

        <div class="payment-history-table-wrap">
            <asp:GridView ID="gvPaymentHistory" runat="server"
                CssClass="payment-history-table"
                AutoGenerateColumns="false"
                GridLines="None"
                EmptyDataText="No payment records found for this member.">
                <Columns>
                    <asp:BoundField DataField="PaymentID" HeaderText="Payment ID" />
                    <asp:BoundField DataField="PolicyNumber" HeaderText="Policy No." />
                    <asp:BoundField DataField="PaymentDate" HeaderText="Payment Date" DataFormatString="{0:dd MMM yyyy}" HtmlEncode="false" />
                    <asp:BoundField DataField="AmountPaid" HeaderText="Amount Paid" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:BoundField DataField="PatmentMethod" HeaderText="Method" />
                    <asp:BoundField DataField="PaymentReferenceNumber" HeaderText="Reference No." />
                    <asp:BoundField DataField="ReceiptNumber" HeaderText="Receipt No." />
                    <asp:BoundField DataField="PaymentStatus" HeaderText="Status" />
                    <asp:BoundField DataField="PremiumAmount" HeaderText="Premium" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:BoundField DataField="BalanceAmount" HeaderText="Balance" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:BoundField DataField="DueDate" HeaderText="Due Date" DataFormatString="{0:dd MMM yyyy}" HtmlEncode="false" />
                    <asp:BoundField DataField="LatePaymentPenalty" HeaderText="Late Penalty" DataFormatString="{0:C}" HtmlEncode="false" />
                </Columns>
                <HeaderStyle CssClass="ph-header" />
                <RowStyle CssClass="ph-row" />
                <AlternatingRowStyle CssClass="ph-row-alt" />
                <EmptyDataRowStyle CssClass="ph-empty" />
            </asp:GridView>
        </div>
    </main>

    <script>
        (function () {
            var table = document.querySelector('.payment-history-table');
            var input = document.getElementById('phSearch');
            if (!table || !input) return;

            // Data rows only: skip the header and the "no payments" row
            var rows = Array.prototype.filter.call(table.querySelectorAll('tr'), function (tr) {
                return tr.cells.length > 1 && !tr.querySelector('th');
            });

            function apply() {
                var terms = input.value.toLowerCase().split(/\s+/).filter(Boolean);
                var shown = 0;

                rows.forEach(function (tr) {
                    var text = tr.textContent.toLowerCase().replace(/\s+/g, ' ');
                    var match = terms.every(function (t) { return text.indexOf(t) !== -1; });
                    tr.style.display = match ? '' : 'none';

                    if (match) {
                        // keep the striping even after rows are hidden
                        tr.classList.toggle('ph-row', shown % 2 === 0);
                        tr.classList.toggle('ph-row-alt', shown % 2 === 1);
                        shown++;
                    }
                });

                var count = document.getElementById('phCount');
                if (rows.length === 0) count.textContent = '';
                else if (shown === 0) count.textContent = 'No payments match your search.';
                else if (terms.length === 0) count.textContent = 'Showing all ' + rows.length + ' payment(s).';
                else count.textContent = 'Showing ' + shown + ' of ' + rows.length + ' payment(s).';
            }

            input.addEventListener('input', apply);

            document.getElementById('phClear').addEventListener('click', function () {
                input.value = '';
                apply();
                input.focus();
            });

            document.getElementById('phPrint').addEventListener('click', function () {
                // Copy the table and drop rows hidden by the search box
                var clone = table.cloneNode(true);
                Array.prototype.forEach.call(clone.querySelectorAll('tr'), function (tr) {
                    if (tr.style.display === 'none') tr.parentNode.removeChild(tr);
                });

                var memberId = '<%= MemberSession.MemberID %>';
                var printed = new Date().toLocaleString();

                var html =
                    '<!DOCTYPE html><html><head><meta charset="utf-8"><title>Payment history</title>' +
                    '<style>' +
                    '@page { size: A4 landscape; margin: 12mm; }' +
                    'body { font-family: Segoe UI, Arial, sans-serif; color: #000; background: #fff; margin: 0; }' +
                    'h2 { margin: 0 0 4px; font-size: 18px; }' +
                    'p { margin: 0 0 12px; font-size: 12px; }' +
                    'table { width: 100%; border-collapse: collapse; font-size: 11px; }' +
                    'th, td { border: 1px solid #999; padding: 5px 6px; text-align: left; }' +
                    'th { background: #e8eef7; -webkit-print-color-adjust: exact; print-color-adjust: exact; }' +
                    'tr { page-break-inside: avoid; }' +
                    '</style></head><body>' +
                    '<h2>Mgobhozi Funeral Services: Payment history</h2>' +
                    '<p>Member number: ' + memberId + ' &nbsp;|&nbsp; Printed on ' + printed + '</p>' +
                    clone.outerHTML +
                    '</body></html>';

                var frame = document.createElement('iframe');
                frame.style.cssText = 'position:fixed;right:0;bottom:0;width:0;height:0;border:0;';
                document.body.appendChild(frame);

                var doc = frame.contentWindow.document;
                doc.open();
                doc.write(html);
                doc.close();

                setTimeout(function () {
                    frame.contentWindow.focus();
                    frame.contentWindow.print();
                    setTimeout(function () { document.body.removeChild(frame); }, 1000);
                }, 300);
            });

            apply();
        })();
    </script>
</asp:Content>
