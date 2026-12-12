using LocadoraGamesApp.Cadastros;
using LocadoraGamesApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace LocadoraGamesApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var tela = ConfigureDI.ServiceProvider!.GetService<TFormulario>();
            if (tela != null)
            {
                tela.MdiParent = this;
                tela.Show();
            }
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroCliente>();
        }

        private void funcionarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroFuncionario>();
        }

        private void produtoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroProduto>();
        }

        private void locacaoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroLocacao>();
        }
    }
}
