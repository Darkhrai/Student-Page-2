using System;
using System.IO;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class Form1 : Form
    {
        public bool SwitchRoleRequested = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cboTerm.SelectedIndex < 0)
            {
                cboTerm.SelectedIndex = 0; // "Fall"
            }
            currentTime.Value = DateTime.Now.Year;

            // Chair/Dean get the Search button. Students get the Load button.
            // (Chair/Dean open appeals through Search, so they can't load a student's draft and edit it.)
            btnSearch.Visible = AppealManager.IsChairOrDean;
            btnLoadAppeal.Visible = !AppealManager.IsChairOrDean;

            // Ask before closing, so a student doesn't lose work by accident.
            this.FormClosing += Form1_FormClosing;

            PopulateControlsFromRecord();
            ApplyLockingMode(AppealManager.IsReviewMode || AppealManager.Current.IsLocked);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            bool isLocked = AppealManager.IsReviewMode || AppealManager.Current.IsLocked;

            // 1. Validation (unless locked/review mode where we are just reading)
            if (!isLocked)
            {
                if (string.IsNullOrWhiteSpace(txtStudentName.Text))
                {
                    MessageBox.Show("Please enter the student's name before proceeding.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStudentName.Focus();
                    return;
                }

                string studentId = txtStudentId.Text.Trim();
                if (!Regex.IsMatch(studentId, @"^[A-Za-z0-9\-]{5,15}$"))
                {
                    MessageBox.Show("Please enter a valid Student ID (5-15 letters or numbers, e.g., S1098234).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStudentId.Focus();
                    return;
                }

                string email = txtEmail.Text.Trim();
                if (string.IsNullOrWhiteSpace(email) || !MailAddress.TryCreate(email, out var addr) || !addr.Host.Contains('.'))
                {
                    MessageBox.Show("Please enter a valid email address (e.g., student@university.edu).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCourse.Text))
                {
                    MessageBox.Show("Please enter the course name or code before proceeding.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCourse.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAppealSummary.Text))
                {
                    MessageBox.Show("Please enter a summary of the issue you are appealing before proceeding.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAppealSummary.Focus();
                    return;
                }

                // 2. Save Page 1 inputs into master record
                SaveControlsToRecord();
            }

            // 3. Open Page 2 (ResolutionForm)
            using var page2 = new ResolutionForm();
            this.Hide();
            page2.ShowDialog();
            this.Show();

            // Refresh upon returning
            PopulateControlsFromRecord();
            ApplyLockingMode(AppealManager.IsReviewMode || AppealManager.Current.IsLocked);
        }

        private void btnSaveAppeal_Click(object sender, EventArgs e)
        {
            SaveControlsToRecord();

            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Appeal JSON (*.json)|*.json";
            sfd.Title = "Save Appeal Record";
            string id = string.IsNullOrWhiteSpace(AppealManager.Current.StudentId) ? "Draft" : AppealManager.Current.StudentId.Trim();
            sfd.FileName = $"Appeal_{id}.json";
            sfd.InitialDirectory = AppealManager.GetAppealsDirectory();

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    AppealManager.SaveAppeal(AppealManager.Current, sfd.FileName);
                    MessageBox.Show(
                        $"Appeal saved successfully!\nLocation: {sfd.FileName}",
                        "Save Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save appeal: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLoadAppeal_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Appeal JSON (*.json)|*.json|All Files (*.*)|*.*";
            ofd.Title = "Load Saved Appeal";
            ofd.InitialDirectory = AppealManager.GetAppealsDirectory();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Students can only load drafts. Submitted appeals are private
                    // and can only be opened by the Chair or Dean through Search.
                    var check = AppealManager.ReadAppeal(ofd.FileName);
                    if (check.IsLocked)
                    {
                        MessageBox.Show(
                            "This appeal has already been submitted.\nSubmitted appeals can only be opened by the Department Chair or Dean.",
                            "Access Denied",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    var record = AppealManager.LoadAppeal(ofd.FileName);
                    AppealManager.IsReviewMode = false;

                    PopulateControlsFromRecord();
                    ApplyLockingMode(false);

                    MessageBox.Show(
                        $"Appeal for {record.StudentName} (ID: {record.StudentId}) loaded successfully!",
                        "Load Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load appeal file: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!AppealManager.IsChairOrDean)
            {
                MessageBox.Show("Only the Department Chair or Dean can access the Appeal Search.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var searchForm = new SearchAppealForm();
            if (searchForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(searchForm.SelectedAppealPath))
            {
                try
                {
                    var record = AppealManager.LoadAppeal(searchForm.SelectedAppealPath);
                    AppealManager.IsReviewMode = true;

                    PopulateControlsFromRecord();
                    ApplyLockingMode(true);

                    MessageBox.Show(
                        $"Loaded appeal for {record.StudentName} in {AppealManager.CurrentRole} Review Mode.\nStudent fields are locked to prevent tampering.",
                        "Chair & Dean Review Mode",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading selected appeal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSwitchRole_Click(object sender, EventArgs e)
        {
            SwitchRoleRequested = true;
            this.Close();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Only warn a student who is still filling in an appeal.
            bool studentIsTyping = !AppealManager.IsReviewMode && !AppealManager.Current.IsLocked;
            bool formIsEmpty = string.IsNullOrWhiteSpace(txtStudentName.Text) && string.IsNullOrWhiteSpace(txtAppealSummary.Text);
            if (!studentIsTyping || formIsEmpty)
            {
                return;
            }

            var answer = MessageBox.Show(
                "Any changes you haven't saved with 'Save Draft' will be lost.\nDo you want to close anyway?",
                "Unsaved Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer == DialogResult.No)
            {
                e.Cancel = true;              // stay on the form
                SwitchRoleRequested = false;  // and cancel a Switch Role click
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (AppealManager.IsReviewMode || AppealManager.Current.IsLocked)
            {
                if (AppealManager.IsChairOrDean)
                {
                    MessageBox.Show("Review Mode is read-only. Use 'Search (Chair & Dean)' to open another appeal or 'Switch Role' to change roles.", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show("This appeal is already submitted and locked. Start a new blank appeal?", "New Appeal", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AppealManager.ResetNewAppeal();
                    PopulateControlsFromRecord();
                    ApplyLockingMode(false);
                }
                return;
            }

            if (MessageBox.Show("Are you sure you want to clear all entered details?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AppealManager.ResetNewAppeal();
                PopulateControlsFromRecord();
            }
        }

        private void SaveControlsToRecord()
        {
            var record = AppealManager.Current;
            record.StudentName = txtStudentName.Text.Trim();
            record.StudentId = txtStudentId.Text.Trim();
            record.StudentEmail = txtEmail.Text.Trim();
            record.Instructor = txtInstructor.Text.Trim();
            record.Course = txtCourse.Text.Trim();
            record.Term = cboTerm.SelectedItem?.ToString() ?? "Fall";
            record.Year = (int)currentTime.Value;
            record.AppealSummary = txtAppealSummary.Text.Trim();
        }

        private void PopulateControlsFromRecord()
        {
            var record = AppealManager.Current;
            txtStudentName.Text = record.StudentName;
            txtStudentId.Text = record.StudentId;
            txtEmail.Text = record.StudentEmail;
            txtInstructor.Text = record.Instructor;
            txtCourse.Text = record.Course;

            if (!string.IsNullOrWhiteSpace(record.Term))
            {
                int index = cboTerm.FindStringExact(record.Term);
                if (index >= 0) cboTerm.SelectedIndex = index;
            }

            if (record.Year >= currentTime.Minimum && record.Year <= currentTime.Maximum)
            {
                currentTime.Value = record.Year;
            }

            txtAppealSummary.Text = record.AppealSummary;
        }

        private void ApplyLockingMode(bool locked)
        {
            // Navigation & Locking requirement: Unauthorized users cannot edit submitted/reviewed statement
            txtStudentName.ReadOnly = locked;
            txtStudentId.ReadOnly = locked;
            txtEmail.ReadOnly = locked;
            txtInstructor.ReadOnly = locked;
            txtCourse.ReadOnly = locked;
            cboTerm.Enabled = !locked;
            currentTime.Enabled = !locked;
            txtAppealSummary.ReadOnly = locked;
            btnSaveAppeal.Enabled = !locked;

            if (AppealManager.IsChairOrDean)
            {
                lblModeBadge.Text = $"MODE: {AppealManager.CurrentRole.ToUpper()} REVIEW (LOCKED)";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(243, 232, 255);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(126, 34, 206);
            }
            else if (locked)
            {
                lblModeBadge.Text = "MODE: SUBMITTED (LOCKED)";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            }
            else
            {
                lblModeBadge.Text = "MODE: STUDENT ENTRY";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            }

            // Keep the badge inside the window's right edge, however long its text is.
            lblModeBadge.Left = this.ClientSize.Width - lblModeBadge.Width - 25;
        }
    }
}
