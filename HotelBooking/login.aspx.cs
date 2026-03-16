using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BT_Login_Click(object sender, EventArgs e)
        {
            if (TB_Email.Text == "" || TB_Password.Text == "")
            {
                LB_Error.Text = "Please fill in all fields.";
                LB_Error.Visible = true;
                return;
            }

            Classes.Users user = new Classes.Users();
            user.email = TB_Email.Text;
            user.password = TB_Password.Text;

            if (user.verifyLogin() == false)
            {
                LB_Error.Text = "Incorrect email or password.";
                PN_Error.Visible = true;
                return;
            }

            Session["email"] = user.email;
            Session["type"] = user.type;
            Session["id"] = user.id;
            Session["name"] = user.name;

            switch (user.type)
            {
                case 0:
                    Response.Redirect("banned.aspx");
                    break;
                case 1:
                    Response.Redirect("index.aspx");
                    break;
                case 2:
                    Response.Redirect("dashboard.aspx");
                    break;
                case 3:
                    Response.Redirect("dashboard.aspx");
                    break;
            }
        }
    }
}