using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Mgobhozi_Web_System.ManagerOperations
{
    public partial class ManagerBoard : System.Web.UI.Page
    {
        public class ReportItem
        {
            public string Name { get; set; }
            public string Url { get; set; }
        }

        private const string BaseUrl =
            "https://app.powerbi.com/view?r=eyJrIjoiOTNjODY1OTgtODU3MS00YjFkLWI3MGItOGMyMzc3MzM0NTRiIiwidCI6IjIyNjgyN2Q2LWE5ZDAtNDcwZC04YzE1LWIxNDZiMDE5MmQ1MSIsImMiOjh9";

        // PAGE IDs: open the report link in a browser, click a page in the left list, and copy the
        // value after "pageName=" from the address bar (it looks like ReportSection1a2b3c...).
        // Paste it between the quotes. Leave "" until you have it: that tab then shows the report's
        // first page with Power BI's own page list, so nothing breaks in the meantime.
        private const string PaymentsPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/e80dbde7dc075c92415e?experience=power-bi";
        private const string ClaimsPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/6c617470ee2ecd9abb06?experience=power-bi";
        private const string MembersPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/bb5aa041312ade7775ea?experience=power-bi";
        private const string PolicyPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/e52e3cc14bd2a2cda1c1?experience=power-bi";
        private const string DependentsPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/07b8326a9aec2c2070b2?experience=power-bi";
        private const string BeneficiariesPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/14fdad7d21da1bcee5ab?experience=power-bi";
        private const string BranchesPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/e52e3cc14bd2a2cda1c1?experience=power-bi";
        private const string StaffPage = "https://app.powerbi.com/groups/me/reports/ee0e1029-c7d6-4d34-bc92-847e1e0c160c/bc88eca63442c7ea34a6?experience=power-bi";

        // Once a page ID is set, the tab opens that page and hides Power BI's own page list,
        // because the tabs above the report do the same job.
        private static string PageUrl(string pageId)
        {
            if (string.IsNullOrWhiteSpace(pageId)) return BaseUrl;
            return BaseUrl + "&pageName=" + Uri.EscapeDataString(pageId.Trim()) + "&navContentPaneEnabled=false";
        }

        // IMPORTANT: the Name values must match the names used in QueryFor / SummaryFor below
        // because the PDF queries are matched on these names.
        private readonly List<ReportItem> Reports = new List<ReportItem>
        {
            new ReportItem { Name = "Payments",      Url = PageUrl(PaymentsPage) },
            new ReportItem { Name = "Claims",        Url = PageUrl(ClaimsPage) },
            new ReportItem { Name = "Members",       Url = PageUrl(MembersPage) },
            new ReportItem { Name = "Policy",        Url = PageUrl(PolicyPage) },
            new ReportItem { Name = "Dependents",    Url = PageUrl(DependentsPage) },
            new ReportItem { Name = "Beneficiaries", Url = PageUrl(BeneficiariesPage) },
            new ReportItem { Name = "Branches",      Url = PageUrl(BranchesPage) },
            new ReportItem { Name = "Staff",         Url = PageUrl(StaffPage) }
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!StaffSession.IsManager)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblManagerName.Text = Server.HtmlEncode(StaffSession.FirstName);
            }

            rptTabs.DataSource = Reports;
            rptTabs.DataBind();
        }

        private ReportItem CurrentReport()
        {
            int i;
            if (!int.TryParse(hfReportIndex.Value, out i) || i < 0 || i >= Reports.Count) i = 0;
            return Reports[i];
        }

        protected void btnSummaryPdf_Click(object sender, EventArgs e)
        {
            var report = CurrentReport();
            byte[] pdf = BuildSummaryPdf(report);

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition",
                "attachment; filename=" + report.Name.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf");
            Response.BinaryWrite(pdf);
            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

      
        private DataTable GetData(string sql)
        {
            var dt = new DataTable();
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var conn = new SqlConnection(connStr))
            using (var da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }
            return dt;
        }

      
        private string QueryFor(string reportName)
        {
            switch (reportName)
            {
                case "Members":
                    return @"SELECT TOP 500 MemberID, FirstName + ' ' + LastName AS Name, PhoneNumber,
                                    EmailAddress, DateJoined, MembershipStatus
                             FROM MEMBER
                             ORDER BY LastName, FirstName";

                case "Payments":
                    return @"SELECT TOP 500 PaymentID, PolicyNumber, MemberID, AmountPaid, PaymentDate,
                                    PatmentMethod AS PaymentMethod, PaymentStatus, DueDate
                             FROM PAYMENT
                             ORDER BY PaymentDate DESC";

                case "Claims":
                    return @"SELECT TOP 500 ClaimID, PolicyNumber, DateOfClaim, ClaimStatus,
                                    AmountClaimed, DateOfDeath, PayoutDate, PayoutMethod
                             FROM CLAIM
                             ORDER BY DateOfClaim DESC";

                case "Policy":
                    return @"SELECT TOP 500 p.PolicyNumber, p.MemberID, pt.PolicyName, p.Category, p.Status,
                                    p.StartDate, p.ExiryDate AS ExpiryDate, p.StandardPrice AS Premium, p.TotalAmount AS Cover
                             FROM POLICY p
                             LEFT JOIN POLICYTYPE pt ON pt.PolicyTypeID = p.PolicyTypeID
                             ORDER BY p.StartDate DESC";

                case "Dependents":
                    return @"SELECT TOP 500 md.MemberDependentID, md.MemberID, d.FirstName + ' ' + d.LastName AS Name,
                                    md.RelationshipToMember AS Relationship, d.DateOfBirth,
                                    md.DependentCoverAmount AS Cover, md.AddedDate,
                                    CASE WHEN md.IsActive = 1 THEN 'Active' ELSE 'Removed' END AS Status
                             FROM MEMBERDEPENDENT md
                             INNER JOIN DEPENDENT d ON d.DependentID = md.DependentID
                             ORDER BY md.AddedDate DESC, md.MemberDependentID DESC";

                case "Beneficiaries":
                    return @"SELECT TOP 500 b.BeneficiaryID, mb.MemberID, b.FirstName + ' ' + b.LastName AS Name,
                                    mb.RelationshipToMember AS Relationship,
                                    CASE WHEN mb.IsPrimaryBeneficiary = 1 THEN 'Primary' ELSE 'Secondary' END AS Priority,
                                    b.BeneficiaryStatus AS Status, b.DateAdded,
                                    CASE WHEN mb.IsActive = 1 THEN 'Active' ELSE 'Removed' END AS Record
                             FROM BENEFICIARY b
                             INNER JOIN MEMBERBENEFICIARY mb ON mb.BeneficiaryID = b.BeneficiaryID
                             ORDER BY b.DateAdded DESC, b.BeneficiaryID DESC";

                case "Branches":
                    return @"SELECT TOP 500 BranchID, BranchName, Address, ISNULL(Suburb, '') AS Suburb,
                                    Province, PhoneNumber, IsActive AS Status
                             FROM BRANCH
                             ORDER BY Province, BranchName";

                case "Staff":
                    // Deliberately no Password or Username column
                    return @"SELECT TOP 500 StaffID, StaffName + ' ' + LastName AS Name, Role, EmailAddress
                             FROM STAFF
                             ORDER BY Role, LastName";

                default:
                    return null;
            }
        }

        // Totals shown above the table (two columns: Label, Value)
        private string SummaryFor(string reportName)
        {
            switch (reportName)
            {
                case "Members":
                    return @"SELECT 'Total members' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value FROM MEMBER
                             UNION ALL
                             SELECT 'Status: ' + ISNULL(MembershipStatus, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM MEMBER GROUP BY MembershipStatus";

                case "Payments":
                    return @"SELECT 'Total payments' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value FROM PAYMENT
                             UNION ALL
                             SELECT 'Total amount paid', 'R ' + CONVERT(varchar(50), ISNULL(SUM(AmountPaid), 0)) FROM PAYMENT
                             UNION ALL
                             SELECT 'Paid this month', 'R ' + CONVERT(varchar(50), ISNULL(SUM(AmountPaid), 0))
                             FROM PAYMENT
                             WHERE MONTH(PaymentDate) = MONTH(GETDATE()) AND YEAR(PaymentDate) = YEAR(GETDATE())
                             UNION ALL
                             SELECT 'Status: ' + ISNULL(PaymentStatus, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM PAYMENT GROUP BY PaymentStatus";

                case "Claims":
                    return @"SELECT 'Total claims' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value FROM CLAIM
                             UNION ALL
                             SELECT 'Total amount claimed', 'R ' + CONVERT(varchar(50), ISNULL(SUM(AmountClaimed), 0)) FROM CLAIM
                             UNION ALL
                             SELECT 'Status: ' + ISNULL(ClaimStatus, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM CLAIM GROUP BY ClaimStatus";

                case "Policy":
                    return @"SELECT 'Total policies' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value FROM POLICY
                             UNION ALL
                             SELECT 'Active monthly premiums', 'R ' + CONVERT(varchar(50), ISNULL(SUM(StandardPrice), 0))
                             FROM POLICY WHERE Status = 'Active'
                             UNION ALL
                             SELECT 'Status: ' + ISNULL(Status, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM POLICY GROUP BY Status
                             UNION ALL
                             SELECT 'Active category: ' + ISNULL(Category, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM POLICY WHERE Status = 'Active' GROUP BY Category";

                case "Dependents":
                    return @"SELECT 'Active dependents' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value
                             FROM MEMBERDEPENDENT WHERE IsActive = 1
                             UNION ALL
                             SELECT 'Removed dependents', CAST(COUNT(*) AS varchar(50))
                             FROM MEMBERDEPENDENT WHERE IsActive = 0
                             UNION ALL
                             SELECT 'Total dependent cover', 'R ' + CONVERT(varchar(50), ISNULL(SUM(DependentCoverAmount), 0))
                             FROM MEMBERDEPENDENT WHERE IsActive = 1
                             UNION ALL
                             SELECT 'Relationship: ' + ISNULL(RelationshipToMember, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM MEMBERDEPENDENT WHERE IsActive = 1 GROUP BY RelationshipToMember";

                case "Beneficiaries":
                    return @"SELECT 'Active beneficiaries' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value
                             FROM MEMBERBENEFICIARY WHERE IsActive = 1
                             UNION ALL
                             SELECT 'Members with a beneficiary', CAST(COUNT(DISTINCT MemberID) AS varchar(50))
                             FROM MEMBERBENEFICIARY WHERE IsActive = 1
                             UNION ALL
                             SELECT 'Status: ' + ISNULL(BeneficiaryStatus, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM BENEFICIARY GROUP BY BeneficiaryStatus";

                case "Branches":
                    return @"SELECT 'Total branches' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value FROM BRANCH
                             UNION ALL
                             SELECT 'Active branches', CAST(COUNT(*) AS varchar(50)) FROM BRANCH
                             WHERE LOWER(LTRIM(RTRIM(IsActive))) IN ('active', 'yes', 'true', '1')
                             UNION ALL
                             SELECT 'Province: ' + ISNULL(Province, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM BRANCH GROUP BY Province";

                case "Staff":
                    return @"SELECT 'Total staff' AS Label, CAST(COUNT(*) AS varchar(50)) AS Value FROM STAFF
                             UNION ALL
                             SELECT 'Role: ' + ISNULL(Role, 'Unknown'), CAST(COUNT(*) AS varchar(50))
                             FROM STAFF GROUP BY Role";

                default:
                    return null;
            }
        }

        // ---------------------------------------------------------------
        // PDF
        // ---------------------------------------------------------------

        // Landscape A4 so wide tables fit
        private PdfPage NewPage(PdfDocument doc)
        {
            PdfPage p = doc.AddPage();
            p.Width = XUnit.FromMillimeter(297);
            p.Height = XUnit.FromMillimeter(210);
            return p;
        }

        private byte[] BuildSummaryPdf(ReportItem report)
        {
            var doc = new PdfDocument();
            doc.Info.Title = report.Name;

            var navy = XColor.FromArgb(10, 31, 61);
            var titleFont = new XFont("Arial", 16, XFontStyle.Bold);
            var headFont = new XFont("Arial", 9, XFontStyle.Bold);
            var bodyFont = new XFont("Arial", 9);
            var boldBody = new XFont("Arial", 10, XFontStyle.Bold);

            PdfPage page = NewPage(doc);
            XGraphics gfx = XGraphics.FromPdfPage(page);

            // Header band
            gfx.DrawRectangle(new XSolidBrush(navy), 0, 0, page.Width, 70);
            gfx.DrawString("Mgobhozi Funeral Services", new XFont("Arial", 18, XFontStyle.Bold),
                XBrushes.White, new XPoint(40, 42));

            gfx.DrawString(report.Name + " Summary", titleFont, XBrushes.Black, new XPoint(40, 105));
            gfx.DrawString("Generated: " + DateTime.Now.ToString("dd MMM yyyy HH:mm"),
                new XFont("Arial", 10), XBrushes.Black, new XPoint(40, 123));

            double y = 150;

            // ---- Summary totals ----
            string summarySql = SummaryFor(report.Name);
            if (summarySql != null)
            {
                DataTable sum = GetData(summarySql);
                foreach (DataRow r in sum.Rows)
                {
                    gfx.DrawString(r["Label"].ToString() + ":", boldBody, XBrushes.Black, new XPoint(40, y));
                    gfx.DrawString(r["Value"].ToString(), bodyFont, XBrushes.Black, new XPoint(200, y));
                    y += 16;
                }
                y += 14;
            }

            // ---- Detail table ----
            string sql = QueryFor(report.Name);
            if (sql == null)
            {
                gfx.DrawString("No data query has been configured for this report.",
                    bodyFont, XBrushes.Black, new XPoint(40, y));
            }
            else
            {
                DataTable dt = GetData(sql);

                double usable = page.Width - 80;
                double colW = usable / dt.Columns.Count;
                int maxChars = Math.Max(4, (int)(colW / 5.2));
                double rowH = 20;

                Action drawHeader = () =>
                {
                    gfx.DrawRectangle(new XSolidBrush(navy), 40, y - 13, usable, rowH);
                    for (int c = 0; c < dt.Columns.Count; c++)
                        gfx.DrawString(dt.Columns[c].ColumnName, headFont, XBrushes.White,
                            new XPoint(46 + c * colW, y));
                    y += rowH;
                };
                drawHeader();

                bool alt = false;
                foreach (DataRow row in dt.Rows)
                {
                    if (y > page.Height - 40)
                    {
                        page = NewPage(doc);
                        gfx = XGraphics.FromPdfPage(page);
                        y = 50;
                        drawHeader();
                    }

                    if (alt)
                        gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(235, 239, 245)), 40, y - 13, usable, rowH);
                    alt = !alt;

                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        object v = row[c];
                        string text;
                        if (v == DBNull.Value) text = "";
                        else if (v is DateTime) text = ((DateTime)v).ToString("dd MMM yyyy");
                        else if (v is decimal) text = "R " + ((decimal)v).ToString("N2");
                        else text = v.ToString();

                        if (text.Length > maxChars) text = text.Substring(0, maxChars - 2) + "..";
                        gfx.DrawString(text, bodyFont, XBrushes.Black, new XPoint(46 + c * colW, y));
                    }
                    y += rowH;
                }
            }

            using (var ms = new MemoryStream())
            {
                doc.Save(ms, false);
                return ms.ToArray();
            }
        }
    }
}