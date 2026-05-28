using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BTL_COFFE
{
    public partial class frmlogin : Form 
    {
        string conn = @"Data Source=MSI;Initial Catalog=QLQuanCaPhe;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
        public frmlogin()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string taiKhoan = tbTaiKhoan.Text.Trim();
            string matKhau = tbMK.Text.Trim();

            if (taiKhoan == "")
            {
                MessageBox.Show("Bạn chưa nhập tài khoản!");
                tbTaiKhoan.Focus();
                return;
            }

            if (matKhau == "")
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu!");
                tbMK.Focus();
                return;
            }

            SqlConnection sqlConn = new SqlConnection(conn);

            try
            {
                sqlConn.Open();

                string sql = @"SELECT HoTen, ChucVu, TrangThai
                       FROM NhanVien
                       WHERE TaiKhoan = @TaiKhoan AND MatKhau = @MatKhau";

                SqlCommand cmd = new SqlCommand(sql, sqlConn);

                cmd.Parameters.AddWithValue("@TaiKhoan", taiKhoan);
                cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string hoTen = reader["HoTen"].ToString();
                    string chucVu = reader["ChucVu"].ToString();
                    string trangThai = reader["TrangThai"].ToString();

                    if (trangThai == "Nghỉ việc")
                    {
                        MessageBox.Show("Tài khoản này đã nghỉ việc, không được đăng nhập!");
                        sqlConn.Close();
                        return;
                    }

                    MessageBox.Show("Đăng nhập thành công!");

                    frmMain f = new frmMain(hoTen, chucVu, taiKhoan);
                    f.Show();
                    this.Hide();

                    sqlConn.Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                    tbTaiKhoan.Clear();
                    tbMK.Clear();
                    tbTaiKhoan.Focus();

                    sqlConn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:\n" + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
