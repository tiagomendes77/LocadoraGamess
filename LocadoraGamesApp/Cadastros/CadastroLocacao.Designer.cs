namespace LocadoraGamesApp.Cadastros
{
    partial class CadastroLocacao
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
            cboCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            cboFuncionario = new ReaLTaiizor.Controls.MaterialComboBox();
            lblDataLocacao = new Label();
            dtpDataLocacao = new DateTimePicker();
            lblDataPrevista = new Label();
            dtpDataPrevista = new DateTimePicker();
            chkDevolvido = new CheckBox();
            dtpDataDevolucao = new DateTimePicker();
            lblItens = new Label();
            panelItens = new Panel();
            cboProduto = new ReaLTaiizor.Controls.MaterialComboBox();
            btnAdicionar = new ReaLTaiizor.Controls.MaterialButton();
            btnRemover = new ReaLTaiizor.Controls.MaterialButton();
            dataGridViewItens = new DataGridView();
            txtTotalDiarias = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            panelItens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItens).BeginInit();
            SuspendLayout();
            //
            // tabPageCadastro
            //
            tabPageCadastro.Controls.Add(txtTotalDiarias);
            tabPageCadastro.Controls.Add(panelItens);
            tabPageCadastro.Controls.Add(lblItens);
            tabPageCadastro.Controls.Add(dtpDataDevolucao);
            tabPageCadastro.Controls.Add(chkDevolvido);
            tabPageCadastro.Controls.Add(dtpDataPrevista);
            tabPageCadastro.Controls.Add(lblDataPrevista);
            tabPageCadastro.Controls.Add(dtpDataLocacao);
            tabPageCadastro.Controls.Add(lblDataLocacao);
            tabPageCadastro.Controls.Add(cboFuncionario);
            tabPageCadastro.Controls.Add(cboCliente);
            tabPageCadastro.Size = new Size(710, 520);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboCliente, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFuncionario, 0);
            tabPageCadastro.Controls.SetChildIndex(lblDataLocacao, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpDataLocacao, 0);
            tabPageCadastro.Controls.SetChildIndex(lblDataPrevista, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpDataPrevista, 0);
            tabPageCadastro.Controls.SetChildIndex(chkDevolvido, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpDataDevolucao, 0);
            tabPageCadastro.Controls.SetChildIndex(lblItens, 0);
            tabPageCadastro.Controls.SetChildIndex(panelItens, 0);
            tabPageCadastro.Controls.SetChildIndex(txtTotalDiarias, 0);
            //
            // tabControlCadastro
            //
            tabControlCadastro.Size = new Size(718, 548);
            //
            // cboCliente
            //
            cboCliente.AutoResize = false;
            cboCliente.BackColor = Color.FromArgb(255, 255, 255);
            cboCliente.Depth = 0;
            cboCliente.DrawMode = DrawMode.OwnerDrawVariable;
            cboCliente.DropDownHeight = 174;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboCliente.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Hint = "Cliente";
            cboCliente.IntegralHeight = false;
            cboCliente.ItemHeight = 43;
            cboCliente.Location = new Point(110, 16);
            cboCliente.MaxDropDownItems = 6;
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(280, 49);
            cboCliente.StartIndex = 0;
            cboCliente.TabIndex = 0;
            //
            // cboFuncionario
            //
            cboFuncionario.AutoResize = false;
            cboFuncionario.BackColor = Color.FromArgb(255, 255, 255);
            cboFuncionario.Depth = 0;
            cboFuncionario.DrawMode = DrawMode.OwnerDrawVariable;
            cboFuncionario.DropDownHeight = 174;
            cboFuncionario.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFuncionario.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFuncionario.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFuncionario.FormattingEnabled = true;
            cboFuncionario.Hint = "Funcionário";
            cboFuncionario.IntegralHeight = false;
            cboFuncionario.ItemHeight = 43;
            cboFuncionario.Location = new Point(405, 16);
            cboFuncionario.MaxDropDownItems = 6;
            cboFuncionario.Name = "cboFuncionario";
            cboFuncionario.Size = new Size(280, 49);
            cboFuncionario.StartIndex = 0;
            cboFuncionario.TabIndex = 1;
            //
            // lblDataLocacao
            //
            lblDataLocacao.AutoSize = true;
            lblDataLocacao.Location = new Point(18, 82);
            lblDataLocacao.Name = "lblDataLocacao";
            lblDataLocacao.Size = new Size(92, 15);
            lblDataLocacao.Text = "Data da Locação";
            //
            // dtpDataLocacao
            //
            dtpDataLocacao.Format = DateTimePickerFormat.Short;
            dtpDataLocacao.Location = new Point(18, 102);
            dtpDataLocacao.Name = "dtpDataLocacao";
            dtpDataLocacao.Size = new Size(160, 23);
            dtpDataLocacao.TabIndex = 2;
            //
            // lblDataPrevista
            //
            lblDataPrevista.AutoSize = true;
            lblDataPrevista.Location = new Point(210, 82);
            lblDataPrevista.Name = "lblDataPrevista";
            lblDataPrevista.Size = new Size(135, 15);
            lblDataPrevista.Text = "Previsão de Devolução";
            //
            // dtpDataPrevista
            //
            dtpDataPrevista.Format = DateTimePickerFormat.Short;
            dtpDataPrevista.Location = new Point(210, 102);
            dtpDataPrevista.Name = "dtpDataPrevista";
            dtpDataPrevista.Size = new Size(160, 23);
            dtpDataPrevista.TabIndex = 3;
            //
            // chkDevolvido
            //
            chkDevolvido.AutoSize = true;
            chkDevolvido.Location = new Point(405, 80);
            chkDevolvido.Name = "chkDevolvido";
            chkDevolvido.Size = new Size(140, 19);
            chkDevolvido.TabIndex = 4;
            chkDevolvido.Text = "Devolvido em:";
            chkDevolvido.UseVisualStyleBackColor = true;
            //
            // dtpDataDevolucao
            //
            dtpDataDevolucao.Enabled = false;
            dtpDataDevolucao.Format = DateTimePickerFormat.Short;
            dtpDataDevolucao.Location = new Point(405, 102);
            dtpDataDevolucao.Name = "dtpDataDevolucao";
            dtpDataDevolucao.Size = new Size(160, 23);
            dtpDataDevolucao.TabIndex = 5;
            //
            // lblItens
            //
            lblItens.AutoSize = true;
            lblItens.Location = new Point(18, 138);
            lblItens.Name = "lblItens";
            lblItens.Size = new Size(94, 15);
            lblItens.Text = "Itens da Locação";
            //
            // panelItens
            //
            panelItens.BorderStyle = BorderStyle.FixedSingle;
            panelItens.Controls.Add(cboProduto);
            panelItens.Controls.Add(btnAdicionar);
            panelItens.Controls.Add(btnRemover);
            panelItens.Controls.Add(dataGridViewItens);
            panelItens.Location = new Point(18, 158);
            panelItens.Name = "panelItens";
            panelItens.Size = new Size(667, 240);
            panelItens.TabIndex = 6;
            //
            // cboProduto
            //
            cboProduto.AutoResize = false;
            cboProduto.BackColor = Color.FromArgb(255, 255, 255);
            cboProduto.Depth = 0;
            cboProduto.DrawMode = DrawMode.OwnerDrawVariable;
            cboProduto.DropDownHeight = 174;
            cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduto.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboProduto.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboProduto.FormattingEnabled = true;
            cboProduto.Hint = "Selecione um Produto";
            cboProduto.IntegralHeight = false;
            cboProduto.ItemHeight = 43;
            cboProduto.Location = new Point(12, 12);
            cboProduto.MaxDropDownItems = 6;
            cboProduto.Name = "cboProduto";
            cboProduto.Size = new Size(415, 49);
            cboProduto.StartIndex = 0;
            cboProduto.TabIndex = 0;
            //
            // btnAdicionar
            //
            btnAdicionar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionar.Depth = 0;
            btnAdicionar.HighEmphasis = true;
            btnAdicionar.Location = new Point(440, 18);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(105, 36);
            btnAdicionar.TabIndex = 1;
            btnAdicionar.Text = "+ Adicionar";
            btnAdicionar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionar.UseVisualStyleBackColor = true;
            //
            // btnRemover
            //
            btnRemover.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemover.Depth = 0;
            btnRemover.HighEmphasis = true;
            btnRemover.Location = new Point(553, 18);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(100, 36);
            btnRemover.TabIndex = 2;
            btnRemover.Text = "- Remover";
            btnRemover.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemover.UseVisualStyleBackColor = true;
            //
            // dataGridViewItens
            //
            dataGridViewItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewItens.Location = new Point(12, 72);
            dataGridViewItens.Name = "dataGridViewItens";
            dataGridViewItens.Size = new Size(641, 154);
            dataGridViewItens.TabIndex = 3;
            //
            // txtTotalDiarias
            //
            txtTotalDiarias.Depth = 0;
            txtTotalDiarias.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTotalDiarias.Hint = "Total Diárias (R$)";
            txtTotalDiarias.Location = new Point(485, 408);
            txtTotalDiarias.Name = "txtTotalDiarias";
            txtTotalDiarias.ReadOnly = true;
            txtTotalDiarias.Size = new Size(200, 48);
            txtTotalDiarias.TabIndex = 7;
            txtTotalDiarias.TabStop = false;
            txtTotalDiarias.Text = "R$ 0,00";
            txtTotalDiarias.TextAlign = HorizontalAlignment.Right;
            //
            // CadastroLocacao
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 615);
            MinimumSize = new Size(724, 615);
            Name = "CadastroLocacao";
            Text = "Cadastro de Locação";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            panelItens.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewItens).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboCliente = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboFuncionario = null!;
        private Label lblDataLocacao = null!;
        private DateTimePicker dtpDataLocacao = null!;
        private Label lblDataPrevista = null!;
        private DateTimePicker dtpDataPrevista = null!;
        private CheckBox chkDevolvido = null!;
        private DateTimePicker dtpDataDevolucao = null!;
        private Label lblItens = null!;
        private Panel panelItens = null!;
        private ReaLTaiizor.Controls.MaterialComboBox cboProduto = null!;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionar = null!;
        private ReaLTaiizor.Controls.MaterialButton btnRemover = null!;
        private DataGridView dataGridViewItens = null!;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTotalDiarias = null!;
    }
}
