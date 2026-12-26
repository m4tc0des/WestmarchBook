# WestmarchBook

Sistema completo de gerenciamento bibliotecário em produção, desenvolvido com **Clean Architecture** e **.NET 10**, composto por uma **API RESTful** em ASP.NET Core e um cliente **Desktop Windows em .NET MAUI (WinUI 3)**. Opera sobre banco de dados relacional **MySQL**, com suporte nativo a operação multi-terminal em rede local (**Servidor + Terminais**), controle de concorrência distribuído, backup automatizado e observabilidade estruturada.

---

## O que o projeto resolve

O **WestmarchBook** centraliza toda a rotina operacional da biblioteca e catalogação bibliográfica: controle individual de exemplares físicos por **Número de Registro** (com gerador inteligente) e Tombo opcional, cadastro completo de leitores e doadores, empréstimos com múltiplos exemplares, ranking de leitura, notificações via WhatsApp, relatórios em PDF, backups agendados e sincronização em rede local em uma única solução estruturada para alta confiabilidade e manutenção contínua.
<img width="1123" height="747" alt="Screenshot_1" src="https://github.com/user-attachments/assets/b11bc689-b891-422a-95bf-f300003c1b3a" />

---

## Principais Funcionalidades

* **Interoperabilidade Multi-Terminal em Rede Local (Servidor + Terminais):**
  * Operação simultânea de múltiplas estações Desktop conectadas ao mesmo servidor **MySQL** na rede local (via IP ou nome do computador Servidor).
  * Controle de concorrência distribuído no MySQL (`GET_LOCK` / `RELEASE_LOCK`) aliado à proteção transacional no `UnitOfWork`, impedindo empréstimos simultâneos do mesmo exemplar físico e colisões de cadastro entre terminais.
  * Armazenamento centralizado de capas e fotos em pasta compartilhada na rede (`ImagensFilarmonica`) com tolerância a falhas de conexão, atualização automática do Dashboard e recarga dinâmica de catálogos nos modais.
* **Autenticação, Segurança, Sessão e Licenciamento:**
  * Login com **JWT** (*Access Token* + *Refresh Token* com rotação), opção de sessão persistente, bloqueio rápido de tela por atalho (`F2` sem encerrar o contexto de trabalho), recuperação de senha por código via e-mail e hashing **Argon2id**.
  * Proteção de credenciais do banco via **Windows DPAPI (`LocalMachine`)** (sem senhas expostas em `config.json`), trava de instância única por máquina via *OS Mutex* (`SingleInstanceGuard`), controle integrado de licenciamento com alerta preventivo de vencimento e tela de **Configurações** protegida por senha do operador.
* **Backup Automatizado e Restauração (`mysqldump`):**
  * Central dedicada de **Backup** no Desktop com diretório principal protegido, até **2 destinos secundários configuráveis** (ex.: unidade externa e pasta sincronizada em nuvem) e execução manual com feedback visual.
  * **Agendamento diário automático** integrado ao Agendador de Tarefas do Windows (*Windows Task Scheduler*) e atalho standalone (`Gerar Backup`), gerando pacotes `.zip` com dump `.sql` completo e suporte a **restauração/importação direta da base (`.zip` ou `.sql`) durante a instalação**.
* **Catalogação Completa do Acervo:**
  * Gestão de **Livros**, **Autores** (com notação **Cutter-Sanborn** e vínculo N:N), **Editoras**, **Gêneros**, **Doadores**, **Tipos de Item** e **Idiomas**.
  * Controle individual de **exemplares físicos (`BookCopy`)** por **Número de Registro único** — equipado com gerador automático padronizado (iniciais de autor/obra, ano, código aleatório criptográfico via `RandomNumberGenerator`, edição e sequência) e *Tombo* opcional —, além de ISBN, CDD, edição, volume, tipo de aquisição (*Compra* ou *Doação*) e capas.
* **Leitores, Empréstimos Master-Detail, Ranking e WhatsApp:**
  * Cadastro de leitores com máscaras automáticas (*Telefone*, *CPF*, *RG* e *CEP*), validação matemática de CPF, consulta automática de endereço via **ViaCEP** e bloqueio anti-duplicidade entre terminais (*CPF*, *RG*, *E-mail* e combinação *Nome Completo + Telefone*).
  * Empréstimos de **múltiplos exemplares** na mesma transação, cálculo automático de devolução, baixa parcial ou total por item, **Ranking de Leitores** e disparo de notificações de vencimento/atraso via **WhatsApp** com templates customizáveis.
