using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class banned : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if the user is logged in
            if (Session["id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            // Check if is actually banned
            int userId = Convert.ToInt32(Session["id"]);

            Classes.Users user = new Classes.Users();
            int type = user.userType(userId);

            if (type != 0)
            {
                Response.Redirect("index.aspx");
                return;
            }
        }
    }
}