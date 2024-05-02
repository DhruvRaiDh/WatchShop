using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.SqlClient;
using System.Data;

namespace WatchShop.components
{
    public class DatabaseHelper
    {
        private static readonly string connectionString = "Data Source=DHRUV_RAIYANI\\SQLEXPRESS;Initial Catalog=WatchShop;Integrated Security=True";

        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null) {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable dataTable = new DataTable();
                SqlCommand command = new SqlCommand(query, connection);
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    // Handle exception, log error, etc.
                    throw ex;
                }
                return dataTable;
            }
        }
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Handle exception, log error, etc.
                    throw ex;
                }
            }
        }

        internal static void ExecuteNonQuery(string query, SqlParameter sqlParameter)
        {
            throw new NotImplementedException();
        }
    }
}
        /*   public static SqlConnection GetConnection()
           {
               SqlConnection connection = new SqlConnection(connectionString);
               return connection;
           }

           public static DataTable ExecuteQuery(string query)
           {
               using (SqlConnection connection = GetConnection())
               {
                   DataTable dataTable = new DataTable();
                   SqlCommand command = new SqlCommand(query, connection);
                   SqlDataAdapter adapter = new SqlDataAdapter(command);

                   try
                   {
                       connection.Open();
                       adapter.Fill(dataTable);
                   }
                   catch (Exception ex)
                   {
                       // Handle exception, log error, etc.
                       throw ex;
                   }

                   return dataTable;
               }
           }

           public static int ExecuteNonQuery(string query)
           {
               using (SqlConnection connection = GetConnection())
               {
                   SqlCommand command = new SqlCommand(query, connection);

                   try
                   {
                       connection.Open();
                       return command.ExecuteNonQuery();
                   }
                   catch (Exception ex)
                   {
                       // Handle exception, log error, etc.
                       throw ex;
                   }
               }
           }*/
    

