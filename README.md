# WestmarchBook

Sistema completo de gerenciamento de biblioteca desenvolvido com **Clean Architecture** e **.NET 10**, composto por uma **API RESTful** em ASP.NET Core e um cliente **Desktop Windows em .NET MAUI**. Permite operar de forma autônoma em **SQLite** (modo demonstração/local) ou conectado ao backend em produção com **MySQL**, mensageria e armazenamento em nuvem.

---

## O que o projeto resolve

O **WestmarchBook** centraliza toda a rotina operacional da biblioteca e catalogação bibliográfica, controle individual de exemplares por número de Tombo, cadastro completo de leitores, empréstimos com múltiplos exemplares, relatórios em PDF e parâmetros configuráveis da instituição em uma única solução estruturada para manutenção e evolução contínua.
<img width="1123" height="747" alt="Screenshot_1" src="https://github.com/user-attachments/assets/b11bc689-b891-422a-95bf-f300003c1b3a" />


---

## Principais Funcionalidades

* **Autenticação, Segurança e Acesso Restrito:**
  * Login com **JWT** (*Access Token* + *Refresh Token* com rotação), recuperação de senha por código via e-mail e hashing **Argon2id**.
  * Tela de **Configurações** protegida por confirmação de senha do operador conectado, permitindo ajustar dinamicamente o prazo padrão de devolução e o limite máximo de livros emprestados simultaneamente por leitor.
* **Catalogação Completa do Acervo:**
  * Gestão de **Livros**, **Autores** (com tabela **Cutter** e associação N:N), **Editoras**, **Gêneros**, **Tipos de Item** (com seleção, inclusão e edição direta no cadastro/edição de livros) e **Idiomas**.
  * Controle de **exemplares físicos (`BookCopy` / `TomboNumber`)**, ISBN, CDD, edição, ano de publicação, tipo de aquisição (*Compra* ou *Doação*) e capas armazenadas localmente ou no **Azure Blob Storage**.
* **Pesquisa Avançada e Central de Relatórios (PDF, Pré-visualização e API):**
  * Busca combinada por *Tipo de Item*, *Idioma*, *Gênero*, disponibilidade, *Título*, *ISBN*, *CDD*, *Autor*, *Editora*, *Tombo* e *ID*.
  * Central de relatórios via **QuestPDF** com **pré-visualização fiel ao PDF** no Desktop e endpoints REST na API (`GET /books/report`, `GET /authors/report`, `GET /readers/report` e `GET /rents/report`), oferecendo 4 relatórios filtráveis:
    * **Relatório de Livros:** informações bibliográficas completas e exemplares/tombos, com filtros por *Status*, *Autor*, *Editora*, *Gênero*, *Ano de Publicação*, *Tipo do Item* e *Idioma*.
    * **Relatório de Autores:** listagem com código Cutter, status e obras vinculadas, com filtros por *Nome/Cutter*, *Status*, *Vínculo com Obras*, *Editora* e *Gênero*.
    * **Relatório de Leitores:** cadastro completo com contatos, documentos (CPF/RG), endereço, status e situação na biblioteca, com filtros por *Nome/CPF/RG/Telefone*, *Status de Cadastro*, *Situação*, *Cidade* e *UF*.
    * **Relatório de Empréstimos e Devoluções:** modos *Todos*, *Em Aberto* (com **previsão de devolução** e destaque de atraso) e *Devoluções* (com **data real de devolução**), além de filtros por *Leitor*, *Livro* e *Somente em atraso*.
* **Leitores com Máscaras, CEP e Empréstimos Master-Detail:**
  * Cadastro de leitores com máscaras automáticas na digitação (*Telefone*, *CPF*, *RG* e *CEP*, persistindo dados sanitizados no banco), validação matemática de CPF, e-mail opcional e preenchimento automático de endereço por **CEP**.
  * Empréstimos com **múltiplos exemplares** na mesma transação, cálculo automático da data prevista conforme configurações do sistema, devolução total ou por item e bloqueio por atraso/limite excedido.
* **Gestão de Usuários e Background Jobs:** Edição de perfil, troca de foto e **exclusão de conta assíncrona** via **RabbitMQ**.

---

## Stack e Decisões Técnicas

* **Backend:** ASP.NET Core Web API (.NET 10) em **Clean Architecture** (`Domain`, `Application`, `Infrastructure`, `Api`)
* **Frontend Desktop:** .NET MAUI (Windows / WinUI 3) seguindo padrão **MVVM** com `CommunityToolkit.Mvvm`, leitura dinâmica de versão via Assembly e publicação *Self-Contained*
* **Banco de Dados & Migrations:** Entity Framework Core com **MySQL** (migrations em `Infrastructure/Migrations`) e **SQLite** (criação e upgrade incremental automático em `DatabaseMigration.cs`)
* **Mensageria, Relatórios & Cloud:** RabbitMQ (`RabbitMQ.Client`), Azure Blob Storage (`Azure.Storage.Blobs`), QuestPDF, integração HTTP com ViaCEP e e-mail transacional (Brevo)
* **Validação & Mapeamento:** FluentValidation e Mapster
* **Testes Automatizados:** `xUnit`, `Shouldly`, `Moq`, `Bogus` e integração end-to-end com banco MySQL real via **Testcontainers**

---

## Estrutura da Solução

* `src/Backend/` — Camadas da API (`Domain`, `Application`, `Infrastructure`, `Api`)
* `src/Shared/` — Contratos DTO (`Communication`) e exceções/mensagens localizadas (`Exception`)
* `src/Frontend/WestmarchBook.Desktop/` — Aplicativo Desktop (.NET MAUI / Windows)
* `tests/` — Suítes de testes (`Validators.Tests`, `UseCases.Tests`, `WebApi.Tests`, `Desktop.Tests` e `CommonTestUtilities`)

---

## Como Executar

1. Clone o repositório e certifique-se de ter o **.NET 10 SDK** instalado.
2. **Modo Desktop Local (SQLite):** Execute `WestmarchBook.Desktop` (o arquivo `appsettings.json` já aponta para SQLite, criando automaticamente `%LocalApplicationData%\WestmarchBook\westmarchbook.db`).
3. **Modo API / Produção:** Configure `appsettings.json` / `appsettings.Development.json` em `WestmarchBook.Api` (MySQL ou SQLite, `JsonWebToken:SigningKey`, e opcionalmente RabbitMQ, Azure Blob Storage e SMTP) e execute `WestmarchBook.Api` ou suba via `Dockerfile`.
4. **Rodar os testes:**
   * `dotnet test tests/Validators.Tests/Validators.Tests.csproj`
   * `dotnet test tests/UseCases.Tests/UseCases.Tests.csproj`
   * `dotnet test tests/Desktop.Tests/Desktop.Tests.csproj`
   * `dotnet test tests/WebApi.Tests/WebApi.Tests.csproj` *(requer Docker ativo para Testcontainers)*

Para o histórico detalhado por versão, consulte o [CHANGELOG.md](./CHANGELOG.md) com as notas de atualizações.
