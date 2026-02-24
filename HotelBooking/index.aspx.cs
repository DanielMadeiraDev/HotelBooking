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
    public partial class index1 : System.Web.UI.Page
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

            string sql = "SELECT TOP 6 * FROM Hotels ORDER BY Stars DESC";

            DataTable data = database.returnSql(sql);

            RP_Hotels.DataSource = data;
            RP_Hotels.DataBind();
        }

        protected void BT_Search_Click(object sender, EventArgs e)
        {

        }

        protected void BT_View_Command(object sender, CommandEventArgs e)
        {
            int hotelId = Convert.ToInt32(e.CommandArgument);

            //Response.Redirect($"Hotel.aspx?hotelId={hotelId}");
        }
    }
}