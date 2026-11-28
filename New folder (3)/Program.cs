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

            // The app starts at the login screen. Closing it closes the app.
            Application.Run(new LoginForm());
        }
    }
}
