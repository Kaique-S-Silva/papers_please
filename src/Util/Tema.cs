namespace papers_please.src.Util
{
    /// <summary>
    /// Centraliza as regras visuais do sistema (cores, fontes e tamanhos).
    /// </summary>
    public static class Tema
    {
        // ---------- Fontes ----------

        public static readonly Font Fonte = new("Segoe UI", 9F);

        public static readonly Font FonteTituloCard = new("Segoe UI", 12F, FontStyle.Bold);

        public static readonly Font FonteValorCard = new("Segoe UI", 9F, FontStyle.Bold);

        // ---------- Cores ----------

        public static readonly Color CorTexto = Color.Black;
        public static readonly Color CorTextoSecundario = Color.DimGray;
        public static readonly Color CorCard = Color.White;
        public static readonly Color CorFundoGrade = Color.White;

        public static readonly Color CorAlerta = Color.Firebrick;

        public static readonly Color CorPrimaria = Color.FromArgb(30, 90, 160);

        public static readonly Color CorTextoBotaoColorido = Color.White;

        // ---------- Tamanhos ----------

        public static readonly Size TamanhoBotao = new(90, 28);

        // ---------- Valores aceitos na propriedade Tag dos controles ----------

        public const string TagPrimario = "primario";

        public const string TagPerigo = "perigo";

        public const string TagEditavel = "editavel";
    }
}
