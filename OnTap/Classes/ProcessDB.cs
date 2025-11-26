using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnTap.Classes
{
    internal class ProcessDB
    {
        string connectionString = "Data Source = LAPTOP-CH6CVADN;Database=BanHang1;Integrated Security=true";
        SqlConnection sqlConnection = null;
        void OpenConnect()
        {
            if(sqlConnection == null)
            {
                sqlConnection = new SqlConnection(connectionString);
            }
             if(sqlConnection != null )
            {
                sqlConnection.Open();
            }
        }

        public DataTable ReadData(string sqlQuery)
        {
            DataTable dt = new DataTable();
            OpenConnect();

            // SqlDataAdapter tự động lấy dữ liệu từ SQL và đổ vào DataTable
            SqlDataAdapter adapter = new SqlDataAdapter(sqlQuery, sqlConnection);
            adapter.Fill(dt);


            // Đóng kết nối
            CloseConnect();

            // Dispose adapter
            adapter.Dispose();
            return dt;
        }
        public void UpdateData(string sqlQuery)
        {
            OpenConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sqlQuery;
            cmd.Connection = sqlConnection;
            cmd.ExecuteNonQuery();
            CloseConnect();
            cmd.Dispose();

        }
        private void CloseConnect()
        {
            if(sqlConnection.State != ConnectionState.Closed)
            {
                sqlConnection.Close();
            }
        }
    }

}
