using Newtonsoft.Json;
using SistemaRestaurantee;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SistemaRestaurantee
{
    using System.Security.Cryptography;
    using System.Text;


    public class FormCadastros : Form 
    {
        public FormCadastros()
        {



            this.BackColor = Color.White;

            // CONTAINER
            Panel container = new Panel();
            container.BackColor = Color.FromArgb(80, Color.Black);
            container.Size = new Size(1000, 600);
            container.BorderStyle = BorderStyle.FixedSingle;

            // FUNDO AQUI
            this.BackgroundImage = Image.FromFile("imageReal.jpg");
            this.BackgroundImageLayout = ImageLayout.Stretch;

            //  TÍTULO
            Label titulo = new Label();
            titulo.Text = "CADASTROS";
            titulo.Dock = DockStyle.Top;
            titulo.Height = 40;
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            titulo.ForeColor = Color.DarkBlue; //  COR DO TEXTO


            // LINHA
            Panel linha = new Panel();
            linha.Height = 1;
            linha.Dock = DockStyle.Top;
            linha.BackColor = Color.Gray;

            // GRID
            FlowLayoutPanel grid = new FlowLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.Padding = new Padding(20);




            Button CriarBotao(string texto, string caminhoIcone)
            {
                Button btn = new Button();
                btn.Text = texto;
                btn.Size = new Size(120, 80); // ajusta largura x altura do botão
                btn.Margin = new Padding(55);

                try
                {
                    btn.Image = Image.FromFile(caminhoIcone); // ajusta o ícone
                }
                catch
                {
                    MessageBox.Show($"Erro ao carregar: {caminhoIcone}");
                }

                Image original = Image.FromFile(caminhoIcone);
                Image mini = original.GetThumbnailImage(64, 64, null, IntPtr.Zero); // 64x64 pixels
                btn.Image = mini;


                btn.ImageAlign = ContentAlignment.TopCenter;   // ← ícone em cima
                btn.TextAlign = ContentAlignment.BottomCenter; // ← texto embaixo
                btn.TextImageRelation = TextImageRelation.ImageAboveText; // ← garante texto abaixo do ícone

                return btn;
            }








            // 🔘 BOTÕES
            Button btnClientes = CriarBotao("Clientes", "icons/clientes.png");
            Button btnProdutos = CriarBotao("Produtos", "icons/produtos.png");
            Button btnEmpresas = CriarBotao("Empresas", "icons/empresas.png");
            Button btnFuncionarios = CriarBotao("Funcionários", "icons/funcionarios.png");
            Button btnFornecedores = CriarBotao("Fornecedores", "icons/fornecedores.png");
            Button btnFabricantes = CriarBotao("Fabricantes", "icons/fabricantes.png");
            Button btnTransportadora = CriarBotao("Transportadora", "icons/transportadora.png");
            Button btnTabelas = CriarBotao("Tabelas", "icons/tabelas.png");
            Button btnLogradouro = CriarBotao("Logradouro", "icons/logradouro.png");
            Button btnNumeroSerie = CriarBotao("Nº Série", "icons/numerodeserie.png");
            Button btnConcorrentes = CriarBotao("Concorrentes", "icons/concorrentes.png");



            // 🔲 PAINEL CLIENTES
            Panel painelClientes = new Panel();
            painelClientes.Dock = DockStyle.Fill;
            painelClientes.BackColor = Color.White; // ou qualquer cor neutra
            painelClientes.Visible = false; // começa oculto
            container.Controls.Add(painelClientes);

            btnClientes.Click += (s, e) =>
            {
                // Limpa tudo do painel
                painelClientes.Controls.Clear();

                // Deixa visível
                painelClientes.Visible = true;

                // 👇 Campos dos clientes
                int topo = 20; // posição inicial vertical
                int espacamento = 30;

                string[] labels = new string[]
                {
        "Nome", "Funcionário", "Classificação", "Tipo de pessoa",
        "CPF / CNPJ", "F", "Conhecimento", "Situação",
        "Bairro", "UF", "Email", "Empresa", "Município", "Sexo"
                };

                Dictionary<string, TextBox> campos = new Dictionary<string, TextBox>();

                foreach (var lbl in labels)
                {
                    Label l = new Label();
                    l.Text = lbl + ":";
                    l.Left = 20;
                    l.Top = topo;
                    l.Width = 120;

                    TextBox t = new TextBox();
                    t.Left = 150;
                    t.Top = topo;
                    t.Width = 200;

                    painelClientes.Controls.Add(l);
                    painelClientes.Controls.Add(t);

                    campos[lbl] = t;

                    topo += espacamento;
                }

                // Botão Salvar Cliente
                Button btnSalvarCliente = new Button();
                btnSalvarCliente.Text = "Salvar Cliente";
                btnSalvarCliente.Top = topo + 10;
                btnSalvarCliente.Left = 150;
                btnSalvarCliente.Width = 120;
                painelClientes.Controls.Add(btnSalvarCliente);

                // Área de registros
                FlowLayoutPanel listaClientes = new FlowLayoutPanel();
                listaClientes.Top = topo + 50;
                listaClientes.Left = 20;
                listaClientes.Width = painelClientes.Width - 40;
                listaClientes.Height = painelClientes.Height - listaClientes.Top - 20;
                listaClientes.AutoScroll = true;
                painelClientes.Controls.Add(listaClientes);

                // Evento salvar
                btnSalvarCliente.Click += (sender2, e2) =>
                {
                    Cliente c = new Cliente
                    {
                        Nome = campos["Nome"].Text,
                        Telefone = campos["CPF / CNPJ"].Text // você pode mapear outros campos aqui
                    };
                    BancoClientes.Lista.Add(c);
                    Banco.SalvarClientes();

                    // Limpar campos
                    foreach (var tb in campos.Values) tb.Clear();

                    // Atualizar lista
                    listaClientes.Controls.Clear();
                    foreach (var cliente in BancoClientes.Lista)
                    {
                        Label lCliente = new Label();
                        lCliente.Text = cliente.Nome; // aqui você pode juntar todos os campos se quiser
                        lCliente.Width = 150;
                        lCliente.Height = 25;
                        lCliente.BorderStyle = BorderStyle.FixedSingle;
                        lCliente.TextAlign = ContentAlignment.MiddleCenter;
                        listaClientes.Controls.Add(lCliente);
                    }
                };
            };






            btnProdutos.Click += (s, e) =>
            {
                // Limpa o container para exibir o formulário de produtos
                container.Controls.Clear();

                // Cria o formulário de produtos e insere no container
                FormProdutos form = new FormProdutos();
                form.TopLevel = false; // Para ser um controle dentro do container
                form.FormBorderStyle = FormBorderStyle.None; // Sem borda
                form.Dock = DockStyle.Fill; // Preenche todo o espaço

                container.Controls.Add(form);
                form.Show();
            };






            btnEmpresas.Click += (s, e) =>
            {
                container.Controls.Clear(); // Limpa o container

                FormEmpresas form = new FormEmpresas();
                form.TopLevel = false; // Inserir dentro do container
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;

                container.Controls.Add(form);
                form.Show();
            };







            // ADICIONA NO GRID
            grid.Controls.Add(btnClientes);
            grid.Controls.Add(btnProdutos);
            grid.Controls.Add(btnEmpresas);
            grid.Controls.Add(btnFornecedores);
            grid.Controls.Add(btnFuncionarios);
            grid.Controls.Add(btnFabricantes);
            grid.Controls.Add(btnTransportadora);
            grid.Controls.Add(btnTabelas);
            grid.Controls.Add(btnLogradouro);
            grid.Controls.Add(btnNumeroSerie);
            grid.Controls.Add(btnConcorrentes);


            // MONTA
            container.Controls.Add(grid);
            container.Controls.Add(linha);
            container.Controls.Add(titulo);

            this.Controls.Add(container);

            // CENTRALIZAR
            this.Resize += (s, e) =>
            {
                container.Left = (this.ClientSize.Width - container.Width) / 2;
                container.Top = (this.ClientSize.Height - container.Height) / 2;
            };
        }

        Button CriarBotao(string texto)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new Size(120, 80);
            btn.Margin = new Padding(55);
            return btn;
        }
    }

    public class Cliente
    {
        public string Nome { get; set; }
        public string Telefone { get; set; }
    }

    public static class BancoClientes
    {
        public static List<Cliente> Lista = new List<Cliente>();
    }


