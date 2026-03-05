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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHotel();
            }
        }

        private void LoadHotel()
        {
            if (Request.QueryString["id"] == null)
            {
                Response.Redirect("index.aspx");
                return;
            }

            int id;

            // Check if the id is a valid int
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("index.aspx");
                return;
            }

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
    }
}