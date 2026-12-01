using papers_please.src.DAO;
using papers_please.src.Model;

namespace papers_please.src.Forms.Cadastros
{
    /// <summary>
    /// Cadastro de categorias de produto.
    /// Botões, busca, grade e fluxo vêm de <see cref="FrmCadastroBase"/>;
    /// </summary>
    public partial class FrmCategorias : FrmCadastroBase
    {
        private readonly CategoryDAO _dao = new();

        public FrmCategorias()
        {
            InitializeComponent();
        }

        protected override Control? CampoInicial => txtNome;

        protected override object CarregarRegistros(string busca, bool incluirInativos) =>
            _dao.SearchCategories(busca, incluirInativos);

        protected override void ConfigurarColunas()
        {
            ConfigurarColuna(nameof(Category.CategoryId), "Código", peso: 15);
            ConfigurarColuna(nameof(Category.Name), "Nome", peso: 40);
            ConfigurarColuna(nameof(Category.Description), "Descrição", peso: 80);
            ConfigurarColuna(nameof(Category.IsActive), "Ativa", peso: 12);
        }

        protected override void PreencherCampos(object registro)
        {
            var categoria = (Category)registro;
            txtId.Text = categoria.CategoryId.ToString();
            txtNome.Text = categoria.Name;
            txtDescricao.Text = categoria.Description ?? string.Empty;
            chkAtivo.Checked = categoria.IsActive;
        }

        protected override void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            chkAtivo.Checked = true;
        }

        protected override bool ValidarCampos() =>
            ValidarObrigatorio(txtNome, "Nome");

        protected override void SalvarRegistro()
        {
            var categoria = new Category
            {
                CategoryId = (RegistroSelecionado as Category)?.CategoryId ?? 0,
                Name = txtNome.Text.Trim(),
                Description = TextoOuNulo(txtDescricao),
                IsActive = chkAtivo.Checked
            };

            if (ModoInclusao)
                _dao.InsertCategory(categoria);
            else
                _dao.UpdateCategory(categoria);
        }

        protected override void ExcluirRegistro(object registro) =>
            _dao.SetCategoryActive(((Category)registro).CategoryId, false);

        protected override string DescreverRegistro(object registro) =>
            $"a categoria \"{((Category)registro).Name}\"";
    }
}
