using papers_please.src.DAO;
using papers_please.src.Model;
using papers_please.src.Util;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Cadastro de promoções (nome e período). Os produtos e o percentual de desconto de cada um
    /// ficam na N:N special_offer_products, editada pelo botão "Produtos...".
    /// A tela de venda aplica sozinha o desconto das promoções ativas e vigentes no dia.
    /// </summary>
    public partial class FrmPromocoes : FrmCadastroBase
    {
        private readonly SpecialOfferDAO _dao = new();

        public FrmPromocoes()
        {
            InitializeComponent();
        }

        protected override Control? CampoInicial => txtNome;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (EmModoDesign)
                return;

            dgvRegistros.CellFormatting += dgvRegistros_CellFormatting;
        }

        protected override object CarregarRegistros(string busca, bool incluirInativos) =>
            _dao.SearchSpecialOffers(busca, incluirInativos);

        protected override void ConfigurarColunas()
        {
            ConfigurarColuna(nameof(SpecialOffer.SpecialOfferId), "Código", peso: 15);
            ConfigurarColuna(nameof(SpecialOffer.Name), "Nome", peso: 45);
            ConfigurarColuna(nameof(SpecialOffer.Description), "Descrição", peso: 60);
            ConfigurarColuna(nameof(SpecialOffer.StartDate), "Início", peso: 20, formato: "dd/MM/yyyy");
            ConfigurarColuna(nameof(SpecialOffer.EndDate), "Fim", peso: 20, formato: "dd/MM/yyyy");
            ConfigurarColuna(nameof(SpecialOffer.IsActive), "Ativa", peso: 10);
        }

        /// <summary>Promoções que já terminaram aparecem em cinza na grade.</summary>
        private void dgvRegistros_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvRegistros.Rows[e.RowIndex].DataBoundItem is not SpecialOffer promocao)
                return;

            if (!promocao.IsActive || promocao.EndDate.Date < DateTime.Today)
                e.CellStyle!.ForeColor = Tema.CorTextoSecundario;
        }

        protected override void PreencherCampos(object registro)
        {
            var promocao = (SpecialOffer)registro;
            txtId.Text = promocao.SpecialOfferId.ToString();
            txtNome.Text = promocao.Name;
            txtDescricao.Text = promocao.Description ?? string.Empty;
            dtpInicio.Value = promocao.StartDate.Date;
            dtpFim.Value = promocao.EndDate.Date;
            chkAtivo.Checked = promocao.IsActive;
            AtualizarSituacao();
        }

        protected override void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            dtpInicio.Value = DateTime.Today;
            dtpFim.Value = DateTime.Today.AddDays(7);
            chkAtivo.Checked = true;
            AtualizarSituacao();
        }

        private void dtpPeriodo_ValueChanged(object? sender, EventArgs e) => AtualizarSituacao();

        /// <summary>Mostra se, com as datas da tela, a promoção está valendo hoje.</summary>
        private void AtualizarSituacao()
        {
            DateTime hoje = DateTime.Today, inicio = dtpInicio.Value.Date, fim = dtpFim.Value.Date;

            (string texto, Color cor) = (chkAtivo.Checked, inicio, fim) switch
            {
                _ when fim < inicio => ("Período inválido", Tema.CorAlerta),
                (false, _, _) => ("Desativada", Tema.CorTextoSecundario),
                _ when hoje < inicio => ($"Começa em {(inicio - hoje).Days} dia(s)", Tema.CorTexto),
                _ when hoje > fim => ("Encerrada", Tema.CorTextoSecundario),
                _ => ("Valendo hoje", Tema.CorPrimaria)
            };

            lblSituacao.Text = texto;
            lblSituacao.ForeColor = cor;
        }

        protected override bool ValidarCampos()
        {
            if (!ValidarObrigatorio(txtNome, "Nome"))
                return false;

            // O banco também garante isso (CHECK end_date >= start_date).
            if (dtpFim.Value.Date < dtpInicio.Value.Date)
                return Invalido(dtpFim, "A data final não pode ser antes da data inicial.");

            if (ModoInclusao && dtpFim.Value.Date < DateTime.Today &&
                !Mensagens.Confirmar("O período informado já terminou, então a promoção não vai valer em nenhuma venda.\n\nGravar mesmo assim?"))
                return false;

            return true;
        }

        protected override void SalvarRegistro()
        {
            var promocao = new SpecialOffer
            {
                SpecialOfferId = (RegistroSelecionado as SpecialOffer)?.SpecialOfferId ?? 0,
                Name = txtNome.Text.Trim(),
                Description = TextoOuNulo(txtDescricao),
                StartDate = dtpInicio.Value.Date,
                EndDate = dtpFim.Value.Date,
                IsActive = chkAtivo.Checked
            };

            // Depois de incluir, selecione a promoção na lista e use "Produtos..." para os descontos.
            if (ModoInclusao)
                _dao.InsertSpecialOffer(promocao);
            else
                _dao.UpdateSpecialOffer(promocao);
        }

        // Como nos outros cadastros, "Excluir" só desativa: as vendas antigas guardam o desconto
        // no próprio item, então apagar a promoção não muda o histórico, mas desativar é mais seguro.
        protected override void ExcluirRegistro(object registro) =>
            _dao.SetSpecialOfferActive(((SpecialOffer)registro).SpecialOfferId, false);

        protected override string DescreverRegistro(object registro) =>
            $"a promoção \"{((SpecialOffer)registro).Name}\"";

        /// <summary>"Produtos..." só faz sentido para uma promoção já gravada (precisa do ID).</summary>
        protected override void AtualizarBotoes()
        {
            base.AtualizarBotoes();
            btnProdutos.Enabled = !ModoInclusao;
        }

        private void btnProdutos_Click(object? sender, EventArgs e)
        {
            if (RegistroSelecionado is not SpecialOffer promocao)
                return;

            using var tela = new FrmProdutosPromocao(promocao);
            tela.ShowDialog(this);
        }
    }
}
