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

        public partial class frmDMK : Form
        {
            string TKH;
            string TKHienTai;
            string conn = "Data Source=.;Initial Catalog=QLQuanCaPhe;Integrated Security=True;TrustServerCertificate=True";
            public frmDMK()
            {
                InitializeComponent();

            }
            public frmDMK(string taiKhoan)
            {
                InitializeComponent();
                TKH = taiKhoan;
            }

            private void Form2_Load(object sender, EventArgs e)
            {

            }

            private void label1_Click(object sender, EventArgs e)
            {

            }

            private void button1_Click(object sender, EventArgs e)
            {
                string MKCu = tbCu.Text.Trim();
                string MKMoi = tbMoi.Text.Trim();
                string MKMoi2 = tbxMoi.Text.Trim();
                //kiểm tra nhập không rỗng
                if (MKCu == "" || MKMoi == "" || MKMoi2 == "")
                {
                    MessageBox.Show("Bạn phải nhập đầy đủ thông tin!");
                    return;
                }
                else if (MKCu == MKMoi)
                {
                    MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ!");
                    tbMoi.Focus();
                    return;
                }
                else if (MKMoi != MKMoi2)
                {
                    MessageBox.Show("Khong khop Mat khau moi!");

                    return;

                }
                else
                {
                    try
                    {
                        SqlConnection connSql = new SqlConnection(conn);
                        connSql.Open();
                        // ktra mk cu
                        string Ktra = @"SELECT COUNT(*) 
                                    FROM NhanVien WHERE TaiKhoan = @TaiKhoan AND MatKhau = @MatKhau";

                        SqlCommand cmdKtra = new SqlCommand(Ktra, connSql);

                        cmdKtra.Parameters.AddWithValue("@TaiKhoan", TKH);
                        cmdKtra.Parameters.AddWithValue("@MatKhau", MKCu);

                        int count = (int)cmdKtra.ExecuteScalar();
                        // count = 0 sai mk cu va count = 1 dung mk cu chay tiep thay doi mk moi
                        if(count == 0)
                        {
                            MessageBox.Show("Mật khẩu cũ không đúng!");
                            tbCu.Focus();
                            connSql.Close(); 
                            return;
                        }
                        string SqlUpdate = @"UPDATE NhanVien set MatKhau =  @MatKhauMoi
                                            WHERE TaiKhoan = @TaiKhoan";
                        SqlCommand cmdUpdate = new SqlCommand(SqlUpdate, connSql);
                        cmdUpdate.Parameters.AddWithValue("@MatKhauMoi", MKMoi);
                        cmdUpdate.Parameters.AddWithValue("@TaiKhoan", TKH);
                        int status = cmdUpdate.ExecuteNonQuery();

                    if (status > 0) {
                            MessageBox.Show("Đổi mật khẩu thành công!");
                            connSql.Close();
                            this.Close();

                        }
                        else
                        {
                            MessageBox.Show("Đổi mật khẩu thất bại!");
                            connSql.Close();

                        }


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }

            }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
    }

