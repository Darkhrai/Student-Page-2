using System;
using System.IO;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class Form1 : Form
    {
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

            ApplyLockingMode(AppealManager.IsReviewMode);
            PopulateControlsFromRecord();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // 1. Validation (unless in review mode where we are just reading)
            if (!AppealManager.IsReviewMode)
            {
                if (string.IsNullOrWhiteSpace(txtStudentName.Text))
                {
                    MessageBox.Show("Please enter the student's name before proceeding.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStudentName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtStudentId.Text))
                {
                    MessageBox.Show("Please enter the student ID number before proceeding.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStudentId.Focus();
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
            }

            // 2. Save Page 1 inputs into master record
            SaveControlsToRecord();

            // 3. Open Page 2 (ResolutionForm)
            using var page2 = new ResolutionForm();
            this.Hide();
            page2.ShowDialog();
            this.Show();

            // Refresh upon returning
            PopulateControlsFromRecord();
            ApplyLockingMode(AppealManager.IsReviewMode);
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
                    var record = AppealManager.LoadAppeal(ofd.FileName);
                    AppealManager.IsReviewMode = record.IsLocked;

                    PopulateControlsFromRecord();
                    ApplyLockingMode(AppealManager.IsReviewMode);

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
            using var searchForm = new SearchAppealForm();
            if (searchForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(searchForm.SelectedAppealPath))
            {
                try
                {
                    var record = AppealManager.LoadAppeal(searchForm.SelectedAppealPath);
                    // Chair / Dean search activates Review Mode with student fields locked
                    AppealManager.IsReviewMode = true;

                    PopulateControlsFromRecord();
                    ApplyLockingMode(true);

                    MessageBox.Show(
                        $"Loaded appeal for {record.StudentName} in Chair/Dean Review Mode.\nStudent fields are locked to prevent tampering.",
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (AppealManager.IsReviewMode)
            {
                // Switch back to Student Mode
                if (MessageBox.Show("Switch back to Student Entry Mode and clear fields?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AppealManager.IsReviewMode = false;
                    AppealManager.Current = new AppealRecord();
                    PopulateControlsFromRecord();
                    ApplyLockingMode(false);
                }
                return;
            }

            if (MessageBox.Show("Are you sure you want to clear all entered details?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AppealManager.Current = new AppealRecord();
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

        private void ApplyLockingMode(bool isReviewMode)
        {
            // Navigation & Locking requirement: Unauthorized users cannot edit student statement
            txtStudentName.ReadOnly = isReviewMode;
            txtStudentId.ReadOnly = isReviewMode;
            txtEmail.ReadOnly = isReviewMode;
            txtInstructor.ReadOnly = isReviewMode;
            txtCourse.ReadOnly = isReviewMode;
            cboTerm.Enabled = !isReviewMode;
            currentTime.Enabled = !isReviewMode;
            txtAppealSummary.ReadOnly = isReviewMode;

            if (isReviewMode)
            {
                lblModeBadge.Text = "MODE: CHAIR && DEAN REVIEW (LOCKED)";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(243, 232, 255);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(126, 34, 206);
            }
            else
            {
                lblModeBadge.Text = "MODE: STUDENT ENTRY";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            }
        }
    }
}
