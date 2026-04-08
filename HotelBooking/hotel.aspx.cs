using HotelBooking.Classes;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class hotel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHotel();
                LoadRatings(GetHotelId());
            }

            if (Session["id"] == null)
            {
                ReviewForm.Visible = false;
            }
            else
            {
                int userId = Convert.ToInt32(Session["id"]);

                Classes.Ratings rating = new Classes.Ratings();

                if (rating.UserAlreadyLeftRating(userId, GetHotelId()))
                {
                    ReviewForm.Visible = false;
                }

                Classes.Users user = new Classes.Users();

                if (user.userType(userId) == 0)
                {
                    Response.Redirect("banned.aspx");
                    return;
                }
            }

            LB_BookingMessage.Visible = false;
        }

        private int GetHotelId()
        {
            int id;

            if (Request.QueryString["id"] == null || !int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("index.aspx");
                return -1;
            }

            return id;
        }

        private void LoadHotel()
        {
            int id = GetHotelId();

            Classes.Hotels hotel = new Classes.Hotels();
            
            if (!hotel.GetHotel(id))
            {
                Response.Redirect("index.aspx");
                return;
            }

            LB_Name.Text = hotel.name;
            LB_Country.Text = hotel.country;
            LB_Stars.Text = new string('★', hotel.stars);
            LB_Price.Text = "From " + hotel.singlePrice.ToString("F2") + "€/night";

            if (hotel.rating > 0)
            {
                LB_Rating.Text = "Rating - " + String.Format("{0:0.0}", hotel.rating);
            } else
            {
                LB_Rating.Text = "Rating - No Ratings Yet";
            }
            
            IMG_Hotel.ImageUrl = hotel.imagePath;

            Page.Title = hotel.name + " - HotelBooking";

        }
        
        private void LoadRatings(int hotelId)
        {
            Classes.Ratings rating = new Ratings();

            RP_Ratings.DataSource = rating.GetRatingByHotel(hotelId);
            RP_Ratings.DataBind();
        }
        protected void BT_SubmitRating_Click(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            Ratings rating = new Ratings();

            rating.userId = Convert.ToInt32(Session["id"]);
            rating.hotelId = GetHotelId();
            rating.rating = Convert.ToInt32(DDL_Rating.SelectedValue);
            rating.content = TB_Review.Text;

            rating.Create();

            Response.Redirect(Request.RawUrl);

            //TODO: Modify the overall rating of the hotel after a new rating is added
        }

        protected void BT_Book_Click(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            DateTime checkIn = Convert.ToDateTime(TB_CheckIn.Text);
            DateTime checkOut = Convert.ToDateTime(TB_CheckOut.Text);

            if (checkOut <= checkIn)
            {
                LB_BookingMessage.CssClass = "block mt-3 px-6 py-3 rounded-lg bg-red-500/20 border border-red-500";
                LB_BookingMessage.Text = "Check-out date must be after Check-in";
                LB_BookingMessage.Visible = true;
                return;
            }

            string roomType = DDL_RoomType.SelectedValue;

            Hotels hotel = new Hotels();
            hotel.GetHotel(GetHotelId());

            int available = hotel.GetAvailableRooms(GetHotelId(), roomType, checkIn, checkOut);

            if (available <= 0)
            {
                LB_BookingMessage.CssClass = "block mt-3 px-6 py-3 rounded-lg bg-red-500/20 border border-red-500";
                LB_BookingMessage.Text = "No rooms available for selected dates";
                LB_BookingMessage.Visible = true;
                return;
            }

            int nights = (checkOut - checkIn).Days;
            decimal pricePerNight = hotel.GetRoomPrice(roomType);
            decimal totalPrice = pricePerNight * nights;

            Bookings booking = new Bookings();

            booking.userId = Convert.ToInt32(Session["id"]);
            booking.hotelId = GetHotelId();
            booking.checkIn = checkIn;
            booking.checkOut = checkOut;
            booking.price = totalPrice;
            booking.roomType = roomType;

            booking.Create();
            hotel.DecreaseRoom(GetHotelId(), roomType);

            LB_BookingMessage.CssClass = "block mt-3 px-6 py-3 rounded-lg bg-white/20 border border-white";
            LB_BookingMessage.Text = "Successfully booked!";
            LB_BookingMessage.Visible = true;
        }
    }
}