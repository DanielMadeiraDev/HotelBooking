using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class bookings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadBookings();
            }
        }

        private void LoadBookings()
        {
            Classes.Bookings booking = new Classes.Bookings();

            RP_Bookings.DataSource = booking.GetBookingsByUser(Convert.ToInt32(Session["id"]));
            RP_Bookings.DataBind();
        }
    }
}