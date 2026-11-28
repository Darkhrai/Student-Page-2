namespace Student_Page;

// PAGE 2: Seeking Resolution - the steps the student took before appealing.
public partial class ResolutionForm : Form
{
    public ResolutionForm()
    {
        InitializeComponent();
    }

    private void ResolutionForm_Load(object sender, EventArgs e)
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

    private void btnNext_Click(object sender, EventArgs e)
    {
        if (AppData.CanEdit)
        {
            if (txtStep1Name.Text.Trim() == "" || txtStep1Outcome.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in Step 1 (the instructor's name and the outcome) before continuing.",
                    "Step 1 Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStep1Name.Focus();
                return;
            }
            SaveToAppeal();
        }

        // Go to Page 3. This page waits hidden until Page 3 is closed.
        this.Hide();
        using var page3 = new resolutionSought();
        page3.ShowDialog();
        this.Show();

        // The appeal may have been submitted on Page 3, so refresh and re-lock.
        ShowAppeal();
        LockFields();
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        this.Close(); // FormClosing (above) saves the boxes first
    }

    private void btnSaveDraft_Click(object sender, EventArgs e)
    {
        SaveToAppeal();
        AppData.SaveDraft();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        DialogResult answer = MessageBox.Show("Are you sure you want to clear Page 2?",
            "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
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

    // Step 2 unlocks once Step 1 has something in it, and Step 3 once Step 2 does.
    private void Step1_TextChanged(object sender, EventArgs e)
    {
        UpdateStepLocks();
    }

    private void Step2_TextChanged(object sender, EventArgs e)
    {
        UpdateStepLocks();
    }

    // ---------- Helpers ----------

    private void UpdateStepLocks()
    {
        if (!AppData.CanEdit)
        {
            // Read-only mode: show every step so it can be read.
            grpStep2.Enabled = true;
            grpStep3.Enabled = true;
            return;
        }

        bool step1Filled = txtStep1Name.Text.Trim() != "" || txtStep1Outcome.Text.Trim() != "";
        bool step2Filled = txtStep2Name.Text.Trim() != "" || txtStep2Outcome.Text.Trim() != "";
        grpStep2.Enabled = step1Filled;
        grpStep3.Enabled = step1Filled && step2Filled;
    }

    // Copies the boxes on this page INTO the shared appeal.
    private void SaveToAppeal()
    {
        Appeal a = AppData.Current;
        a.Step1Name = txtStep1Name.Text.Trim();
        a.Step1Outcome = txtStep1Outcome.Text.Trim();
        a.Step2Name = txtStep2Name.Text.Trim();
        a.Step2Outcome = txtStep2Outcome.Text.Trim();
        a.Step3Name = txtStep3Name.Text.Trim();
        a.Step3Outcome = txtStep3Outcome.Text.Trim();
    }

    // Copies the shared appeal OUT into the boxes on this page.
    private void ShowAppeal()
    {
        Appeal a = AppData.Current;

        // Handy: if Step 1 is empty, start it with the instructor's name from Page 1.
        txtStep1Name.Text = a.Step1Name != "" ? a.Step1Name : a.Instructor;
        txtStep1Outcome.Text = a.Step1Outcome;
        txtStep2Name.Text = a.Step2Name;
        txtStep2Outcome.Text = a.Step2Outcome;
        txtStep3Name.Text = a.Step3Name;
        txtStep3Outcome.Text = a.Step3Outcome;
    }

    // Makes the page read-only when the user isn't allowed to edit (see AppData.CanEdit).
    private void LockFields()
    {
        bool locked = !AppData.CanEdit;

        txtStep1Name.ReadOnly = locked;
        txtStep1Outcome.ReadOnly = locked;
        txtStep2Name.ReadOnly = locked;
        txtStep2Outcome.ReadOnly = locked;
        txtStep3Name.ReadOnly = locked;
        txtStep3Outcome.ReadOnly = locked;

        btnSaveDraft.Enabled = !locked;
        btnClear.Enabled = !locked;

        UpdateStepLocks();
        AppData.ShowModeBadge(lblModeBadge, this);
    }
}
