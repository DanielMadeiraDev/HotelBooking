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
                Response.Redirect("login.asxp");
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

            hotel.managerId = Convert.ToInt32(Session["id"]);
            hotel.name = TB_Name.Text;
            hotel.country = TB_Country.Text;
            hotel.stars = Convert.ToInt32(TB_Stars.Text);
            hotel.price = Convert.ToInt32(TB_Price.Text);

            hotel.Create();

            

            if (FU_Image.HasFile)
            {
                string folder = Server.MapPath("~/Images/hotels/");
                string path = folder + hotel.id + ".png";

                FU_Image.SaveAs(path);
            }

            hotel.imagePath = "/Images/hotels/" + hotel.id + ".png";
            hotel.Update();

            Response.Redirect("/dashboard.aspx");
        }
    }
}