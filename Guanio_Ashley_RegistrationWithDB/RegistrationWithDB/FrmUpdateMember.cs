using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            cboStudentID.DisplayMember = "StudentId";
            cboStudentID.DataSource = clubRegistrationQuery.GetStudentIds();
            cboStudentID.SelectedIndex = -1;   // start blank, like Figure 2
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            cboGender.SelectedIndex = -1;
            cboProgram.SelectedIndex = -1;
        }

        private void cboStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            long id;
            if (cboStudentID.SelectedIndex < 0 || !long.TryParse(cboStudentID.Text, out id))
                return;

            if (clubRegistrationQuery.GetMember(id))
            {
                txtLastName.Text = clubRegistrationQuery._LastName;
                txtFirstName.Text = clubRegistrationQuery._FirstName;
                txtMiddleName.Text = clubRegistrationQuery._MiddleName;
                txtAge.Text = clubRegistrationQuery._Age.ToString();
                cboGender.Text = clubRegistrationQuery._Gender;
                cboProgram.Text = clubRegistrationQuery._Program;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            long id;
            int age;
            if (cboStudentID.SelectedIndex < 0 || !long.TryParse(cboStudentID.Text, out id))
            {
                MessageBox.Show("Select a Student ID first.");
                return;
            }
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Age must be a number.");
                return;
            }

            try
            {
                clubRegistrationQuery.UpdateMember(id, txtFirstName.Text, txtMiddleName.Text,
                    txtLastName.Text, age, cboGender.Text, cboProgram.Text);
                MessageBox.Show("Member updated.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
