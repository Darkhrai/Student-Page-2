using System;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class ResolutionForm : Form
    {
        public ResolutionForm()
        {
            InitializeComponent();
            this.FormClosing += (s, e) =>
            {
                if (!AppealManager.IsReviewMode && !AppealManager.Current.IsLocked)
                {
                    SaveControlsToRecord();
                }
            };
        }

        public ResolutionForm(string instructorName) : this()
        {
            if (!string.IsNullOrWhiteSpace(instructorName))
            {
                txtStep1Name.Text = instructorName;
            }
        }

        private void ResolutionForm_Load(object sender, EventArgs e)
        {
            PopulateControlsFromRecord();
            UpdateStepLocking();
            ApplyModeStyling(AppealManager.IsReviewMode || AppealManager.Current.IsLocked);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            bool locked = AppealManager.IsReviewMode || AppealManager.Current.IsLocked;

            // Validate that at least Step 1 is filled (unless locked/review mode)
            if (!locked)
            {
                if (string.IsNullOrWhiteSpace(txtStep1Name.Text) && string.IsNullOrWhiteSpace(txtStep1Outcome.Text))
                {
                    MessageBox.Show(
                        "Please provide your communication details for Step 1 (Instructor) before proceeding.",
                        "Step 1 Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtStep1Name.Focus();
                    return;
                }

                SaveControlsToRecord();
            }

            // Open Page 3 (resolutionSought)
            using var page3 = new resolutionSought();
            this.Hide();
            page3.ShowDialog();
            this.Show();

            PopulateControlsFromRecord();
            UpdateStepLocking();
            ApplyModeStyling(AppealManager.IsReviewMode || AppealManager.Current.IsLocked);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (!AppealManager.IsReviewMode && !AppealManager.Current.IsLocked)
            {
                SaveControlsToRecord();
            }
            this.Close();
        }

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            SaveControlsToRecord();

            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Appeal JSON (*.json)|*.json";
            sfd.Title = "Save Appeal Draft";
            string id = string.IsNullOrWhiteSpace(AppealManager.Current.StudentId) ? "Draft" : AppealManager.Current.StudentId.Trim();
            sfd.FileName = $"Appeal_{id}.json";
            sfd.InitialDirectory = AppealManager.GetAppealsDirectory();

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    AppealManager.SaveAppeal(AppealManager.Current, sfd.FileName);
                    MessageBox.Show("Appeal draft saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (AppealManager.IsReviewMode || AppealManager.Current.IsLocked) return;

            if (MessageBox.Show("Are you sure you want to clear Page 2 fields?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                txtStep1Name.Clear();
                txtStep1Outcome.Clear();
                txtStep2Name.Clear();
                txtStep2Outcome.Clear();
                txtStep3Name.Clear();
                txtStep3Outcome.Clear();
                UpdateStepLocking();
                txtStep1Name.Focus();
            }
        }

        private void Step1_TextChanged(object sender, EventArgs e)
        {
            UpdateStepLocking();
        }

        private void Step2_TextChanged(object sender, EventArgs e)
        {
            UpdateStepLocking();
        }

        /// <summary>
        /// Navigation & Locking: Step 2 is locked until Step 1 has content; Step 3 is locked until Step 2 has content.
        /// </summary>
        private void UpdateStepLocking()
        {
            if (AppealManager.IsReviewMode || AppealManager.Current.IsLocked)
            {
                // In locked/review mode, all steps are enabled for reading (textboxes are ReadOnly)
                grpStep1.Enabled = true;
                grpStep2.Enabled = true;
                grpStep3.Enabled = true;
                return;
            }

            bool step1HasContent = !string.IsNullOrWhiteSpace(txtStep1Name.Text) || !string.IsNullOrWhiteSpace(txtStep1Outcome.Text);
            grpStep2.Enabled = step1HasContent;

            bool step2HasContent = !string.IsNullOrWhiteSpace(txtStep2Name.Text) || !string.IsNullOrWhiteSpace(txtStep2Outcome.Text);
            grpStep3.Enabled = step1HasContent && step2HasContent;
        }

        private void SaveControlsToRecord()
        {
            var record = AppealManager.Current;
            record.Step1Name = txtStep1Name.Text.Trim();
            record.Step1Outcome = txtStep1Outcome.Text.Trim();
            record.Step2Name = txtStep2Name.Text.Trim();
            record.Step2Outcome = txtStep2Outcome.Text.Trim();
            record.Step3Name = txtStep3Name.Text.Trim();
            record.Step3Outcome = txtStep3Outcome.Text.Trim();
        }

        private void PopulateControlsFromRecord()
        {
            var record = AppealManager.Current;
            txtStep1Name.Text = record.Step1Name;
            txtStep1Outcome.Text = record.Step1Outcome;
            txtStep2Name.Text = record.Step2Name;
            txtStep2Outcome.Text = record.Step2Outcome;
            txtStep3Name.Text = record.Step3Name;
            txtStep3Outcome.Text = record.Step3Outcome;
        }

        private void ApplyModeStyling(bool locked)
        {
            txtStep1Name.ReadOnly = locked;
            txtStep1Outcome.ReadOnly = locked;
            txtStep2Name.ReadOnly = locked;
            txtStep2Outcome.ReadOnly = locked;
            txtStep3Name.ReadOnly = locked;
            txtStep3Outcome.ReadOnly = locked;
            btnClear.Enabled = !locked;
            btnSaveDraft.Enabled = !locked;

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
