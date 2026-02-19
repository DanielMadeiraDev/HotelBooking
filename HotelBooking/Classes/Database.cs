using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HotelBooking.Classes
{
    public class Database
    {
        private string connectionString;
        private SqlConnection databaseConnection;

        public Database()
        {
            connectionString = ConfigurationManager.ConnectionStrings["sql"].ToString();

            databaseConnection = new SqlConnection(connectionString);
            databaseConnection.Open();
        }

        ~Database()
        {
            try
            {
                databaseConnection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error closing database connection: " + ex.Message);
            }
        }

        #region Transaction

        public SqlTransaction initializeTransaction()
        {
            return databaseConnection.BeginTransaction();
        }

        public SqlTransaction initializeTransaction(IsolationLevel isolation)
        {
            return databaseConnection.BeginTransaction(isolation);
        }

        #endregion

        #region SQL Actions

        public void executeSql(string sql, List<SqlParameter> parameters = null, SqlTransaction transaction = null)
        {
            SqlCommand command = new SqlCommand(sql, databaseConnection);

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters.ToArray());
            }

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            command.ExecuteNonQuery();
            command.Dispose();
            command = null;
        }

        public int executeAndReturnSql(string sql, List<SqlParameter> parameters = null, SqlTransaction transaction = null)
        {
            SqlCommand command = new SqlCommand(sql, databaseConnection);

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters.ToArray());
            }

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            int id = (int)command.ExecuteScalar();

            command.Dispose();
            command = null;

            return id;
        }

        #endregion

        #region SQL Searches

        public DataTable returnSql(string sql, List<SqlParameter> parameters = null, SqlTransaction transaction = null)
        {
            SqlCommand command = new SqlCommand(sql, databaseConnection);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            DataTable registers = new DataTable();

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters.ToArray());
            }

            SqlDataReader data = command.ExecuteReader();

            registers.Load(data);
            data = null;

            command.Dispose();
            command = null;

            return registers;
        }

        #endregion
    }
}