* **Pesquisa Avançada e Central de Relatórios (PDF, Pré-visualização e API):**
  * Busca paginada e combinada por *Tipo de Item*, *Idioma*, *Gênero*, disponibilidade, *Título*, *ISBN*, *CDD*, *Autor*, *Editora*, *Número de Registro* e *ID*.
  * Central de relatórios via **QuestPDF** com **pré-visualização fiel ao PDF** no Desktop e endpoints REST na API (`GET /books/report`, `GET /authors/report`, `GET /readers/report` e `GET /rents/report`), cobrindo **Livros**, **Autores**, **Leitores** e **Empréstimos/Devoluções**.
* **Observabilidade e Diagnóstico:**
  * Logs estruturados com **Serilog** no Desktop e na API (arquivos diários rotativos, medição de tempo de execução dos casos de uso, captura global no `ExceptionFilter` e atalho rápido para inspeção da pasta de logs).

---

## Stack e Decisões Técnicas

* **Backend:** ASP.NET Core Web API (.NET 10) em **Clean Architecture** (`Domain`, `Application`, `Infrastructure`, `Api`) e princípios de **DDD Tático** (interfaces de repositório segregadas e Use Cases isolados)
* **Frontend Desktop:** .NET MAUI (Windows / WinUI 3) seguindo padrão **MVVM** com `CommunityToolkit.Mvvm`, leitura dinâmica de versão via Assembly e publicação *Self-Contained* (`win-x64`)
* **Banco de Dados & Concorrência:** Entity Framework Core com **MySQL 8.0 / 8.4 LTS** (`MySql.EntityFrameworkCore`), migrations automatizadas na inicialização e locks de sessão distribuídos
* **Observabilidade & Segurança:** Serilog (`Serilog.Sinks.File`), criptografia de segredos locais com Windows DPAPI (`ProtectedData`), Argon2id e JWT
* **Mensageria, Relatórios & Integrações:** RabbitMQ (`RabbitMQ.Client`), Azure Blob Storage / armazenamento em rede SMB, QuestPDF, ViaCEP e e-mail transacional (Brevo)
* **Instalador & Distribuição:** Empacotamento via **Inno Setup** com estrutura modular (`app`, `Backups`, `Imagens`, `mysql`, `scripts`) e assistente para instalação em modo **Servidor** (provisionamento silencioso do serviço MySQL, Firewall, compartilhamento SMB e importação opcional de base) ou **Terminal**
* **Validação, Mapeamento & Testes Automatizados:** FluentValidation, Mapster, `xUnit`, `Shouldly`, `Moq`, `Bogus` e testes de integração end-to-end contra container MySQL real via **Testcontainers**

---

## Estrutura da Solução

* `src/Backend/` — Camadas de domínio, aplicação, infraestrutura e API (`Domain`, `Application`, `Infrastructure`, `Api`)
* `src/Shared/` — Contratos DTO (`Communication`) e exceções/mensagens centralizadas (`Exception`)
* `src/Frontend/WestmarchBook.Desktop/` — Cliente Desktop Windows (.NET MAUI / WinUI 3)
* `installer/` — Scripts de provisionamento silencioso do MySQL, compartilhamento em rede e rotinas standalone de backup
* `tests/` — Suítes de testes unitários e de integração (`Validators.Tests`, `UseCases.Tests`, `Desktop.Tests`, `WebApi.Tests` e `CommonTestUtilities`)

---

## Como Executar

1. Clone o repositório e certifique-se de ter o **.NET 10 SDK** e uma instância do **MySQL 8.0+** em execução (localmente ou via Docker).
2. **Aplicação Desktop (.NET MAUI / Windows):** Configure os dados de conexão do servidor MySQL (`Server`, `Port`, `Database`, `Username`) em `src/Frontend/WestmarchBook.Desktop/config.json` e execute o projeto `WestmarchBook.Desktop` (as migrations do EF Core são verificadas e aplicadas automaticamente ao iniciar).
3. **Web API (ASP.NET Core):** Configure a connection string do MySQL e `JsonWebToken:SigningKey` (além de RabbitMQ, Azure Blob Storage e SMTP, se aplicável) em `src/Backend/WestmarchBook.Api` e execute `WestmarchBook.Api` ou suba via `Dockerfile`.
4. **Executar as suítes de testes:**
   * `dotnet test tests/Validators.Tests/Validators.Tests.csproj`
   * `dotnet test tests/UseCases.Tests/UseCases.Tests.csproj`
   * `dotnet test tests/Desktop.Tests/Desktop.Tests.csproj`
   * `dotnet test tests/WebApi.Tests/WebApi.Tests.csproj` *(requer Docker ativo para o MySQL via Testcontainers)*

Para o histórico detalhado por versão, consulte o [CHANGELOG.md](./CHANGELOG.md) com as notas de atualizações.
