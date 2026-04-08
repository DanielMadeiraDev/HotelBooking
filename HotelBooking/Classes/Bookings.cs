using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HotelBooking.Classes
{
    public class Bookings
    {
        Database database;

        public int userId;
        public int hotelId;
        public DateTime checkIn;
        public DateTime checkOut;
        public int numberOfGuests;
        public string roomType;
        public decimal price;

        public Bookings()
        {
            database = new Database();
        }

        public DataTable GetBookingsByUser(int userId)
        {
            string sql = @"SELECT b.id, h.name AS HotelName, h.imagePath, b.checkIn, b.checkOut, b.numberOfGuests, b.price, b.roomType FROM Bookings AS b INNER JOIN Hotels AS h ON b.hotelId = h.id WHERE b.userId = @userId ORDER BY b.checkIn DESC";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@userId", SqlDbType = System.Data.SqlDbType.Int, Value = userId},
            };

            return database.returnSql(sql, parameters);
        }

        public DataTable GetBookingsByHotel(int hotelId)
        {
            string sql = @"SELECT b.id, b.checkIn, b.checkOut, b.price, b.roomType, u.name AS userName FROM Bookings b INNER JOIN Users u ON b.userId = u.id WHERE b.hotelId = @hotelId ORDER BY b.checkIn DESC";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName = "@hotelId", SqlDbType = SqlDbType.Int, Value = hotelId }
            };

            return database.returnSql(sql, parameters);
        }

        public void Create()
        {
            string sql = @"INSERT INTO Bookings (userId, hotelId, checkIn, checkOut, numberOfGuests, price, roomType) VALUES(@userId, @hotelId, @checkIn, @checkOut, @guests, @price, @roomType)";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@userId", SqlDbType = System.Data.SqlDbType.Int, Value = userId},
                new SqlParameter() {ParameterName = "@hotelId", SqlDbType = System.Data.SqlDbType.Int, Value = hotelId},
                new SqlParameter() {ParameterName = "@checkIn", SqlDbType = System.Data.SqlDbType.Date, Value = checkIn},
                new SqlParameter() {ParameterName = "@checkOut", SqlDbType= System.Data.SqlDbType.Date, Value = checkOut},
                new SqlParameter() {ParameterName = "@guests", SqlDbType = System.Data.SqlDbType.Int, Value = numberOfGuests},
                new SqlParameter() {ParameterName = "@price", SqlDbType = System.Data.SqlDbType.Decimal, Value = price},
                new SqlParameter() {ParameterName = "@roomType", SqlDbType = System.Data.SqlDbType.VarChar, Value = roomType}
            };

            database.executeSql(sql, parameters);
        }

        public void Delete(int bookingId)
        {
            string sql = "DELETE FROM Bookings WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() { ParameterName = "@id", SqlDbType = SqlDbType.Int, Value = bookingId }
            };

            database.executeSql(sql, parameters);
        }
    }
}