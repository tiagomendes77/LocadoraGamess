namespace LocadoraGamesApp.Cadastros
{
    partial class CadastroFuncionario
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
            txtEmail = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            //
            // tabPageCadastro
            //
            tabPageCadastro.Controls.Add(txtEmail);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Size = new Size(540, 340);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtEmail, 0);
            //
            // tabControlCadastro
            //
            tabControlCadastro.Size = new Size(548, 368);
            //
            // txtNome
            //
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.Hint = "Nome";
            txtNome.Location = new Point(18, 80);
            txtNome.MaxLength = 100;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(500, 48);
            txtNome.TabIndex = 0;
            //
            // txtEmail
            //
            txtEmail.Depth = 0;
            txtEmail.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEmail.Hint = "E-mail";
            txtEmail.Location = new Point(18, 144);
            txtEmail.MaxLength = 150;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(500, 48);
            txtEmail.TabIndex = 1;
            //
            // CadastroFuncionario
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(554, 415);
            Name = "CadastroFuncionario";
            Text = "Cadastro de Funcionário";
            tabPageCadastro.ResumeLayout(false);
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEmail = null!;
    }
}
