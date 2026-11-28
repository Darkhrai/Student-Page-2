using System.Text.Json;

namespace Student_Page;

// CHAIR AND DEAN ONLY: search the submitted appeals using the Python script, then open one to read.
// Students can never reach this screen (the login screen only sends Chair/Dean here).
public partial class SearchAppealForm : Form
{
    // One row of search results. The names match what search_appeal.py prints.
    private class SearchResult
    {
        public string StudentId { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string Course { get; set; } = "";
        public string Term { get; set; } = "";
        public string Status { get; set; } = "";
        public string Date { get; set; } = "";
        public string FilePath { get; set; } = "";
    }

    public SearchAppealForm()
    {
        InitializeComponent();
    }

    private void SearchAppealForm_Load(object sender, EventArgs e)
    {
        btnClose.Text = "Log Out";
        RunSearch(""); // show every submitted appeal to start with
    }

    // ---------- Buttons ----------

    private void btnSearch_Click(object sender, EventArgs e)
    {
        RunSearch(txtSearchQuery.Text.Trim());
    }

    private void btnShowAll_Click(object sender, EventArgs e)
    {
        txtSearchQuery.Clear();
        RunSearch("");
    }

    private void btnOpenAppeal_Click(object sender, EventArgs e)
    {
        OpenSelectedAppeal();
    }

    private void dgvResults_DoubleClick(object sender, EventArgs e)
    {
        OpenSelectedAppeal();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        this.Close(); // back to the login screen
    }

    // ---------- Helpers ----------

    // Asks search_appeal.py for matching appeals and shows them in the table.
    private void RunSearch(string query)
    {
        dgvResults.Rows.Clear();

        try
        {
            // Python prints the results as JSON text, e.g. [{"StudentId": "S1098234", ...}]
            string json = AppData.RunPython("search_appeal.py", query, AppData.AppealsFolder);
            List<SearchResult> results = JsonSerializer.Deserialize<List<SearchResult>>(json) ?? new List<SearchResult>();

            foreach (SearchResult r in results)
            {
                // The file path goes in a hidden column, so the right appeal opens even if the table is sorted.
                dgvResults.Rows.Add(r.StudentId, r.StudentName, r.Course, r.Term, r.Status, r.Date, r.FilePath);
            }

            lblStatus.Text = $"Found {results.Count} submitted appeal(s).";
            lblStatus.ForeColor = System.Drawing.Color.Green;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Search failed. Is Python installed?";
            lblStatus.ForeColor = System.Drawing.Color.Red;
            MessageBox.Show($"The Python search could not run:\n{ex.Message}", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Opens the selected appeal on Page 1 in read-only mode.
    private void OpenSelectedAppeal()
    {
        if (dgvResults.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an appeal from the list first.", "Select Appeal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string path = dgvResults.SelectedRows[0].Cells["colFilePath"].Value?.ToString() ?? "";

        try
        {
            AppData.Current = AppData.LoadFromFile(path);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open the appeal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Show the appeal. AppData.CanEdit is false for the Chair/Dean, so every page is read-only.
        this.Hide();
        using var page1 = new Form1();
        page1.ShowDialog();
        this.Show();
    }
}
