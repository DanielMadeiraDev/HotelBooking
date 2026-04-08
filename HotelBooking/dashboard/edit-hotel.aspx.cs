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

            LB_Message.Visible = false;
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
            Classes.Hotels hotel = new Classes.Hotels();

            int hotelId = GetHotelId();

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
                string folder = Server.MapPath("~/Images/Hotels/");
                string folderPath = folder + hotelId + ".png";

                FU_Image.SaveAs(folderPath);
            }

            if (!FU_Image.FileName.EndsWith(".png"))
            {
                LB_Message.Visible = true;
                LB_Message.Text = "Only .png images allowed.";
                return;
            }

            hotel.Update();

            Response.Redirect("/dashboard.aspx");
        }
    }
}