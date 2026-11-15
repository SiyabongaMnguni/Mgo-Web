using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System
{
    public partial class Contact : Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBranches();
            }
        }

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            BranchGrid.PageIndex = 0;
            BindBranches();
        }

        protected void ClearBtn_Click(object sender, EventArgs e)
        {
            SearchBox.Text = "";
            BranchGrid.PageIndex = 0;
            BindBranches();
        }

        protected void BranchGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BranchGrid.PageIndex = e.NewPageIndex;
            BindBranches();
        }

        private void BindBranches()
        {
            string search = (SearchBox.Text ?? "").Trim();

            // Only active branches are shown. If IsActive holds other words in your data
            // (for example "Open"), add them to the IN list below.
            const string query = @"
                SELECT BranchID,
                       BranchName,
                       CASE WHEN StreetAddress IS NULL OR LTRIM(RTRIM(StreetAddress)) = ''
                                 OR StreetAddress = Address
                            THEN Address
                            ELSE Address + ', ' + StreetAddress
                       END AS FullAddress,
                       ISNULL(Suburb, '') AS Suburb,
                       Province,
                       PhoneNumber
                FROM BRANCH
                WHERE LOWER(LTRIM(RTRIM(IsActive))) IN ('active', 'yes', 'true', '1')
                  AND (@Search = ''
                       OR BranchName    LIKE @Like ESCAPE '\'
                       OR Address       LIKE @Like ESCAPE '\'
                       OR StreetAddress LIKE @Like ESCAPE '\'
                       OR Suburb        LIKE @Like ESCAPE '\'
                       OR Province      LIKE @Like ESCAPE '\')
                ORDER BY BranchName";

            try
            {
                var table = new DataTable();

                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(query, conn))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.VarChar, 50).Value = search;
                    cmd.Parameters.Add("@Like", SqlDbType.VarChar, 120).Value = "%" + EscapeLike(search) + "%";
                    adapter.Fill(table);
                }

                BranchGrid.DataSource = table;
                BranchGrid.DataBind();

                BranchErrorPanel.Visible = false;
                BranchCountText.Text = CountText(table.Rows.Count, search);
            }
            catch (Exception)
            {
                BranchGrid.DataSource = null;
                BranchGrid.DataBind();
                BranchErrorPanel.Visible = true;
                BranchCountText.Text = "";
            }
        }

        // Stops %, _ and [ typed by a visitor from acting as wildcards in the search
        private static string EscapeLike(string value)
        {
            return value.Replace("\\", "\\\\")
                        .Replace("%", "\\%")
                        .Replace("_", "\\_")
                        .Replace("[", "\\[");
        }

        private static string CountText(int count, string search)
        {
            if (count == 0) return "";

            string noun = count == 1 ? "branch" : "branches";
            return search.Length == 0
                ? "Showing all " + count + " " + noun + "."
                : count + " " + noun + " found for \u201C" + System.Web.HttpUtility.HtmlEncode(search) + "\u201D.";
        }
    }
}