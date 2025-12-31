using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmSaoluu : Form
    {
        public FrmSaoluu()
        {
            InitializeComponent();
        }

        // Lấy chuỗi kết nối từ lớp KetNoi của bạn
        // Lưu ý: Bạn có thể cần public biến trkn trong KetNoi hoặc copy chuỗi đó ra đây.
        // Ở đây tôi giả định chuỗi kết nối cơ bản.
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=Library_GT;Integrated Security=True;Encrypt=False";

        // --- CHỨC NĂNG SAO LƯU (BACKUP) ---
        private void btnBrowseBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "SQL Server Backup Files (*.bak)|*.bak";
            sfd.Title = "Chọn nơi lưu file Backup";
            // Tên file mặc định có ngày giờ
            sfd.FileName = "Library_Backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                txtBackupPath.Text = sfd.FileName;
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBackupPath.Text))
            {
                MessageBox.Show("Vui lòng chọn nơi lưu file!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Hiện thanh progress giả lập để người dùng biết đang chạy
                progressBar1.Visible = true;
                progressBar1.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = "Đang thực hiện sao lưu...";
                Application.DoEvents();

                string cmd = $"BACKUP DATABASE [Library_GT] TO DISK = '{txtBackupPath.Text}'";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(cmd, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sao lưu dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = "Sao lưu thành công!";
                Logger.GhiNhatKy("BACKUP", "Database", "", "Sao lưu dữ liệu vào: " + txtBackupPath.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sao lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Sao lưu thất bại.";
            }
            finally
            {
                progressBar1.Visible = false;
            }
        }

        // --- CHỨC NĂNG PHỤC HỒI (RESTORE) ---
        private void btnBrowseRestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "SQL Server Backup Files (*.bak)|*.bak";
            ofd.Title = "Chọn file Backup để phục hồi";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtRestorePath.Text = ofd.FileName;
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRestorePath.Text))
            {
                MessageBox.Show("Vui lòng chọn file Backup!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cảnh báo quan trọng
            if (MessageBox.Show("CẢNH BÁO: Việc phục hồi sẽ ghi đè toàn bộ dữ liệu hiện tại bằng dữ liệu trong file backup.\nBạn có chắc chắn muốn tiếp tục không?",
                "Xác nhận phục hồi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                progressBar1.Visible = true;
                progressBar1.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = "Đang thực hiện phục hồi... Vui lòng đợi.";
                Application.DoEvents();

                // QUAN TRỌNG: Kết nối vào MASTER để Restore, không được kết nối vào Library_GT
                // Chúng ta sửa chuỗi kết nối để trỏ vào master
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
                builder.InitialCatalog = "master";
                string masterConnection = builder.ConnectionString;

                using (SqlConnection conn = new SqlConnection(masterConnection))
                {
                    conn.Open();

                    // 1. Đá tất cả user ra khỏi DB (Set Single User)
                    string sqlSetSingle = "ALTER DATABASE [Library_GT] SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
                    using (SqlCommand cmd1 = new SqlCommand(sqlSetSingle, conn))
                    {
                        cmd1.ExecuteNonQuery();
                    }

                    // 2. Thực hiện Restore
                    string sqlRestore = $"USE master; RESTORE DATABASE [Library_GT] FROM DISK = '{txtRestorePath.Text}' WITH REPLACE;";
                    using (SqlCommand cmd2 = new SqlCommand(sqlRestore, conn))
                    {
                        cmd2.ExecuteNonQuery();
                    }

                    // 3. Trả lại trạng thái Multi User
                    string sqlSetMulti = "ALTER DATABASE [Library_GT] SET MULTI_USER";
                    using (SqlCommand cmd3 = new SqlCommand(sqlSetMulti, conn))
                    {
                        cmd3.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Phục hồi dữ liệu thành công!\nChương trình cần khởi động lại để cập nhật dữ liệu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Logger.GhiNhatKy("RESTORE", "Database", "", "Phục hồi dữ liệu từ: " + txtRestorePath.Text);
                Application.Restart();
            
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phục hồi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Phục hồi thất bại.";

                // Cố gắng trả lại trạng thái Multi User nếu lỗi
                try
                {
                    SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
                    builder.InitialCatalog = "master";
                    using (SqlConnection conn = new SqlConnection(builder.ConnectionString))
                    {
                        conn.Open();
                        new SqlCommand("ALTER DATABASE [Library_GT] SET MULTI_USER", conn).ExecuteNonQuery();
                    }
                }
                catch { }
            }
            finally
            {
                progressBar1.Visible = false;
            }
        }

        private void FrmSaoluu_Load(object sender, EventArgs e)
        {

        }
    }
}