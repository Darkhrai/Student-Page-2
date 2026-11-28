namespace Student_Page
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using var login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                {
                    break;
                }

                if (AppealManager.IsChairOrDean)
                {
                    using var searchForm = new SearchAppealForm();
                    if (searchForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(searchForm.SelectedAppealPath))
                    {
                        try
                        {
                            AppealManager.LoadAppeal(searchForm.SelectedAppealPath);
                            AppealManager.IsReviewMode = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error loading selected appeal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            continue;
                        }
                    }
                    else
                    {
                        // Chair/Dean closed search without opening an appeal -> back to role login
                        continue;
                    }
                }

                using var mainForm = new Form1();
                Application.Run(mainForm);

                if (!mainForm.SwitchRoleRequested)
                {
                    break;
                }
            }
        }
    }
}
