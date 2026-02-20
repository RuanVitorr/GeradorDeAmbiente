using Npgsql;

namespace GeradorDeAmbiente.Repository
{
    public class PostoRepository
    {
        private readonly string _connectionString;

        public PostoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Guid CriarPosto(Guid clienteId, string nomePosto)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                Guid localizacaoId = Guid.NewGuid();
                Guid idBaseLocalizacao = Guid.NewGuid();
                Guid postoColetaId = Guid.NewGuid();

                //  cria Localização
                string insertLocalizacao = @"
                    INSERT INTO public.""LocalizacoesFisicas""
                    (""Id"", ""Logradouro"", ""Numero"", ""Bairro"", ""Cidade"", ""UF"", ""CreatedDate"", ""IdBase"")
                    VALUES
                    (@id, 'Rua sete de setembro', '100', 'Centro', 'João Pessoa', 'PB', NOW(), @idBase);";

                using var cmdLocalizacao = new NpgsqlCommand(insertLocalizacao, conn, transaction);
                cmdLocalizacao.Parameters.AddWithValue("id", localizacaoId);
                cmdLocalizacao.Parameters.AddWithValue("idBase", idBaseLocalizacao);
                cmdLocalizacao.ExecuteNonQuery();

                // cria Posto
                string insertPosto = @"
                    INSERT INTO public.""PostosColeta""
                    (""Id"", ""ClienteId"", ""LocalizacaoFisicaId"", ""Nome"", ""Status"", ""CreatedDate"", ""IdBase"")
                    VALUES
                    (@postoId, @clienteId, @localizacaoId, @nome, '1', NOW(), gen_random_uuid());";

                using var cmdPosto = new NpgsqlCommand(insertPosto, conn, transaction);
                cmdPosto.Parameters.AddWithValue("postoId", postoColetaId);
                cmdPosto.Parameters.AddWithValue("clienteId", clienteId);
                cmdPosto.Parameters.AddWithValue("localizacaoId", localizacaoId);
                cmdPosto.Parameters.AddWithValue("nome", nomePosto);
                cmdPosto.ExecuteNonQuery();

                transaction.Commit();
                return postoColetaId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
