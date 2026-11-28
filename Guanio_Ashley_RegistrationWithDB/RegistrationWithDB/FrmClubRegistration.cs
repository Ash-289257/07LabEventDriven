using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            try
            {
                clubRegistrationQuery = new ClubRegistrationQuery();
                count = clubRegistrationQuery.GetMaxID();   // continue the ID after existing rows
                RefreshListOfClubMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to ClubDB. Run the SQL scripts in SSMS first and check the connection string in ClubRegistrationQuery.cs.\n\n" + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        private int RegistrationID()
        {
            count += 1;
            return count;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtStudentID.Text.Trim() == "" || txtLastName.Text.Trim() == "" ||
                txtFirstName.Text.Trim() == "" || txtAge.Text.Trim() == "" ||
                cboGender.SelectedIndex < 0 || cboProgram.SelectedIndex < 0)
            {
                MessageBox.Show("Please fill in all the fields.");
                return;
            }

            if (!long.TryParse(txtStudentID.Text, out StudentId) || !int.TryParse(txtAge.Text, out Age))
            {
                MessageBox.Show("Student ID and Age must be numbers.");
                return;
            }

            try
            {
                ID = RegistrationID();
                LastName = txtLastName.Text;
                FirstName = txtFirstName.Text;
                MiddleName = txtMiddleName.Text;
                Gender = cboGender.Text;
                Program = cboProgram.Text;

                clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
                MessageBox.Show("Student registered.");
                RefreshListOfClubMembers();
            }
            catch (Exception ex)
            {
                count -= 1;   // the insert failed, so give the ID back
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            FrmUpdateMember frm = new FrmUpdateMember();
            frm.ShowDialog();
            RefreshListOfClubMembers();   // show the updated data after the form closes
        }
    }
}
