using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking.dashboard
{
    public partial class create_hotel : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("/login.aspx");
                return;
            }

            int type = Convert.ToInt32(Session["type"]);

            if (type != 3)
            {
                Response.Redirect("/index.aspx");
                return;
            }
        }

        protected void BT_Create_Click(object sender, EventArgs e)
        {
            Classes.Hotels hotel = new Classes.Hotels();

            hotel.managerId = Convert.ToInt32(TB_ManagerId.Text);
            hotel.name = TB_Name.Text;
            hotel.country = TB_Country.Text;
            hotel.stars = Convert.ToInt32(TB_Stars.Text);
            hotel.singleRooms = Convert.ToInt32(TB_SingleRooms.Text);
            hotel.doubleRooms = Convert.ToInt32(TB_DoubleRooms.Text);
            hotel.suiteRooms = Convert.ToInt32(TB_SuiteRooms.Text);
            hotel.singlePrice = Convert.ToDecimal(TB_SinglePrice.Text);
            hotel.doublePrice = Convert.ToDecimal(TB_DoublePrice.Text);
            hotel.suitePrice = Convert.ToDecimal(TB_SuitePrice.Text);

            int hotelId = hotel.Create();

            if (FU_Image.HasFile)
            {
                string folder = Server.MapPath("~/Images/hotels/");
                string path = folder + hotelId + ".png";

                FU_Image.SaveAs(path);

                hotel.UpdateImage(hotelId, "/Images/Hotels/" + hotelId + ".png");
            }

            Response.Redirect("/dashboard.aspx");
        }
    }
}