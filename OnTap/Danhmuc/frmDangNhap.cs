using OnTap.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnTap.Danhmuc
{
    public partial class frmDangNhap : Form
    {
        Classes.ProcessDB dtBase = new Classes.ProcessDB();
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string user = txtTendangnhap.Text.Trim();
            string pass = txtMatkhau.Text.Trim();

            if (user == "" || pass == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                return;
            }

            string sql = "SELECT u.Username, nv.TenNhanVien " +
                         "FROM tblUser u JOIN tblNhanVien nv ON u.Username = nv.MaNhanVien " +
                         "WHERE u.Username = N'" + user + "' AND u.Passw = N'" + pass + "' ";

            DataTable dt = dtBase.ReadData(sql);

            if (dt.Rows.Count > 0)
            {
                // ✅ Sửa lỗi lấy sai tên cột
                Session.MaNV = dt.Rows[0]["Username"].ToString();
                Session.TenNV = dt.Rows[0]["TenNhanVien"].ToString();

                MessageBox.Show("Đăng nhập thành công!");


                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }
        }
    }
}
