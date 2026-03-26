using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking.dashboard
{
    public partial class edit_profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if logged in
            if (Session["id"] == null)
            {
                Response.Redirect("/login.aspx");
                return;
            }

            // Check if banned
            int userId = Convert.ToInt32(Session["id"]);

            Classes.Users user = new Classes.Users();
            int type = user.userType(userId);

            if (type == 0)
            {
                Response.Redirect("/banned.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUser();
            }
        }

        private void LoadUser()
        {
            Classes.Users user = new Classes.Users();

            DataTable data = user.returnUserData(Convert.ToInt32(Session["id"]));

            if (data == null)
            {
                return;
            }

            TB_Email.Text = data.Rows[0]["email"].ToString();
            TB_Name.Text = data.Rows[0]["name"].ToString();
        }

        protected void BT_Save_Click(object sender, EventArgs e)
        {
            try
            {
                Classes.Users user = new Classes.Users();

                if (String.IsNullOrEmpty(TB_Email.Text) || String.IsNullOrEmpty(TB_Name.Text))
                {
                    throw new Exception("The Email and Name fields cannot be empty");
                }

                user.id = Convert.ToInt32(Session["id"]);
                user.name = TB_Name.Text;
                user.email = TB_Email.Text;

                Session["name"] = user.name;
                Session["email"] = user.email;

                user.updateUser();

                if (TB_Password.Text != "")
                {
                    user.updatePassword(TB_Password.Text);
                }

                LB_Error.CssClass = "block mt-3 px-6 py-3 rounded-lg bg-white/20 border border-white";
                LB_Error.Text = "Profile updated successfully";
                LB_Error.Visible = true;
            }
            catch (Exception ex)
            {
                LB_Error.CssClass = "block mt-3 px-6 py-3 rounded-lg bg-red-500/20 border border-red-500";
                LB_Error.Text = "Error updating profile: " + ex.Message;
                LB_Error.Visible = true;
            }
        }
    }
}