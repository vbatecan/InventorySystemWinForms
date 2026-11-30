using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace InventorySystem.Shared
{
    public class Connection
    {
        private static string CONNECTION_STRING = "server=148.222.53.51;database=u312211237_dcss_db;username=u312211237_dbuser;password=Paulgabrielcamacho21;";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(CONNECTION_STRING);
            try {
                conn.Open();
                return conn;
            } catch (MySqlException e) {
                MessageBox.Show("Error connecting to the database: " + e.Message, "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return conn;
        }
    }
}
