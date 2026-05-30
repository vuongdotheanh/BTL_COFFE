    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace BTL_COFFE
    {
        public partial class frmMain : Form
        {
            string namelog;
            string Chuclog;
            string TKlog;

            public frmMain()
            {
                InitializeComponent();
            
            }

            private void panel1_Paint(object sender, PaintEventArgs e)
            {

            }
            public frmMain(string hoTen, string chucVu, string taiKhoan)
            {
                InitializeComponent();

                namelog = hoTen;
                Chuclog = chucVu;
                TKlog = taiKhoan;
                if(Chuclog == "thungan" || Chuclog == "phucvu")
                {
                    mnuQL.Enabled = false;
                }
                else
                {
                    mnuQL.Enabled = true;
                }
            }

            private void frmMain_Load(object sender, EventArgs e)
            {
                lbNguoiDung.Text = "Người dùng: " + namelog;
                lbChucVu.Text = "Chức vụ: " + Chuclog;
            }

            private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
            {

            }

            private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
            {
                this.Close();   
            }

            private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
            {

                DialogResult result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {

                    frmlogin f = new frmlogin();

                

                    f.Show();

                    this.Close();
                }
            }

            private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
            {
                QLNV f = new QLNV();
                f.ShowDialog();
         }

            private void bánVéToolStripMenuItem_Click(object sender, EventArgs e)
            {

            }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDMK f = new frmDMK(TKlog);    
            f.ShowDialog();
            
        }

        private void thanhToánToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
    }
