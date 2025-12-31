using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    internal class KetNoi
    {
        string trkn = @"Data Source=.\SQLEXPRESS;Initial Catalog=Library_GT;Integrated Security=True;Encrypt=False;Connection Timeout=60;";
        public SqlConnection GetConnection()
        {

            return new SqlConnection(trkn);
        }
        public DataTable ExcuteQuery1(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
                {
                    try
                    {
                        // Fill tự động mở và đóng kết nối an toàn
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi truy vấn (ExcuteQuery1): " + ex.Message);
                    }
                }
            }
            return dt;

        }

        public DataTable ExecuteQuery(string sql)
        {
            return ExcuteQuery1(sql);
        }

        public DataTable ExecuteSPQuery(string spName, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null) cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        try
                        {
                            adapter.Fill(dt);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi SP (ExecuteSPQuery): " + ex.Message);
                        }
                    }
                }
            }
            return dt;
        }
     
        public int ExecuteSPNonQuery(string spName, Dictionary<string, object> parameters)
        {
            int rowsAffected = 0;
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            // Tự động thêm @ nếu thiếu
                            string key = param.Key.StartsWith("@") ? param.Key : "@" + param.Key;
                            object value = param.Value ?? DBNull.Value;
                            cmd.Parameters.AddWithValue(key, value);
                        }
                    }

                    try
                    {
                        conn.Open();
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                      
                        throw;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
            return rowsAffected;
        }




        public object ExecuteScalar1(string sql)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    try
                    {
                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi Scalar: " + ex.Message);
                        return null;
                    }
                }
            }
        }

        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(trkn))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }

        public int ExcuteNonQuery1(string tv)
        {
            int sl = 0;
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(tv, conn))
                {
                    try
                    {
                        conn.Open();
                        sl = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi Insert/Update: " + ex.Message);
                    }
                }
            }
            return sl;
        }
        // Ví dụ về hàm INSERT/UPDATE/DELETE an toàn hơn
        public int ExcuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            int sl = 0;
            using (SqlConnection sqlconn = new SqlConnection(trkn))
            {
                sqlconn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, sqlconn))
                {
                    // Thêm các tham số từ đầu vào của hàm
                    cmd.Parameters.AddRange(parameters);
                    try
                    {
                        sl = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            return sl;
        }
        public async Task<DataTable> GetDataTableAsync(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi Async: " + ex.Message);
                    }
                }
            }
            return dt;
        }
        public async Task<object> ExecuteScalarAsync(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    try
                    {
                        await conn.OpenAsync(); // Mở bất đồng bộ
                        return await cmd.ExecuteScalarAsync();
                    }
                    catch (Exception ex)
                    {
                        // Log lỗi ngầm hoặc throw để form xử lý
                        throw new Exception("Lỗi Database: " + ex.Message);
                    }
                }
            }
        }
    }
}
