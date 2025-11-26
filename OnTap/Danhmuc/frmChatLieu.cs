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
using Excel = Microsoft.Office.Interop.Excel;

namespace OnTap.Danhmuc
{
    public partial class frmChatLieu : Form
    {
        Classes.ProcessDB dtBase = new Classes.ProcessDB();

        public frmChatLieu()
        {
            InitializeComponent();
        }

        private void frmChatLieu_Load(object sender, EventArgs e)
        {
            dgvChatLieu.DataSource = dtBase.ReadData("Select * from tblChatLieu");
            // Nếu chưa đăng nhập thì mở form đăng nhập
            if (Session.MaNV == "")
            {
                frmDangNhap dn = new frmDangNhap();
                dn.ShowDialog(); // mở dạng chờ

                // Nếu đăng nhập xong vẫn rỗng → thoát form hoá đơn
                if (Session.MaNV == "")
                {
                    this.Close();
                    return;
                }
            }

        }

        private void dgvChatLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaCL.Text = dgvChatLieu.Rows[e.RowIndex].Cells["MaChatLieu"].Value.ToString();
            txtTenCL.Text = dgvChatLieu.Rows[e.RowIndex].Cells["TenChatLieu"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if(txtMaCL.Text.Trim() == "")
            {
                MessageBox.Show("ban can nhap ma chat lieu");
                txtMaCL.Focus();
                return;
            }
            if(txtTenCL.Text.Trim() == "")
            {
                MessageBox.Show("ban can ten chat lieu");
                txtTenCL.Focus();
                return;
            }
            DataTable dtCL = dtBase.ReadData("Select * from tblChatLieu where MaChatLieu = '" + txtMaCL + "'");
            if(dtCL.Rows.Count > 0)
            {
                MessageBox.Show("ma nay da ton tai vui long nhap ma khac");
                txtMaCL.Focus();
                return;
            }
            dtBase.UpdateData("insert into tblChatLieu values('" + txtMaCL.Text + "',N'" + txtTenCL.Text + "')");
            frmChatLieu_Load(sender, e);
            ResetValues();
            MessageBox.Show("them thanh cong");

        }

        private void ResetValues()
        {
            txtTenCL.Text = "";
            txtMaCL.Text = "";
            txtMaCL.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if(dgvChatLieu.Rows.Count == null)
            {
                MessageBox.Show("ban phai chon de xoa");
            }
            dtBase.UpdateData("delete tblChatLieu where MaChatLieu ='"
                + dgvChatLieu.CurrentRow.Cells[0].Value.ToString() + "'");
            frmChatLieu_Load(sender,e);
            MessageBox.Show("xoa thanh cong");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaCL.Text.Trim() == "")
            {
                MessageBox.Show("ban can nhap ma chat lieu de sua");
                txtMaCL.Focus();
                return;
            }
            if (txtTenCL.Text.Trim() == "")
            {
                MessageBox.Show("ban can nhap ten chat lieu de sua");
                txtTenCL.Focus(); return;
            }
            string sql = "UPDATE tblChatLieu SET TenChatLieu = N'"
                + txtTenCL.Text + "'where MaChatLieu = '" + txtMaCL.Text + "'";
            dtBase.UpdateData(sql);
            frmChatLieu_Load(sender, e);
            ResetValues();
            MessageBox.Show("sua thanh cong");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            //Bước 3 : Khai báo và khởi tạo các thành phần của đối tượng MICROSOFT.OFFICE.INTERPOP.EXCEL
            Excel.Application exApp = new Excel.Application();
            Excel.Workbook exBook = exApp.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
            Excel.Worksheet exsheet = (Excel.Worksheet)exBook.Worksheets[1];
            Excel.Range tenTruong = (Excel.Range)exsheet.Cells[1, 1];
            //Bước 4: Định dạng file excel;
            tenTruong.Range["B2"].Font.Size = 25;
            tenTruong.Range["B2"].Font.Name = "Times New Roman";
            tenTruong.Range["B2"].Font.Color = Color.Red;
            tenTruong.Range["B2"].Value2 = "DANH SÁCH SẢN PHẨM";

            tenTruong.Range["A4:F4"].Font.Size = 13;
            tenTruong.Range["A4:F4"].Font.Name = "Times New Roman";
            tenTruong.Range["A4:F4"].Font.Color = Color.Black;
            tenTruong.Range["A4:F4"].Font.Bold = true;

            tenTruong.Range["A4"].Value = "Mã sản phẩm ";
            tenTruong.Range["B4"].Value = "Tên sản phẩm ";

            int hang = 5;
            for (int i = 0; i < dgvChatLieu.Rows.Count - 1; i++)
            {
                tenTruong.Range["A" + hang.ToString()].Value = dgvChatLieu.Rows[i].Cells[0].Value.ToString();
                tenTruong.Range["B" + hang.ToString()].Value = dgvChatLieu.Rows[i].Cells[1].Value.ToString();
                hang++;
            }
            exsheet.Name = "DSChatLieu";
            //Bước 5: Kích hoạt file excel;
            exBook.Activate();

            //Bước 6: lưu file;
            SaveFileDialog dlFile = new SaveFileDialog();
            if (dlFile.ShowDialog() == DialogResult.OK)
            {
                exBook.SaveAs(dlFile.FileName.ToString());
            }

            //Bước 7: Thoát khỏi ứng dụng;
            exApp.Quit();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã nhập mã chưa
            string maCanTim = txtMaCL.Text.Trim();
            if (string.IsNullOrEmpty(maCanTim))
            {
                MessageBox.Show("Vui lòng nhập Mã Chất Liệu cần tìm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaCL.Focus();
                return;
            }

            // 2. Thực hiện truy vấn tìm kiếm
            // Sử dụng LIKE để tìm kiếm gần đúng (chứa từ khóa) hoặc dấu = để tìm chính xác
            // Dưới đây là tìm chính xác:
            string sql = "SELECT * FROM tblChatLieu WHERE MaChatLieu = '" + maCanTim + "'";

            // Nếu muốn tìm gần đúng (ví dụ nhập 'CL' ra 'CL01', 'CL02') thì dùng dòng dưới:
            // string sql = "SELECT * FROM tblChatLieu WHERE MaChatLieu LIKE '%" + maCanTim + "%'";

            DataTable dtTimKiem = dtBase.ReadData(sql);

            // 3. Kiểm tra kết quả và hiển thị
            if (dtTimKiem.Rows.Count > 0)
            {
                // Gán dữ liệu tìm được vào DataGridView
                dgvChatLieu.DataSource = dtTimKiem;

                // Hiển thị lại thông tin lên các TextBox (lấy dòng đầu tiên)
                txtMaCL.Text = dtTimKiem.Rows[0]["MaChatLieu"].ToString();
                txtTenCL.Text = dtTimKiem.Rows[0]["TenChatLieu"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy chất liệu nào với mã: " + maCanTim, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Nếu không tìm thấy, có thể load lại toàn bộ danh sách hoặc xóa trắng grid tùy ý
                // dgvChatLieu.DataSource = null; 
            }
        }
    }
}
