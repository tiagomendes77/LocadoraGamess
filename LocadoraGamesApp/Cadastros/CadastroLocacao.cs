using LocadoraGamesApp.Base;
using LocadoraGamesApp.Models;
using LocadoraGamesDomain;
using LocadoraGamesService.Base;
using LocadoraGamesService.Validators;

namespace LocadoraGamesApp.Cadastros
{
    public partial class CadastroLocacao : CadastroBase
    {
        private readonly IBaseService<Locacao> _locacaoService;
        private readonly IBaseService<ItemLocacao> _itemLocacaoService;
        private readonly IBaseService<Cliente> _clienteService;
        private readonly IBaseService<Funcionario> _funcionarioService;
        private readonly IBaseService<Produto> _produtoService;

        private List<ItemLocacaoViewModel> _itens = new();

        public CadastroLocacao(
            IBaseService<Locacao> locacaoService,
            IBaseService<ItemLocacao> itemLocacaoService,
            IBaseService<Cliente> clienteService,
            IBaseService<Funcionario> funcionarioService,
            IBaseService<Produto> produtoService)
        {
            _locacaoService = locacaoService;
            _itemLocacaoService = itemLocacaoService;
            _clienteService = clienteService;
            _funcionarioService = funcionarioService;
            _produtoService = produtoService;

            InitializeComponent();
            ConfiguraGridItens();

            cboProduto.Format += cboProduto_Format;
            chkDevolvido.CheckedChanged += chkDevolvido_CheckedChanged;
            btnAdicionar.Click += btnAdicionar_Click;
            btnRemover.Click += btnRemover_Click;

            CarregaCombos();
            InicializaDatas();
        }

