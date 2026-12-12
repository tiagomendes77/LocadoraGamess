using LocadoraGamesApp.Base;
using LocadoraGamesDomain;
using LocadoraGamesService.Base;
using LocadoraGamesService.Validators;

namespace LocadoraGamesApp.Cadastros
{
    public partial class CadastroProduto : CadastroBase
    {
        private readonly IBaseService<Produto> _produtoService;

        public CadastroProduto(IBaseService<Produto> produtoService)
        {
            _produtoService = produtoService;
            InitializeComponent();
        }

        private void PreencheObjeto(Produto produto)
        {
            produto.Nome = txtNome.Text.Trim();
            produto.Tipo = cboTipo.SelectedItem?.ToString() ?? "";

            var textoValor = txtValorDiaria.Text.Replace("R$", "").Trim();
            if (!decimal.TryParse(textoValor, out decimal valorDiaria))
                throw new InvalidOperationException("Informe um valor de diária válido!");

            produto.ValorDiaria = valorDiaria;
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            cboTipo.SelectedIndex = -1;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var produto = _produtoService.ReadById(id);
                    if (produto == null) return;

                    PreencheObjeto(produto);
                    _produtoService.Update<ProdutoValidator>(produto);
                }
                else
                {
                    var produto = new Produto();
                    PreencheObjeto(produto);
                    _produtoService.Create<ProdutoValidator>(produto);
                }

                LimpaCampos();
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _produtoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Erro ao excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _produtoService.ReadAll<Produto>();

            if (dataGridViewConsulta.Columns["Nome"] is DataGridViewColumn colNome)
                colNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (dataGridViewConsulta.Columns["ValorDiaria"] is DataGridViewColumn colValor)
            {
                colValor.HeaderText = "Valor Diária";
                colValor.DefaultCellStyle.Format = "C2";
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var produto = _produtoService.ReadById(id);
            if (produto == null) return;

            txtId.Text = produto.Id.ToString();
            txtNome.Text = produto.Nome;
            cboTipo.SelectedItem = produto.Tipo;
            txtValorDiaria.Text = produto.ValorDiaria.ToString("N2");
        }
    }
}
