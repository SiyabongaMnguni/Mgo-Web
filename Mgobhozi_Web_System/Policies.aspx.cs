using System;
using System.Configuration;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace Mgobhozi_Web_System
{
    public partial class Policies : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPolicies();
            }
        }

        private void BindPolicies()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT PolicyTypeID, PolicyName, PolicyTypeDescription, 
                                         PolicyPrice, CoverAmount, MaximumDependents 
                                  FROM PolicyType 
                                  ORDER BY PolicyPrice ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    PoliciesRepeater.DataSource = dt;
                    PoliciesRepeater.DataBind();
                }
            }
        }
    }
}