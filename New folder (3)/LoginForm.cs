namespace Student_Page;

// The first screen. The user picks a role.
// Students go to the appeal form. The Chair and Dean need a passcode and go to the search screen.
public partial class LoginForm : Form
{
    // Staff passcodes. (Tell the marker these during the demo. They are NOT shown on screen.)
    private const string ChairPasscode = "chair123";
    private const string DeanPasscode = "dean123";

    public LoginForm()
    {
        InitializeComponent();
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {
        cboRole.SelectedIndex = 0; // "Student"
    }

    private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Students don't need a passcode, so the box is turned off for them.
        bool isStudent = cboRole.Text == "Student";
        txtPasscode.Enabled = !isStudent;
        txtPasscode.PlaceholderText = isStudent ? "Not required for Students" : "Enter staff passcode";
        txtPasscode.Clear();
    }

    private void btnContinue_Click(object sender, EventArgs e)
    {
        string role = cboRole.Text;

        // 1. Check the passcode for staff roles
        bool wrongChairCode = role == "Department Chair" && txtPasscode.Text != ChairPasscode;
        bool wrongDeanCode = role == "Dean" && txtPasscode.Text != DeanPasscode;
        if (wrongChairCode || wrongDeanCode)
        {
            MessageBox.Show("Invalid passcode for the selected role.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPasscode.Clear();
            txtPasscode.Focus();
            return;
        }

        // 2. Remember who is logged in, and start with an empty appeal
        if (role == "Student") AppData.Role = "Student";
        if (role == "Department Chair") AppData.Role = "Chair";
        if (role == "Dean") AppData.Role = "Dean";
        AppData.Current = new Appeal();
        txtPasscode.Clear();

        // 3. Open the right screen. When it closes, come back to this login screen.
        this.Hide();
        if (AppData.Role == "Student")
        {
            using var page1 = new Form1();
            page1.ShowDialog();
        }
        else
        {
            using var search = new SearchAppealForm();
            search.ShowDialog();
        }
        this.Show();
    }
}
