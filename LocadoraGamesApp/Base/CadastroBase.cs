using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace LocadoraGamesApp.Base
{
    public partial class CadastroBase : MaterialForm
    {
        protected bool IsEditMode = false;

        public CadastroBase()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show("Deseja realmente cancelar?", "Cancelar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
            {
                LimpaCampos();
                tabControlCadastro.SelectedIndex = 1;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Novo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridViewConsulta.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um registro para excluir!", "Excluir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resp = MessageBox.Show("Deseja realmente excluir o registro?", "Excluir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
            {
                var id = Convert.ToInt32(dataGridViewConsulta.SelectedRows[0].Cells["Id"].Value);
                Deletar(id);
                CarregaGrid();
            }
        }

        private void tabPageConsulta_Enter(object sender, EventArgs e)
        {
            CarregaGrid();
        }

        private void dataGridViewConsulta_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Editar();
        }

        protected virtual void CarregaGrid() { }
        protected virtual void Salvar() { }
        protected virtual void Deletar(int id) { }
        protected virtual void CarregarRegistro(DataGridViewRow row) { }

        protected virtual void Novo()
        {
            LimpaCampos();
            tabControlCadastro.SelectedIndex = 0;
        }

        protected virtual void Editar()
        {
            if (dataGridViewConsulta.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um registro para editar!", "Editar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            IsEditMode = true;
            CarregarRegistro(dataGridViewConsulta.SelectedRows[0]);
            tabControlCadastro.SelectedIndex = 0;
        }

        protected virtual void LimpaCampos()
        {
            IsEditMode = false;
            foreach (var control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit textBox)
                    textBox.Clear();
            }
        }
    }
}