        private void ConfiguraGridItens()
        {
            dataGridViewItens.AutoGenerateColumns = false;
            dataGridViewItens.AllowUserToAddRows = false;
            dataGridViewItens.ReadOnly = true;
            dataGridViewItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewItens.Columns.Clear();

            dataGridViewItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProdutoNome",
                HeaderText = "Produto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridViewItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProdutoTipo",
                HeaderText = "Tipo",
                Width = 100
            });
            dataGridViewItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ValorDiaria",
                HeaderText = "Valor Diária",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
        }

        private void CarregaCombos()
        {
            cboCliente.DisplayMember = "Nome";
            cboCliente.ValueMember = "Id";
            cboCliente.DataSource = _clienteService.ReadAll<Cliente>();
            cboCliente.SelectedIndex = -1;

            cboFuncionario.DisplayMember = "Nome";
            cboFuncionario.ValueMember = "Id";
            cboFuncionario.DataSource = _funcionarioService.ReadAll<Funcionario>();
            cboFuncionario.SelectedIndex = -1;

            cboProduto.DisplayMember = "Nome";
            cboProduto.ValueMember = "Id";
            cboProduto.DataSource = _produtoService.ReadAll<Produto>();
            cboProduto.SelectedIndex = -1;
        }

        private void InicializaDatas()
        {
            dtpDataLocacao.Value = DateTime.Today;
            dtpDataPrevista.Value = DateTime.Today.AddDays(3);
            chkDevolvido.Checked = false;
            dtpDataDevolucao.Value = DateTime.Today;
            dtpDataDevolucao.Enabled = false;
        }

        private void cboProduto_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Produto p)
                e.Value = $"{p.Nome} ({p.Tipo}) - {p.ValorDiaria:C2}";
        }

        private void chkDevolvido_CheckedChanged(object? sender, EventArgs e)
        {
            dtpDataDevolucao.Enabled = chkDevolvido.Checked;
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            if (cboProduto.SelectedItem is not Produto produto)
            {
                MessageBox.Show("Selecione um produto para adicionar!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var item in _itens)
            {
                if (item.ProdutoId == produto.Id)
                {
                    MessageBox.Show("Este produto já foi adicionado nesta locação!", "Atenção",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            _itens.Add(new ItemLocacaoViewModel
            {
                ProdutoId = produto.Id,
                ProdutoNome = produto.Nome,
                ProdutoTipo = produto.Tipo,
                ValorDiaria = produto.ValorDiaria
            });

            AtualizaGridItens();
            cboProduto.SelectedIndex = -1;
        }

        private void btnRemover_Click(object? sender, EventArgs e)
        {
            if (dataGridViewItens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um item para remover!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridViewItens.SelectedRows[0].DataBoundItem is ItemLocacaoViewModel item)
            {
                _itens.Remove(item);
                AtualizaGridItens();
            }
        }

        private void AtualizaGridItens()
        {
            dataGridViewItens.DataSource = null;
            dataGridViewItens.DataSource = _itens;

            decimal total = 0;
            foreach (var item in _itens)
                total += item.ValorDiaria;

            txtTotalDiarias.Text = total.ToString("C2");
        }

        private void PreencheCabecalho(Locacao locacao)
        {
            if (cboCliente.SelectedValue == null)
                throw new InvalidOperationException("Cliente deve ser informado!");
            if (cboFuncionario.SelectedValue == null)
                throw new InvalidOperationException("Funcionário deve ser informado!");

            locacao.ClienteId = Convert.ToInt32(cboCliente.SelectedValue);
            locacao.FuncionarioId = Convert.ToInt32(cboFuncionario.SelectedValue);
            locacao.DataLocacao = dtpDataLocacao.Value.Date;
            locacao.DataPrevistaDevolucao = dtpDataPrevista.Value.Date;
            locacao.DataDevolucao = chkDevolvido.Checked ? dtpDataDevolucao.Value.Date : null;
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            _itens = new List<ItemLocacaoViewModel>();
            cboCliente.SelectedIndex = -1;
            cboFuncionario.SelectedIndex = -1;
            cboProduto.SelectedIndex = -1;
            InicializaDatas();
            AtualizaGridItens();
        }

        protected override void Novo()
        {
            CarregaCombos();
            base.Novo();
        }

        protected override void Salvar()
        {
            try
            {
                if (_itens.Count == 0)
                    throw new InvalidOperationException("A locação deve possuir pelo menos um produto!");

                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var locacao = _locacaoService.ReadById(id, "Itens");
                    if (locacao == null) return;

                    PreencheCabecalho(locacao);

                    // Apaga os itens antigos da locação e grava a lista atual da tela
                    foreach (var itemAntigo in locacao.Itens.ToList())
                        _itemLocacaoService.Delete(itemAntigo.Id);

                    locacao.Itens.Clear();
                    foreach (var itemTela in _itens)
                    {
                        locacao.Itens.Add(new ItemLocacao
                        {
                            LocacaoId = locacao.Id,
                            ProdutoId = itemTela.ProdutoId,
                            ValorDiaria = itemTela.ValorDiaria
                        });
                    }

                    _locacaoService.Update<LocacaoValidator>(locacao);
                }
                else
                {
                    var locacao = new Locacao();
                    PreencheCabecalho(locacao);

                    foreach (var itemTela in _itens)
                    {
                        locacao.Itens.Add(new ItemLocacao
                        {
                            ProdutoId = itemTela.ProdutoId,
                            ValorDiaria = itemTela.ValorDiaria
                        });
                    }

                    _locacaoService.Create<LocacaoValidator>(locacao);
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
                var locacao = _locacaoService.ReadById(id, "Itens");
                if (locacao == null) return;

                // Remove primeiro os itens para respeitar ON DELETE RESTRICT
                foreach (var item in locacao.Itens.ToList())
                    _itemLocacaoService.Delete(item.Id);

                _locacaoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Erro ao excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _locacaoService.ReadAll<LocacaoViewModel>(
                "Cliente", "Funcionario", "Itens", "Itens.Produto");

            dataGridViewConsulta.Columns["ClienteNome"]!.HeaderText = "Cliente";
            dataGridViewConsulta.Columns["ClienteNome"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewConsulta.Columns["FuncionarioNome"]!.HeaderText = "Funcionário";
            dataGridViewConsulta.Columns["DataLocacao"]!.HeaderText = "Locação";
            dataGridViewConsulta.Columns["DataLocacao"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewConsulta.Columns["DataPrevistaDevolucao"]!.HeaderText = "Prev. Devolução";
            dataGridViewConsulta.Columns["DataPrevistaDevolucao"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewConsulta.Columns["DataDevolucao"]!.HeaderText = "Devolução";
            dataGridViewConsulta.Columns["DataDevolucao"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewConsulta.Columns["QtdItens"]!.HeaderText = "Itens";
            dataGridViewConsulta.Columns["TotalDiarias"]!.HeaderText = "Total Diárias";
            dataGridViewConsulta.Columns["TotalDiarias"]!.DefaultCellStyle.Format = "C2";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var locacao = _locacaoService.ReadById(id, "Cliente", "Funcionario", "Itens", "Itens.Produto");
            if (locacao == null) return;

            CarregaCombos();
            txtId.Text = locacao.Id.ToString();
            cboCliente.SelectedValue = locacao.ClienteId;
            cboFuncionario.SelectedValue = locacao.FuncionarioId;
            dtpDataLocacao.Value = locacao.DataLocacao;
            dtpDataPrevista.Value = locacao.DataPrevistaDevolucao;

            chkDevolvido.Checked = locacao.DataDevolucao.HasValue;
            dtpDataDevolucao.Value = locacao.DataDevolucao ?? DateTime.Today;

            _itens = new List<ItemLocacaoViewModel>();
            foreach (var item in locacao.Itens)
            {
                _itens.Add(new ItemLocacaoViewModel
                {
                    ProdutoId = item.ProdutoId,
                    ProdutoNome = item.Produto?.Nome ?? "",
                    ProdutoTipo = item.Produto?.Tipo ?? "",
                    ValorDiaria = item.ValorDiaria
                });
            }

            AtualizaGridItens();
        }
    }
}
