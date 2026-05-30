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
using System.IO;

namespace BTL_COFFE
{
    public partial class QLNV : Form
    {
        string conn = @"Data Source=MSI;Initial Catalog=QLQuanCaPhe;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
        string linkAnh = "";

        public QLNV()
        {
            InitializeComponent();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        void loadDta()
        {
            SqlConnection connsql = new SqlConnection(conn);

            string sql = @"SELECT IDNhanVien, HoTen, TaiKhoan, MatKhau, Email, SDT, ChucVu, TrangThai, Anh FROM NhanVien";
            SqlDataAdapter da = new SqlDataAdapter(sql, connsql);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataNV.DataSource = dt;
            if (dataNV.Columns["Anh"] != null)
            {
                dataNV.Columns["Anh"].Visible = false;
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            loadDta();
        }

        private void dataNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Row = dataNV.Rows[e.RowIndex];

                idNV.Text = Row.Cells["IDNhanVien"].Value.ToString();
                nameNV.Text = Row.Cells["HoTen"].Value.ToString();
                tkNV.Text = Row.Cells["TaiKhoan"].Value.ToString();
                mkNV.Text = Row.Cells["MatKhau"].Value.ToString();
                emNV.Text = Row.Cells["Email"].Value.ToString();
                sdtNV.Text = Row.Cells["SDT"].Value.ToString();
                ttNV.Text = Row.Cells["TrangThai"].Value.ToString();
                cvNV.Text = Row.Cells["ChucVu"].Value.ToString();
                if (Row.Cells["Anh"].Value != null)
                {
                    linkAnh = Row.Cells["Anh"].Value.ToString();
                }
                else
                {
                    linkAnh = "";
                }

                if (linkAnh != "" && System.IO.File.Exists(linkAnh))
                {
                    avata.Image = Image.FromFile(linkAnh);
                    avata.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    avata.Image = null;
                }
            }
        }