public class FormClientes : Form
        {
            TextBox txtNome;
            TextBox txtTelefone;
            Button btnPesquisar;
            DataGridView dgv;

            public FormClientes()
            {
                this.Text = "Pesquisa de Clientes";
                this.BackColor = Color.White;

                // 🔲 PAINEL DE FILTROS (igual Pegasus)
                Panel painelTopo = new Panel();
                painelTopo.Height = 120;
                painelTopo.Dock = DockStyle.Top;
                painelTopo.BackColor = Color.FromArgb(240, 240, 240);

            
                

                // NOME
                Label lblNome = new Label();
                lblNome.Text = "Nome:";
                lblNome.Top = 20;
                lblNome.Left = 20;


                txtNome = new TextBox();
                txtNome.Top = 40;
                txtNome.Left = 20;
                txtNome.Width = 200;

                // TELEFONE
                Label lblTel = new Label();
                lblTel.Text = "Telefone:";
                lblTel.Top = 20;
                lblTel.Left = 250;

                txtTelefone = new TextBox();
                txtTelefone.Top = 40;
                txtTelefone.Left = 250;
                txtTelefone.Width = 200;



                // BOTÃO PESQUISAR
                btnPesquisar = new Button();
                btnPesquisar.Text = "Pesquisar";
                btnPesquisar.Top = 40;
                btnPesquisar.Left = 480;
                btnPesquisar.Width = 120;

                btnPesquisar.Click += (s, e) =>
                {
                    Filtrar();
                };

        Button btnNovo = new Button();
        btnNovo.Text = "Novo Cliente";
        btnNovo.Top = 40;
        btnNovo.Left = 620;
        btnNovo.Width = 140;

        btnNovo.Click += (s, e) =>
        {

            if (!string.IsNullOrEmpty(txtNome.Text))
            {
                BancoClientes.Lista.Add(new Cliente
                {
                    Nome = txtNome.Text,
                    Telefone = txtTelefone.Text
                });
            Banco.SalvarClientes();
                AtualizarLista();
            }
        };

        // ADICIONAR NO PAINEL
                painelTopo.Controls.Add(lblNome);
                painelTopo.Controls.Add(txtNome);
                painelTopo.Controls.Add(lblTel);
                painelTopo.Controls.Add(txtTelefone);
                painelTopo.Controls.Add(btnPesquisar);
                painelTopo.Controls.Add(btnNovo);

        // 🔲 TABELA (igual parte de baixo da imagem)
        dgv = new DataGridView();
                dgv.Dock = DockStyle.Fill;
                dgv.AutoGenerateColumns = true;

        // 🔵 DUPLO CLIQUE (EDITAR)
        dgv.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex < 0) return;

            var cliente = (Cliente)dgv.Rows[e.RowIndex].DataBoundItem;

            string novoNome = Prompt("Editar Nome", cliente.Nome);
            string novoTel = Prompt("Editar Telefone", cliente.Telefone);

            cliente.Nome = novoNome;
            cliente.Telefone = novoTel;

            AtualizarLista();
        };

        // 🔴 EXCLUIR (BOTÃO DIREITO)
        ContextMenuStrip menu = new ContextMenuStrip();

        menu.Items.Add("Excluir").Click += (s, e) =>
        {
            if (dgv.SelectedRows.Count > 0)
            {
                var cliente = (Cliente)dgv.SelectedRows[0].DataBoundItem;
                BancoClientes.Lista.Remove(cliente);
                AtualizarLista();
            }
        };

        dgv.ContextMenuStrip = menu;

        this.Controls.Add(dgv);
                this.Controls.Add(painelTopo);

                AtualizarLista();
            }

            void AtualizarLista()
            {
                dgv.DataSource = null;
                dgv.DataSource = BancoClientes.Lista;
            }

            void Filtrar()
            {
                var lista = BancoClientes.Lista;

                if (!string.IsNullOrEmpty(txtNome.Text))
                {
                    lista = lista
                        .Where(c => c.Nome.ToLower().Contains(txtNome.Text.ToLower()))
                        .ToList();
                }

                if (!string.IsNullOrEmpty(txtTelefone.Text))
                {
                    lista = lista
                        .Where(c => c.Telefone.Contains(txtTelefone.Text))
                        .ToList();
                }

                dgv.DataSource = null;
                dgv.DataSource = lista;
            }
        string Prompt(string titulo, string valorInicial)
        {
            Form form = new Form();
            form.Text = titulo;
            form.Size = new Size(300, 150);
            form.StartPosition = FormStartPosition.CenterScreen;

            TextBox txt = new TextBox();
            txt.Text = valorInicial;
            txt.Dock = DockStyle.Top;

            Button btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.Dock = DockStyle.Bottom;

            form.Controls.Add(txt);
            form.Controls.Add(btnOk);

            string resultado = valorInicial;

            btnOk.Click += (s, e) =>
            {
                resultado = txt.Text;
                form.Close();
            };

            form.ShowDialog();

            return resultado;
        }
    }


    public class FormEmpresas : Form
    {
        public FormEmpresas()
        {
            this.Text = "Cadastro de Empresas";
            this.BackColor = Color.White;
            this.WindowState = FormWindowState.Maximized;

            Label lblNome = new Label() { Text = "Nome da Empresa", Left = 20, Top = 20 };
            TextBox txtNome = new TextBox() { Left = 20, Top = 50, Width = 300 };

            // Adicione outros campos, se necessário

            this.Controls.Add(lblNome);
            this.Controls.Add(txtNome);
        }
    }







    public static class Seguranca
    {
        public static string Hash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return Convert.ToBase64String(bytes);
            }
        }
    }

    public class PedidoDelivery
    {
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public string Telefone { get; set; }
        public string Status { get; set; }
    }

    public static class Tema
    {
        public static Color CorPrincipal = Color.FromArgb(0, 120, 215);
        public static Color CorFundo = Color.White;
        public static Color CorBotao = Color.FromArgb(0, 120, 215);

        public static void EstilizarBotao(Button btn)
        {
            btn.BackColor = CorBotao;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Height = 40;
            btn.Width = 150;
        }
    }

    public static class Banco
    {
        public static List<Venda> vendas = new List<Venda>();

        public static List<Conta> contas = new List<Conta>();

        // ✅ CRIE ISSO AQUI (FALTAVA!)
        public static List<PedidoDelivery> pedidos = new List<PedidoDelivery>();

        public static void SalvarVendas()
        {
            string json = JsonConvert.SerializeObject(vendas);
            File.WriteAllText("vendas.json", json);
        }

        // ❌ REMOVA ESSA LINHA (APAGA!)
        // List<PedidoDelivery> pedidos = Banco.pedidos;

        public static void SalvarPedidos()
        {
            string json = JsonConvert.SerializeObject(pedidos);
            File.WriteAllText("pedidos.json", json);
        }

        public static void CarregarPedidos()
        {
            if (File.Exists("pedidos.json"))
            {
                pedidos = JsonConvert.DeserializeObject<List<PedidoDelivery>>(
                    File.ReadAllText("pedidos.json")
                ) ?? new List<PedidoDelivery>();
            }
        }

        public static void SalvarContas()
        {
            string json = JsonConvert.SerializeObject(contas);
            File.WriteAllText("contas.json", json);
        }

        public static void CarregarContas()
        {
            if (File.Exists("contas.json"))
            {
                contas = JsonConvert.DeserializeObject<List<Conta>>(
                    File.ReadAllText("contas.json")
                ) ?? new List<Conta>();
            }
        }

        public static void CarregarVendas()
        {
            if (File.Exists("vendas.json"))
            {
                string json = File.ReadAllText("vendas.json");
                vendas = JsonConvert.DeserializeObject<List<Venda>>(json) ?? new List<Venda>();
            }
        }

        public static void SalvarProdutos()
        {
            string json = JsonConvert.SerializeObject(FormProdutos.lista);
            File.WriteAllText("produtos.json", json);
        }

        public static void CarregarProdutos()
        {
            if (File.Exists("produtos.json"))
            {
                string json = File.ReadAllText("produtos.json");
                FormProdutos.lista = JsonConvert.DeserializeObject<List<Produto>>(json) ?? new List<Produto>();
            }
        }

        public static void SalvarUsuarios()
        {
            string json = JsonConvert.SerializeObject(FormCadastroUsuario.usuarios);
            File.WriteAllText("usuarios.json", json);
        }

        public static void CarregarUsuarios()
        {
            if (File.Exists("usuarios.json"))
            {
                string json = File.ReadAllText("usuarios.json");
                FormCadastroUsuario.usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json) ?? new List<Usuario>();
            }
        }

        public static void SalvarClientes()
        {
            string json = JsonConvert.SerializeObject(BancoClientes.Lista);
            File.WriteAllText("clientes.json", json);
        }

        public static void CarregarClientes()
        {
            if (File.Exists("clientes.json"))
            {
                BancoClientes.Lista = JsonConvert.DeserializeObject<List<Cliente>>(
                    File.ReadAllText("clientes.json")
                ) ?? new List<Cliente>();
            }
        }
    }



    public class Produto
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public string Categoria { get; set; }
    }

    public class Conta
    {
        public string Nome { get; set; }
        public string Tipo { get; set; }
    }

    public class FormVendas : Form
    {
        ComboBox cmbProdutos = new ComboBox();
        TextBox txtQuantidade = new TextBox();
        Button btnVender = new Button();
        Button btnExcluir = new Button(); // novo
        Button btnConcluido = new Button(); // novo

        Label lblTotal = new Label();
        Label lblTextoTotal = new Label();

        public FormVendas()
        {
            this.Text = "Vendas";
            this.Size = new Size(400, 270);

            // === LABEL PRODUTO ===
            Label l1 = new Label() { Text = "Produto:", Left = 20, Top = 20, Width = 80 };
            cmbProdutos.Left = 120; cmbProdutos.Top = 20; cmbProdutos.Width = 180;

            // === LABEL QUANTIDADE ===
            Label l2 = new Label() { Text = "Quantidade:", Left = 20, Top = 60, Width = 80 };
            txtQuantidade.Left = 120; txtQuantidade.Top = 60; txtQuantidade.Width = 100;

            // === BOTÃO VENDER ===
            btnVender.Text = "Vender";
            btnVender.Left = 120;
            btnVender.Top = 100;
            btnVender.Width = 100;


            // === BOTÃO CONCLUÍDO ===
            btnConcluido.Text = "Concluído";
            btnConcluido.Left = 120;
            btnConcluido.Top = 140;
            btnConcluido.Width = 100;

            // === LABEL TOTAL ===
            lblTextoTotal.Text = "Total:";
            lblTextoTotal.Left = 20;
            lblTextoTotal.Top = 180;
            lblTextoTotal.Width = 80;

            lblTotal.Text = "R$ 0,00";
            lblTotal.Left = 120;
            lblTotal.Top = 180;
            lblTotal.Width = 100;
            lblTotal.Font = new Font(lblTotal.Font, FontStyle.Bold);

            // === CARREGAR PRODUTOS NO COMBOBOX ===
            foreach (var p in FormProdutos.lista)
            {
                cmbProdutos.Items.Add(p.Nome);
            }

            // === EVENTOS PARA CALCULAR TOTAL DINAMICAMENTE ===
            cmbProdutos.SelectedIndexChanged += (s, e) => CalcularTotal();
            txtQuantidade.TextChanged += (s, e) => CalcularTotal();

            // === CLICK DO BOTÃO VENDER ===
            btnVender.Click += (s, e) =>
            {
                if (cmbProdutos.SelectedIndex == -1 || string.IsNullOrEmpty(txtQuantidade.Text))
                {
                    MessageBox.Show("Preencha os dados corretamente.");
                    return;
                }

                if (!int.TryParse(txtQuantidade.Text, out int quantidade))
                {
                    MessageBox.Show("Quantidade inválida.");
                    return;
                }

                string nomeProduto = cmbProdutos.Text;
                var produto = FormProdutos.lista.Find(p => p.Nome == nomeProduto);

                if (produto == null)
                {
                    MessageBox.Show("Produto não encontrado.");
                    return;
                }

                if (produto.Estoque >= quantidade)
                {
                    produto.Estoque -= quantidade;

                    decimal total = quantidade * produto.Preco;

                    // SALVAR VENDA
                    Venda v = new Venda()
                    {
                        Produto = produto.Nome,
                        Quantidade = quantidade,
                        Total = total
                    };

                    Banco.vendas.Add(v);

                    Banco.SalvarProdutos();
                    Banco.SalvarVendas();

                    // ALERTA DE ESTOQUE BAIXO
                    if (produto.Estoque <= 5)
                    {
                        MessageBox.Show("⚠️ Estoque baixo de: " + produto.Nome);
                    }

                    // RECIBO
                    MessageBox.Show(
                        "----- RECIBO -----\n" +
                        "Produto: " + produto.Nome + "\n" +
                        "Qtd: " + quantidade + "\n" +
                        "Total: R$ " + total.ToString("0.00") + "\n" +
                        "------------------"
                    );

                    txtQuantidade.Clear();
                    cmbProdutos.SelectedIndex = -1;

                    CalcularTotal();
                }
                else
                {
                    MessageBox.Show("Estoque insuficiente!");
                }
            };

            // === CLICK DO BOTÃO CONCLUÍDO ===
            btnConcluido.Click += (s, e) =>
            {
                this.Close(); // fecha o formulário sem precisar clicar no X
            };

            // === ADICIONAR CONTROLES NA TELA ===
            this.Controls.Add(l1);
            this.Controls.Add(cmbProdutos);
            this.Controls.Add(l2);
            this.Controls.Add(txtQuantidade);
            this.Controls.Add(btnVender);
            this.Controls.Add(btnConcluido);
            this.Controls.Add(lblTextoTotal);
            this.Controls.Add(lblTotal);
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);
        }

        void CalcularTotal()
        {
            if (cmbProdutos.SelectedIndex == -1 || string.IsNullOrEmpty(txtQuantidade.Text))
            {
                lblTotal.Text = "R$ 0,00";
                return;
            }

            if (int.TryParse(txtQuantidade.Text, out int quantidade))
            {
                string nomeProduto = cmbProdutos.Text;
                var produto = FormProdutos.lista.Find(p => p.Nome == nomeProduto);

                if (produto != null)
                {
                    decimal total = quantidade * produto.Preco;
                    lblTotal.Text = "R$ " + total.ToString("0.00");
                }
            }
        }
    }

    public class Venda
    {
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal Total { get; set; }
    }


    public class Usuario
    {
        public string Nome { get; set; }
        public string Login { get; set; }
        public string Senha { get; set; }
    }

    public class FormLogin : Form
    {
        TextBox txtLogin = new TextBox();
        TextBox txtSenha = new TextBox();
        Button btnEntrar = new Button();
        Button btnCadastrar = new Button();
        Label titulo = new Label();
        CheckBox chkLembrar = new CheckBox();


        public FormLogin()
        {
            // === CheckBox ===
            chkLembrar.Text = "Lembrar usuário";
            chkLembrar.Left = 300;
            chkLembrar.Top = 230;


            this.Controls.Add(chkLembrar);
            this.Text = "Sistema Financeiro - Login";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // === TÍTULO ===
            titulo.Text = "LOGIN";
            titulo.Font = new Font("Arial", 18, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Top = 30;
            titulo.Left = 150;

            // === LOGIN ===
            Label l1 = new Label()
            {
                Text = "Usuário",
                Left = 50,
                Top = 100,
                Font = new Font("Arial", 10)
            };

            txtLogin.Left = 50;
            txtLogin.Top = 126;
            txtLogin.Width = 280;
            txtLogin.Font = new Font("Arial", 12);
            txtLogin.TextAlign = HorizontalAlignment.Center; // AQUI

            // === SENHA ===
            Label l2 = new Label()
            {
                Text = "Senha",
                Left = 50,
                Top = 160,
                Font = new Font("Arial", 10)
            };

            txtSenha.Left = 50;
            txtSenha.Top = 186;
            txtSenha.Width = 280;
            txtSenha.Font = new Font("Arial", 12);
            txtSenha.PasswordChar = '*';
            txtSenha.TextAlign = HorizontalAlignment.Center; // AQUI

            // === BOTÃO ENTRAR ===
            btnEntrar.Text = "Entrar";
            btnEntrar.Left = 120;
            btnEntrar.Top = 220;
            btnEntrar.Width = 150;
            btnEntrar.Height = 40;
            btnEntrar.BackColor = Color.FromArgb(0, 50, 50);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.FlatStyle = FlatStyle.Flat;

            // === BOTÃO CADASTRAR ===
            btnCadastrar.Text = "Criar Conta";
            btnCadastrar.Left = 120;
            btnCadastrar.Top = 270;
            btnCadastrar.Width = 150;
            btnCadastrar.Height = 35;
            btnCadastrar.FlatStyle = FlatStyle.Flat;

            // === EVENTO LOGIN ===
            btnEntrar.Click += (s, e) =>
            {
                bool encontrado = false;

                foreach (var u in FormCadastroUsuario.usuarios)
                {
                    if (u.Login == txtLogin.Text && u.Senha == Seguranca.Hash(txtSenha.Text))
                    {
                        encontrado = true;
                        break;
                    }
                }

                if (encontrado)
                {
                    if (chkLembrar.Checked)
                    {
                        File.WriteAllText("lembrar.txt", txtLogin.Text);
                    }
                    else
                    {
                        if (File.Exists("lembrar.txt"))
                            File.Delete("lembrar.txt");
                    }

                    this.Hide();
                    new FormMenu().Show();
                }
                else
                {
                    MessageBox.Show("Login inválido");
                }
               
            };

            // === EVENTO CADASTRO ===
            btnCadastrar.Click += (s, e) =>
            {
                new FormCadastroUsuario().ShowDialog();
            };

            // === ADICIONAR NA TELA ===
            this.Controls.Add(titulo);
            this.Controls.Add(l1);
            this.Controls.Add(txtLogin);
            this.Controls.Add(l2);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnEntrar);
            this.Controls.Add(btnCadastrar);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            Tema.EstilizarBotao(btnEntrar);
            Tema.EstilizarBotao(btnCadastrar);

            if (File.Exists("lembrar.txt"))
            {
                txtLogin.Text = File.ReadAllText("lembrar.txt");
                chkLembrar.Checked = true;
            }
        }
    }








    public class FormProdutos : Form
    {
        TextBox txtNome = new TextBox();
        TextBox txtPreco = new TextBox();
        TextBox txtEstoque = new TextBox();
        ComboBox cmbCategoria = new ComboBox();
        Button btnSalvar = new Button();
        DataGridView dgv = new DataGridView();


        public static List<Produto> lista = new List<Produto>();

        Produto produtoEditando = null;

        void AtualizarTabela()
        {
            dgv.DataSource = null;
            dgv.DataSource = lista;
        }

        public FormProdutos()
        {
            this.Text = "Cadastro de Produtos";
            this.Size = new Size(650, 420);

            // === CAMPOS ===
            Label l1 = new Label() { Text = "Nome", Left = 20, Top = 20 };
            txtNome.Left = 20; txtNome.Top = 45; txtNome.Width = 180;

            Label l2 = new Label() { Text = "Preço", Left = 220, Top = 20 };
            txtPreco.Left = 220; txtPreco.Top = 45; txtPreco.Width = 100;

            Label l3 = new Label() { Text = "Estoque", Left = 340, Top = 20 };
            txtEstoque.Left = 340; txtEstoque.Top = 45; txtEstoque.Width = 100;

            Label l4 = new Label() { Text = "Categoria", Left = 460, Top = 20 };
            cmbCategoria.Left = 460; cmbCategoria.Top = 45; cmbCategoria.Width = 120;
            cmbCategoria.Items.AddRange(new string[] { "Comida", "Bebida", "Sobresa" });

            btnSalvar.Text = "Salvar";
            btnSalvar.Left = 20;
            btnSalvar.Top = 85;
            btnSalvar.Width = 100;
            btnSalvar.Click += BtnSalvar_Click;



            // Criar botões
            Button btnExcluir = new Button();
            Button btnConcluido = new Button();
            Button btnEditar = new Button();


            // Configuração EDITAR
            btnEditar.Text = "Editar";
            btnEditar.Left = 140;
            btnEditar.Top = 85;
            btnEditar.Width = 100;
            btnEditar.Click += BtnEditar_Click;

            // Adicionar à tela
            this.Controls.Add(btnEditar);

            // Configurar botão Excluir
            btnExcluir.Text = "Excluir";
            btnExcluir.Left = 260;
            btnExcluir.Top = 85;
            btnExcluir.Width = 100;
            btnExcluir.Click += BtnExcluir_Click;

            // Configurar botão Concluído
            btnConcluido.Text = "Concluído";
            btnConcluido.Left = 380;
            btnConcluido.Top = 85;
            btnConcluido.Width = 100;
            btnConcluido.Click += (s, e) => this.Close();


            // === DATAGRIDVIEW ===
            dgv.Left = 20; // margem esquerda
            dgv.Top = 150; // logo abaixo dos campos
            dgv.Width = this.ClientSize.Width - 40; // margem nas laterais
            dgv.Height = this.ClientSize.Height - 160; // subtrai altura dos campos e margens
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoGenerateColumns = true;


        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;










        // Adicionar botões ao formulário
        // === ADICIONAR CONTROLES ===
        this.Controls.Add(l1); this.Controls.Add(txtNome);
            this.Controls.Add(l2); this.Controls.Add(txtPreco);
            this.Controls.Add(l3); this.Controls.Add(txtEstoque);
            this.Controls.Add(l4); this.Controls.Add(cmbCategoria);
            this.Controls.Add(btnSalvar); this.Controls.Add(btnEditar);
            this.Controls.Add(btnExcluir); this.Controls.Add(btnConcluido);
            this.Controls.Add(dgv);
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // CARREGAR PRODUTOS
            Banco.CarregarProdutos();
            AtualizarTabela();
        }






void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um produto para excluir.");
                return;
            }

            string nomeProduto = dgv.SelectedRows[0].Cells["Nome"].Value.ToString();
            var produto = lista.FirstOrDefault(p => p.Nome == nomeProduto);

            if (produto != null)
            {
                if (MessageBox.Show($"Deseja excluir o produto {nomeProduto}?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    lista.Remove(produto);
                    Banco.SalvarProdutos();
                    AtualizarTabela(); // atualiza a DataGridView
                    MessageBox.Show("Produto excluído!");
                }
            }
        }



        void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPreco.Text, out decimal preco))
            {
                MessageBox.Show("Preço inválido");
                return;
            }

            if (!int.TryParse(txtEstoque.Text, out int estoque))
            {
                MessageBox.Show("Estoque inválido");
                return;
            }

            if (produtoEditando != null)
            {
                // EDITANDO
                produtoEditando.Nome = txtNome.Text;
                produtoEditando.Preco = preco;
                produtoEditando.Estoque = estoque;
                produtoEditando.Categoria = cmbCategoria.Text;

                produtoEditando = null;
                btnSalvar.Text = "Salvar";

                MessageBox.Show("Produto atualizado!");
            }
            else
            {
                // NOVO PRODUTO
                Produto p = new Produto()
                {
                    Nome = txtNome.Text,
                    Preco = preco,
                    Estoque = estoque,
                    Categoria = cmbCategoria.Text
                };

                lista.Add(p);

                MessageBox.Show("Produto cadastrado!");
            }

            Banco.SalvarProdutos();
            AtualizarTabela();

            txtNome.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            cmbCategoria.Text = "";
        }



        void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um produto para editar.");
                return;
            }

            string nomeProduto = dgv.SelectedRows[0].Cells["Nome"].Value.ToString();
            produtoEditando = lista.FirstOrDefault(p => p.Nome == nomeProduto);

            if (produtoEditando != null)
            {
                txtNome.Text = produtoEditando.Nome;
                txtPreco.Text = produtoEditando.Preco.ToString();
                txtEstoque.Text = produtoEditando.Estoque.ToString();
                cmbCategoria.Text = produtoEditando.Categoria;

                btnSalvar.Text = "Atualizar";
            }
        }
    }


    public class FormCadastroUsuario : Form
    {
        TextBox txtNome = new TextBox();
        TextBox txtLogin = new TextBox();
        TextBox txtSenha = new TextBox();
        Button btnCadastrar = new Button();

        public static List<Usuario> usuarios = new List<Usuario>();

        public FormCadastroUsuario()
        {
            this.Text = "Cadastro de Usuário";
            this.Size = new Size(300, 250);

            Label l1 = new Label() { Text = "Nome", Left = 20, Top = 20 };
            txtNome.Left = 20;
            txtNome.Top = 40;
            txtNome.Width = 200;

            Label l2 = new Label() { Text = "Login", Left = 20, Top = 70 };
            txtLogin.Left = 20;
            txtLogin.Top = 90;
            txtLogin.Width = 200;

            Label l3 = new Label() { Text = "Senha", Left = 20, Top = 120 };
            txtSenha.Left = 20;
            txtSenha.Top = 140;
            txtSenha.Width = 200;

            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.Left = 20;
            btnCadastrar.Top = 180;

            btnCadastrar.Click += (s, e) =>
            {
                Usuario u = new Usuario();

                u.Nome = txtNome.Text;
                u.Login = txtLogin.Text;
                u.Senha = Seguranca.Hash(txtSenha.Text);    

                usuarios.Add(u);

                Banco.SalvarUsuarios();

                MessageBox.Show("Usuário cadastrado!");

                this.Close();
            };

            // ADICIONAR CONTROLES NA TELA
            this.Controls.Add(l1);
            this.Controls.Add(txtNome);
            this.Controls.Add(l2);
            this.Controls.Add(txtLogin);
            this.Controls.Add(l3);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnCadastrar);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);
        }
    }
    






    public class FormMenu : Form
    {
        Panel areaPrincipal;
        Panel menuLateral;
        
        

        public FormMenu()
        {
            this.Text = "Sistema Financeiro";
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Sistema Financeiro";
            

            Label lblTotalDia = new Label();

            lblTotalDia.Left = 20;
            lblTotalDia.Top = 20;
            lblTotalDia.Width = 200;
            lblTotalDia.Font = new Font("Arial", 12, FontStyle.Bold);

            

            void AtualizarTotalDia()
            {
                decimal total = 0;

                foreach (var v in Banco.vendas)
                {
                    total += v.Total;
                }

                lblTotalDia.Text = "Total do dia: R$ " + total.ToString("0.00");
            }




            MenuStrip menu = new MenuStrip();
            

            ToolStripMenuItem arquivo = new ToolStripMenuItem("Arquivo");
            ToolStripMenuItem sair = new ToolStripMenuItem("Sair");
            sair.Click += (s, e) => Application.Exit();
            arquivo.DropDownItems.Add(sair);

            ToolStripMenuItem ajuda = new ToolStripMenuItem("Ajuda");
            ToolStripMenuItem sobre = new ToolStripMenuItem("Sobre");
            sobre.Click += (s, e) =>
            {
                MessageBox.Show("Sistema Restaurante v1.0");
            };
            ajuda.DropDownItems.Add(sobre);

            menu.Items.Add(arquivo);
            menu.Items.Add(ajuda);
            menu.Dock = DockStyle.Top;

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);



            //MENU LATERAL
            menuLateral = new Panel();
            menuLateral.Width = 200;
            menuLateral.Dock = DockStyle.Left;
            menuLateral.BackColor = Color.FromArgb(30, 30, 30);

            

            //MENU PRINCIPAL
            areaPrincipal = new Panel();
            areaPrincipal.Dock = DockStyle.Fill;
            areaPrincipal.BackColor = Color.White;

            this.Controls.Add(areaPrincipal);
            this.Controls.Add(menuLateral);
            
            areaPrincipal.Controls.Add(lblTotalDia);



            






            Button btnCaixa = new Button();
            btnCaixa.Text = "Caixa";
            btnCaixa.Dock = DockStyle.Top;
            btnCaixa.Height = 60;

            Button btnMesas = new Button();
            btnMesas.Text = "Mesas";
            btnMesas.Dock = DockStyle.Top;
            btnMesas.Height = 60;

            Button btnPedidos = new Button();
            btnPedidos.Text = "Pedidos";
            btnPedidos.Dock = DockStyle.Top;
            btnPedidos.Height = 60;

            // ESTILO
            btnCaixa.ForeColor = Color.White;
            btnMesas.ForeColor = Color.White;
            btnPedidos.ForeColor = Color.White;

            btnCaixa.FlatStyle = FlatStyle.Flat;
            btnMesas.FlatStyle = FlatStyle.Flat;
            btnPedidos.FlatStyle = FlatStyle.Flat;


            // FINANCEIRO
            Button btnFinanceiro = new Button();
            btnFinanceiro.Text = "Financeiro";
            btnFinanceiro.Dock = DockStyle.Top;
            btnFinanceiro.Height = 60;
            btnFinanceiro.ForeColor = Color.White;
            btnFinanceiro.FlatStyle = FlatStyle.Flat;
            btnFinanceiro.FlatAppearance.BorderSize = 0;


            // DELIVERY
            Button btnDelivery = new Button();
            btnDelivery.Text = "Delivery";
            btnDelivery.Dock = DockStyle.Top;
            btnDelivery.Height = 60;
            btnDelivery.ForeColor = Color.White;
            btnDelivery.FlatStyle = FlatStyle.Flat;
            btnDelivery.FlatAppearance.BorderSize = 0;


            // CADASTROS
            Button btnCadastros = new Button();
            btnCadastros.Text = "Cadastros";


            btnCadastros.Dock = DockStyle.Top;
            btnCadastros.Height = 60;
            btnCadastros.ForeColor = Color.White;
            btnCadastros.FlatStyle = FlatStyle.Flat;
            btnCadastros.FlatAppearance.BorderSize = 0;


            // ADICIONAR (IMPORTANTE ORDEM!)
            menuLateral.Controls.Add(btnDelivery);
            menuLateral.Controls.Add(btnFinanceiro);
            menuLateral.Controls.Add(btnPedidos);
            menuLateral.Controls.Add(btnMesas);
            menuLateral.Controls.Add(btnCaixa);
            menuLateral.Controls.Add(btnCadastros);






            btnCaixa.Height = 60;
            btnMesas.Height = 60;
            btnPedidos.Height = 60;

            btnCaixa.FlatAppearance.BorderSize = 0;
            btnMesas.FlatAppearance.BorderSize = 0;
            btnPedidos.FlatAppearance.BorderSize = 0;

            btnCaixa.MouseEnter += (s, e) => btnCaixa.BackColor = Color.FromArgb(50, 50, 50);
            btnCaixa.MouseLeave += (s, e) => btnCaixa.BackColor = Color.FromArgb(30, 30, 30);






            void AbrirForm(Form f)
            {
                areaPrincipal.Controls.Clear();

                f.TopLevel = false;
                f.FormBorderStyle = FormBorderStyle.None; // 🔥 ISSO REMOVE A BORDA
                f.Dock = DockStyle.Fill;

                areaPrincipal.Controls.Add(f);
                f.Show();
            }


            void MostrarMenuFinanceiro()
            {
                areaPrincipal.Controls.Clear();

                Button btnContas = new Button();
                btnContas.Text = "Contas";
                btnContas.Size = new Size(150, 80);
                btnContas.Location = new Point(50, 50);

                Button btnTitulos = new Button();
                btnTitulos.Text = "Títulos";
                btnTitulos.Size = new Size(150, 80);
                btnTitulos.Location = new Point(250, 50);

                Button btnFluxo = new Button();
                btnFluxo.Text = "Fluxo de Caixa";
                btnFluxo.Size = new Size(150, 80);
                btnFluxo.Location = new Point(450, 50);

                btnContas.BackColor = Color.FromArgb(0, 120, 215);
                btnContas.ForeColor = Color.White;
                btnContas.FlatStyle = FlatStyle.Flat;
                btnContas.FlatAppearance.BorderSize = 0;

                btnTitulos.BackColor = Color.FromArgb(0, 120, 215);
                btnTitulos.ForeColor = Color.White;
                btnTitulos.FlatStyle = FlatStyle.Flat;
                btnTitulos.FlatAppearance.BorderSize = 0;

                btnFluxo.BackColor = Color.FromArgb(0, 120, 215);
                btnFluxo.ForeColor = Color.White;
                btnFluxo.FlatStyle = FlatStyle.Flat;
                btnFluxo.FlatAppearance.BorderSize = 0;
                // EVENTOS
                btnContas.Click += (s, e) =>
                {
                    AbrirForm(new FormContas());
                };

                btnTitulos.Click += (s, e) =>
                {
                    AbrirForm(new FormTitulos());
                };

                btnFluxo.Click += (s, e) =>
                {
                    AbrirForm(new FormFinanceiro()); // seu fluxo atual
                };

                areaPrincipal.Controls.Add(btnContas);
                areaPrincipal.Controls.Add(btnTitulos);
                areaPrincipal.Controls.Add(btnFluxo);
            }




            var caixa = new FormCaixa();
            caixa.FormClosed += (s, e2) => AtualizarTotalDia();
            AbrirForm(caixa);
            btnPedidos.Click += (s, e) =>
            {
                AbrirForm(new FormVendas());
            };

            btnMesas.Click += (s, e) =>
            {
                MessageBox.Show("Tela de mesas ainda será criada");
            };
            btnFinanceiro.Click += (s, e) =>
            {
                MostrarMenuFinanceiro();
            };
            btnDelivery.Click += (s, e) =>
            {
                AbrirForm(new FormDelivery());
            };
            btnCadastros.Click += (s, e) =>
            {
                AbrirForm(new FormCadastros());
            };




            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);
    
            AtualizarTotalDia();


            
        }

    }

    public class FormContas : Form
    {
        TextBox txtNome = new TextBox();
        ComboBox cmbTipo = new ComboBox();
        Button btnSalvar = new Button();
        DataGridView dgv = new DataGridView();

        public FormContas()
        {
            this.Text = "Contas";
            this.BackColor = Color.White;

            Label l1 = new Label() { Text = "Nome", Left = 20, Top = 20 };
            txtNome.Left = 20; txtNome.Top = 45; txtNome.Width = 200;

            Label l2 = new Label() { Text = "Tipo", Left = 240, Top = 20 };
            cmbTipo.Left = 240; cmbTipo.Top = 45; cmbTipo.Width = 150;

            cmbTipo.Items.AddRange(new string[]
            {
            "Caixa",
            "Banco",
            "Cartão",
            "Pix"
            });

            btnSalvar.Text = "Salvar";
            btnSalvar.Left = 20;
            btnSalvar.Top = 80;

            btnSalvar.Click += (s, e) =>
            {
                Conta c = new Conta()
                {
                    Nome = txtNome.Text,
                    Tipo = cmbTipo.Text
                };

                Banco.contas.Add(c);
                Banco.SalvarContas();

                AtualizarTabela();

                txtNome.Clear();
                cmbTipo.Text = "";

                MessageBox.Show("Conta cadastrada!");
            };

            dgv.Left = 20;
            dgv.Top = 130;
            dgv.Width = 500;
            dgv.Height = 300;

            this.Controls.Add(l1);
            this.Controls.Add(txtNome);
            this.Controls.Add(l2);
            this.Controls.Add(cmbTipo);
            this.Controls.Add(btnSalvar);
            this.Controls.Add(dgv);

            AtualizarTabela();
        }

        void AtualizarTabela()
        {
            dgv.DataSource = null;
            dgv.DataSource = Banco.contas;
        }
    }

    public class FormTitulos : Form
    {
        public FormTitulos()
        {
            this.Text = "Títulos";
            this.BackColor = Color.White;

            Label lbl = new Label();
            lbl.Text = "Tela de Títulos (em construção)";
            lbl.AutoSize = true;
            lbl.Left = 50;
            lbl.Top = 50;

            this.Controls.Add(lbl);
        }
    }

    public class FormFinanceiro : Form
    {


        Label lblTotalDia = new Label();
        Label lblTotalGeral = new Label();
        DataGridView dgvVendas = new DataGridView();




        public FormFinanceiro()
        {
            this.Text = "Financeiro";
            this.BackColor = Color.White;

            // === TOTAL DO DIA ===
            lblTotalDia.Left = 20;
            lblTotalDia.Top = 20;
            lblTotalDia.Font = new Font("Arial", 14, FontStyle.Bold);

            // === TOTAL GERAL ===
            lblTotalGeral.Left = 20;
            lblTotalGeral.Top = 60;
            lblTotalGeral.Font = new Font("Arial", 14, FontStyle.Bold);

            // === TABELA ===
            dgvVendas.Dock = DockStyle.Bottom;
            dgvVendas.Height = 400;
            dgvVendas.AutoGenerateColumns = true;

            this.Controls.Add(lblTotalDia);
            this.Controls.Add(lblTotalGeral);
            this.Controls.Add(dgvVendas);

            AtualizarTela();
        }

        void AtualizarTela()
        {
            decimal total = Banco.vendas.Sum(v => v.Total);

            lblTotalDia.Text = "Total do dia: R$ " + total.ToString("0.00");
            lblTotalGeral.Text = "Total geral: R$ " + total.ToString("0.00");

            dgvVendas.DataSource = null;
            dgvVendas.DataSource = Banco.vendas;
        }
    }


    public class FormDelivery : Form
    {
        TextBox txtNome;
        TextBox txtEndereco;
        TextBox txtTelefone;
        Button btnAdicionar;
        DataGridView dgvPedidos;

        public FormDelivery()
        {
            this.Text = "Delivery";
            this.BackColor = Color.White;

            // === CRIAR CONTROLES ===
            txtNome = new TextBox() { Left = 20, Top = 20, Width = 200, ForeColor = Color.Gray, Text = "Nome do cliente" };
            txtEndereco = new TextBox() { Left = 20, Top = 60, Width = 200, ForeColor = Color.Gray, Text = "Endereço" };
            txtTelefone = new TextBox() { Left = 20, Top = 100, Width = 200, ForeColor = Color.Gray, Text = "Telefone" };
            btnAdicionar = new Button() { Text = "Adicionar Pedido", Left = 250, Top = 20, Width = 150 };
            dgvPedidos = new DataGridView() { Left = 20, Top = 150, Width = 600, Height = 300, AutoGenerateColumns = true };

            // === PLACEHOLDER SIMULADO ===
            txtNome.Enter += (s, e) =>
            {
                if (txtNome.Text == "Nome do cliente") { txtNome.Text = ""; txtNome.ForeColor = Color.Black; }
            };
            txtNome.Leave += (s, e) =>
            {
                if (txtNome.Text == "") { txtNome.Text = "Nome do cliente"; txtNome.ForeColor = Color.Gray; }
            };

            txtEndereco.Enter += (s, e) =>
            {
                if (txtEndereco.Text == "Endereço") { txtEndereco.Text = ""; txtEndereco.ForeColor = Color.Black; }
            };
            txtEndereco.Leave += (s, e) =>
            {
                if (txtEndereco.Text == "") { txtEndereco.Text = "Endereço"; txtEndereco.ForeColor = Color.Gray; }
            };

            txtTelefone.Enter += (s, e) =>
            {
                if (txtTelefone.Text == "Telefone") { txtTelefone.Text = ""; txtTelefone.ForeColor = Color.Black; }
            };
            txtTelefone.Leave += (s, e) =>
            {
                if (txtTelefone.Text == "") { txtTelefone.Text = "Telefone"; txtTelefone.ForeColor = Color.Gray; }
            };

            // === ADICIONAR PEDIDO ===
            btnAdicionar.Click += (s, e) =>
            {
                PedidoDelivery p = new PedidoDelivery()
                {
                    Nome = txtNome.Text,
                    Endereco = txtEndereco.Text,
                    Telefone = txtTelefone.Text,
                    Status = "Em preparo"
                };

                Banco.pedidos.Add(p);
                Banco.SalvarPedidos();
                AtualizarTabela();

                txtNome.Text = "Nome do cliente"; txtNome.ForeColor = Color.Gray;
                txtEndereco.Text = "Endereço"; txtEndereco.ForeColor = Color.Gray;
                txtTelefone.Text = "Telefone"; txtTelefone.ForeColor = Color.Gray;
            };

            // === ADICIONAR CONTROLES AO FORM ===
            this.Controls.Add(txtNome);
            this.Controls.Add(txtEndereco);
            this.Controls.Add(txtTelefone);
            this.Controls.Add(btnAdicionar);
            this.Controls.Add(dgvPedidos);
        }

        void AtualizarTabela()
        {
            dgvPedidos.DataSource = null;
            dgvPedidos.DataSource = Banco.pedidos;

        }

    }






    public class FormCaixa : Form
        {
            ComboBox cmbProdutos = new ComboBox();
            TextBox txtQtd = new TextBox();
            Button btnAdicionar = new Button();
            Button btnFinalizar = new Button();

            DataGridView dgvCarrinho = new DataGridView();
            Label lblTotal = new Label();

        List<ItemVenda> carrinho = new List<ItemVenda>();

        public FormCaixa()
            {

                this.KeyPreview = true;

                this.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        FinalizarVenda(null, null);
                    }
                };


                btnFinalizar.BackColor = Color.Green;
                btnFinalizar.ForeColor = Color.White;
                btnFinalizar.FlatStyle = FlatStyle.Flat;



                //CAIXA PDV
                this.Text = "CAIXA PDV";
                this.WindowState = FormWindowState.Maximized;

                cmbProdutos.Left = 20;
                cmbProdutos.Top = 20;
                cmbProdutos.Width = 200;

                txtQtd.Left = 230;
                txtQtd.Top = 20;
                txtQtd.Width = 80;

                btnAdicionar.Text = "Adicionar";
                btnAdicionar.Left = 320;
                btnAdicionar.Top = 20;

                dgvCarrinho.Left = 20;
                dgvCarrinho.Top = 60;
                dgvCarrinho.Width = 600;
                dgvCarrinho.Height = 300;
                dgvCarrinho.AutoGenerateColumns = true;

                btnFinalizar.Text = "Finalizar Venda";
                btnFinalizar.Left = 20;
                btnFinalizar.Top = 380;
                btnFinalizar.Width = 200;
                btnFinalizar.Height = 50;

                lblTotal.Left = 250;
                lblTotal.Top = 390;
                lblTotal.Font = new Font("Arial", 16, FontStyle.Bold);

                foreach (var p in FormProdutos.lista)
                    cmbProdutos.Items.Add(p.Nome);

                btnAdicionar.Click += AdicionarCarrinho;
                btnFinalizar.Click += FinalizarVenda;

                this.Controls.Add(cmbProdutos);
                this.Controls.Add(txtQtd);
                this.Controls.Add(btnAdicionar);
                this.Controls.Add(dgvCarrinho);
                this.Controls.Add(btnFinalizar);
                this.Controls.Add(lblTotal);
                this.BackColor = Color.White;
                this.Font = new Font("Segoe UI", 10);

                AtualizarTotal();


            }


            void AdicionarCarrinho(object sender, EventArgs e)
            {
                if (cmbProdutos.SelectedIndex == -1) return;
                if (!int.TryParse(txtQtd.Text, out int qtd)) return;

                var produto = FormProdutos.lista
                    .Find(p => p.Nome == cmbProdutos.Text);

                if (produto.Estoque < qtd)
                {
                    MessageBox.Show("Sem estoque!");
                    return;
                }

            carrinho.Add(new ItemVenda
            {
                Produto = produto.Nome,
                Quantidade = qtd,
                Preco = produto.Preco
            });

            dgvCarrinho.DataSource = null;
                dgvCarrinho.DataSource = carrinho;

                AtualizarTotal();
            }

            void AtualizarTotal()
            {
            decimal total = carrinho.Sum(v => v.Subtotal);
            lblTotal.Text = "TOTAL: R$ " + total.ToString("0.00");
            }

            void FinalizarVenda(object sender, EventArgs e)
            {
                foreach (var item in carrinho)
                {
                    var produto = FormProdutos.lista
                        .Find(p => p.Nome == item.Produto);

                    if (produto.Estoque < item.Quantidade)
                    {
                        MessageBox.Show("Estoque insuficiente para " + produto.Nome);
                        return;
                    }

                    produto.Estoque -= item.Quantidade;

                Banco.vendas.Add(new Venda
                {
                    Produto = item.Produto,
                    Quantidade = item.Quantidade,
                    Total = item.Subtotal
                });

            }

                string recibo = "---- RECIBO ----\n";

                foreach (var item in carrinho)
                {
                    recibo += $"{item.Produto} x{item.Quantidade} - R$ {item.Subtotal}\n";
                }

                MessageBox.Show(recibo);

                Banco.SalvarProdutos();
                Banco.SalvarVendas();

                MessageBox.Show("Venda finalizada!");

                carrinho.Clear();
                dgvCarrinho.DataSource = null;

                AtualizarTotal();
            }


        public class ItemVenda
        {
            public string Produto { get; set; }
            public int Quantidade { get; set; }
            public decimal Preco { get; set; }
            public decimal Subtotal => Quantidade * Preco;
        }







        static class Program
            {
                [STAThread]
                static void Main()
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);

                    Banco.CarregarUsuarios();
                    Banco.CarregarProdutos();
                    Banco.CarregarVendas(); 
                    Banco.CarregarPedidos();
                    Banco.CarregarContas();
                    Banco.CarregarClientes();

                Application.Run(new FormLogin());

                }
            }
        }
}



