using Npgsql;
using System.Data;
using GeradorDeAmbiente.Configuration;
using GeradorDeAmbiente.Repository;



namespace GeradorDeAmbiente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            string cliente = txtCliente.Text.Trim();
            string posto = txtPosto.Text.Trim();

            
            string finalidadeRG = txtFinalidadeRG.Text.Trim();
            string finalidadeCPF = txtFinalidadeCPF.Text.Trim();
            string finalidadeSOAP = txtFinalidadeSOAP.Text.Trim();

            if (string.IsNullOrWhiteSpace(cliente) ||
                string.IsNullOrWhiteSpace(posto) ||
                string.IsNullOrWhiteSpace(finalidadeRG) ||
                string.IsNullOrWhiteSpace(finalidadeCPF) ||
                string.IsNullOrWhiteSpace(finalidadeSOAP))
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }

            if (cliente.Equals(posto, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Cliente e posto não podem ter o mesmo nome.");
                return;
            }

            try
            {
                
                string? ambienteSelecionado = cmbAmbiente.SelectedItem?.ToString();


                if (string.IsNullOrWhiteSpace(ambienteSelecionado))
                {
                    MessageBox.Show("Selecione um ambiente.");
                    return;
                }

                string connectionString = DatabaseConfig.GetConnection(ambienteSelecionado);

                // ===== Cliente =====
                var clienteRepo = new ClienteRepository(connectionString);

                if (clienteRepo.ClienteExiste(cliente))
                {
                    MessageBox.Show("Já existe um cliente com esse nome.");
                    return;
                }

                Guid clienteId = clienteRepo.CriarCliente(cliente);

                // ===== Posto =====
                var postoRepo = new PostoRepository(connectionString);

                Guid postoColetaId = postoRepo.CriarPosto(clienteId, posto);

                // ===== Finalidades (RG + CNH) mesmo posto =====
                var finalidadeRepo = new FinalidadeRepository(connectionString);
                finalidadeRepo.CriarFinalidadesRgCnhESoap(postoColetaId,finalidadeRG,finalidadeCPF, finalidadeSOAP);


                MessageBox.Show("Cliente, Posto e Finalidades (RG + CNH) criados com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro:\n" + ex.Message);
            }



        }

        private void txtCliente_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFluxo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            cmbAmbiente.DataSource = DatabaseConfig.GetEnvironments();

        }

        private void cmbAmbiente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
