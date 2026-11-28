using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class ResolutionForm : Form
    {
        public ResolutionForm()
        {
            InitializeComponent();
        }

        public ResolutionForm(string instructorName) : this()
        {
            if (!string.IsNullOrWhiteSpace(instructorName))
            {
                txtStep1Name.Text = instructorName;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation: Ensure at least Step 1 (Instructor) has details
            if (string.IsNullOrWhiteSpace(txtStep1Name.Text) && string.IsNullOrWhiteSpace(txtStep1Outcome.Text))
            {
                MessageBox.Show(
                    "Please provide at least Step 1 (Instructor/Faculty) resolution communication details before saving.",
                    "Missing Step 1 Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtStep1Name.Focus();
                return;
            }
            var sb = new StringBuilder();
            sb.AppendLine("Resolution steps successfully recorded!");
            sb.AppendLine();
            if (!string.IsNullOrWhiteSpace(txtStep1Name.Text) || !string.IsNullOrWhiteSpace(txtStep1Outcome.Text))
            {
                sb.AppendLine($"• Step 1 (Instructor): {txtStep1Name.Text.Trim()} - Documented");
            }
            if (!string.IsNullOrWhiteSpace(txtStep2Name.Text) || !string.IsNullOrWhiteSpace(txtStep2Outcome.Text))
            {
                sb.AppendLine($"• Step 2 (Dept Chair): {txtStep2Name.Text.Trim()} - Documented");
            }
            if (!string.IsNullOrWhiteSpace(txtStep3Name.Text) || !string.IsNullOrWhiteSpace(txtStep3Outcome.Text))
            {
                sb.AppendLine($"• Step 3 (Dean): {txtStep3Name.Text.Trim()} - Documented");
            }
            MessageBox.Show(sb.ToString(), "Resolution Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to clear all resolution details?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                txtStep1Name.Clear();
                txtStep1Outcome.Clear();
                txtStep2Name.Clear();
                txtStep2Outcome.Clear();
                txtStep3Name.Clear();
                txtStep3Outcome.Clear();
                txtStep1Name.Focus();
            }
        }
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStep1Outcome.Text) &&
                string.IsNullOrWhiteSpace(txtStep2Outcome.Text) &&
                string.IsNullOrWhiteSpace(txtStep3Outcome.Text))
            {
                MessageBox.Show("Please enter some resolution details before exporting.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog.Title = "Save Seeking Resolution Steps";
            saveFileDialog.FileName = $"Resolution_Steps_{DateTime.Now:yyyyMMdd}.txt";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                var content = new StringBuilder();
                content.AppendLine("==================================================");
                content.AppendLine("         SEEKING RESOLUTION RECORD (PAGE 2)");
                content.AppendLine("==================================================");
                content.AppendLine($"Date Exported : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                content.AppendLine("--------------------------------------------------");
                content.AppendLine("STEP 1: INSTRUCTOR OR FACULTY MEMBER");
                content.AppendLine($"Name    : {txtStep1Name.Text.Trim()}");
                content.AppendLine($"Outcome : {txtStep1Outcome.Text.Trim()}");
                content.AppendLine("--------------------------------------------------");
                content.AppendLine("STEP 2: DEPARTMENT CHAIR OR PROGRAM DIRECTOR");
                content.AppendLine($"Name    : {txtStep2Name.Text.Trim()}");
                content.AppendLine($"Outcome : {txtStep2Outcome.Text.Trim()}");
                content.AppendLine("--------------------------------------------------");
                content.AppendLine("STEP 3: DEAN OR FACULTY DESIGNATE");
                content.AppendLine($"Name    : {txtStep3Name.Text.Trim()}");
                content.AppendLine($"Outcome : {txtStep3Outcome.Text.Trim()}");
                content.AppendLine("==================================================");
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, content.ToString());
                    MessageBox.Show("Resolution steps successfully exported to file!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResolutionForm_Load(object sender, EventArgs e) { }
        private void btnNext_Click(object sender, EventArgs e) { }
        private void btnBack_Click(object sender, EventArgs e) { this.Close(); }
        private void btnSaveDraft_Click(object sender, EventArgs e) { }
        private void Step1_TextChanged(object sender, EventArgs e) { }
        private void Step2_TextChanged(object sender, EventArgs e) { }
    }
}