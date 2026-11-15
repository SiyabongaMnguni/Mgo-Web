using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System
{
    public partial class MemberMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
            }
        }
        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Account/Login.aspx");
        }
        protected string HomeUrl
        {
            get
            {
                return ResolveUrl(StaffSession.IsManager
                    ? "~/ManagerOperations/ManagerBoard.aspx"
                    : "~/MemberOperations/MemberDashboard.aspx");
            }
        }
    }
}