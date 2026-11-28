using System.Text.RegularExpressions;

namespace Student_Page;

// PAGE 1: Student and course information + summary of the appeal.
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        // Students can load their drafts. The Chair/Dean came here from the search screen.
        btnLoadAppeal.Visible = AppData.Role == "Student";
        if (AppData.Role != "Student")
        {
            btnSwitchRole.Text = "Back to Search";
        }

        // Ask before closing, so a student doesn't lose work by accident.
        this.FormClosing += Form1_FormClosing;

        ShowAppeal();
        LockFields();
    }

    // ---------- Buttons ----------

    private void btnNext_Click(object sender, EventArgs e)
    {
        if (AppData.CanEdit)
        {
            if (!IsPageValid()) return;
            SaveToAppeal();
        }

        // Go to Page 2. This page waits hidden until Page 2 is closed.
        this.Hide();
        using var page2 = new ResolutionForm();
        page2.ShowDialog();
        this.Show();

        // The appeal may have been submitted on Page 3, so refresh and re-lock.
        ShowAppeal();
        LockFields();
    }

    private void btnSaveAppeal_Click(object sender, EventArgs e)
    {
        SaveToAppeal();
        AppData.SaveDraft();
    }

    private void btnLoadAppeal_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new OpenFileDialog();
        dialog.Title = "Load Appeal Draft";
        dialog.Filter = "Appeal Draft (*.json)|*.json";
        dialog.InitialDirectory = AppData.DraftsFolder;

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return; // user pressed Cancel
        }

        try
        {
            Appeal appeal = AppData.LoadFromFile(dialog.FileName);

            // Submitted appeals are private. Only the Chair and Dean can open them (through Search).
            if (appeal.IsSubmitted)
            {
                MessageBox.Show("This appeal has already been submitted.\nOnly the Department Chair or Dean can open submitted appeals.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AppData.Current = appeal;
            ShowAppeal();
            LockFields();
            MessageBox.Show("Draft loaded!", "Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load the file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        DialogResult answer = MessageBox.Show("Are you sure you want to clear the whole appeal (all 3 pages)?",
            "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            AppData.Current = new Appeal();
            ShowAppeal();
            txtStudentName.Focus();
        }
    }

    private void btnSwitchRole_Click(object sender, EventArgs e)
    {
        this.Close(); // goes back to the login screen (or the search screen for Chair/Dean)
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // Only warn a student who has typed something and hasn't submitted.
        bool hasTyped = txtStudentName.Text != "" || txtAppealSummary.Text != "";
        if (!AppData.CanEdit || !hasTyped)
        {
            return;
        }

        DialogResult answer = MessageBox.Show("Anything you haven't saved with 'Save Draft' will be lost.\nClose anyway?",
            "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (answer == DialogResult.No)
        {
            e.Cancel = true; // stay on this page
        }
    }

    // ---------- Helpers ----------

    // Checks the boxes before going to the next page. Shows a message for the first problem found.
    private bool IsPageValid()
    {
        if (txtStudentName.Text.Trim() == "")
        {
            return ShowProblem("Please enter the student's name.", txtStudentName);
        }
        // 5 to 15 letters or numbers, for example S1098234
        if (!Regex.IsMatch(txtStudentId.Text.Trim(), "^[A-Za-z0-9]{5,15}$"))
        {
            return ShowProblem("Please enter a valid Student ID (5-15 letters or numbers, e.g. S1098234).", txtStudentId);
        }
        string email = txtEmail.Text.Trim();
        if (!email.Contains('@') || !email.Contains('.'))
        {
            return ShowProblem("Please enter a valid email address (e.g. student@university.edu).", txtEmail);
        }
        if (txtCourse.Text.Trim() == "")
        {
            return ShowProblem("Please enter the course name or code.", txtCourse);
        }
        if (txtAppealSummary.Text.Trim() == "")
        {
            return ShowProblem("Please enter a summary or reason for your appeal.", txtAppealSummary);
        }
        return true;
    }

    private bool ShowProblem(string message, Control box)
    {
        MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        box.Focus();
        return false;
    }

    // Copies the boxes on this page INTO the shared appeal.
    private void SaveToAppeal()
    {
        Appeal a = AppData.Current;
        a.StudentName = txtStudentName.Text.Trim();
        a.StudentId = txtStudentId.Text.Trim();
        a.StudentEmail = txtEmail.Text.Trim();
        a.Instructor = txtInstructor.Text.Trim();
        a.Course = txtCourse.Text.Trim();
        a.Term = cboTerm.Text;
        a.Year = (int)currentTime.Value;
        a.AppealSummary = txtAppealSummary.Text.Trim();
    }

    // Copies the shared appeal OUT into the boxes on this page.
    private void ShowAppeal()
    {
        Appeal a = AppData.Current;
        txtStudentName.Text = a.StudentName;
        txtStudentId.Text = a.StudentId;
        txtEmail.Text = a.StudentEmail;
        txtInstructor.Text = a.Instructor;
        txtCourse.Text = a.Course;
        cboTerm.Text = a.Term;
        currentTime.Value = Math.Clamp(a.Year, (int)currentTime.Minimum, (int)currentTime.Maximum);
        txtAppealSummary.Text = a.AppealSummary;
    }

    // Makes the page read-only when the user isn't allowed to edit (see AppData.CanEdit).
    private void LockFields()
    {
        bool locked = !AppData.CanEdit;

        txtStudentName.ReadOnly = locked;
        txtStudentId.ReadOnly = locked;
        txtEmail.ReadOnly = locked;
        txtInstructor.ReadOnly = locked;
        txtCourse.ReadOnly = locked;
        cboTerm.Enabled = !locked;
        currentTime.Enabled = !locked;
        txtAppealSummary.ReadOnly = locked;

        btnSaveAppeal.Enabled = !locked;
        btnLoadAppeal.Enabled = !locked;
        btnClear.Enabled = !locked;

        AppData.ShowModeBadge(lblModeBadge, this);
    }
}
