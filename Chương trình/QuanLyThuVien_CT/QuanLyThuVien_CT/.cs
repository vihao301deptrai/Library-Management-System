using QuanLyThuVien_CT;
using System;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        while (true)
        {
            // 1. Dọn dẹp bộ nhớ trước khi mở Form mới (Cực kỳ quan trọng)
            GC.Collect();
            GC.WaitForPendingFinalizers();

            DialogResult loginResult;

            // Dùng using để đảm bảo biến login "chết" hẳn sau khi đóng
            using (LoginFrm login = new LoginFrm())
            {
                loginResult = login.ShowDialog();
            }

            if (loginResult == DialogResult.OK)
            {
                DialogResult homeResult;

                // Dùng using cho HomeForm
                using (HomeForm home = new HomeForm())
                {
                    homeResult = home.ShowDialog();
                }

                // 2. Dọn dẹp ngay sau khi HomeForm đóng
                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (homeResult != DialogResult.Retry)
                {
                    break; // Thoát nếu không phải Đăng xuất
                }
            }
            else
            {
                break; // Thoát nếu tắt form đăng nhập
            }
        }
    }
}