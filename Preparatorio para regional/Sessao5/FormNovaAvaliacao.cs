using Microsoft.Data.SqlClient;
using Sessao5.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sessao5
{
    public partial class FormNovaAvaliacao : Form
    {
        public FormNovaAvaliacao()
        {
            InitializeComponent();
            CarregarAvaliacoes();
        }

        

        private void CarregarAvaliacoes()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    string sql = @"
                        SELECT
                            ar.Id,
                            ar.DataAvaliacao,
                            COALESCE(pc.Nome, 'Não informado') AS Paciente,
                            COALESCE(pp.Nome, 'Não informado') AS Profissional,
                            ar.NotaFinalPonderada,
                            ar.NivelRisco,
                            ar.ClienteId
                        FROM AvaliacaoRisco ar

                        LEFT JOIN Cliente c
                            ON c.Id = ar.ClienteId

                        LEFT JOIN Pessoa pc
                            ON pc.Id = c.Id

                        LEFT JOIN Profissional pr
                            ON pr.Id = ar.ProfissionalId

                        LEFT JOIN Pessoa pp
                            ON pp.Id = pr.Id

                        ORDER BY ar.DataAvaliacao DESC;
                    ";

                    using SqlDataAdapter adapter =
                        new SqlDataAdapter(sql, connection);

                    DataTable tabela = new DataTable();

                    adapter.Fill(tabela);

                    dgvAvaliacoes.DataSource = tabela;

                    ConfigurarColunas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar avaliações: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ConfigurarColunas()
        {
            dgvAvaliacoes.Columns["Id"].HeaderText =
                "ID da Avaliação";

            dgvAvaliacoes.Columns["DataAvaliacao"].HeaderText =
                "Data";

            dgvAvaliacoes.Columns["DataAvaliacao"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvAvaliacoes.Columns["Paciente"].HeaderText =
                "Paciente";

            dgvAvaliacoes.Columns["Profissional"].HeaderText =
                "Profissional";

            dgvAvaliacoes.Columns["NotaFinalPonderada"].HeaderText =
                "Nota Final";

            dgvAvaliacoes.Columns["NotaFinalPonderada"]
                .DefaultCellStyle.Format = "N2";

            dgvAvaliacoes.Columns["NivelRisco"].HeaderText =
                "Nível de Risco";

            // Ocultar o ID utilizado internamente
            dgvAvaliacoes.Columns["ClienteId"].Visible = false;

            if (!dgvAvaliacoes.Columns.Contains("btnRelatorio"))
            {
                DataGridViewButtonColumn btnRelatorio =
                    new DataGridViewButtonColumn();

                btnRelatorio.Name = "btnRelatorio";
                btnRelatorio.HeaderText = "Ações";
                btnRelatorio.Text = "Ver Relatório";
                btnRelatorio.UseColumnTextForButtonValue = true;

                dgvAvaliacoes.Columns.Add(btnRelatorio);
            }

            if (!dgvAvaliacoes.Columns.Contains("btnExcluir"))
            {
                DataGridViewButtonColumn btnExcluir =
                    new DataGridViewButtonColumn();

                btnExcluir.Name = "btnExcluir";
                btnExcluir.HeaderText = "";
                btnExcluir.Text = "Excluir";
                btnExcluir.UseColumnTextForButtonValue = true;

                dgvAvaliacoes.Columns.Add(btnExcluir);
            }

            dgvAvaliacoes.CellContentClick += dgvAvaliacoes_CellContentClick;
        }

        private void dgvAvaliacoes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string coluna =
                dgvAvaliacoes.Columns[e.ColumnIndex].Name;

            DataGridViewRow linha =
                dgvAvaliacoes.Rows[e.RowIndex];

            int avaliacaoId =
                Convert.ToInt32(linha.Cells["Id"].Value);

            if (coluna == "btnRelatorio")
            {
                object valorCliente =
                    linha.Cells["ClienteId"].Value;

                if (valorCliente == DBNull.Value)
                {
                    MessageBox.Show("Paciente não informado.");
                    return;
                }

                int clienteId = Convert.ToInt32(valorCliente);

                // Abrir o formulário de histórico usando clienteId.
            }

            if (coluna == "btnExcluir")
            {
                // Excluir a avaliação usando avaliacaoId.
            }
        }
    }
}
