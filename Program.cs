using papers_please.src.Conexao;
using papers_please.src.Forms;

namespace papers_please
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

            var connectionSuccessful = DBConnection.TestConnection(out string errorMessage);
            if (!connectionSuccessful)
            {
                MessageBox.Show(errorMessage, "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;            // fechou o login: encerra o programa
            }

            Application.Run(new FrmPrincipal());
        }
    }
}
