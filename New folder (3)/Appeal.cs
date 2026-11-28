using System.Diagnostics;
using System.Text.Json;

namespace Student_Page;

// All the information from the 3 pages of one appeal.
// This is what gets saved to (and loaded from) a .json file.
public class Appeal
{
    // Page 1: student and course information
    public string StudentName { get; set; } = "";
    public string StudentId { get; set; } = "";
    public string StudentEmail { get; set; } = "";
    public string Instructor { get; set; } = "";
    public string Course { get; set; } = "";
    public string Term { get; set; } = "Fall";
    public int Year { get; set; } = DateTime.Now.Year;
    public string AppealSummary { get; set; } = "";

    // Page 2: steps taken to seek a resolution
    public string Step1Name { get; set; } = "";
    public string Step1Outcome { get; set; } = "";
    public string Step2Name { get; set; } = "";
    public string Step2Outcome { get; set; } = "";
    public string Step3Name { get; set; } = "";
    public string Step3Outcome { get; set; } = "";

    // Page 3: resolution sought, checklist and signature
    public string ResolutionSought { get; set; } = "";
    public string AttachedFile { get; set; } = "";
    public bool AttemptedResolution { get; set; }
    public bool OutcomeIdentified { get; set; }
    public bool TruthfulCertified { get; set; }
    public bool FeePaid { get; set; }
    public string Signature { get; set; } = "";
    public DateTime SubmissionDate { get; set; } = DateTime.Now;

    // True once the student clicks "Final Submit". After that nobody can change it.
    public bool IsSubmitted { get; set; }
}

// Things that every form needs to share.
public static class AppData
{
    // The appeal that is currently open on the screen.
    public static Appeal Current = new Appeal();

    // Who is logged in: "Student", "Chair" or "Dean".
    public static string Role = "Student";

    // LOCKING RULE (used by every page):
    // Only a student can edit, and only until the appeal is submitted.
    // The Chair and Dean can read appeals but never change them.
    public static bool CanEdit => Role == "Student" && !Current.IsSubmitted;

    // Submitted appeals are saved here. The Python search looks in this folder.
    public static string AppealsFolder => MakeFolder("Appeals");

    // Students save their drafts here, separate from submitted appeals.
    public static string DraftsFolder => MakeFolder("Drafts");

    private static string MakeFolder(string name)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, name);
        Directory.CreateDirectory(folder); // does nothing if it already exists
        return folder;
    }

    // ---------- Saving and loading ----------

    public static void SaveToFile(Appeal appeal, string path)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(appeal, options);
        File.WriteAllText(path, json);
    }

    public static Appeal LoadFromFile(string path)
    {
        string json = File.ReadAllText(path);
        Appeal? appeal = JsonSerializer.Deserialize<Appeal>(json);
        if (appeal == null)
        {
            throw new Exception("This file is not a valid appeal.");
        }
        return appeal;
    }

    // "Save Draft" on all 3 pages uses this.
    // Each page copies its boxes into AppData.Current first, then calls this.
    public static void SaveDraft()
    {
        using SaveFileDialog dialog = new SaveFileDialog();
        dialog.Title = "Save Appeal Draft";
        dialog.Filter = "Appeal Draft (*.json)|*.json";
        dialog.InitialDirectory = DraftsFolder;
        dialog.FileName = $"Draft_{Current.StudentId}.json";

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return; // user pressed Cancel
        }

        try
        {
            SaveToFile(Current, dialog.FileName);
            MessageBox.Show("Draft saved!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not save the draft: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // The file name for a submitted appeal, inside the Appeals folder.
    // If that student already submitted one, add the date and time so we never overwrite it.
    public static string GetSubmitPath()
    {
        string path = Path.Combine(AppealsFolder, $"Appeal_{Current.StudentId}.json");
        if (File.Exists(path))
        {
            string time = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            path = Path.Combine(AppealsFolder, $"Appeal_{Current.StudentId}_{time}.json");
        }
        return path;
    }

    // ---------- Python ----------

    // Runs one of our Python scripts and returns whatever it printed.
    // Example: RunPython("search_appeal.py", "smith", AppealsFolder)
    public static string RunPython(string scriptName, params string[] arguments)
    {
        var info = new ProcessStartInfo("python");
        info.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, scriptName));
        foreach (string argument in arguments)
        {
            info.ArgumentList.Add(argument);
        }
        info.UseShellExecute = false;
        info.RedirectStandardOutput = true;
        info.RedirectStandardError = true;
        info.CreateNoWindow = true;

        using Process process = Process.Start(info)!;
        string output = process.StandardOutput.ReadToEnd();
        string errors = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            throw new Exception(errors);
        }
        return output;
    }

    // ---------- Look ----------

    // Sets the coloured "MODE" badge in the top-right corner of a page.
    public static void ShowModeBadge(Label badge, Form page)
    {
        if (Role != "Student")
        {
            badge.Text = $"MODE: {Role.ToUpper()} REVIEW (READ-ONLY)";
            badge.BackColor = System.Drawing.Color.FromArgb(243, 232, 255);
            badge.ForeColor = System.Drawing.Color.FromArgb(126, 34, 206);
        }
        else if (Current.IsSubmitted)
        {
            badge.Text = "MODE: SUBMITTED (LOCKED)";
            badge.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
            badge.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
        }
        else
        {
            badge.Text = "MODE: STUDENT ENTRY";
            badge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            badge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
        }

        // Keep the badge inside the right edge of the window, however long the text is.
        badge.Left = page.ClientSize.Width - badge.Width - 25;
    }
}
