using HotelBooking.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class hotel : System.Web.UI.Page
    {
        Classes.Database database;
        Classes.Ratings rating;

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
            
            IMG_Hotel.ImageUrl = hotel.imagePath;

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
                //TODO
            }
        }
    }
}