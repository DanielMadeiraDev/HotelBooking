using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HotelBooking.Classes
{
    public class Users
    {
        Database database;

        public int id;
        public string email;
        public string name;
        public string password;
        public int salt;
        public int type;

        public Users()
        {
            database = new Database();
        }

        public bool verifyLogin()
        {
            string sql = @"SELECT * FROM Users WHERE email = @email AND password = HASHBYTES('SHA2_512', CONCAT(@password, salt))";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@email", SqlDbType = System.Data.SqlDbType.VarChar, Value = email},
                new SqlParameter() {ParameterName = "@password", SqlDbType = System.Data.SqlDbType.VarChar, Value = password}
            };

            DataTable data = database.returnSql(sql, parameters);

            if (data == null || data.Rows.Count == 0)
            {
                return false;
            }

            id = int.Parse(data.Rows[0]["id"].ToString());
            name = data.Rows[0]["name"].ToString();
            email = data.Rows[0]["email"].ToString();
            type = int.Parse(data.Rows[0]["type"].ToString());

            return true;
        }

        public void Add()
        {
            string sql = @"INSERT INTO Users (email, name, password, type, salt) VALUES(@email, @name, HASHBYTES('SHA2_512', CONCAT(@password, @salt)), @type, @salt)";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@email", SqlDbType = System.Data.SqlDbType.VarChar, Value = this.email},
                new SqlParameter() {ParameterName = "@name", SqlDbType = System.Data.SqlDbType.VarChar, Value = this.name},
                new SqlParameter() {ParameterName = "@password", SqlDbType = System.Data.SqlDbType.VarChar, Value = this.password},
                new SqlParameter() {ParameterName = "@type", SqlDbType = System.Data.SqlDbType.Int, Value = this.type},
                new SqlParameter() {ParameterName = "@salt", SqlDbType = System.Data.SqlDbType.Int, Value = this.salt}
            };

            database.executeSql(sql, parameters);
        }

        internal DataTable ListAllUsers()
        {
            return database.returnSql("SELECT * FROM Users");
        }

        public DataTable ListAllAvailableUsers()
        {
            string sql = $@"SELECT id, email, name, type FROM Users WHERE type != 0";

            return database.returnSql(sql);
        }

        public void updateUser()
        {
            string sql = @"UPDATE Users SET name = @name, email = @email WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@name", SqlDbType = System.Data.SqlDbType.VarChar, Value = name},
                new SqlParameter() {ParameterName = "@email", SqlDbType = System.Data.SqlDbType.VarChar, Value = email},
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            database.executeSql(sql, parameters);

        }

        public DataTable returnUserData(int id)
        {
            string sql = "SELECT * FROM Users WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            DataTable data = database.returnSql(sql, parameters);

            if (data.Rows.Count == 0)
            {
                return null;
            }

            return data;
        }

        public int userType(int id)
        {
            string sql = "SELECT type FROM Users WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            DataTable data = database.returnSql(sql, parameters);

            if (data == null || data.Rows.Count == 0 )
            {
                return -1;
            }

            return int.Parse(data.Rows[0][0].ToString());
        }

        public void activateOrDeactivateUser(int id)
        {
            int type = this.userType(id);

            if (type == 0)
            {
                type = 1;
            } else
            {
                type = 0;
            }

            string sql = "UPDATE Users SET type = @type WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@type", SqlDbType = System.Data.SqlDbType.Int, Value = type},
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            database.executeSql(sql, parameters);
        }

        public void ToggleManager(int id)
        {
            int type = this.userType(id);

            if (type == 1)
            {
                type = 2;
            } else if (type == 2)
            {
                type = 1;
            } else
            {
                return;
            }

            string sql = "UPDATE Users SET type = @type WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@type", SqlDbType = System.Data.SqlDbType.Int, Value = type},
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            database.executeSql(sql, parameters);
        }

        public void removeUser(int id)
        {
            string sql = "DELETE FROM Users WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            database.executeSql(sql, parameters);
        }

        public void updatePassword(string password)
        {
            string sql = "UPDATE Users SET password = HASHBYTES('SHA2_512', CONCAT(@password, salt)) WHERE id = @id";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@password", SqlDbType = System.Data.SqlDbType.VarChar, Value = password},
                new SqlParameter() {ParameterName = "@id", SqlDbType = System.Data.SqlDbType.Int, Value = id}
            };

            database.executeSql(sql, parameters);
        }

        public DataTable returnUserData(string email)
        {
            string sql = "SELECT * FROM Users WHERE email = @email";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@email", SqlDbType = System.Data.SqlDbType.VarChar, Value = email}
            };

            DataTable data = database.returnSql(sql, parameters);

            return data;
        }

        public DataTable GetAll()
        {
            string sql = "SELECT * FROM Users";

            return database.returnSql(sql);
        }

        public DataTable GetUsers(string search, int page, int pageSize)
        {
            string sql = @"SELECT id, name, email, type FROM Users WHERE name LIKE @search ORDER BY id OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            List<SqlParameter> parameters = new List<SqlParameter>()
            {
                new SqlParameter("@search", "%" + search + "%"),
                new SqlParameter("@offset", (page - 1) * pageSize),
                new SqlParameter("@pageSize", pageSize)
            };

            return database.returnSql(sql, parameters);
        }
    }
}