        void lammoi()
        {
            idNV.Clear();
            nameNV.Clear();
            tkNV.Clear();
            mkNV.Clear();
            emNV.Clear();
            sdtNV.Clear();
            ttNV.SelectedIndex = -1;
            cvNV.SelectedIndex = -1;
            linkAnh = "";
            avata.Image = null;
            nameNV.Focus();
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            lammoi();
            loadDta();
        }
        // add                                                                                                                                                   //ADD
        private void btnThem_Click(object sender, EventArgs e)
        {
            SqlConnection connSqlSTR = new SqlConnection(conn);

            string hoTen = nameNV.Text.Trim();
            string taiKhoan = tkNV.Text.Trim();
            string matKhau = mkNV.Text.Trim();
            string email = emNV.Text.Trim();
            string sdt = sdtNV.Text.Trim();
            string tt = ttNV.Text.Trim();
            string cv = cvNV.Text.Trim();

            if (hoTen == "" || taiKhoan == "" || matKhau == "" || tt == "" || cv == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                try
                {
                    connSqlSTR.Open();

                    string sqlKtra = @"SELECT COUNT(*)  FROM NhanVien  WHERE TaiKhoan = @TaiKhoan";

                    SqlCommand cmdKiemTra = new SqlCommand(sqlKtra, connSqlSTR);
                    cmdKiemTra.Parameters.AddWithValue("@TaiKhoan", taiKhoan);

                    int count = (int)cmdKiemTra.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Tài khoản đã tồn tại. Vui lòng chọn tài khoản khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tkNV.Focus();
                        connSqlSTR.Close();
                        return;
                    }

                    string sqlAdd = @"INSERT INTO NhanVien(HoTen, ChucVu, TaiKhoan, MatKhau, TrangThai, Email, SDT, Anh)
                                      VALUES(@HoTen, @ChucVu, @TaiKhoan, @MatKhau, @TrangThai, @Email, @SDT, @Anh)";

                    SqlCommand cmdAdd = new SqlCommand(sqlAdd, connSqlSTR);

                    cmdAdd.Parameters.AddWithValue("@HoTen", hoTen);
                    cmdAdd.Parameters.AddWithValue("@ChucVu", cv);
                    cmdAdd.Parameters.AddWithValue("@TaiKhoan", taiKhoan);
                    cmdAdd.Parameters.AddWithValue("@MatKhau", matKhau);
                    cmdAdd.Parameters.AddWithValue("@TrangThai", tt);
                    cmdAdd.Parameters.AddWithValue("@Email", email);
                    cmdAdd.Parameters.AddWithValue("@SDT", sdt);
                    cmdAdd.Parameters.AddWithValue("@Anh", linkAnh);

                    int kq = cmdAdd.ExecuteNonQuery();

                    if (kq > 0)
                    {
                        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        connSqlSTR.Close();
                        loadDta();
                        lammoi();
                    }
                    else
                    {
                        MessageBox.Show("Thêm nhân viên thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        connSqlSTR.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // edit                                                                  //EDIt
        private void btnSua_Click(object sender, EventArgs e)
        {
            SqlConnection connSql = new SqlConnection(conn);

            string hoTen = nameNV.Text.Trim();
            string taiKhoan = tkNV.Text.Trim();
            string matKhau = mkNV.Text.Trim();
            string email = emNV.Text.Trim();
            string sdt = sdtNV.Text.Trim();
            string tt = ttNV.Text.Trim();
            string cv = cvNV.Text.Trim();
            string ID = idNV.Text.Trim();

            if (ID == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (hoTen == "" || taiKhoan == "" || matKhau == "" || tt == "" || cv == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                try
                {
                    connSql.Open();

                    string sqlUpdate = @"UPDATE NhanVien SET HoTen = @HoTen, ChucVu = @ChucVu, TaiKhoan = @TaiKhoan, MatKhau = @MatKhau, TrangThai = @TrangThai,  Email = @Email, SDT = @SDT,Anh = @Anh WHERE IDNhanVien = @IDNhanVien";
                    SqlCommand cmd = new SqlCommand(sqlUpdate, connSql);

                    cmd.Parameters.AddWithValue("@IDNhanVien", ID);
                    cmd.Parameters.AddWithValue("@HoTen", hoTen);
                    cmd.Parameters.AddWithValue("@ChucVu", cv);
                    cmd.Parameters.AddWithValue("@TaiKhoan", taiKhoan);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                    cmd.Parameters.AddWithValue("@TrangThai", tt);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    cmd.Parameters.AddWithValue("@Anh", linkAnh);

                    int kq = cmd.ExecuteNonQuery();
                    if (kq > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!");
                        connSql.Close();
                        loadDta();
                        lammoi();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại!");
                        connSql.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // xoa                                                             //DELETE
        private void btnXoa_Click(object sender, EventArgs e)
        {
            SqlConnection connSql = new SqlConnection(conn);

            string ID = idNV.Text.Trim();
            if (ID == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                connSql.Open();
                string delete = @"DELETE FROM NhanVien  WHERE IDNhanVien = @IDNhanVien";
                SqlCommand cmd = new SqlCommand(delete, connSql);
                cmd.Parameters.AddWithValue("@IDNhanVien", ID);
                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    connSql.Close();
                    loadDta();
                    lammoi();
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    connSql.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        // chon anh                                                                 //CHON ANH              
        private void btnChon_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofder = new OpenFileDialog();

            ofder.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofder.ShowDialog() == DialogResult.OK)
            {
                linkAnh = ofder.FileName;

                avata.Image = Image.FromFile(linkAnh);
               

                
                if (idNV.Text.Trim() != "")
                {
                    SqlConnection connSql = new SqlConnection(conn);

                    try
                    {
                        connSql.Open();

                        string sql = @"UPDATE NhanVien SET Anh = @Anh WHERE IDNhanVien = @IDNhanVien";

                        SqlCommand cmd = new SqlCommand(sql, connSql);

                        cmd.Parameters.AddWithValue("@Anh", linkAnh);
                        cmd.Parameters.AddWithValue("@IDNhanVien", idNV.Text.Trim());

                        int kq = cmd.ExecuteNonQuery();

                        loadDta();
                        lammoi();

                        connSql.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi lưu ảnh: " + ex.Message);
                    }
                }
               
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}