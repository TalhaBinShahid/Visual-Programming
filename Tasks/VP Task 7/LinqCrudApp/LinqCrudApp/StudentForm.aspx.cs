using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace LinqCrudApp
{
    public partial class StudentForm : System.Web.UI.Page
    {
        public static List<Student> studentList = new List<Student>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (studentList.Count == 0)
                {
                    studentList.Add(new Student
                    {
                        ID = 1,
                        Name = "Alyan Ahmed",
                        Email = "alyan@example.com",
                        City = "Rawalpindi",
                        Age = 22,
                        Phone = "0300-1234567",
                        Course = "Computer Science",
                        Gender = "Male"
                    });

                    studentList.Add(new Student
                    {
                        ID = 2,
                        Name = "Zain Khan",
                        Email = "zain@example.com",
                        City = "Rawalpindi",
                        Age = 20,
                        Phone = "0301-2345678",
                        Course = "Software Engineering",
                        Gender = "Male"
                    });

                    studentList.Add(new Student
                    {
                        ID = 3,
                        Name = "Ali Hassan",
                        Email = "ali@example.com",
                        City = "Islamabad",
                        Age = 25,
                        Phone = "0302-3456789",
                        Course = "Information Technology",
                        Gender = "Male"
                    });

                    studentList.Add(new Student
                    {
                        ID = 4,
                        Name = "Fatima Noor",
                        Email = "fatima@example.com",
                        City = "Islamabad",
                        Age = 21,
                        Phone = "0303-4567890",
                        Course = "Data Science",
                        Gender = "Female"
                    });

                    studentList.Add(new Student
                    {
                        ID = 5,
                        Name = "Sara Ali",
                        Email = "sara@example.com",
                        City = "Rawalpindi",
                        Age = 23,
                        Phone = "0304-5678901",
                        Course = "Computer Science",
                        Gender = "Female"
                    });

                    studentList.Add(new Student
                    {
                        ID = 6,
                        Name = "Hamza Malik",
                        Email = "hamza@example.com",
                        City = "Lahore",
                        Age = 24,
                        Phone = "0305-6789012",
                        Course = "Cyber Security",
                        Gender = "Male"
                    });
                }
                BindGrid();
            }
        }

        private void BindGrid()
        {
            gvStudents.DataSource = studentList;
            gvStudents.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Student newStudent = new Student
            {
                ID = int.Parse(txtId.Text),
                Name = txtName.Text,
                Email = txtEmail.Text,
                City = txtCity.Text,
                Age = int.Parse(txtAge.Text),
                Phone = txtPhone.Text,
                Course = ddlCourse.SelectedValue,
                Gender = rbGender.SelectedValue
            };
            studentList.Add(newStudent);
            BindGrid();
            ClearInputs();
            lblMessage.Text = "Student Added Successfully!";
        }

        private void ClearInputs()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtCity.Text = "";
            txtAge.Text = "";
            txtPhone.Text = "";
            ddlCourse.SelectedIndex = 0;
            rbGender.ClearSelection();
        }

        protected void gvStudents_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvStudents_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;
            BindGrid();
        }

        protected void gvStudents_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvStudents.Rows[e.RowIndex];

            string name = (row.Cells[1].Controls[0] as TextBox).Text;
            string email = (row.Cells[2].Controls[0] as TextBox).Text;
            string city = (row.Cells[3].Controls[0] as TextBox).Text;
            int age = int.Parse((row.Cells[4].Controls[0] as TextBox).Text);
            string phone = (row.Cells[5].Controls[0] as TextBox).Text;
            string course = (row.Cells[6].Controls[0] as TextBox).Text;
            string gender = (row.Cells[7].Controls[0] as TextBox).Text;

            Student obj = studentList.FirstOrDefault(x => x.ID == id);
            if (obj != null)
            {
                obj.Name = name;
                obj.Email = email;
                obj.City = city;
                obj.Age = age;
                obj.Phone = phone;
                obj.Course = course;
                obj.Gender = gender;
            }

            gvStudents.EditIndex = -1;
            BindGrid();
        }

        protected void gvStudents_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
            Student obj = studentList.FirstOrDefault(x => x.ID == id);
            if (obj != null)
            {
                studentList.Remove(obj);
            }
            BindGrid();
        }
    }
}