using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HotelBooking
{
    public partial class search : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadResults();
            }
        }

        private void loadResults()
        {
            string country = Request.QueryString["country"];
            string checkInQuery = Request.QueryString["checkin"];
            string checkOutQuery = Request.QueryString["checkout"];

            if (string.IsNullOrEmpty(country) || string.IsNullOrEmpty(checkInQuery) || string.IsNullOrEmpty(checkOutQuery))
            {
                LB_Info.Text = "Please fill all the fields.";
                return;
            }

            DateTime checkIn = Convert.ToDateTime(checkInQuery);
            DateTime checkOut = Convert.ToDateTime(checkOutQuery);

            if (checkOut <= checkIn)
            {
                LB_Info.Text = "Invalid dates";
                return;
            }

            int nights = (checkOut -  checkIn).Days;

            LB_Info.Text = "Results in " + country + " for " + nights + " night(s)";

            Classes.Hotels hotel = new Classes.Hotels();

            DataTable data = hotel.SearchByCountry(country);

            if (data.Rows.Count == 0)
            {
                LB_Info.Text = "No results found.";
                return; 
            }

            data.Columns.Add("totalPrice", typeof(decimal)); // adicionar uma culuna nova

            foreach (DataRow row in data.Rows)
            {
                decimal single = Convert.ToDecimal(row["singlePrice"]);
                decimal dbl = Convert.ToDecimal(row["doublePrice"]);
                decimal suite = Convert.ToDecimal(row["suitePrice"]);

                decimal cheapest = Math.Min(single, Math.Min(dbl, suite));

                row["totalPrice"] = cheapest * nights;
            }

            RP_Results.DataSource = data;
            RP_Results.DataBind();
        }

        protected void BT_View_Command(object sender, CommandEventArgs e)
        {
            int hotelId = Convert.ToInt32(e.CommandArgument);

            Response.Redirect($"Hotel.aspx?id={hotelId}");
        }
    }
}