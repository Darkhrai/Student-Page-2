using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Student_Page
{
    public partial class SearchAppealForm : Form
    {
        private class SearchResultItem
        {
            public string StudentId { get; set; } = "";
            public string StudentName { get; set; } = "";
            public string Course { get; set; } = "";
            public string Term { get; set; } = "";
            public string Status { get; set; } = "";
            public string Date { get; set; } = "";
            public string FilePath { get; set; } = "";
        }

        private List<SearchResultItem> _results = new List<SearchResultItem>();

        public string SelectedAppealPath { get; private set; } = "";

        public SearchAppealForm()
        {
            InitializeComponent();
        }

        private void SearchAppealForm_Load(object sender, EventArgs e)
        {
            // Initial search to display existing submitted appeals
            ExecutePythonSearch("");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ExecutePythonSearch(txtSearchQuery.Text.Trim());
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearchQuery.Clear();
            ExecutePythonSearch("");
        }

        private void ExecutePythonSearch(string query)
        {
            lblStatus.Text = "Running Python search engine...";
            lblStatus.ForeColor = System.Drawing.Color.Blue;
            Application.DoEvents();

            string scriptPath = Path.Combine(Application.StartupPath, "search_appeal.py");
            if (!File.Exists(scriptPath))
            {
                scriptPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "search_appeal.py"));
            }
            if (!File.Exists(scriptPath))
            {
                scriptPath = Path.GetFullPath("search_appeal.py");
            }

            string appealsFolder = AppealManager.GetAppealsDirectory();

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "python",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                psi.ArgumentList.Add(scriptPath);
                psi.ArgumentList.Add(query);
                psi.ArgumentList.Add(appealsFolder);

                using Process? proc = Process.Start(psi);
                if (proc == null)
                {
                    lblStatus.Text = "Could not start Python search process.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string stdout = proc.StandardOutput.ReadToEnd();
                string stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();

                if (!string.IsNullOrWhiteSpace(stderr) && proc.ExitCode != 0)
                {
                    lblStatus.Text = "Python search error.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    MessageBox.Show($"Python Error:\n{stderr}", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _results = JsonSerializer.Deserialize<List<SearchResultItem>>(stdout) ?? new List<SearchResultItem>();

                dgvResults.Rows.Clear();
                foreach (var item in _results)
                {
                    dgvResults.Rows.Add(
                        item.StudentId,
                        item.StudentName,
                        item.Course,
                        item.Term,
                        item.Status,
                        item.Date,
                        item.FilePath
                    );
                }

                lblStatus.Text = $"Python search returned {_results.Count} matching appeal(s).";
                lblStatus.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Search failed.";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Search failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenAppeal_Click(object sender, EventArgs e)
        {
            OpenSelectedAppeal();
        }

        private void dgvResults_DoubleClick(object sender, EventArgs e)
        {
            OpenSelectedAppeal();
        }

        private void OpenSelectedAppeal()
        {
            if (dgvResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appeal from the results list to review.", "Select Appeal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? path = dgvResults.SelectedRows[0].Cells["colFilePath"].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(path))
            {
                SelectedAppealPath = path;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
