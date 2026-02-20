using Npgsql;

namespace GeradorDeAmbiente.Repository
{
    public class FinalidadeRepository
    {
        private readonly string _connectionString;

        public FinalidadeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Cria finalidades de RG e CNH vinculadas no MESMO PostoColetaId.
        /// </summary>
        public void CriarFinalidadesRgCnhESoap(Guid postoColetaId, string nomeFinalidadeRG, string nomeFinalidadeCNH, string nomeFinalidadeSoap)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                CriarFinalidadeRG(conn, tx, postoColetaId, nomeFinalidadeRG);
                CriarFinalidadeCNH(conn, tx, postoColetaId, nomeFinalidadeCNH);
                CriarFinalidadeSoapCpf(conn, tx, postoColetaId, nomeFinalidadeSoap);

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Cria apenas a finalidade RG , .
        /// </summary>
        public void CriarFinalidadeRG(Guid postoColetaId, string nomeFinalidadeRG)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                CriarFinalidadeRG(conn, tx, postoColetaId, nomeFinalidadeRG);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Cria apenas a finalidade CNH .
        /// </summary>
        public void CriarFinalidadeCNH(Guid postoColetaId, string nomeFinalidadeCNH)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                CriarFinalidadeCNH(conn, tx, postoColetaId, nomeFinalidadeCNH);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Cria apenas a finalidade SOAP (Pesquisa CPF via SOAP) .
        /// </summary>
        public void CriarFinalidadeSoapCpf(Guid postoColetaId, string nomeFinalidadeSoap)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                CriarFinalidadeSoapCpf(conn, tx, postoColetaId, nomeFinalidadeSoap);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // -------------------------
        // RG 
        // -------------------------
        private static void CriarFinalidadeRG(NpgsqlConnection conn,NpgsqlTransaction tx,Guid postoColetaId,string nomeFinalidadeRG)
        {
            // IDs de Controle e Vinculação (UUIDs)
            Guid v_id_base = Guid.NewGuid();
            Guid v_finalidade_id = Guid.NewGuid();

            // IDs de Configuração
            Guid v_conf_biografico_id = Guid.NewGuid();
            Guid v_conf_conexao_id = Guid.NewGuid();

            // IDs de Grupos
            Guid v_grupo_docs_id = Guid.NewGuid();
            Guid v_grupo_pessoal_id = Guid.NewGuid();
            Guid v_grupo_filiacao_id = Guid.NewGuid();

            // IDs de WebServices e Autenticação
            Guid v_ws_bio_id = Guid.NewGuid();
            Guid v_ws_status_id = Guid.NewGuid();
            Guid v_auth_ws_bio_id = Guid.NewGuid();
            Guid v_auth_ws_status_id = Guid.NewGuid();

            // --------------------------------------------------------------------------------------------
            // FINALIDADE E CONFIGURAÇÕES
            // --------------------------------------------------------------------------------------------
            Exec(conn, tx, @"
        INSERT INTO public.""Finalidades""
        (""Id"", ""FluxoPadraoId"", ""PostoColetaId"", ""CriterioDecisaoFluxo"", ""Nome"", ""Descricao"", ""Ativo"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, NULL, @PostoColetaId, 0, @Nome, 'para Identidade', true, @IdBase, NOW(), NOW());
    ",
            ("Id", v_finalidade_id),
            ("PostoColetaId", postoColetaId),
            ("Nome", nomeFinalidadeRG),
            ("IdBase", v_id_base));

            Exec(conn, tx, @"
        INSERT INTO public.""ConfiguracoesDadosBiograficos""
        (""Id"", ""FinalidadeId"", ""Nome"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, @FinalidadeId, 'configuracaoDadosBiograficos para RG', @IdBase, NOW(), NOW());
    ",
            ("Id", v_conf_biografico_id),
            ("FinalidadeId", v_finalidade_id),
            ("IdBase", v_id_base));

            Exec(conn, tx, @"
        INSERT INTO public.""ConfiguracoesConexao""
        (""Id"", ""FinalidadeId"", ""Nome"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, @FinalidadeId, 'configuracaoConexao - RG ', @IdBase, NOW(), NOW());
    ",
            ("Id", v_conf_conexao_id),
            ("FinalidadeId", v_finalidade_id),
            ("IdBase", v_id_base));

            // --------------------------------------------------------------------------------------------
            // GRUPOS E CAMPOS BIOGRÁFICOS
            // --------------------------------------------------------------------------------------------
            // GRUPO: Documentos
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Documentos');
    ",
            ("Id", v_grupo_docs_id),
            ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 6, 'rg', 'RG da pessoa teste', 'RG da pessoa teste', '', '', true, false, true, 2, 100, @IdBase, NOW(), 'Chaveamento_rgSp', @GrupoId),
        (gen_random_uuid(), 4, 'cpf', 'CPF teste ', 'CPF teste ', '', '###.###.###-##', true, false, true, 3, 100, @IdBase, NOW(), 'Chaveamento_cpf', @GrupoId);
    ",
            ("IdBase", v_id_base),
            ("GrupoId", v_grupo_docs_id));

            // GRUPO: Informações Pessoais
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Informações Pessoais');
    ",
            ("Id", v_grupo_pessoal_id),
            ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 0, 'nomeCompleto', 'Nome Completo teste', 'Nome Completo teste', '', '', true, true, true, 0, 250, @IdBase, NOW(), 'nome_legitimado', @GrupoId),
        (gen_random_uuid(), 1, 'dataNascimento', 'Data que nasceu teste', 'Data que nasceu teste', '', '##/##/####', true, true, true, 1, 100, @IdBase, NOW(), 'Chaveamento_nascimento', @GrupoId);
    ",
            ("IdBase", v_id_base),
            ("GrupoId", v_grupo_pessoal_id));

