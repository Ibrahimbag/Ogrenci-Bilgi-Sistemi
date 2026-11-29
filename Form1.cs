using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Staj_Takip_Sistemi
{
    public partial class Form1 : MaterialForm
    {
        public Form1()
        {
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;

            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800,
                Primary.BlueGrey900,
                Primary.BlueGrey500,
                Accent.LightBlue200,
                TextShade.WHITE
            );
        }

        StudentDBEntities db = new StudentDBEntities();

        int RegistryID = 0;
        int StudentID = 0;
        int LessonID = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            listele();
        }

        void listele()
        {
            dataGridView1.DataSource = db.Students
                .Select(s => new
                {
                    s.StudentID,
                    s.Name,
                    s.Surname,
                    s.Email
                })
                .ToList();

            dataGridView2.DataSource = db.Lessons
                .Select(l => new
                {
                    l.LessonID,
                    l.Name,
                    l.Description,
                    l.Credit,
                    l.Akts,
                    Semester = l.Semester == false ? "Güz" : "Bahar"
                })
                .ToList();

            dataGridView3.DataSource = db.LessonRegistrations
                .Select(r => new
                {
                    r.RegistryID,
                    r.StudentID,
                    r.LessonID,
                    r.RegistrationDate
                })
                .ToList();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            Students student = new Students
            {
                Name = txtNameStudent.Text,
                Surname = txtSurname.Text,
                Email = txtEmail.Text
            };

            db.Students.Add(student);
            db.SaveChanges();

            listele();
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            Students student = db.Students.Find(StudentID);
            db.Students.Remove(student);
            db.SaveChanges();

            listele();
        }

        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            Students student = db.Students.Find(StudentID);
            
            student.Name = txtNameStudent.Text;
            student.Surname= txtSurname.Text;
            student.Email= txtEmail.Text;
            
            db.SaveChanges();

            listele();
        }

        private void btnAddLesson_Click(object sender, EventArgs e)
        {
            Lessons lessons = new Lessons
            {
                Name = txtNameLesson.Text,
                Description = txtDesc.Text,
                Credit = sldCredit.Value,
                Akts = sldAkts.Value,
                Semester = cmbSemester.Text == "Güz" ? false : true,
            };

            db.Lessons.Add(lessons);
            db.SaveChanges();

            listele();
        }

        private void btnEditLesson_Click(object sender, EventArgs e)
        {
            Lessons lesson = db.Lessons.Find(LessonID);

            lesson.Name = txtNameLesson.Text;
            lesson.Description = txtDesc.Text;
            lesson.Credit = sldCredit.Value;
            lesson.Akts = sldAkts.Value;
            lesson.Semester = cmbSemester.Text == "Güz" ? false : true;

            db.SaveChanges();

            listele();
        }

        private void btnDeleteLesson_Click(object sender, EventArgs e)
        {
            Lessons lesson = db.Lessons.Find(LessonID);
            db.Lessons.Remove(lesson);
            db.SaveChanges();

            listele();
        }

        private void btnAddRegistry_Click(object sender, EventArgs e)
        {
            LessonRegistrations registry = new LessonRegistrations
            {
                StudentID = decimal.ToInt32(nmrStudentID.Value),
                LessonID = decimal.ToInt32(nmrLessonID.Value)
            };

            db.LessonRegistrations.Add(registry);
            db.SaveChanges();

            listele();
        }

        private void btnDeleteRegistry_Click(object sender, EventArgs e)
        {
            LessonRegistrations registry = db.LessonRegistrations.Find(RegistryID);
            db.LessonRegistrations.Remove(registry);
            db.SaveChanges();

            listele();
        }

        void getIds()
        {
            StudentID = decimal.ToInt32(nmrIdStudent.Value);
            LessonID = decimal.ToInt32(nmrIdLesson.Value);
            RegistryID = decimal.ToInt32(nmrRegistryID.Value);
        }

        private void nmrId_ValueChanged(object sender, EventArgs e)
        {
            getIds();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            StudentID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            nmrIdStudent.Value = StudentID;

            txtNameStudent.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtSurname.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LessonID = int.Parse(dataGridView2.CurrentRow.Cells[0].Value.ToString());
            nmrIdLesson.Value = LessonID;

            txtNameLesson.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            txtDesc.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
            sldCredit.Value = int.Parse(dataGridView2.CurrentRow.Cells[3].Value.ToString());
            sldAkts.Value = int.Parse(dataGridView2.CurrentRow.Cells[4].Value.ToString());
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            RegistryID = int.Parse(dataGridView3.CurrentRow.Cells[0].Value.ToString());
            nmrRegistryID.Value = RegistryID;
            nmrStudentID.Value = int.Parse(dataGridView3.CurrentRow.Cells[1].Value.ToString());
            nmrLessonID.Value = int.Parse(dataGridView3.CurrentRow.Cells[2].Value.ToString());
        }
    }
}
