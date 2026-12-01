
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Stock_Flow
{
    public partial class Form1 : Form
    {
        TextBox txtNome = new();
        TextBox txtPreco = new();
        TextBox txtQtd = new();

        string conexao = "Server=localhost;Port=3306;Database=StockFlow;Uid=root;Pwd=;";

        ComboBox cmbCat = new()
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        DataGridView grid = new()
        {
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        int? idSel = null;

        public Form1()
        {
            Text = "Cadastro de Produtos";
            ClientSize = new Size(900, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 245, 250);
            Font = new Font("Segoe UI", 10);

            // CABEÇALHO
            Panel header = new Panel();
            header.SetBounds(0, 0, 900, 100);
            header.BackColor = Color.FromArgb(75, 35, 140);

            Label titulo = new Label();
            titulo.Text = "Cadastro de Produtos";
            titulo.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            titulo.ForeColor = Color.White;
            titulo.SetBounds(30, 15, 500, 40);

            Label subtitulo = new Label();
            subtitulo.Text = "Gerencie os produtos da sua loja";
            subtitulo.Font = new Font("Segoe UI", 11);
            subtitulo.ForeColor = Color.White;
            subtitulo.SetBounds(33, 58, 400, 25);

            header.Controls.Add(titulo);
            header.Controls.Add(subtitulo);
            Controls.Add(header);

            // CAMPOS
            Campo("Nome:", txtNome, 125);
            Campo("Preço:", txtPreco, 175);
            Campo("Quantidade:", txtQtd, 225);
            Campo("Categoria:", cmbCat, 275);

            // BOTÕES
            Botao("Salvar", 150, Color.FromArgb(100, 50, 190), Salvar);
            Botao("Excluir", 290, Color.FromArgb(210, 55, 65), Excluir);
            Botao("Limpar", 430, Color.FromArgb(90, 90, 110), Limpar);

            // TABELA
            grid.SetBounds(25, 390, 840, 260);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.LightGray;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 35;
            grid.RowHeadersVisible = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(75, 35, 140);

            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 205, 250);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 242, 250);

            grid.CellClick += Grid_CellClick;
            Controls.Add(grid);

            // CARREGAMENTO INICIAL
            CarregarCategorias();
            CarregarGrid();
        }

        // PERSONALIZAÇÃO DOS CAMPOS
        void Campo(string rotulo, Control c, int y)
        {
            Label label = new Label();
            label.Text = rotulo;
            label.Left = 25;
            label.Top = y + 5;
            label.Width = 120;
            label.ForeColor = Color.FromArgb(45, 40, 65);
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            c.SetBounds(150, y, 400, 32);
            c.Font = new Font("Segoe UI", 10);
            c.BackColor = Color.White;
            c.ForeColor = Color.FromArgb(40, 40, 50);

            if (c is TextBox txt)
                txt.BorderStyle = BorderStyle.FixedSingle;

            if (c is ComboBox cmb)
                cmb.FlatStyle = FlatStyle.Flat;

            Controls.Add(label);
            Controls.Add(c);
        }

        // PERSONALIZAÇÃO DOS BOTÕES
        void Botao(string texto, int x, Color cor, EventHandler acao)
        {
            Button b = new Button();
            b.Text = texto;
            b.SetBounds(x, 330, 120, 40);
            b.BackColor = cor;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Click += acao;
            Controls.Add(b);
        }

        // CARREGAR CATEGORIAS
        void CarregarCategorias()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();

                    string sql = "SELECT Id, Nome FROM Categorias ORDER BY Nome";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbCat.Items.Clear();

                        while (reader.Read())
                        {
                            cmbCat.Items.Add(new Categoria
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nome = reader["Nome"].ToString()
                            });
                        }
                    }
                }

                if (cmbCat.Items.Count > 0)
                    cmbCat.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message);
            }
        }

        // CARREGAR PRODUTOS NA TABELA
        void CarregarGrid()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();

                    string sql = @"
                        SELECT p.Id, p.Nome, p.Preco, p.Quantidade,
                               c.Nome AS Categoria
                        FROM Produtos p
                        INNER JOIN Categorias c ON p.IdCategoria = c.Id
                        ORDER BY p.Id DESC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(sql, conn))
                    {
                        System.Data.DataTable tabela =
                            new System.Data.DataTable();

                        adapter.Fill(tabela);
                        grid.DataSource = tabela;
                    }
                }

                if (grid.Columns.Contains("Id"))
                    grid.Columns["Id"].Visible = false;

                if (grid.Columns.Contains("Preco"))
                    grid.Columns["Preco"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos: " + ex.Message);
            }
        }

        // SALVAR OU ATUALIZAR PRODUTO
        void Salvar(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtPreco.Text) ||
                string.IsNullOrWhiteSpace(txtQtd.Text) ||
                cmbCat.SelectedItem == null)
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }

            string precoTexto = txtPreco.Text.Trim()
                .Replace("R$", "").Replace(" ", "");

            if (!decimal.TryParse(precoTexto,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.GetCultureInfo("pt-BR"),
                out decimal preco) || preco < 0)
            {
                MessageBox.Show("Digite um preço válido.");
                return;
            }

            if (!int.TryParse(txtQtd.Text, out int quantidade) ||
                quantidade < 0)
            {
                MessageBox.Show("Digite uma quantidade válida.");
                return;
            }

            Categoria categoria = (Categoria)cmbCat.SelectedItem;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();

                    string sql;

                    if (idSel == null)
                    {
                        sql = @"INSERT INTO Produtos
                            (Nome, Preco, Quantidade, IdCategoria)
                            VALUES (@nome, @preco, @qtd, @categoria)";
                    }
                    else
                    {
                        sql = @"UPDATE Produtos SET
                            Nome = @nome,
                            Preco = @preco,
                            Quantidade = @qtd,
                            IdCategoria = @categoria
                            WHERE Id = @id";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                        cmd.Parameters.AddWithValue("@preco", preco);
                        cmd.Parameters.AddWithValue("@qtd", quantidade);
                        cmd.Parameters.AddWithValue("@categoria", categoria.Id);

                        if (idSel != null)
                            cmd.Parameters.AddWithValue("@id", idSel.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(idSel == null
                    ? "Produto cadastrado com sucesso!"
                    : "Produto atualizado com sucesso!");

                Limpar(null, EventArgs.Empty);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar produto: " + ex.Message);
            }
        }

        // EXCLUIR PRODUTO
        void Excluir(object sender, EventArgs e)
        {
            if (idSel == null)
            {
                MessageBox.Show("Selecione um produto na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este produto?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();

                    string sql = "DELETE FROM Produtos WHERE Id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idSel.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Produto excluído com sucesso!");

                Limpar(null, EventArgs.Empty);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir produto: " + ex.Message);
            }
        }

        // LIMPAR CAMPOS
        void Limpar(object sender, EventArgs e)
        {
            txtNome.Clear();
            txtPreco.Clear();
            txtQtd.Clear();

            if (cmbCat.Items.Count > 0)
                cmbCat.SelectedIndex = 0;

            idSel = null;
            grid.ClearSelection();
        }

        // SELECIONAR PRODUTO NA TABELA
        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow linha = grid.Rows[e.RowIndex];

            idSel = Convert.ToInt32(linha.Cells["Id"].Value);
            txtNome.Text = linha.Cells["Nome"].Value.ToString();
            txtPreco.Text = Convert.ToDecimal(linha.Cells["Preco"].Value)
                .ToString("N2",
                System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));

            txtQtd.Text = linha.Cells["Quantidade"].Value.ToString();

            string nomeCategoria = linha.Cells["Categoria"].Value.ToString();

            for (int i = 0; i < cmbCat.Items.Count; i++)
            {
                Categoria categoria = (Categoria)cmbCat.Items[i];

                if (categoria.Nome == nomeCategoria)
                {
                    cmbCat.SelectedIndex = i;
                    break;
                }
            }
        }

        // CLASSE PARA REPRESENTAR CATEGORIAS
        class Categoria
        {
            public int Id { get; set; }
            public string Nome { get; set; }

            public override string ToString()
            {
                return Nome;
            }
        }
    }
}
