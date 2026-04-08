using HotelBooking.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking.dashboard
{
    public partial class hotel_bookings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("../login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["id"]);

            Users user = new Users();

            if (user.userType(userId) != 2)
            {
                Response.Redirect("../index.aspx");
                return;
            }

            int hotelId = GetHotelId();

            Classes.Hotels hotel = new Classes.Hotels();

            if (!hotel.GetHotel(hotelId) || hotel.managerId != userId)
            {
                Response.Redirect("../dashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadBookings();
            }
        }

        private int GetHotelId()
        {
            int id;

            if (Request.QueryString["id"] == null || !int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("dashboard.aspx");
                return -1;
            }

            return id;
        }

        private void LoadBookings()
        {
            Classes.Bookings booking = new Classes.Bookings();

            RP_HotelBookings.DataSource = booking.GetBookingsByHotel(GetHotelId());
            RP_HotelBookings.DataBind();
        }

        protected void BT_Delete_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            var item = (RepeaterItem)btn.NamingContainer;

            int bookingId = Convert.ToInt32(((HiddenField)item.FindControl("HF_BookingId")).Value);
            string roomType = ((HiddenField)item.FindControl("HF_RoomType")).Value;

            int hotelId = GetHotelId();

            Hotels hotel = new Hotels();
            hotel.id = hotelId;
            hotel.IncreaseRoom(GetHotelId(), roomType);

            Bookings booking = new Bookings();
            booking.Delete(bookingId);

            Response.Redirect(Request.RawUrl);
        }
    }
}