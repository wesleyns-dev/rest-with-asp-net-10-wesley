# RestWithASPNET10

API REST desenvolvida em **C#** com **ASP.NET / .NET 10** como projeto prático de curso, explorando arquitetura em camadas, boas práticas de APIs REST, versionamento, persistência de dados, serialização customizada e testes automatizados.

## Tecnologias e Ferramentas

- **Linguagem & Framework:** C#, ASP.NET / .NET 10
- **Banco de Dados & Migrations:** Banco relacional, estrutura de `migrations` e `dataset`, configuração com Evolve (`EvolveConfig.cs` / `DatabaseConfig.cs`)
- **Serialização:** `System.Text.Json` com conversores/serializadores customizados (`DateSerializer`, `GenderSerializer`)
- **Testes Automatizados:** xUnit (`RestWithASPNET10.Tests`)
- **Ferramentas de Desenvolvimento:** Visual Studio, Git, GitHub e arquivo de requisições `.http` (`RestWithASPNET10.http`)

## Arquitetura e Recursos Implementados

- **Arquitetura em Camadas:** Separação entre `Controllers`, `Services`, `Repositories`, `Model` e `Data`.
- **Padrões de Projeto:**
  - *Generic Repository* (`IRepository` e implementações em `Repositories/Impl`).
  - *Data Transfer Object (DTO)* e *Converters* (`Data/DTO` e `Data/Converter`, ex.: `PersonDTO`).
- **Versionamento de API:** Endpoints organizados por versão em `Controllers/V1` e `Controllers/V2` (ex.: `PersonController` nas versões V1 e V2, além de `BookController`).
- **Logging:** Configuração centralizada (`LoggingConfig.cs`) e uso de `ILogger<T>` nos controllers e serviços.
- **Serialização Customizada:** Tratamento específico de datas e campos como gênero via `JsonSerializers`.
- **Migrations e Datasets:** Organização de scripts de migração e carga inicial em `db/migrations` e `db/dataset`.
- **Testes:** Suíte de testes automatizados no projeto `RestWithASPNET10.Tests`.

## Estrutura do Projeto

```text
RestWithASPNET10/
├── Configurations/     # Configurações de banco, migrations (Evolve) e logs
├── Controllers/
│   ├── V1/             # Endpoints da versão 1
│   └── V2/             # Endpoints da versão 2
├── Data/
│   ├── Converter/      # Conversores entre entidades e DTOs
│   └── DTO/            # Objetos de transferência de dados
├── db/
│   ├── dataset/        # Dados iniciais / cargas
│   └── migrations/     # Scripts de migração do banco
├── JsonSerializers/    # Serializadores customizados (System.Text.Json)
├── Model/              # Entidades, classes base e contexto
├── Repositories/       # Interfaces e implementações de repositório
├── Services/           # Regras de negócio e implementações de serviço
├── appsettings.json    # Configurações da aplicação
├── Program.cs          # Inicialização e configuração do pipeline
└── RestWithASPNET10.http
RestWithASPNET10.Tests/ # Testes automatizados (xUnit)
