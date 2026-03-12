using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class dashboard_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if logged in
            if (Session["id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            // Check if banned
            int userId = Convert.ToInt32(Session["id"]);

            Classes.Users user = new Classes.Users();
            int type = user.userType(userId);

            if (type == 0)
            {
                Response.Redirect("banned.aspx");
                return;
            }

            switch (type)
            {
                case 1:
                    PN_User.Visible = true;
                    break;
                case 2:
                    PN_Manager.Visible = true;
                    LoadManagerHotels();
                    break;
                case 3:
                    PN_Admin.Visible = true;
                    LoadAllHotels();
                    LoadUsers();
                    break;
            }
        }

        private void LoadManagerHotels()
        {
            Classes.Hotels hotel = new Classes.Hotels();

            RP_ManagerHotels.DataSource = hotel.GetByManager(Convert.ToInt32(Session["id"]));
            RP_ManagerHotels.DataBind();
        }

        private void LoadAllHotels()
        {
            Classes.Hotels hotel = new Classes.Hotels();

            RP_AllHotels.DataSource = hotel.GetAll();
            RP_AllHotels.DataBind();
        }

        private void LoadUsers()
        {
            Classes.Users user = new Classes.Users();

            RP_Users.DataSource = user.GetAll();
            RP_Users.DataBind();
        }
    }
}