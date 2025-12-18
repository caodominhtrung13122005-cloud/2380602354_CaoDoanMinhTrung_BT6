using Quản_Lý_Sinh_Viên.Models;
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


namespace Quản_Lý_Sinh_Viên
{
    public partial class Form1 : Form
    {
        private Model1 db = new Model1();

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

        }
        

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.AllowUserToAddRows = false;

            // gán DataPropertyName theo đúng field trả về từ LoadSinhVien()
            dgvSinhVien.Columns[0].DataPropertyName = "StudentID";
            dgvSinhVien.Columns[1].DataPropertyName = "FullName";
            dgvSinhVien.Columns[2].DataPropertyName = "FacultyName";
            dgvSinhVien.Columns[3].DataPropertyName = "AverageScore";

            LoadKhoa();
            LoadSinhVien();
            ResetForm();
        }
        void LoadKhoa()
        {
            cbKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKhoa.DataSource = db.Faculties.ToList();
            cbKhoa.DisplayMember = "FacultyName";
            cbKhoa.ValueMember = "FacultyID";
        }

        void LoadSinhVien()
        {
            var data = db.Students.Select(s => new
            {
                s.StudentID,
                s.FullName,
                FacultyName = s.Faculty.FacultyName,
                s.AverageScore
            }).ToList();

            dgvSinhVien.DataSource = data;
        }
        bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text)
                || string.IsNullOrWhiteSpace(txtHoTen.Text)
                || string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }

            if (txtMaSV.Text.Trim().Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải có 10 kí tự!");
                return false;
            }

            if (!double.TryParse(txtDiemTB.Text.Trim(), out _))
            {
                MessageBox.Show("Điểm TB không hợp lệ!");
                return false;
            }
            if (cbKhoa.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa!");
                return false;
            }

            return true;
        }

        void ResetForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            if (cbKhoa.Items.Count > 0) cbKhoa.SelectedIndex = 0;
            txtMaSV.Focus();
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            string maSV = txtMaSV.Text.Trim();

            var sv = db.Students.FirstOrDefault(x => x.StudentID == maSV);
            if (sv != null)
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!");
                return;
            }

            Student newSV = new Student
            {
                StudentID = maSV,
                FullName = txtHoTen.Text.Trim(),
                AverageScore = double.Parse(txtDiemTB.Text.Trim()),
                FacultyID = (int)cbKhoa.SelectedValue
            };

            db.Students.Add(newSV);
            db.SaveChanges();

            LoadSinhVien();
            ResetForm();

            MessageBox.Show("Thêm mới dữ liệu thành công!");


        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            string maSV = txtMaSV.Text.Trim();

            var sv = db.Students.FirstOrDefault(x => x.StudentID == maSV);
            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy MSSV cần sửa!");
                return;
            }

            sv.FullName = txtHoTen.Text.Trim();
            sv.AverageScore = double.Parse(txtDiemTB.Text.Trim());
            sv.FacultyID = (int)cbKhoa.SelectedValue;

            db.SaveChanges();

            LoadSinhVien();
            ResetForm();

            MessageBox.Show("Cập nhật dữ liệu thành công!");


        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();

            var sv = db.Students.FirstOrDefault(x => x.StudentID == maSV);
            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                return;
            }

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                db.Students.Remove(sv);
                db.SaveChanges();

                LoadSinhVien();
                ResetForm();

                MessageBox.Show("Xóa sinh viên thành công!");
            }
        }
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSinhVien.Rows[e.RowIndex].IsNewRow) return;

            var row = dgvSinhVien.Rows[e.RowIndex];

            txtMaSV.Text = row.Cells[0].Value?.ToString(); // StudentID
            txtHoTen.Text = row.Cells[1].Value?.ToString(); // FullName
            cbKhoa.Text = row.Cells[2].Value?.ToString(); // FacultyName
            txtDiemTB.Text = row.Cells[3].Value?.ToString(); // AverageScore

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
