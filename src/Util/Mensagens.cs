namespace papers_please.src.Util
{
    /// <summary>
    /// Caixas de mensagem padronizadas do sistema (mesmos títulos e ícones em todas as telas).
    /// </summary>
    public static class Mensagens
    {
        public static void Sucesso(string texto) =>
            MessageBox.Show(texto, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Aviso(string texto) =>
            MessageBox.Show(texto, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Erro(string texto) =>
            MessageBox.Show(texto, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirmar(string texto) =>
            MessageBox.Show(texto, "Confirmação", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }
}
