using System.ComponentModel;
using papers_please.src.Util;

namespace papers_please.src.Forms.Componentes
{
    /// <summary>
    /// Card de indicador (título em cima, valor embaixo) usado no dashboard,
    /// nos relatórios e nos totais de venda/compra.
    /// Depois de compilar o projeto, aparece na Caixa de Ferramentas para arrastar.
    /// </summary>
    /// <example>
    /// cardEstoqueBaixo.Valor = "4";
    /// cardEstoqueBaixo.EmAlerta = true;   // valor fica na cor de alerta
    /// </example>
    [ToolboxItem(true)]
    [DefaultProperty(nameof(Titulo))]
    public class CardIndicador : UserControl
    {
        private readonly Label lblTitulo;
        private readonly Label lblValor;
        private bool _emAlerta;

        public CardIndicador()
        {
            lblTitulo = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Tema.FonteTituloCard,
                ForeColor = Tema.CorTextoSecundario,
                Text = "Título"
            };

            lblValor = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Tema.FonteValorCard,
                ForeColor = Tema.CorTexto,
                Text = "0"
            };

            // A ordem importa para o Dock: o Fill é adicionado primeiro (fica à frente).
            Controls.Add(lblValor);
            Controls.Add(lblTitulo);

            BackColor = Tema.CorCard;
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding(10);
            Size = new Size(170, 60);
        }

        /// <summary>Texto de cima. Ex.: "Vendas hoje".</summary>
        [Category("Card")]
        [Description("Título exibido no topo do card.")]
        [DefaultValue("Título")]
        public string Titulo
        {
            get => lblTitulo.Text;
            set => lblTitulo.Text = value;
        }

        /// <summary>Valor em destaque. Ex.: "R$ 1.250,00".</summary>
        [Category("Card")]
        [Description("Valor exibido em destaque no card.")]
        [DefaultValue("0")]
        public string Valor
        {
            get => lblValor.Text;
            set => lblValor.Text = value;
        }

        /// <summary>Quando true, o valor aparece na cor de alerta (ex.: estoque baixo).</summary>
        [Category("Card")]
        [Description("Mostra o valor na cor de alerta do tema.")]
        [DefaultValue(false)]
        public bool EmAlerta
        {
            get => _emAlerta;
            set
            {
                _emAlerta = value;
                lblValor.ForeColor = value ? Tema.CorAlerta : Tema.CorTexto;
            }
        }
    }
}
