using Npgsql;

namespace GeradorDeAmbiente.Repository
{
    public class ClienteRepository
    {
        private readonly string _connectionString;

        public ClienteRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool ClienteExiste(string nome)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            string sql = @"SELECT ""Id""
                           FROM public.""Clientes""
                           WHERE ""Nome"" = @nome";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("nome", nome);

            var result = cmd.ExecuteScalar();

            return result != null;
        }

        public Guid CriarCliente(string nome)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            string insertCliente = @"
        INSERT INTO public.""Clientes""
        (""Id"", ""Nome"", ""Descricao"", ""Status"", ""CreatedDate"", ""IdBase"")
        VALUES
        (gen_random_uuid(), @nome, 'Cliente Principal', '1', NOW(), gen_random_uuid())
        RETURNING ""Id"";";

            using var cmd = new NpgsqlCommand(insertCliente, conn);
            cmd.Parameters.AddWithValue("nome", nome);

            var result = cmd.ExecuteScalar();

            if (result is Guid id)
                return id;

            throw new Exception("Erro ao criar cliente: Id não retornado.");
        }

    }
}
