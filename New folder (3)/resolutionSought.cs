namespace Student_Page;

// PAGE 3: Resolution sought, supporting file, checklist, signature and final submit.
public partial class resolutionSought : Form
{
    public resolutionSought()
    {
        InitializeComponent();
    }

    private void resolutionSought_Load(object sender, EventArgs e)
    {
        // Whenever this page closes (Back button or the X), keep what was typed.
        this.FormClosing += (s, args) =>
        {
            if (AppData.CanEdit) SaveToAppeal();
        };

        ShowAppeal();
        LockFields();
    }

    // ---------- Buttons ----------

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
        // In read-only mode this button just says "Close".
        if (!AppData.CanEdit)
        {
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

        // 2. Mark the appeal as submitted and save it into the Appeals folder
        SaveToAppeal();
        Appeal a = AppData.Current;
        a.SubmissionDate = DateTime.Now; // set by the program, not typed by the student
        a.IsSubmitted = true;            // from now on, AppData.CanEdit is false = everything locked

        string path;
        try
        {
            path = AppData.GetSubmitPath();
            AppData.SaveToFile(a, path);
        }
        catch (Exception ex)
        {
            a.IsSubmitted = false; // saving failed, so it is NOT submitted. The student can try again.
            MessageBox.Show($"Could not submit the appeal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // 3. Ask Python to combine all 3 pages into one text report (next to the saved appeal)
        string reportMessage;
        try
        {
            AppData.RunPython("link_appeal.py", path);
            reportMessage = "A full text report was created in the Appeals folder.";
        }
        catch
        {
            reportMessage = "(The text report could not be created because Python did not run.)";
        }

        // 4. Done
        MessageBox.Show(
            "Academic Appeal Successfully Submitted!\n\n" +
            $"• Student: {a.StudentName} ({a.StudentId})\n" +
            $"• Course: {a.Course}\n" +
            $"• Date: {a.SubmissionDate:yyyy-MM-dd}\n\n" +
            "The appeal is now locked and can be reviewed by the Department Chair and Dean.\n" +
            reportMessage + "\n\n" +
            "To start a new appeal, click 'Switch Role' on Page 1 and log in again.",
            "Appeal Submitted",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        this.Close();
    }

    private void btnSaveDraft_Click(object sender, EventArgs e)
    {
        SaveToAppeal();
        AppData.SaveDraft();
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
            txtResolutionSought.Focus();
        }
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        this.Close(); // FormClosing (above) saves the boxes first
    }

    // ---------- Helpers ----------

    // Copies the boxes on this page INTO the shared appeal.
    private void SaveToAppeal()
    {
        Appeal a = AppData.Current;
        a.ResolutionSought = txtResolutionSought.Text.Trim();
        a.AttachedFile = txtAttachedFile.Text.Trim();
        a.AttemptedResolution = chkResolutionAttempted.Checked;
        a.OutcomeIdentified = chkOutcomeIdentified.Checked;
        a.TruthfulCertified = chkTruthful.Checked;
        a.FeePaid = chkFeePaid.Checked;
        a.Signature = txtSignature.Text.Trim();
    }

    // Copies the shared appeal OUT into the boxes on this page.
    private void ShowAppeal()
    {
        Appeal a = AppData.Current;
        txtResolutionSought.Text = a.ResolutionSought;
        txtAttachedFile.Text = a.AttachedFile;
        chkResolutionAttempted.Checked = a.AttemptedResolution;
        chkOutcomeIdentified.Checked = a.OutcomeIdentified;
        chkTruthful.Checked = a.TruthfulCertified;
        chkFeePaid.Checked = a.FeePaid;

        // Handy: start the signature with the student's name from Page 1.
        txtSignature.Text = a.Signature != "" ? a.Signature : a.StudentName;

        // Show the real submission date once submitted, otherwise today.
        dtpDate.Value = a.IsSubmitted ? a.SubmissionDate : DateTime.Now;
    }

    // Makes the page read-only when the user isn't allowed to edit (see AppData.CanEdit).
    private void LockFields()
    {
        bool locked = !AppData.CanEdit;

        txtResolutionSought.ReadOnly = locked;
        btnBrowseFile.Enabled = !locked;
        chkResolutionAttempted.Enabled = !locked;
        chkOutcomeIdentified.Enabled = !locked;
        chkTruthful.Enabled = !locked;
        chkFeePaid.Enabled = !locked;
        txtSignature.ReadOnly = locked;
        dtpDate.Enabled = false; // the date is filled in automatically, so nobody can change it

        btnSaveDraft.Enabled = !locked;
        btnClear.Enabled = !locked;
        btnSubmit.Text = locked ? "Close" : "Final Submit Appeal";

        AppData.ShowModeBadge(lblModeBadge, this);
    }
}
