using LocadoraGamesApp.Base;
using LocadoraGamesDomain;
using LocadoraGamesService.Base;
using LocadoraGamesService.Validators;

namespace LocadoraGamesApp.Cadastros
{
    public partial class CadastroFuncionario : CadastroBase
    {
        private readonly IBaseService<Funcionario> _funcionarioService;

        public CadastroFuncionario(IBaseService<Funcionario> funcionarioService)
        {
            _funcionarioService = funcionarioService;
            InitializeComponent();
        }

        private void PreencheObjeto(Funcionario funcionario)
        {
            funcionario.Nome = txtNome.Text.Trim();
            funcionario.Email = txtEmail.Text.Trim();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var funcionario = _funcionarioService.ReadById(id);
                    if (funcionario == null) return;

                    PreencheObjeto(funcionario);
                    _funcionarioService.Update<FuncionarioValidator>(funcionario);
                }
                else
                {
                    var funcionario = new Funcionario();
                    PreencheObjeto(funcionario);
                    _funcionarioService.Create<FuncionarioValidator>(funcionario);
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
                _funcionarioService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Erro ao excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _funcionarioService.ReadAll<Funcionario>();

            if (dataGridViewConsulta.Columns["Nome"] is DataGridViewColumn colNome)
                colNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var funcionario = _funcionarioService.ReadById(id);
            if (funcionario == null) return;

            txtId.Text = funcionario.Id.ToString();
            txtNome.Text = funcionario.Nome;
            txtEmail.Text = funcionario.Email;
        }
    }
}
