using System.Text;

namespace Student_Page;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        cboTerm.SelectedIndex = 0; // Default to "Fall"
        currentTime.Value = DateTime.Now.Year;
    }

    private void btnSubmit_Click(object sender, EventArgs e)
    {
        // Validation for required fields
        if (string.IsNullOrWhiteSpace(txtStudentName.Text))
        {
            MessageBox.Show("Please enter the student's name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtStudentName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtStudentId.Text))
        {
            MessageBox.Show("Please enter the student ID number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtStudentId.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtCourse.Text))
        {
            MessageBox.Show("Please enter the course name or code.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCourse.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtAppealSummary.Text))
        {
            MessageBox.Show("Please enter a summary or reason for your appeal.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtAppealSummary.Focus();
            return;
        }

        // Summary Confirmation Dialog
        var confirmationText = new StringBuilder();
        confirmationText.AppendLine("Your appeal has been successfully prepared!");
        confirmationText.AppendLine();
        confirmationText.AppendLine($"• Student: {txtStudentName.Text.Trim()} (ID: {txtStudentId.Text.Trim()})");
        confirmationText.AppendLine($"• Email: {(string.IsNullOrWhiteSpace(txtEmail.Text) ? "N/A" : txtEmail.Text.Trim())}");
        confirmationText.AppendLine($"• Course: {txtCourse.Text.Trim()}");
        confirmationText.AppendLine($"• Instructor: {(string.IsNullOrWhiteSpace(txtInstructor.Text) ? "N/A" : txtInstructor.Text.Trim())}");
        confirmationText.AppendLine($"• Term: {cboTerm.SelectedItem} {currentTime.Value}");
        confirmationText.AppendLine();
        confirmationText.AppendLine("Would you like to clear the form after submission?");

        DialogResult result = MessageBox.Show(
            confirmationText.ToString(),
            "Appeal Submitted Successfully",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information);

        if (result == DialogResult.Yes)
        {
            ResetForm();
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        DialogResult confirm = MessageBox.Show(
            "Are you sure you want to clear all entered details?",
            "Confirm Reset",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            ResetForm();
        }
    }

    private void btnSaveToFile_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtStudentName.Text) && string.IsNullOrWhiteSpace(txtAppealSummary.Text))
        {
            MessageBox.Show("Please enter some details before exporting.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog saveFileDialog = new SaveFileDialog();
        saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
        saveFileDialog.Title = "Save Appeal Summary";
        saveFileDialog.FileName = $"Appeal_{txtStudentId.Text.Trim()}_{DateTime.Now:yyyyMMdd}.txt";

        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            var content = new StringBuilder();
            content.AppendLine("==================================================");
            content.AppendLine("         STUDENT ACADEMIC APPEAL FORM");
            content.AppendLine("==================================================");
            content.AppendLine($"Date Submitted : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            content.AppendLine($"Student Name   : {txtStudentName.Text.Trim()}");
            content.AppendLine($"Student ID #   : {txtStudentId.Text.Trim()}");
            content.AppendLine($"Student Email  : {txtEmail.Text.Trim()}");
            content.AppendLine($"Instructor     : {txtInstructor.Text.Trim()}");
            content.AppendLine($"Course         : {txtCourse.Text.Trim()}");
            content.AppendLine($"Academic Term  : {cboTerm.SelectedItem} {currentTime.Value}");
            content.AppendLine("--------------------------------------------------");
            content.AppendLine("SUMMARY OF APPEAL:");
            content.AppendLine("--------------------------------------------------");
            content.AppendLine(txtAppealSummary.Text.Trim());
            content.AppendLine("==================================================");

            try
            {
                File.WriteAllText(saveFileDialog.FileName, content.ToString());
                MessageBox.Show("Appeal successfully exported to file!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void ResetForm()
    {
        txtStudentName.Clear();
        txtStudentId.Clear();
        txtEmail.Clear();
        txtInstructor.Clear();
        txtCourse.Clear();
        cboTerm.SelectedIndex = 0;
        currentTime.Value = DateTime.Now.Year;
        txtAppealSummary.Clear();
        txtStudentName.Focus();
    }
}
(no newline at end of file)