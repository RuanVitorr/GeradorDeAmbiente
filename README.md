🧪 Gerador de Ambiente para Testes (QA Environment Builder)

Aplicação desktop em C# (.NET) + Windows Forms para popular banco PostgreSQL com dados necessários para testes (Cliente, Posto e Finalidades como RG/CNH/SOAP), garantindo consistência com transações e reduzindo trabalho manual.

Este projeto foi pensado para Quality Assurance Engineering, automatizando setup de dados para testes funcionais e validações de API/debug.

🎯 Por que esse projeto existe?

Em rotina de QA, criar cenário na mão no banco costuma ser:

demorado

sujeito a erro

repetitivo (e repetição é a mãe do bug)

difícil de padronizar entre pessoas

Essa ferramenta resolve isso criando dados de forma rápida, consistente e reprodutível.

🛠️ Tecnologias

C#

.NET

Windows Forms

PostgreSQL

Npgsql

✅ Funcionalidades

✔ Criação/verificação de Cliente

✔ Criação de Posto

✔ Criação de Finalidades (ex: RG, CNH, SOAP)

✔ Execução com transação (Commit/Rollback)

✔ Inserção parametrizada (evita SQL Injection)

✔ Ferramenta pensada para acelerar setup de testes

🗂️ Estrutura do Projeto
GeradorDeAmbiente/
└── GeradorDeAmbiente/
    ├── bin/
    ├── obj/
    ├── Configuration/
    │   └── DatabaseConfig.cs
    ├── Repository/
    │   ├── clienteRepository.cs
    │   ├── finalidadeRepository.cs
    │   └── PostoRepository.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── Program.cs
    ├── GeradorDeAmbiente.csproj
    └── GeradorDeAmbiente.csproj.user
🔹 Configuration

DatabaseConfig.cs: centraliza configuração de acesso ao banco (connection string / parâmetros).

🔹 Repository

Camada responsável por conversar com o banco:

clienteRepository.cs: valida se existe + cria cliente

PostoRepository.cs: cria posto de coleta

finalidadeRepository.cs: cria finalidades e lida com cenários (RG, CNH, múltiplas)

🔒 Transações e integridade (importante pra QA)

Operações que precisam acontecer juntas rodam em transação:

deu tudo certo → Commit

qualquer falha → Rollback

Isso evita ambiente “meia bomba” (cliente criado, posto não, finalidade duplicada… aquele caos).

⚙️ Como rodar

Clone o projeto

Abra no Visual Studio

Configure o banco em Configuration/DatabaseConfig.cs

Execute (F5)

📦 Como gerar o .exe (Publicar)

No Visual Studio:

Clique com botão direito no projeto → Publish

Escolha Folder

(Opcional) Self-contained se quiser rodar sem instalar .NET

Publicar

O executável ficará dentro da pasta publish.

📈 Valor de portfólio (QA Engineering)

Esse projeto demonstra na prática:

automação de setup de testes

domínio de SQL e PostgreSQL na rotina de QA

consistência via transações

organização por camadas (UI / Config / Repository)

mentalidade de engenharia: reduzir esforço manual e risco de erro

É o tipo de projeto que mostra que você não é só “testador de clique”, e sim alguém que constrói ferramentas pra melhorar o processo.

🧠 Próximas melhorias (ideias boas pra fortalecer ainda mais o portfólio)

Logging em arquivo (ex: logs/geracao_ambiente.log)

Botão “Gerar ambiente completo” com resumo do que foi criado (IDs)

Validação visual dos campos (mensagens claras)

Exportar “relatório” em .txt ou .json com os registros criados

Suporte a múltiplos ambientes (dev/hml/prod) via config

👨‍💻 Autor

Projeto desenvolvido por QA com experiência em:

testes funcionais

testes de API

debug em endpoints

banco de dados

automação (Postman e evolução com Cypress)
