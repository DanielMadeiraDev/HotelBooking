using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class hotels : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHotels();
            }
        }

        private void LoadHotels()
        {
            Classes.Hotels hotel = new Classes.Hotels();

            RP_Hotels.DataSource = hotel.GetAll();
            RP_Hotels.DataBind();
        }
    }
}