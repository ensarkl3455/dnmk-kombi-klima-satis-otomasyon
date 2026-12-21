using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DnmkSatisOtomasyon.Data
{
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                var cfg = ConfigurationManager.ConnectionStrings["DnmkVtysDb"]?.ConnectionString;
                return !string.IsNullOrWhiteSpace(cfg)
                    ? cfg
                    : @"Data Source=ENSAR\SQLENSAR;Initial Catalog=eticaretsql_vtys;Integrated Security=True;TrustServerCertificate=True;";
            }
        }

        public static DataTable ExecuteStoredProcedureTable(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static object ExecuteStoredProcedureScalar(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int ExecuteStoredProcedureNonQuery(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }
    }
}
