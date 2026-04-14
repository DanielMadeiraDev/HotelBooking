using HotelBooking.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {   
            if (!IsPostBack)
            {
                LoadFeaturedHotels();
            }
        }

        private void LoadFeaturedHotels()
        {
            Database database = new Database();

            string sql = "SELECT TOP 6 * FROM Hotels ORDER BY Rating DESC";

            DataTable data = database.returnSql(sql);

            RP_Hotels.DataSource = data;
            RP_Hotels.DataBind();
        }

        protected void BT_Search_Click(object sender, EventArgs e)
        {
            string country = TB_Country.Text;
            string checkIn = TB_CheckIn.Text;
            string checkOut = TB_CheckOut.Text;

            Response.Redirect($"search.aspx?country={country}&checkin={checkIn}&checkout={checkOut}");
        }

        protected void BT_View_Command(object sender, CommandEventArgs e)
        {
            int hotelId = Convert.ToInt32(e.CommandArgument);

            Response.Redirect($"Hotel.aspx?id={hotelId}");
        }
    }
}