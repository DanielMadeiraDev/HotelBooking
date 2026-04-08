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

        public int singleRooms;
        public int doubleRooms;
        public int suiteRooms;

        public decimal singlePrice;
        public decimal doublePrice;
        public decimal suitePrice;

        public Hotels()
        {
            database = new Database();
        }
        public bool GetHotel(int hotelId)
        {
            string sql = "SELECT * FROM Hotels WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@id", hotelId)
            };

            DataTable data = database.returnSql(sql, parameters);

            if (data.Rows.Count == 0)
                return false;

            DataRow row = data.Rows[0];

            id = Convert.ToInt32(row["id"]);
            managerId = Convert.ToInt32(row["managerId"]);
            name = row["name"].ToString();
            country = row["country"].ToString();
            stars = Convert.ToInt32(row["stars"]);
            rating = Convert.ToDecimal(row["rating"]);
            imagePath = row["imagePath"].ToString();
            active = Convert.ToInt32(row["active"]);

            singleRooms = Convert.ToInt32(row["singleRooms"]);
            doubleRooms = Convert.ToInt32(row["doubleRooms"]);
            suiteRooms = Convert.ToInt32(row["suiteRooms"]);

            singlePrice = Convert.ToDecimal(row["singlePrice"]);
            doublePrice = Convert.ToDecimal(row["doublePrice"]);
            suitePrice = Convert.ToDecimal(row["suitePrice"]);

            return true;
        }

        // to add the image we need to use the update method becase of the id
        public int Create()
        {
            string sql = @"INSERT INTO Hotels (managerId, name, country, stars, singleRooms, singlePrice, doubleRooms, doublePrice, suiteRooms, suitePrice, imagePath) OUTPUT INSERTED.id VALUES (@managerId, @name, @country, @stars, @singleRooms, @singlePrice, @doubleRooms, @doublePrice, @suiteRooms, @suitePrice, '')";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@managerId", SqlDbType = System.Data.SqlDbType.Int, Value = managerId},
                new SqlParameter() {ParameterName = "@name", SqlDbType = System.Data.SqlDbType.VarChar, Value = name},
                new SqlParameter() {ParameterName = "@country", SqlDbType = System.Data.SqlDbType.VarChar, Value = country},
                new SqlParameter() {ParameterName = "@stars", SqlDbType = System.Data.SqlDbType.Int, Value = stars},
                new SqlParameter() {ParameterName = "@singleRooms", SqlDbType = System.Data.SqlDbType.Int, Value = singleRooms},
                new SqlParameter() {ParameterName = "@singlePrice", SqlDbType = System.Data.SqlDbType.Money, Value = singlePrice},
                new SqlParameter() {ParameterName = "@doubleRooms", SqlDbType = System.Data.SqlDbType.Int, Value = doubleRooms},
                new SqlParameter() {ParameterName = "@doublePrice", SqlDbType = System.Data.SqlDbType.Money, Value = doublePrice},
                new SqlParameter() {ParameterName = "@suiteRooms", SqlDbType = System.Data.SqlDbType.Int, Value = suiteRooms},
                new SqlParameter() {ParameterName = "@suitePrice", SqlDbType = System.Data.SqlDbType.Money, Value = suitePrice}
            };

            return database.executeAndReturnSql(sql, parameters);
        }

        public void Update()
        {
            string sql = @"UPDATE Hotels SET name = @name, country = @country, stars = @stars, imagePath = @imagePath,singleRooms = @singleRooms,doubleRooms = @doubleRooms,suiteRooms = @suiteRooms,singlePrice = @singlePrice,doublePrice = @doublePrice,suitePrice = @suitePriceWHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@name", SqlDbType = System.Data.SqlDbType.VarChar, Value = name},
                new SqlParameter() {ParameterName = "@country", SqlDbType = System.Data.SqlDbType.VarChar, Value = country},
                new SqlParameter() { ParameterName = "@stars", SqlDbType = System.Data.SqlDbType.VarChar, Value = stars },
                new SqlParameter() { ParameterName = "@imagePath", SqlDbType = System.Data.SqlDbType.VarChar, Value = imagePath },
                new SqlParameter() { ParameterName = "@id", SqlDbType = System.Data.SqlDbType.VarChar, Value = id },
                new SqlParameter() {ParameterName = "@singleRooms", SqlDbType = System.Data.SqlDbType.Int, Value = singleRooms},
                new SqlParameter() {ParameterName = "@singlePrice", SqlDbType = System.Data.SqlDbType.Money, Value = singlePrice},
                new SqlParameter() {ParameterName = "@doubleRooms", SqlDbType = System.Data.SqlDbType.Int, Value = doubleRooms},
                new SqlParameter() {ParameterName = "@doublePrice", SqlDbType = System.Data.SqlDbType.Money, Value = doublePrice},
                new SqlParameter() {ParameterName = "@suiteRooms", SqlDbType = System.Data.SqlDbType.Int, Value = suiteRooms},
                new SqlParameter() {ParameterName = "@suitePrice", SqlDbType = System.Data.SqlDbType.Money, Value = suitePrice}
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

        public void IncreaseRoom(int hotelId, string roomType)
        {
            string column = "";

            if (roomType == "single")
            {
                column = "singleRooms";
            }
            else if (roomType == "double")
            {
                column = "doubleRooms";
            }
            else if (roomType == "suite")
            {
                column = "suiteRooms";
            }

            string sql = $"UPDATE Hotels SET {column} = {column} + 1 WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName = "@id", SqlDbType = SqlDbType.Int, Value = hotelId }
            };

            database.executeSql(sql, parameters);
        }

        public void DecreaseRoom(int hotelId, string roomType)
        {
            string column = "";

            if (roomType == "single")
            {
                column = "singleRooms";
            }
            else if (roomType == "double")
            {
                column = "doubleRooms";
            }
            else if (roomType == "suite")
            {
                column = "suiteRooms";
            }

            string sql = $"UPDATE Hotels SET {column} = {column} - 1 WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName = "@id", SqlDbType = SqlDbType.Int, Value = hotelId }
            };

            database.executeSql(sql, parameters);
        }

        public DataTable SearchByCountry(string country)
        {
            string sql = "SELECT * FROM Hotels WHERE active = 1 AND country LIKE @country";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@country", SqlDbType = System.Data.SqlDbType.VarChar, Value = "%" + country + "%"},
            };

            return database.returnSql(sql, parameters);
        }

        public DataTable GetAll()
        {
            string sql = "SELECT * FROM Hotels WHERE active = 1";

            return database.returnSql(sql);
        }

        public int GetAvailableRooms(int hotelId, string roomType, DateTime checkIn, DateTime checkOut)
        {
            int totalRooms = 0;

            if (roomType == "single") totalRooms = singleRooms;
            if (roomType == "double") totalRooms = doubleRooms;
            if (roomType == "suite") totalRooms = suiteRooms;

            string sql = @"SELECT COUNT(*) FROM Bookings WHERE hotelId = @hotelId AND roomType = @roomType AND NOT (checkOut <= @checkIn OR checkIn >= @checkOut)";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@hotelId", hotelId),
                new SqlParameter("@roomType", roomType),
                new SqlParameter("@checkIn", checkIn),
                new SqlParameter("@checkOut", checkOut)
            };

            int booked = Convert.ToInt32(database.returnSql(sql, parameters).Rows[0][0]);

            return totalRooms - booked;
        }

        public decimal GetRoomPrice(string roomType)
        {
            if (roomType == "single") 
            {
                return singlePrice;
            } 

            if (roomType == "double")
            {
                return doublePrice;
            }

            if (roomType == "suite")
            {
                return suitePrice;
            }

            return 0;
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