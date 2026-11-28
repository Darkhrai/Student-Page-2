using System;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            cboRole.SelectedIndex = 0; // Student by default
            UpdatePasscodeState();
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePasscodeState();
        }

        private void UpdatePasscodeState()
        {
            bool isStudent = cboRole.SelectedIndex == 0;
            txtPasscode.Enabled = !isStudent;
            if (isStudent)
            {
                txtPasscode.Clear();
                txtPasscode.PlaceholderText = "Not required for Students";
            }
            else
            {
                txtPasscode.PlaceholderText = "Enter Chair or Dean passcode";
                txtPasscode.Focus();
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            string selected = cboRole.SelectedItem?.ToString() ?? "Student";

            if (selected == "Student")
            {
                AppealManager.CurrentRole = "Student";
                AppealManager.IsReviewMode = false;
                AppealManager.ResetNewAppeal();
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            string code = txtPasscode.Text.Trim();
            if (selected == "Department Chair" && code == "chair123")
            {
                AppealManager.CurrentRole = "Chair";
                AppealManager.IsReviewMode = true;
                AppealManager.ResetNewAppeal();
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            if (selected == "Dean" && code == "dean123")
            {
                AppealManager.CurrentRole = "Dean";
                AppealManager.IsReviewMode = true;
                AppealManager.ResetNewAppeal();
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            MessageBox.Show(
                "Invalid passcode for the selected role.\n(Demo: chair123 for Chair, dean123 for Dean)",
                "Access Denied",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtPasscode.SelectAll();
            txtPasscode.Focus();
        }
    }
}
