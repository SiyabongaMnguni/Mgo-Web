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

        // Replace each ID with the ReportSection... value from the Power BI address bar.
        // IMPORTANT: the Name values must stay "Payments", "Claims", "Members"
        // because the PDF queries below are matched on these names.
        private readonly List<ReportItem> Reports = new List<ReportItem>
        {
            new ReportItem { Name = "Payments", Url = BaseUrl + "&pageName=PAYMENTS_ID" },
            new ReportItem { Name = "Claims",   Url = BaseUrl + "&pageName=CLAIMS_ID" },
            new ReportItem { Name = "Members",  Url = BaseUrl + "&pageName=MEMBERS_ID" }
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

        // ---------------------------------------------------------------
        // DATA
        // ---------------------------------------------------------------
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

        // Detail table for each report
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