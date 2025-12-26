using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using QLSV.School;

namespace QLSV
{
    public partial class Form1 : Form
    {
        private SchoolContext _context;
        private BindingSource _bindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _context = new SchoolContext();
            _context.SchoolDBs.Load();

            // fill majors from existing data (distinct) for convenience
            var majors = _context.SchoolDBs.Select(s => s.Major).Where(m => m != null).Distinct().ToList();
            cboMajor.Items.AddRange(majors.Cast<object>().ToArray());

            _bindingSource.DataSource = _context.SchoolDBs.Local.ToBindingList();
            dgvStudents.DataSource = _bindingSource;

            // configure columns
            if (dgvStudents.Columns["StudentId"] != null)
                dgvStudents.Columns["StudentId"].ReadOnly = true;

            UpdateControlsFromCurrent();
        }

        private void TrySaveChanges()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message);
            }
        }

        private void UpdateControlsFromCurrent()
        {
            if (_bindingSource.Current is SchoolDB current)
            {
                txtFullName.Text = current.FullName;
                txtAge.Text = current.Age?.ToString() ?? string.Empty;
                cboMajor.Text = current.Major ?? string.Empty;
            }
            else
            {
                txtFullName.Text = string.Empty;
                txtAge.Text = string.Empty;
                cboMajor.Text = string.Empty;
            }
        }

        private void dgvStudents_CurrentCellChanged(object sender, EventArgs e)
        {
            UpdateControlsFromCurrent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("FullName is required.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age))
            {
                age = 0;
            }

            var student = new SchoolDB
            {
                FullName = txtFullName.Text.Trim(),
                Age = age,
                Major = cboMajor.Text.Trim()
            };

            _context.SchoolDBs.Add(student);
            TrySaveChanges();

            // refresh majors list
            if (!string.IsNullOrEmpty(student.Major) && !cboMajor.Items.Contains(student.Major))
                cboMajor.Items.Add(student.Major);

            _bindingSource.Position = _bindingSource.IndexOf(student);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!(_bindingSource.Current is SchoolDB current))
                return;

            var res = MessageBox.Show("Xóa sinh viên đang chọn?", "Confirm", MessageBoxButtons.YesNo);
            if (res != DialogResult.Yes)
                return;

            _context.SchoolDBs.Remove(current);
            TrySaveChanges();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!(_bindingSource.Current is SchoolDB current))
                return;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("FullName is required.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age))
                age = 0;

            current.FullName = txtFullName.Text.Trim();
            current.Age = age;
            current.Major = cboMajor.Text.Trim();

            _context.Entry(current).State = EntityState.Modified;
            TrySaveChanges();

            if (!string.IsNullOrEmpty(current.Major) && !cboMajor.Items.Contains(current.Major))
                cboMajor.Items.Add(current.Major);

            // refresh grid
            dgvStudents.Refresh();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Position > 0)
                _bindingSource.Position--;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Position < _bindingSource.Count - 1)
                _bindingSource.Position++;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
