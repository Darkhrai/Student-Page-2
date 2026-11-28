using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class resolutionSought : Form
    {
        public resolutionSought()
        {
            InitializeComponent();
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
            // 2. Prepare confirmation summary
            var sb = new StringBuilder();
            sb.AppendLine("Academic Appeal Successfully Submitted!");
            sb.AppendLine();
            sb.AppendLine($"• Digitally Signed By : {txtSignature.Text.Trim()}");
            sb.AppendLine($"• Date of Submission : {dtpDate.Value:yyyy-MM-dd}");
            sb.AppendLine($"• Prior Resolution   : Confirmed");
            sb.AppendLine($"• Truth Certification : Verified");
            sb.AppendLine($"• Fee Status          : {(chkFeePaid.Checked ? "Paid" : "Pending")}");
            sb.AppendLine($"• Attached Document   : {(string.IsNullOrWhiteSpace(txtAttachedFile.Text) ? "None" : Path.GetFileName(txtAttachedFile.Text))}");
            sb.AppendLine();
            sb.AppendLine("Your appeal has been recorded and will be submitted to the Appeal Hearing Panel.");
            MessageBox.Show(
                sb.ToString(),
                "Appeal Submitted Successfully",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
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
            this.Close();
        }

        private void resolutionSought_Load(object sender, EventArgs e) { }
        private void btnSaveDraft_Click(object sender, EventArgs e) { }
    }
}