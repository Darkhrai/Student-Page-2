using System;
using System.IO;
using System.Text.Json;

namespace Student_Page
{
    /// <summary>
    /// Master data model representing a student academic appeal across all 3 pages.
    /// </summary>
    public class AppealRecord
    {
        // --- PAGE 1: STUDENT & COURSE INFORMATION ---
        public string StudentName { get; set; } = "";
        public string StudentId { get; set; } = "";
        public string StudentEmail { get; set; } = "";
        public string Course { get; set; } = "";
        public string Instructor { get; set; } = "";
        public string Term { get; set; } = "Fall";
        public int Year { get; set; } = DateTime.Now.Year;
        public string AppealSummary { get; set; } = "";

        // --- PAGE 2: SEEKING RESOLUTION (PRIOR STEPS) ---
        public string Step1Name { get; set; } = "";
        public string Step1Outcome { get; set; } = "";
        public string Step2Name { get; set; } = "";
        public string Step2Outcome { get; set; } = "";
        public string Step3Name { get; set; } = "";
        public string Step3Outcome { get; set; } = "";

        // --- PAGE 3: RESOLUTION SOUGHT & CHECKLIST ---
        public string ResolutionSought { get; set; } = "";
        public string AttachedFile { get; set; } = "";
        public bool AttemptedResolution { get; set; } = false;
        public bool OutcomeIdentified { get; set; } = false;
        public bool TruthfulCertified { get; set; } = false;
        public bool FeePaid { get; set; } = false;
        public string Signature { get; set; } = "";
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        // --- WORKFLOW STATUS & LOCKING ---
        public string Status { get; set; } = "Draft"; // "Draft", "Submitted", "Under Review", "Resolved"
        public bool IsLocked { get; set; } = false;
    }

    /// <summary>
    /// Handles robust JSON saving, loading, and directory management for appeals.
    /// </summary>
    public static class AppealManager
    {
        private static AppealRecord _current = new AppealRecord();

        public static AppealRecord Current
        {
            get => _current;
            set => _current = value ?? new AppealRecord();
        }

        // Active mode: Student vs Chair / Dean Review
        public static bool IsReviewMode { get; set; } = false;
        public static string CurrentRole { get; set; } = "Student"; // "Student", "Chair", "Dean"
        public static bool IsChairOrDean => CurrentRole == "Chair" || CurrentRole == "Dean";
        public static string CurrentFilePath { get; set; } = "";

        public static void ResetNewAppeal()
        {
            _current = new AppealRecord();
            CurrentFilePath = "";
            if (!IsChairOrDean)
            {
                IsReviewMode = false;
            }
        }

        public static string GetAppealsDirectory()
        {
            // First check if project source directory has an Appeals folder (when running under bin\Debug or bin\Release)
            string projectDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Appeals"));
            if (Directory.Exists(projectDir))
            {
                return projectDir;
            }

            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Appeals");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            return dir;
        }

        public static string SaveAppeal(AppealRecord record, string? targetPath = null)
        {
            if (string.IsNullOrWhiteSpace(targetPath))
            {
                if (!string.IsNullOrWhiteSpace(CurrentFilePath))
                {
                    targetPath = CurrentFilePath;
                }
                else
                {
                    string id = string.IsNullOrWhiteSpace(record.StudentId) ? "Draft" : record.StudentId.Trim();
                    targetPath = Path.Combine(GetAppealsDirectory(), $"Appeal_{id}.json");
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(record, options);
            File.WriteAllText(targetPath, json);
            CurrentFilePath = targetPath;
            return targetPath;
        }

        public static AppealRecord LoadAppeal(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Appeal file not found.", filePath);
            }

            string json = File.ReadAllText(filePath);
            var record = JsonSerializer.Deserialize<AppealRecord>(json);
            if (record == null)
            {
                throw new InvalidOperationException("Failed to parse appeal data.");
            }

            Current = record;
            CurrentFilePath = filePath;
            return record;
        }
    }
}
