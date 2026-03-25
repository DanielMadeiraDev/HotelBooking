using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HotelBooking.Classes
{
    public class Ratings
    {
        Database database = new Database();

        public int id;
        public int userId;
        public int hotelId;
        public int rating;
        public string content;

        public Ratings()
        {
            Database database = new Database();
        }

        public void Create()
        {
            string sql = @"INSERT INTO Ratings (userId, hotelId, rating, content) VALUES (@userId, @hotelId, @rating, @content)";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName = "@userId", SqlDbType = System.Data.SqlDbType.Int, Value = userId },
                new SqlParameter() { ParameterName = "@hotelId", SqlDbType = System.Data.SqlDbType.Int, Value = hotelId },
                new SqlParameter() { ParameterName = "@rating", SqlDbType = System.Data.SqlDbType.Int, Value = rating },
                new SqlParameter() { ParameterName = "@content", SqlDbType = System.Data.SqlDbType.VarChar, Value = content }
            };

            database.executeSql(sql, parameters);

            UpdateHotelRating(hotelId);
        }

        public void UpdateHotelRating(int hotelId)
        {
            string sql = "SELECT AVG(CAST(rating AS DECIMAL(10, 2))) AS avgRating FROM Ratings WHERE hotelId = @hotelId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@hotelId", SqlDbType = System.Data.SqlDbType.Int, Value = hotelId }
            };

            DataTable data = database.returnSql(sql, parameters);

            decimal avgRating = 0;

            if (data.Rows.Count > 0 && data.Rows[0]["avgRating"] != DBNull.Value)
            {
                avgRating = Convert.ToDecimal(data.Rows[0]["avgRating"]);
            }

            string updateSql = "UPDATE Hotels SET rating = @rating WHERE id = @hotelId";

            List<SqlParameter> updateParameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "rating", SqlDbType = System.Data.SqlDbType.Decimal, Value = avgRating },
                new SqlParameter() {ParameterName = "hotelId", SqlDbType = System.Data.SqlDbType.Int, Value = hotelId }
            };

            database.executeSql(updateSql, updateParameters);
        }

        public DataTable GetRatingByHotel(int hotelId)
        {
            string sql = @"SELECT Ratings.rating, Ratings.content, Users.name FROM Ratings INNER JOIN Users ON Ratings.userId = Users.id WHERE hotelId = @hotelId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName = "@hotelId", SqlDbType = System.Data.SqlDbType.Int, Value = hotelId }
            };

            return database.returnSql(sql, parameters);
        }

        public bool UserAlreadyLeftRating(int userId, int hotelId)
        {
            string sql = "SELECT COUNT(*) FROM Ratings WHERE userId = @userId AND hotelId = @hotelId";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName = "@userId", SqlDbType = System.Data.SqlDbType.Int, Value = userId },
                new SqlParameter() { ParameterName = "@hotelId", SqlDbType = System.Data.SqlDbType.Int, Value = hotelId }
            };

            DataTable data = database.returnSql(sql, parameters);

            int count = Convert.ToInt32(data.Rows[0][0]);

            return count > 0;
        }
    }
}