            // GRUPO: Filiação
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Filiação');
    ",
            ("Id", v_grupo_filiacao_id),
            ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 0, 'nomeMae', 'nome da mae', 'nome da mae', '', '', true, true, false, 4, 100, @IdBase, NOW(), '', @GrupoId),
        (gen_random_uuid(), 0, 'nomePai', 'nome do pai', 'nome do pai', '', '', true, true, false, 5, 100, @IdBase, NOW(), '', @GrupoId);
    ",
            ("IdBase", v_id_base),
            ("GrupoId", v_grupo_filiacao_id));

            // --------------------------------------------------------------------------------------------
            //  WEB SERVICES E PARÂMETROS
            // --------------------------------------------------------------------------------------------

            // WS 1: Dados Biográficos
            Exec(conn, tx, @"
        INSERT INTO public.""WebServices""
        (""Id"", ""ConfiguracaoConexaoId"", ""TipoWebService"", ""EstiloWebService"", ""Nome"", ""Metodo"", ""UrlBase"", ""Endpoint"", ""Headers"")
        VALUES
        (@Id, @ConfiguracaoConexaoId, 1, 0, 'Dados Biográficos - de RG', 'GET', 'https://mock.certfy.tech/', 'prodesp/registros/{rg}', '{}');
    ",
            ("Id", v_ws_bio_id),
            ("ConfiguracaoConexaoId", v_conf_conexao_id));

            Exec(conn, tx, @"
        INSERT INTO public.""AutenticacaoRequisicoes""
        (""Id"", ""WebServiceId"", ""Ativa"", ""Tipo"", ""Endpoint"", ""MetodoToken"", ""HeaderDestino"", ""PrefixoHeader"")
        VALUES
        (@Id, @WebServiceId, false, 'OAuth2', 'v1/auth', 'GET', 'Authorization', 'Bearer');
    ",
            ("Id", v_auth_ws_bio_id),
            ("WebServiceId", v_ws_bio_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRespostaRequisicaoAutenticacao""
        (""AutenticacaoRequisicaoDBId"", ""Nome"", ""Placeholder"")
        VALUES
        (@AuthId, 'AccessToken', 'access_token'),
        (@AuthId, 'ExpiresIn', 'expries_in');
    ",
            ("AuthId", v_auth_ws_bio_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Label"", ""TipoCampo"", ""Posicao"", ""OrigemAutomatica"", ""Placeholder"",
         ""OrdemUrl"", ""Obrigatorio"", ""InputUsuario"", ""Sensivel"", ""Valor"", ""KeyMapper"")
        VALUES
        (@WsId, 'rg', 'RG', 6, 'path', 'path', 'rg', 0, true, true, false, '', '');
    ",
            ("WsId", v_ws_bio_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRespostaRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Placeholder"")
        VALUES
        (@WsId, 'cpf', 'cpf'),
        (@WsId, 'rg', 'rg'),
        (@WsId, 'nomeCompleto', 'nome'),
        (@WsId, 'dataNascimento', 'nascimentoData'),
        (@WsId, 'nomeMae', 'mae'),
        (@WsId, 'nomePai', 'pai');
    ",
            ("WsId", v_ws_bio_id));

            // WS 2: CONSULTA_STATUS_COLETA
            Exec(conn, tx, @"
        INSERT INTO public.""WebServices""
        (""Id"", ""ConfiguracaoConexaoId"", ""TipoWebService"", ""EstiloWebService"", ""Nome"", ""Metodo"", ""UrlBase"", ""Endpoint"", ""Headers"")
        VALUES
        (@Id, @ConfiguracaoConexaoId, 0, 0, 'CONSULTA_STATUS_COLETA', 'POST', 'https://homolog.biometria.sp.gov.br/api/biometria/coletas', '', '{}');
    ",
            ("Id", v_ws_status_id),
            ("ConfiguracaoConexaoId", v_conf_conexao_id));

            Exec(conn, tx, @"
        INSERT INTO public.""AutenticacaoRequisicoes""
        (""Id"", ""WebServiceId"", ""Ativa"", ""Tipo"", ""Endpoint"", ""MetodoToken"", ""HeaderDestino"", ""PrefixoHeader"")
        VALUES
        (@Id, @WebServiceId, true, 'OAuth2',
         'https://homolog.biometria.sp.gov.br/auth/realms/biometria/protocol/openid-connect/token',
         'POST', 'Authorization', 'Bearer');
    ",
            ("Id", v_auth_ws_status_id),
            ("WebServiceId", v_ws_status_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosAutenticacao""
        (""AutenticacaoRequisicaoDBId"", ""Nome"", ""Posicao"", ""Placeholder"", ""OrdemUrl"", ""Valor"")
        VALUES
        (@AuthId, 'client_id', 'body', 'client_id', NULL, 'sicapi.vsoft.2'),
        (@AuthId, 'client_secret', 'body', 'client_secret', NULL, 'ccd663aa-2ee5-4a67-8fc1-8f08bd08b649'),
        (@AuthId, 'grant_type', 'body', 'grant_type', NULL, 'client_credentials'),
        (@AuthId, 'scope', 'body', 'scope', NULL, 'validador_consulta_status_validacao imagem_situacao_digitais match_confronto biometria_cadastrar');
    ",
            ("AuthId", v_auth_ws_status_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Label"", ""TipoCampo"", ""Posicao"", ""OrigemAutomatica"", ""Placeholder"",
         ""OrdemUrl"", ""Obrigatorio"", ""InputUsuario"", ""Sensivel"", ""Valor"", ""KeyMapper"")
        VALUES
        (@WsId, 'idAtendimento', 'ID Atendimento', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, ''),
        (@WsId, 'nomeLegitimado', 'Nome Legitimado', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, 'nome_legitimado'),
        (@WsId, 'rgSpLegitimado', 'RG SP Legitimado', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, 'Chaveamento_rgSp'),
        (@WsId, 'dadosColeta.data', 'Data Coleta', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '2025-06-17T10:12:39', ''),
        (@WsId, 'dadosColeta.ipEstacao', 'IP Estacao', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '192.168.1.7', ''),
        (@WsId, 'dadosBiometricos', 'imagem', NULL, 'body', NULL, 'BIOMETRICO.FACE', NULL, false, false, false, NULL, ''),
        (@WsId, 'rgSp', 'RG SP', NULL, 'body', 'contextoLocal', 'data_nascimento', NULL, false, false, false, NULL, 'Chaveamento_rgSp'),
        (@WsId, 'cpf', 'CPF', NULL, 'body', 'contextoLocal', 'cpf_mapper', NULL, false, false, false, NULL, 'Chaveamento_cpf'),
        (@WsId, 'finalidade', 'finalidade', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'RG', '');
    ",
            ("WsId", v_ws_status_id));
        }

        // -------------------------
        // CNH 
        // -------------------------
        private static void CriarFinalidadeCNH(NpgsqlConnection conn,NpgsqlTransaction tx,Guid postoColetaId,string nomeFinalidadeCNH)
        {
            // IDs de Controle (UUIDs)
            Guid v_id_base = Guid.NewGuid();
            Guid v_finalidade_id = Guid.NewGuid();

            // IDs de Configuração
            Guid v_conf_biografico_id = Guid.NewGuid();
            Guid v_conf_conexao_id = Guid.NewGuid();

            // IDs de Grupos (Conforme o JSON de CNH)
            Guid v_grupo_pessoal_id = Guid.NewGuid();
            Guid v_grupo_filiacao_id = Guid.NewGuid();

            // IDs de WebServices e Autenticação
            Guid v_ws_cnh_id = Guid.NewGuid();
            Guid v_ws_status_id = Guid.NewGuid();
            Guid v_auth_ws_cnh_id = Guid.NewGuid();
            Guid v_auth_ws_status_id = Guid.NewGuid();

            // --------------------------------------------------------------------------------------------
            // 1. FINALIDADE CNH E CONFIGURAÇÕES
            // --------------------------------------------------------------------------------------------
            Exec(conn, tx, @"
        INSERT INTO public.""Finalidades""
        (""Id"", ""FluxoPadraoId"", ""PostoColetaId"", ""CriterioDecisaoFluxo"", ""Nome"", ""Descricao"", ""Ativo"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, NULL, @PostoColetaId, 0, @Nome, 'para Detran', true, @IdBase, NOW(), NOW());
    ",
            ("Id", v_finalidade_id),
            ("PostoColetaId", postoColetaId),
            ("Nome", nomeFinalidadeCNH),
            ("IdBase", v_id_base));

            Exec(conn, tx, @"
        INSERT INTO public.""ConfiguracoesDadosBiograficos""
        (""Id"", ""FinalidadeId"", ""Nome"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, @FinalidadeId, 'configuracaoDadosBiograficos para CNH', @IdBase, NOW(), NOW());
    ",
            ("Id", v_conf_biografico_id),
            ("FinalidadeId", v_finalidade_id),
            ("IdBase", v_id_base));

            Exec(conn, tx, @"
        INSERT INTO public.""ConfiguracoesConexao""
        (""Id"", ""FinalidadeId"", ""Nome"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, @FinalidadeId, 'configuracaoConexao para CNH', @IdBase, NOW(), NOW());
    ",
            ("Id", v_conf_conexao_id),
            ("FinalidadeId", v_finalidade_id),
            ("IdBase", v_id_base));

            // --------------------------------------------------------------------------------------------
            // 2. GRUPOS E CAMPOS (CNH - CPF)
            // --------------------------------------------------------------------------------------------
            // Grupo: Informações Pessoais
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Informações Pessoais');
    ",
            ("Id", v_grupo_pessoal_id),
            ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 0, 'nomeCompleto', 'Nome Completo', 'Nome Completo do requerente', '', '', true, true, true, 0, 250, @IdBase, NOW(), 'nome_legitimado', @GrupoId),
        (gen_random_uuid(), 1, 'dataNascimento', 'Data que nasceu', 'Data de nascimento do requerente', '', '', true, true, true, 1, 100, @IdBase, NOW(), '', @GrupoId),
        (gen_random_uuid(), 0, 'rg', 'RG da pessoa', 'RG do requerente', '', '', true, false, true, 2, 100, @IdBase, NOW(), 'Chaveamento_rgSp', @GrupoId),
        (gen_random_uuid(), 4, 'cpf', 'CPF', 'CPF', '', '###.###.###-##', true, false, true, 3, 100, @IdBase, NOW(), 'Chaveamento_cpf', @GrupoId);
    ",
            ("IdBase", v_id_base),
            ("GrupoId", v_grupo_pessoal_id));

            // Grupo: Filiação
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Filiação');
    ",
            ("Id", v_grupo_filiacao_id),
            ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 0, 'nomeMae', 'nome da mae', 'nome da mae', '', '', true, true, false, 4, 100, @IdBase, NOW(), '', @GrupoId),
        (gen_random_uuid(), 0, 'nomePai', 'nome do pai', 'nome do pai', '', '', true, true, false, 5, 100, @IdBase, NOW(), '', @GrupoId);
    ",
            ("IdBase", v_id_base),
            ("GrupoId", v_grupo_filiacao_id));

            // --------------------------------------------------------------------------------------------
            // 3. WEB SERVICES CNH (PESQUISA POR CPF)
            // --------------------------------------------------------------------------------------------

            // WS 1: Consulta Detran por CPF
            Exec(conn, tx, @"
        INSERT INTO public.""WebServices""
        (""Id"", ""ConfiguracaoConexaoId"", ""TipoWebService"", ""EstiloWebService"", ""Nome"", ""Metodo"", ""UrlBase"", ""Endpoint"", ""Headers"")
        VALUES
        (@Id, @ConfiguracaoConexaoId, 1, 0, 'Dados Biográficos - Detran - CPF', 'GET', 'https://mock.certfy.tech/', 'detran/rest/biometria/consulta/renach/cpf/{cpf}', '{}');
    ",
            ("Id", v_ws_cnh_id),
            ("ConfiguracaoConexaoId", v_conf_conexao_id));

            Exec(conn, tx, @"
        INSERT INTO public.""AutenticacaoRequisicoes""
        (""Id"", ""WebServiceId"", ""Ativa"", ""Tipo"", ""Endpoint"", ""MetodoToken"", ""HeaderDestino"", ""PrefixoHeader"")
        VALUES
        (@Id, @WebServiceId, false, 'OAuth2', 'v1/auth', 'GET', 'Authorization', 'Bearer');
    ",
            ("Id", v_auth_ws_cnh_id),
            ("WebServiceId", v_ws_cnh_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Label"", ""TipoCampo"", ""Posicao"", ""OrigemAutomatica"", ""Placeholder"",
         ""OrdemUrl"", ""Obrigatorio"", ""InputUsuario"", ""Sensivel"", ""Valor"", ""KeyMapper"")
        VALUES
        (@WsId, 'cpf', 'CPF', 4, 'path', 'path', 'cpf', 0, true, true, false, '', '');
    ",
            ("WsId", v_ws_cnh_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRespostaRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Placeholder"")
        VALUES
        (@WsId, 'cpf', 'cpf'),
        (@WsId, 'rg', 'rg.numero'),
        (@WsId, 'nomeCompleto', 'nome'),
        (@WsId, 'dataNascimento', 'dataNascimento'),
        (@WsId, 'nomeMae', 'nomeMae'),
        (@WsId, 'nomePai', 'nomePai');
    ",
            ("WsId", v_ws_cnh_id));

            // WS 2: CONSULTA_STATUS_COLETA (Envio da Coleta CNH)
            Exec(conn, tx, @"
        INSERT INTO public.""WebServices""
        (""Id"", ""ConfiguracaoConexaoId"", ""TipoWebService"", ""EstiloWebService"", ""Nome"", ""Metodo"", ""UrlBase"", ""Endpoint"", ""Headers"")
        VALUES
        (@Id, @ConfiguracaoConexaoId, 0, 0, 'CONSULTA_STATUS_COLETA', 'POST', 'https://homolog.biometria.sp.gov.br/api/biometria/coletas', '', '{}');
    ",
            ("Id", v_ws_status_id),
            ("ConfiguracaoConexaoId", v_conf_conexao_id));

            Exec(conn, tx, @"
        INSERT INTO public.""AutenticacaoRequisicoes""
        (""Id"", ""WebServiceId"", ""Ativa"", ""Tipo"", ""Endpoint"", ""MetodoToken"", ""HeaderDestino"", ""PrefixoHeader"")
        VALUES
        (@Id, @WebServiceId, true, 'OAuth2',
         'https://homolog.biometria.sp.gov.br/auth/realms/biometria/protocol/openid-connect/token',
         'POST', 'Authorization', 'Bearer');
    ",
            ("Id", v_auth_ws_status_id),
            ("WebServiceId", v_ws_status_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosAutenticacao""
        (""AutenticacaoRequisicaoDBId"", ""Nome"", ""Posicao"", ""Placeholder"", ""OrdemUrl"", ""Valor"")
        VALUES
        (@AuthId, 'client_id', 'body', 'client_id', NULL, 'sicapi.vsoft.2'),
        (@AuthId, 'client_secret', 'body', 'client_secret', NULL, 'ccd663aa-2ee5-4a67-8fc1-8f08bd08b649'),
        (@AuthId, 'grant_type', 'body', 'grant_type', NULL, 'client_credentials'),
        (@AuthId, 'scope', 'body', 'scope', NULL, 'validador_consulta_status_validacao imagem_situacao_digitais match_confronto biometria_cadastrar'),
        (@AuthId, 'Content-Type', 'header', 'Content-Type', NULL, 'application/x-www-form-urlencoded');
    ",
            ("AuthId", v_auth_ws_status_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Label"", ""TipoCampo"", ""Posicao"", ""OrigemAutomatica"", ""Placeholder"",
         ""OrdemUrl"", ""Obrigatorio"", ""InputUsuario"", ""Sensivel"", ""Valor"", ""KeyMapper"")
        VALUES
        (@WsId, 'nomeLegitimado', 'Nome Legitimado', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, 'nome_legitimado'),
        (@WsId, 'rgSpLegitimado', 'RG SP Legitimado', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, ''),
        (@WsId, 'dadosColeta.data', 'Data Coleta', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '2025-06-17T10:12:39', ''),
        (@WsId, 'rgSp', 'RG SP', NULL, 'body', 'contextoLocal', 'data_nascimento', NULL, false, false, false, NULL, 'Chaveamento_rgSp'),
        (@WsId, 'cpf', 'CPF', NULL, 'body', 'contextoLocal', 'cpf_mapper', NULL, false, false, false, NULL, 'Chaveamento_cpf'),
        (@WsId, 'finalidade', 'finalidade', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'CNH', '');
    ",
            ("WsId", v_ws_status_id));
        }

        // -------------------------
        // SOAP - Pesquisa CPF (Detran/Prodesp) + Envio Coleta 
        // -------------------------
        
        private static void CriarFinalidadeSoapCpf(NpgsqlConnection conn,NpgsqlTransaction tx,Guid postoColetaId,string nomeFinalidadeSoap)
        {
            // IDs de Controle
            Guid v_id_base = Guid.NewGuid();
            Guid v_finalidade_id = Guid.NewGuid();

            // Config
            Guid v_conf_biografico_id = Guid.NewGuid();
            Guid v_conf_conexao_id = Guid.NewGuid();

            // Grupos (como no JSON)
            Guid v_grupo_pessoal_id = Guid.NewGuid();
            Guid v_grupo_docs_id = Guid.NewGuid();
            Guid v_grupo_filiacao_id = Guid.NewGuid();

            // WebServices + Auth
            Guid v_ws_soap_id = Guid.NewGuid();
            Guid v_ws_status_id = Guid.NewGuid();

            Guid v_auth_ws_soap_id = Guid.NewGuid();
            Guid v_auth_ws_status_id = Guid.NewGuid();

            // --------------------------------------------------------------------------------------------
            // 1) FINALIDADE E CONFIGURAÇÕES
            // --------------------------------------------------------------------------------------------
            Exec(conn, tx, @"
        INSERT INTO public.""Finalidades""
        (""Id"", ""FluxoPadraoId"", ""PostoColetaId"", ""CriterioDecisaoFluxo"", ""Nome"", ""Descricao"", ""Ativo"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, NULL, @PostoColetaId, 0, @Nome, 'Consulta de dados biográficos na Prodesp/Detran via SOAP e envio de coleta', true, @IdBase, NOW(), NOW());
    ",
                ("Id", v_finalidade_id),
                ("PostoColetaId", postoColetaId),
                ("Nome", nomeFinalidadeSoap),
                ("IdBase", v_id_base));

            Exec(conn, tx, @"
        INSERT INTO public.""ConfiguracoesDadosBiograficos""
        (""Id"", ""FinalidadeId"", ""Nome"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, @FinalidadeId, 'Dados Biográficos Detran', @IdBase, NOW(), NOW());
    ",
                ("Id", v_conf_biografico_id),
                ("FinalidadeId", v_finalidade_id),
                ("IdBase", v_id_base));

            Exec(conn, tx, @"
        INSERT INTO public.""ConfiguracoesConexao""
        (""Id"", ""FinalidadeId"", ""Nome"", ""IdBase"", ""CreatedDate"", ""ModifiedDate"")
        VALUES
        (@Id, @FinalidadeId, 'Conexão Detran SP - CPF e Envio', @IdBase, NOW(), NOW());
    ",
                ("Id", v_conf_conexao_id),
                ("FinalidadeId", v_finalidade_id),
                ("IdBase", v_id_base));

            // --------------------------------------------------------------------------------------------
            // 2) GRUPOS E CAMPOS (iguais ao JSON)
            // --------------------------------------------------------------------------------------------

            // Grupo: Informações Pessoais
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Informações Pessoais');
    ",
                ("Id", v_grupo_pessoal_id),
                ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            // dataNascimento: Tipo = 1 (como tu pediu)
            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 0, 'nome', 'Nome Completo', 'Nome Completo', 'Nome completo retornado do Detran', '', true, true, true, 0, 200, @IdBase, NOW(), 'nome_legitimado', @GrupoId),
        (gen_random_uuid(), 1, 'dataNascimento', 'Data de Nascimento', 'Data de Nascimento', 'Data de nascimento formatada', '##/##/####', true, true, true, 1, 10, @IdBase, NOW(), 'Chaveamento_nascimento', @GrupoId);
    ",
                ("IdBase", v_id_base),
                ("GrupoId", v_grupo_pessoal_id));

            // Grupo: Documentos
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Documentos');
    ",
                ("Id", v_grupo_docs_id),
                ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 2, 'renach', 'Renach', 'Renach', '', '', true, true, false, 5, 200, @IdBase, NOW(), '', @GrupoId),
        (gen_random_uuid(), 4, 'cpf', 'CPF', 'CPF', 'CPF utilizado na busca', '###.###.###-##', true, false, true, 3, 14, @IdBase, NOW(), 'Chaveamento_cpf', @GrupoId);
    ",
                ("IdBase", v_id_base),
                ("GrupoId", v_grupo_docs_id));

            // Grupo: Filiação
            Exec(conn, tx, @"
        INSERT INTO public.""GrupoCamposDadosBiograficos""
        (""Id"", ""ConfiguracaoDadoBiograficoId"", ""Nome"")
        VALUES
        (@Id, @ConfiguracaoDadoBiograficoId, 'Filiação');
    ",
                ("Id", v_grupo_filiacao_id),
                ("ConfiguracaoDadoBiograficoId", v_conf_biografico_id));

            Exec(conn, tx, @"
        INSERT INTO public.""CamposDadosBiograficos""
        (""Id"", ""Tipo"", ""Nome"", ""Label"", ""Placeholder"", ""Descricao"", ""Mascara"", ""Ativo"",
         ""BloquearPreenchimentoManual"", ""PreenchimentoObrigatorio"", ""OrdemDeExibicao"", ""ComprimentoMaximo"",
         ""IdBase"", ""CreatedDate"", ""KeyMapper"", ""GrupoCamposDadosBiograficosId"")
        VALUES
        (gen_random_uuid(), 0, 'nomeMae', 'Nome da Mãe', 'Nome da Mãe', 'Filiação materna', '', true, true, false, 4, 200, @IdBase, NOW(), '', @GrupoId),
        (gen_random_uuid(), 0, 'nomePai', 'Nome do Pai', 'Nome do Pai', 'Filiação paterna', '', true, true, false, 5, 200, @IdBase, NOW(), '', @GrupoId);
    ",
                ("IdBase", v_id_base),
                ("GrupoId", v_grupo_filiacao_id));

            // --------------------------------------------------------------------------------------------
            // 3) WEB SERVICE 1: SOAP (igual JSON)
            // --------------------------------------------------------------------------------------------
            Exec(conn, tx, @"
        INSERT INTO public.""WebServices""
        (""Id"", ""ConfiguracaoConexaoId"", ""TipoWebService"", ""EstiloWebService"", ""Nome"", ""Metodo"", ""UrlBase"", ""Endpoint"", ""Headers"")
        VALUES
        (@Id, @ConfiguracaoConexaoId, 1, 1, 'Obter Dados Biográficos - SOAP', 'POST',
         'http://ws.e-cnhsp.sp.gov.br', '/eaigefor/DadosBiograficosService',
         @Headers);
    ",
                ("Id", v_ws_soap_id),
                ("ConfiguracaoConexaoId", v_conf_conexao_id),
                ("Headers", "{\"SOAPAction\":\"http://impl.ws.eai.gefor.detran.prodesp.sp.gov.br/DadosBiograficosService/obterDadosBiograficosRequest\",\"Content-Type\":\"text/xml; charset=utf-8\"}"));

            Exec(conn, tx, @"
        INSERT INTO public.""AutenticacaoRequisicoes""
        (""Id"", ""WebServiceId"", ""Ativa"", ""Tipo"", ""Endpoint"", ""MetodoToken"", ""HeaderDestino"", ""PrefixoHeader"")
        VALUES
        (@Id, @WebServiceId, true, 'Basic', NULL, NULL, 'Authorization', 'Basic ');
    ",
                ("Id", v_auth_ws_soap_id),
                ("WebServiceId", v_ws_soap_id));

            // Username / Password (JSON)
            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosAutenticacao""
        (""AutenticacaoRequisicaoDBId"", ""Nome"", ""Posicao"", ""Placeholder"", ""OrdemUrl"", ""Valor"")
        VALUES
        (@AuthId, 'username', 'header', 'username', NULL, @User),
        (@AuthId, 'password', 'header', 'password', NULL, @Pass);
    ",
                ("AuthId", v_auth_ws_soap_id),
                ("User", "XXXXXX"),
                ("Pass", "XXXXX"));

            // Parâmetros SOAP (JSON)
            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Label"", ""TipoCampo"", ""Posicao"", ""OrigemAutomatica"", ""Placeholder"",
         ""OrdemUrl"", ""Obrigatorio"", ""InputUsuario"", ""Sensivel"", ""Valor"", ""KeyMapper"")
        VALUES
        (@WsId, 'Envelope', 'Envelope XML', 4, 'body', 'sistema', 'cpf', 0, true, false, false, @Envelope, ''),
        (@WsId, 'cpf', 'CPF', 4, 'body', 'input', '{cpf}', 0, true, true, false, '', '');
    ",
                ("WsId", v_ws_soap_id),
                ("Envelope", "XXXXX"));

            // Resposta SOAP (JSON)
            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRespostaRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Placeholder"")
        VALUES
        (@WsId, 'nome', 'resultado.nome'),
        (@WsId, 'nomeMae', 'resultado.nomeMae'),
        (@WsId, 'nomePai', 'resultado.nomePai'),
        (@WsId, 'dataNascimento', 'resultado.dataNascimento'),
        (@WsId, 'registro', 'resultado.registro'),
        (@WsId, 'renach', 'resultado.renach');
    ",
                ("WsId", v_ws_soap_id));

            // --------------------------------------------------------------------------------------------
            // 4) WEB SERVICE 2: CONSULTA_STATUS_COLETA (JSON fiel, com TODOS parametrosRequisicao)
            // --------------------------------------------------------------------------------------------
            Exec(conn, tx, @"
        INSERT INTO public.""WebServices""
        (""Id"", ""ConfiguracaoConexaoId"", ""TipoWebService"", ""EstiloWebService"", ""Nome"", ""Metodo"", ""UrlBase"", ""Endpoint"", ""Headers"")
        VALUES
        (@Id, @ConfiguracaoConexaoId, 0, 0, 'CONSULTA_STATUS_COLETA', 'POST',
         'https://homolog.biometria.sp.gov.br/api/biometria/coletas', '', '{}');
    ",
                ("Id", v_ws_status_id),
                ("ConfiguracaoConexaoId", v_conf_conexao_id));

            Exec(conn, tx, @"
        INSERT INTO public.""AutenticacaoRequisicoes""
        (""Id"", ""WebServiceId"", ""Ativa"", ""Tipo"", ""Endpoint"", ""MetodoToken"", ""HeaderDestino"", ""PrefixoHeader"")
        VALUES
        (@Id, @WebServiceId, true, 'OAuth2',
         'https://homolog.biometria.sp.gov.br/auth/realms/biometria/protocol/openid-connect/token',
         'POST', 'Authorization', 'Bearer');
    ",
                ("Id", v_auth_ws_status_id),
                ("WebServiceId", v_ws_status_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosAutenticacao""
        (""AutenticacaoRequisicaoDBId"", ""Nome"", ""Posicao"", ""Placeholder"", ""OrdemUrl"", ""Valor"")
        VALUES
        (@AuthId, 'client_id', 'body', 'client_id', NULL, 'sicapi.vsoft.2'),
        (@AuthId, 'client_secret', 'body', 'client_secret', NULL, 'ccd663aa-2ee5-4a67-8fc1-8f08bd08b649'),
        (@AuthId, 'grant_type', 'body', 'grant_type', NULL, 'client_credentials'),
        (@AuthId, 'scope', 'body', 'scope', NULL, 'validador_consulta_status_validacao imagem_situacao_digitais match_confronto biometria_cadastrar');
    ",
                ("AuthId", v_auth_ws_status_id));

            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRespostaRequisicaoAutenticacao""
        (""AutenticacaoRequisicaoDBId"", ""Nome"", ""Placeholder"")
        VALUES
        (@AuthId, 'ExpiresIn', 'expries_in'),
        (@AuthId, 'AccessToken', 'access_token');
    ",
                ("AuthId", v_auth_ws_status_id));

            // TODOS os parametrosRequisicao do WS2 (iguais ao JSON)
            Exec(conn, tx, @"
        INSERT INTO public.""ParametrosRequisicao""
        (""WebServiceDBId"", ""Nome"", ""Label"", ""TipoCampo"", ""Posicao"", ""OrigemAutomatica"", ""Placeholder"",
         ""OrdemUrl"", ""Obrigatorio"", ""InputUsuario"", ""Sensivel"", ""Valor"", ""KeyMapper"")
        VALUES
        (@WsId, 'idAtendimento', 'ID Atendimento', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, ''),
        (@WsId, 'nomeLegitimado', 'Nome Legitimado', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, 'nome_legitimado'),
        (@WsId, 'rgSpLegitimado', 'RG SP Legitimado', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, 'Chaveamento_rgSp'),
        (@WsId, 'dataNascimento', 'Data Nasc.', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '1992-09-30', 'Chaveamento_nascimento'),
        (@WsId, 'cpf', 'CPF', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, NULL, 'Chaveamento_cpf'),
        (@WsId, 'finalidade', 'finalidade', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'CNH', ''),
        (@WsId, 'idColeta', 'idColeta', NULL, 'query', NULL, NULL, NULL, false, false, false, 'c71216a3-5dfa-495c-930e-e4edab2df00a', ''),
        (@WsId, 'dadosColeta.data', 'Data Coleta', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '2025-06-17T10:12:39', ''),
        (@WsId, 'dadosColeta.softwareCaptura.nome', 'Nome Software', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'Onboarding Presencial', ''),
        (@WsId, 'dadosColeta.codigoLocal', 'Código Local', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '0389-7', ''),
        (@WsId, 'dadosColeta.softwareCaptura.fabricante', 'Fabricante', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'Vsoft Tecnologia', ''),
        (@WsId, 'dadosColeta.nomeLocal', 'Nome Local', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'SSP JULIA TESTE', ''),
        (@WsId, 'dadosColeta.softwareCaptura.versao', 'Versão Software', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '0.0.1', ''),
        (@WsId, 'dadosColeta.cpfOperador', 'CPF Operador', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '98765432100', ''),
        (@WsId, 'dadosColeta.nomeOperador', 'Nome Operador', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'Vsoft', ''),
        (@WsId, 'dadosColeta.tipoEstacao', 'Tipo Estação', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'PCO', ''),
        (@WsId, 'dadosColeta.ipEstacao', 'IP Estacao', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, '192.168.1.7', ''),
        (@WsId, 'dadosColeta.hostname', 'Hostname', NULL, 'body', 'contextoLocal', NULL, NULL, false, false, false, 'NB0282', ''),
        (@WsId, 'dadosBiometricos', 'imagem', NULL, 'body', NULL, 'BIOMETRICO.FACE', NULL, false, false, false, NULL, ''),
        (@WsId, 'dadosBiometricos', 'imagem', NULL, 'body', NULL, 'BIOMETRICO.DIGITAL', NULL, false, false, false, NULL, ''),
        (@WsId, 'dadosBiometricos', 'imagem', NULL, 'body', NULL, 'BIOMETRICO.ASSINATURA', NULL, false, false, false, NULL, '');
    ",
                ("WsId", v_ws_status_id));
        }


        // =========================================================
        // Helper simples
        // =========================================================
        private static void Exec(NpgsqlConnection conn, NpgsqlTransaction tx, string sql, params (string name, object value)[] parameters)
        {
            using var cmd = new NpgsqlCommand(sql, conn, tx);

            foreach (var (name, value) in parameters)
                cmd.Parameters.AddWithValue(name, value);

            cmd.ExecuteNonQuery();
        }
    }
}
