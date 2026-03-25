using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HotelBooking.Classes
{
    public class Hotels
    {
        Database database;

        public int id;
        public int managerId;
        public string name;
        public string country;
        public int stars;
        public decimal rating;
        public string imagePath;
        public int active;
        public decimal price;

        public Hotels()
        {
            database = new Database();
        }
        public bool GetHotel(int hotelId)
        {
            string sql = "SELECT * FROM hotels WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = hotelId}
            };

            DataTable data = database.returnSql(sql, parameters);

            if (data.Rows.Count == 0)
            {
                return false; 
            }

            DataRow row = data.Rows[0];

            id = Convert.ToInt32(row["id"]);
            managerId = Convert.ToInt32(row["managerId"]);
            name = row["name"].ToString();
            country = row["country"].ToString();
            stars = Convert.ToInt32(row["stars"]);
            rating = Convert.ToDecimal(row["rating"]);
            imagePath = row["imagePath"].ToString();
            active = Convert.ToInt32(row["active"]);
            price = Convert.ToDecimal(row["price"]);

            return true;
        }

        // to add the image you need to use the update method becase of the id
        public int Create()
        {
            string sql = @"INSERT INTO Hotels (managerId, name, country, stars, price, imagePath) OUTPUT INSERTED.id VALUES (@managerId, @name, @country, @stars, @price, '')";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@managerId", SqlDbType = System.Data.SqlDbType.Int, Value = managerId},
                new SqlParameter() {ParameterName = "@name", SqlDbType = System.Data.SqlDbType.VarChar, Value = name},
                new SqlParameter() {ParameterName = "@country", SqlDbType = System.Data.SqlDbType.VarChar, Value = country},
                new SqlParameter() {ParameterName = "@stars", SqlDbType = System.Data.SqlDbType.Int, Value = stars},
                new SqlParameter() {ParameterName = "@price", SqlDbType = System.Data.SqlDbType.Money, Value = price}
            };

            return database.executeAndReturnSql(sql, parameters);
        }

        public void Update()
        {
            string sql = @"UPDATE Hotels SET name = @name, country = @country, stars = @stars, price = @price, imagePath = @imagePath WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@name", SqlDbType = System.Data.SqlDbType.VarChar, Value = name},
                new SqlParameter() {ParameterName = "@country", SqlDbType = System.Data.SqlDbType.VarChar, Value = country},
                new SqlParameter() {ParameterName = "@stars", SqlDbType = System.Data.SqlDbType.Int, Value = stars},
                new SqlParameter() {ParameterName = "@price", SqlDbType = System.Data.SqlDbType.Money, Value = price},
                new SqlParameter() {ParameterName = "@imagePath", SqlDbType = System.Data.SqlDbType.VarChar, Value = imagePath},
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            database.executeSql(sql, parameters);
        }

        public void UpdateImage(int id, string imagePath)
        {
            string sql = "UPDATE Hotels SET ImagePath = @ImagePath WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@ImagePath", SqlDbType = System.Data.SqlDbType.VarChar, Value = imagePath},
                new SqlParameter() {ParameterName = "id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            database.executeSql(sql, parameters);
        }

        public DataTable SearchByCountry(string country)
        {
            string sql = "SELECT * FROM Hotels WHERE active = 1 AND country LIKE @country";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@country", SqlDbType = System.Data.SqlDbType.VarChar, Value = country}
            };

            return database.returnSql(sql, parameters);
        }

        public DataTable GetAll()
        {
            string sql = "SELECT * FROM Hotels WHERE active = 1";

            return database.returnSql(sql);
        }

        public DataTable GetByManager(int managerId)
        {
            string sql = "SELECT * FROM Hotels WHERE managerId = @managerId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@managerId", SqlDbType = System.Data.SqlDbType.Int, Value = managerId}
            };

            return database.returnSql(sql, parameters);
        }
    }
}