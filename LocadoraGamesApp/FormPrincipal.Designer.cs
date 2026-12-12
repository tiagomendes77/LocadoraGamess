namespace LocadoraGamesApp
{
    partial class FormPrincipal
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
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            clienteToolStripMenuItem = new ToolStripMenuItem();
            funcionarioToolStripMenuItem = new ToolStripMenuItem();
            produtoToolStripMenuItem = new ToolStripMenuItem();
            locacoesToolStripMenuItem = new ToolStripMenuItem();
            locacaoToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, locacoesToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(534, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            //
            // cadastrosToolStripMenuItem
            //
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clienteToolStripMenuItem, funcionarioToolStripMenuItem, produtoToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            //
            // clienteToolStripMenuItem
            //
            clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            clienteToolStripMenuItem.Size = new Size(140, 22);
            clienteToolStripMenuItem.Text = "Cliente";
            clienteToolStripMenuItem.Click += clienteToolStripMenuItem_Click;
            //
            // funcionarioToolStripMenuItem
            //
            funcionarioToolStripMenuItem.Name = "funcionarioToolStripMenuItem";
            funcionarioToolStripMenuItem.Size = new Size(140, 22);
            funcionarioToolStripMenuItem.Text = "Funcionário";
            funcionarioToolStripMenuItem.Click += funcionarioToolStripMenuItem_Click;
            //
            // produtoToolStripMenuItem
            //
            produtoToolStripMenuItem.Name = "produtoToolStripMenuItem";
            produtoToolStripMenuItem.Size = new Size(140, 22);
            produtoToolStripMenuItem.Text = "Produto";
            produtoToolStripMenuItem.Click += produtoToolStripMenuItem_Click;
            //
            // locacoesToolStripMenuItem
            //
            locacoesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { locacaoToolStripMenuItem });
            locacoesToolStripMenuItem.Name = "locacoesToolStripMenuItem";
            locacoesToolStripMenuItem.Size = new Size(70, 20);
            locacoesToolStripMenuItem.Text = "Locações";
            //
            // locacaoToolStripMenuItem
            //
            locacaoToolStripMenuItem.Name = "locacaoToolStripMenuItem";
            locacaoToolStripMenuItem.Size = new Size(140, 22);
            locacaoToolStripMenuItem.Text = "Locação";
            locacaoToolStripMenuItem.Click += locacaoToolStripMenuItem_Click;
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Sistema de Locadora de Games";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem cadastrosToolStripMenuItem = null!;
        private ToolStripMenuItem clienteToolStripMenuItem = null!;
        private ToolStripMenuItem funcionarioToolStripMenuItem = null!;
        private ToolStripMenuItem produtoToolStripMenuItem = null!;
        private ToolStripMenuItem locacoesToolStripMenuItem = null!;
        private ToolStripMenuItem locacaoToolStripMenuItem = null!;
    }
}
