namespace LocadoraGamesApp.Cadastros
{
    partial class CadastroProduto
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboTipo = new ReaLTaiizor.Controls.MaterialComboBox();
            txtValorDiaria = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            //
            // tabPageCadastro
            //
            tabPageCadastro.Controls.Add(txtValorDiaria);
            tabPageCadastro.Controls.Add(cboTipo);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Size = new Size(540, 340);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(cboTipo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtValorDiaria, 0);
            //
            // tabControlCadastro
            //
            tabControlCadastro.Size = new Size(548, 368);
            //
            // txtNome
            //
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.Hint = "Nome do Jogo ou Console";
            txtNome.Location = new Point(18, 80);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(500, 48);
            txtNome.TabIndex = 0;
            //
            // cboTipo
            //
            cboTipo.AutoResize = false;
            cboTipo.BackColor = Color.FromArgb(255, 255, 255);
            cboTipo.Depth = 0;
            cboTipo.DrawMode = DrawMode.OwnerDrawVariable;
            cboTipo.DropDownHeight = 174;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboTipo.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboTipo.FormattingEnabled = true;
            cboTipo.Hint = "Tipo";
            cboTipo.IntegralHeight = false;
            cboTipo.ItemHeight = 43;
            cboTipo.Items.AddRange(new object[] { "JOGO", "CONSOLE" });
            cboTipo.Location = new Point(18, 146);
            cboTipo.MaxDropDownItems = 4;
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(220, 49);
            cboTipo.StartIndex = 0;
            cboTipo.TabIndex = 1;
            //
            // txtValorDiaria
            //
            txtValorDiaria.Depth = 0;
            txtValorDiaria.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorDiaria.Hint = "Valor da Diária (R$)";
            txtValorDiaria.Location = new Point(258, 146);
            txtValorDiaria.MaxLength = 20;
            txtValorDiaria.Name = "txtValorDiaria";
            txtValorDiaria.Size = new Size(260, 48);
            txtValorDiaria.TabIndex = 2;
            //
            // CadastroProduto
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(554, 415);
            Name = "CadastroProduto";
            Text = "Cadastro de Produto";
            tabPageCadastro.ResumeLayout(false);
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboTipo = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorDiaria = null!;
    }
}
