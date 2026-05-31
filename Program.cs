namespace AutoGarden
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia directamente el formulario principal
            //Application.Run(new Form1());
            Application.Run(new Splash());
        }
    }
}