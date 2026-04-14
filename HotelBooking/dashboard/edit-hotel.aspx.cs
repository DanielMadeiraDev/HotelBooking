using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking.dashboard
{
    public partial class edit_hotel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadHotel();
            }

            int type = Convert.ToInt32(Session["type"]);

            if (type != 2 && type != 3)
            {
                Response.Redirect("/index.aspx");
                return;
            }
        }

        private int GetHotelId()
        {
            int id;

            if (Request.QueryString["id"] == null || !int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("/dashboard.aspx");
                return -1;
            }

            return id;
        }

        private void LoadHotel()
        {
            Classes.Hotels hotel = new Classes.Hotels();

            if (!hotel.GetHotel(GetHotelId()))
            {
                Response.Redirect("/dashboard.aspx");
                return;
            }

            TB_Name.Text = hotel.name;
            TB_ManagerId.Text = hotel.managerId.ToString();
            TB_Country.Text = hotel.country;
            TB_Stars.Text = hotel.stars.ToString();

            TB_SingleRooms.Text = hotel.singleRooms.ToString();
            TB_DoubleRooms.Text = hotel.doubleRooms.ToString();
            TB_SuiteRooms.Text = hotel.suiteRooms.ToString();

            TB_SinglePrice.Text = hotel.singlePrice.ToString();
            TB_DoublePrice.Text = hotel.doublePrice.ToString();
            TB_SuitePrice.Text = hotel.suitePrice.ToString();
        }

        protected void BT_Save_Click(object sender, EventArgs e)
        {
            LB_Error.Text = "";
            LB_Error.CssClass = "block w-full mt-3 px-6 py-3 rounded-lg bg-red-500/20 border border-red-500 text-center";

            int managerId, stars, singleRooms, doubleRooms, suiteRooms;
            decimal singlePrice, doublePrice, suitePrice;

            if (string.IsNullOrWhiteSpace(TB_Name.Text))
            {
                LB_Error.Text = "Name is required.";
                return;
            }

            if (!int.TryParse(TB_ManagerId.Text, out managerId))
            {
                LB_Error.Text = "Invalid Manager ID.";
                return;
            }

            if (string.IsNullOrWhiteSpace(TB_Country.Text))
            {
                LB_Error.Text = "Country is required.";
                return;
            }

            if (!int.TryParse(TB_Stars.Text, out stars) || stars < 1 || stars > 5)
            {
                LB_Error.Text = "Stars must be between 1 and 5.";
                return;
            }

            if (!int.TryParse(TB_SingleRooms.Text, out singleRooms) || singleRooms < 0)
            {
                LB_Error.Text = "Invalid number of single rooms.";
                return;
            }

            if (!int.TryParse(TB_DoubleRooms.Text, out doubleRooms) || doubleRooms < 0)
            {
                LB_Error.Text = "Invalid number of double rooms.";
                return;
            }

            if (!int.TryParse(TB_SuiteRooms.Text, out suiteRooms) || suiteRooms < 0)
            {
                LB_Error.Text = "Invalid number of suites.";
                return;
            }

            if (singleRooms == 0 && doubleRooms == 0 && suiteRooms == 0)
            {
                LB_Error.Text = "Hotel must have at least one room.";
                return;
            }

            if (!decimal.TryParse(TB_SinglePrice.Text, out singlePrice) || singlePrice < 0)
            {
                LB_Error.Text = "Invalid single room price.";
                return;
            }

            if (!decimal.TryParse(TB_DoublePrice.Text, out doublePrice) || doublePrice < 0)
            {
                LB_Error.Text = "Invalid double room price.";
                return;
            }

            if (!decimal.TryParse(TB_SuitePrice.Text, out suitePrice) || suitePrice < 0)
            {
                LB_Error.Text = "Invalid suite price.";
                return;
            }

            int hotelId = GetHotelId();

            Classes.Hotels hotel = new Classes.Hotels();

            hotel.id = hotelId;
            hotel.name = TB_Name.Text;
            hotel.managerId = Convert.ToInt32(TB_ManagerId.Text);
            hotel.country = TB_Country.Text;
            hotel.stars = Convert.ToInt32(TB_Stars.Text);
            hotel.singleRooms = Convert.ToInt32(TB_SingleRooms.Text);
            hotel.doubleRooms = Convert.ToInt32(TB_DoubleRooms.Text);
            hotel.suiteRooms = Convert.ToInt32(TB_SuiteRooms.Text);
            hotel.singlePrice = Convert.ToDecimal(TB_SinglePrice.Text);
            hotel.doublePrice = Convert.ToDecimal(TB_DoublePrice.Text);
            hotel.suitePrice = Convert.ToDecimal(TB_SuitePrice.Text);
            hotel.imagePath = "/Images/Hotels/" + hotelId + ".png";

            if (FU_Image.HasFile)
            {
                if (!FU_Image.FileName.ToLower().EndsWith(".png"))
                {
                    LB_Error.Text = "Only .png images allowed.";
                    return;
                }

                string folder = Server.MapPath("~/Images/Hotels/");
                string path = folder + hotelId + ".png";

                FU_Image.SaveAs(path);
            }

            hotel.Update();

            Response.Redirect("/dashboard.aspx");
        }
    }
}