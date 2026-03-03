using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BT_Register_Click(object sender, EventArgs e)
        {
            try
            {
                string name = TB_Name.Text.Trim();
                if (name.Length < 3)
                {
                    throw new Exception("Name must be at least 3 characters long.");
                }

                string email = TB_Email.Text.Trim();
                if (email == string.Empty || email.Contains("@") == false)
                {
                    throw new Exception("Please enter a valid email address.");
                }

                string password = TB_Password.Text.Trim();
                if (password.Length < 8)
                {
                    throw new Exception("Password must be at least 8 characters long.");
                }

                int type = 1; // Regular user

                Classes.Users user = new Classes.Users();
                user.name = name;
                user.email = email;
                user.password = password;
                user.type = type;
                user.salt = new Random().Next(9999); // isto devia estar no server side, nao no client side

                user.Add();

                Response.Redirect("index.aspx");
            } catch(Exception error)
            {
                PN_Error.Visible = true;
                LB_Error.Text = error.ToString();
            }
        }
    }
}