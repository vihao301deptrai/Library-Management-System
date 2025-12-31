using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVien_CT
{
    public static class Logger
    {
        private static KetNoi kn = new KetNoi();

        // Biến lưu tên tài khoản đang đăng nhập hiện tại
        public static string CurrentUser = "";

        public static void GhiNhatKy(string hanhDong, string bangTacDong, string maDoiTuong, string ghiChu = "")    
        {
            try
            {
                if (string.IsNullOrEmpty(CurrentUser)) return;

                Dictionary<string, object> p = new Dictionary<string, object>
                {
                    { "@TenTK", CurrentUser },
                    { "@HanhDong", hanhDong },
                    { "@BangTacDong", bangTacDong ?? "" },
                    { "@MaDoiTuong", maDoiTuong ?? "" }
                };

                kn.ExecuteSPNonQuery("sp_GhiNhatKy", p);
            }
            catch { } 
        }
    }
}
