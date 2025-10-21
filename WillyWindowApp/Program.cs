namespace WillyWindowApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfi
            //
            // guration.
            ApplicationConfiguration.Initialize();

            LoginForm loginform = new LoginForm();
            DialogResult dialogResult = loginform.ShowDialog();

            if (dialogResult == DialogResult.OK)
            {
                Application.Run(new BankMainForm());
            }
            else
            {
                Application.Exit();
            }
        }
    }
}