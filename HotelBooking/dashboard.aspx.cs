using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class dashboard_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if logged in
            if (Session["id"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            // Check if banned
            int userId = Convert.ToInt32(Session["id"]);

            Classes.Users user = new Classes.Users();
            int type = user.userType(userId);

            if (type == 0)
            {
                Response.Redirect("banned.aspx");
                return;
            }

            switch (type)
            {
                case 1:
                    PN_User.Visible = true;
                    break;
                case 2:
                    PN_Manager.Visible = true;
                    LoadManagerHotels();
                    break;
                case 3:
                    PN_Admin.Visible = true;
                    LoadAllHotels();
                    LoadUsers();
                    break;
            }

            if (!IsPostBack)
            {
                ViewState["page"] = 1;
                LoadUsers();
            } 
            else
            {
                LoadUsers(TB_SearchUser.Text.Trim());
            }
        }

        private void LoadManagerHotels()
        {
            Classes.Hotels hotel = new Classes.Hotels();

            RP_ManagerHotels.DataSource = hotel.GetByManager(Convert.ToInt32(Session["id"]));
            RP_ManagerHotels.DataBind();
        }

        private void LoadAllHotels()
        {
            Classes.Hotels hotel = new Classes.Hotels();

            RP_AllHotels.DataSource = hotel.GetAll();
            RP_AllHotels.DataBind();
        }

        private void LoadUsers(string search = "")
        {
            int page = ViewState["page"] != null ? (int)ViewState["page"] : 1;
            int pageSize = 10;

            Classes.Users user = new Classes.Users();

            var data = user.GetUsers(search, page, pageSize);

            RP_Users.DataSource = data;
            RP_Users.DataBind();

            LB_Page.Text = "Page " + page;

            BT_Prev.Enabled = page > 1;

            BT_Next.Enabled = data.Rows.Count == pageSize;
        }

        protected void BT_Prev_Click(object sender, EventArgs e)
        {
            int page = (int)ViewState["page"];

            if (page > 1)
            {
                ViewState["page"] = page - 1;
            }

            LoadUsers(TB_SearchUser.Text.Trim());
        }

        protected void BT_Next_Click(object sender, EventArgs e)
        {
            ViewState["page"] = (int)ViewState["page"] + 1;
            LoadUsers(TB_SearchUser.Text.Trim());
        }

        protected void TB_SearchUser_TextChanged(object sender, EventArgs e)
        {
            LoadUsers(TB_SearchUser.Text.Trim());
        }

        protected void BT_BanUser_Click(object sender, EventArgs e)
        {
            LinkButton button = (LinkButton)sender;
            RepeaterItem item = (RepeaterItem)button.NamingContainer;
            HiddenField hf = (HiddenField)item.FindControl("HF_UserId");

            int userId = Convert.ToInt32(hf.Value);

            Classes.Users user = new Classes.Users();
            user.activateOrDeactivateUser(userId);

            LoadUsers();
        }

        protected void BT_SwitchType_Click(object sender, EventArgs e)
        {
            LinkButton button = (LinkButton)sender;
            RepeaterItem item = (RepeaterItem)button.NamingContainer;

            HiddenField hf = (HiddenField)item.FindControl("HF_UserId");
            int userId = Convert.ToInt32(hf.Value);

            Classes.Users user = new Classes.Users();
            user.ToggleManager(userId);

            LoadUsers();
        }
    }
}