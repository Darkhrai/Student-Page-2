using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class resolutionSought : Form
    {
        public resolutionSought()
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

        private void resolutionSought_Load(object sender, EventArgs e)
        {
            PopulateControlsFromRecord();
            ApplyLockingMode(AppealManager.IsReviewMode || AppealManager.Current.IsLocked);
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Supporting Document";
            ofd.Filter = "Documents (*.pdf;*.docx;*.txt;*.png;*.jpg)|*.pdf;*.docx;*.txt;*.png;*.jpg|All Files (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtAttachedFile.Text = ofd.FileName;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (AppealManager.IsReviewMode || AppealManager.Current.IsLocked)
            {
                // In review or submitted-locked mode, button acts as Close
                this.Close();
                return;
            }

            // 1. Validation
            if (string.IsNullOrWhiteSpace(txtResolutionSought.Text))
            {
                MessageBox.Show("Please specify the resolution or outcome you are seeking.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtResolutionSought.Focus();
                return;
            }

            if (!chkResolutionAttempted.Checked)
            {
                MessageBox.Show("Please confirm that you have attempted prior resolution (Checklist item 1).", "Checklist Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkResolutionAttempted.Focus();
                return;
            }

            if (!chkTruthful.Checked)
            {
                MessageBox.Show("You must certify that all provided information is truthful and accurate.", "Certification Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkTruthful.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSignature.Text))
            {
                MessageBox.Show("Please enter your name as a digital signature.", "Signature Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSignature.Focus();
                return;
            }

            // 2. Save all data and finalize
            SaveControlsToRecord();
            var record = AppealManager.Current;
            record.SubmissionDate = DateTime.Now; // the real date of submission, set by the program

            string savedPath = "";
            try
            {
                // Always save into the Appeals folder (so Search finds it),
                // without overwriting an earlier submitted appeal.
                string submitPath = AppealManager.GetSubmitPath(record);

                record.Status = "Submitted";
                record.IsLocked = true; // Lock appeal upon final submission
                savedPath = AppealManager.SaveAppeal(record, submitPath);
                AppealManager.IsReviewMode = true;
            }
            catch (Exception ex)
            {
                // Saving failed, so the appeal is NOT submitted. Unlock it so the student can try again.
                record.Status = "Draft";
                record.IsLocked = false;
                MessageBox.Show($"Failed to save final appeal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Run Python Linker if available to generate official summary
            RunPythonLinker(savedPath);

            MessageBox.Show(
                $"Academic Appeal Successfully Finalized and Submitted!\n\n" +
                $"• Student: {record.StudentName} ({record.StudentId})\n" +
                $"• Course: {record.Course}\n" +
                $"• Saved To: {savedPath}\n\n" +
                $"The appeal is now locked and available for Chair and Dean review via the Search tool.",
                "Submission Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void RunPythonLinker(string jsonPath)
        {
            string scriptPath = Path.Combine(Application.StartupPath, "link_appeal.py");
            if (!File.Exists(scriptPath))
            {
                scriptPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "link_appeal.py"));
            }
            if (!File.Exists(scriptPath))
            {
                scriptPath = Path.GetFullPath("link_appeal.py");
            }

            if (!File.Exists(scriptPath)) return;

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = $"\"{scriptPath}\" \"{jsonPath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using Process? proc = Process.Start(psi);
                proc?.WaitForExit(3000);
            }
            catch
            {
                // Non-fatal if Python cannot run directly here
            }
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
            if (AppealManager.IsReviewMode) return;

            if (MessageBox.Show("Are you sure you want to clear Page 3?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                txtResolutionSought.Clear();
                txtAttachedFile.Clear();
                chkResolutionAttempted.Checked = false;
                chkOutcomeIdentified.Checked = false;
                chkTruthful.Checked = false;
                chkFeePaid.Checked = false;
                txtSignature.Clear();
                dtpDate.Value = DateTime.Now;
                txtResolutionSought.Focus();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (!AppealManager.IsReviewMode && !AppealManager.Current.IsLocked)
            {
                SaveControlsToRecord();
            }
            this.Close();
        }

        private void SaveControlsToRecord()
        {
            var record = AppealManager.Current;
            record.ResolutionSought = txtResolutionSought.Text.Trim();
            record.AttachedFile = txtAttachedFile.Text.Trim();
            record.AttemptedResolution = chkResolutionAttempted.Checked;
            record.OutcomeIdentified = chkOutcomeIdentified.Checked;
            record.TruthfulCertified = chkTruthful.Checked;
            record.FeePaid = chkFeePaid.Checked;
            record.Signature = txtSignature.Text.Trim();
            record.SubmissionDate = dtpDate.Value;
        }

        private void PopulateControlsFromRecord()
        {
            var record = AppealManager.Current;
            txtResolutionSought.Text = record.ResolutionSought;
            txtAttachedFile.Text = record.AttachedFile;
            chkResolutionAttempted.Checked = record.AttemptedResolution;
            chkOutcomeIdentified.Checked = record.OutcomeIdentified;
            chkTruthful.Checked = record.TruthfulCertified;
            chkFeePaid.Checked = record.FeePaid;
            txtSignature.Text = string.IsNullOrWhiteSpace(record.Signature) ? record.StudentName : record.Signature;
            dtpDate.Value = record.SubmissionDate > DateTime.MinValue ? record.SubmissionDate : DateTime.Now;
        }

        private void ApplyLockingMode(bool locked)
        {
            txtResolutionSought.ReadOnly = locked;
            btnBrowseFile.Enabled = !locked;
            chkResolutionAttempted.Enabled = !locked;
            chkOutcomeIdentified.Enabled = !locked;
            chkTruthful.Enabled = !locked;
            chkFeePaid.Enabled = !locked;
            txtSignature.ReadOnly = locked;
            dtpDate.Enabled = false; // the date is set automatically when you submit, so it can't be changed
            btnClear.Enabled = !locked;
            btnSaveDraft.Enabled = !locked;

            if (AppealManager.IsChairOrDean)
            {
                lblModeBadge.Text = $"MODE: {AppealManager.CurrentRole.ToUpper()} REVIEW (LOCKED)";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(243, 232, 255);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(126, 34, 206);
                btnSubmit.Text = "Close Review";
            }
            else if (locked)
            {
                lblModeBadge.Text = "MODE: SUBMITTED (LOCKED)";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
                btnSubmit.Text = "Close (Submitted)";
            }
            else
            {
                lblModeBadge.Text = "MODE: STUDENT ENTRY";
                lblModeBadge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
                btnSubmit.Text = "Final Submit Appeal";
            }

            // Keep the badge inside the window's right edge, however long its text is.
            lblModeBadge.Left = this.ClientSize.Width - lblModeBadge.Width - 25;
        }
    }
}
