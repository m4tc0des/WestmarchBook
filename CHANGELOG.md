# Changelog - WestmarchBook

## [2.4.0] - 2026-12-03
Atualização focada em escalabilidade para acervos grandes (SQLite e MySQL via Repository Pattern), navegação sob demanda, ordenação por colunas, melhorias visuais e proteção de regra de negócio na exclusão de empréstimos.

### Adicionado & Melhorado
- **Paginação de Livros em Banco de Dados (`50` por página):**
  - Implementados `GetPagedActiveBooks(BookPagedFilterDto)`, `CountActiveBooks()` e `GetActiveBookCopyByTombo(string)` em `IBookReadOnlyRepository` / `BookRepository` (`Skip`/`Take`, filtros e ordenação direto no SQL, compatível com **SQLite** e **MySQL**).
  - Barra de paginação (`◀ Anterior`, `Próxima ▶` e resumo `Página X de Y`) integrada via `PaginationState` nas abas **Pesquisar**, **Livros** e no modal **Selecionar Livro e Exemplar Disponível** em **Empréstimos**, além de busca pontual no banco ao usar **Bipar Tombo**.
- **Dashboard Leve e Consulta Sob Demanda:**
  - Contador de livros do Dashboard passa a utilizar `CountActiveBooks()` (`COUNT(*)` no banco) em vez de carregar todo o catálogo na abertura ou ao trocar de aba, e os filtros da **Central de Relatórios** passam a ser carregados somente ao abrir a tela de relatórios.
  - Clicar nos cards do Dashboard consulta a base atualizada no momento e abre a tela já preenchida (*Total de Livros* lista os primeiros 50 livros por ID; *Leitores Ativos*, *Empréstimos Vencendo*, *Vencidos* e *Leitores Bloqueados* carregam os registros correspondentes, alertando quando não há leitores bloqueados).
- **Abertura em Branco e Inclusão Imediata:**
  - As abas **Pesquisar**, **Livros**, **Autores**, **Editoras**, **Leitores** e **Empréstimos**, além dos modais de seleção de **Leitor** e **Livro** no empréstimo, passam a iniciar em branco ao navegar pelo menu lateral, carregando registros apenas após pesquisa ou clique em **Pesquisar / Buscar / Mostrar Todos** (mantendo **Gêneros** carregado automaticamente e exibindo imediatamente na grade apenas o registro recém-cadastrado após inclusão).
- **Ordenação Silenciosa por Clique nos Cabeçalhos:**
  - Todas as grades principais e modais passam a iniciar ordenadas por **ID crescente** e alternam ordenação crescente/decrescente ao clicar no título das colunas (**Pesquisar**, **Livros**, **Autores**, **Editoras**, **Leitores**, **Empréstimos** — incluindo datas mais recentes primeiro — e modais de seleção de leitor, livro e autores).
- **Filtro "Mostrar Inativos" e Formatação de Documentos/Telefone em Leitores:**
  - Leitores inativos ficam ocultos por padrão na grade de **Leitores**, com novo checkbox **Mostrar Inativos** ao lado direito do botão **Ativar / Desativar**.
  - Exibição formatada de **Telefone**, **CPF** e **RG** nas grades e detalhes de leitores/empréstimos.
  - Busca expandida no modal de livro para empréstimo contemplando **ID**, **Título**, **ISBN** (com ou sem hífen) e **Autor**, com padronização visual azul nos botões **Buscar** e **OK**.
- **Regra de Negócio na Exclusão de Empréstimos (`DeleteRentByIdUseCase`):**
  - Novo caso de uso `IDeleteRentByIdUseCase` / `DeleteRentByIdUseCase` e chave de erro `ERROR_RENT_CANNOT_BE_DELETED_RETURNED` impedindo na camada `Application`, na `RentsViewModel` e na UI a exclusão de empréstimos com status **Devolvido** (ou com item devolvido), mantendo a exclusão permitida apenas para empréstimos **Em Aberto**.

### Corrigido
- **Atualização de Status Após Devolução em Tela em Branco:** Corrigido em `RentsViewModel` (`SyncVisibleRentAfterMutation`) o bug em que o registro devolvido logo após ser cadastrado permanecia visualmente com status **EM ABERTO** até nova pesquisa.
- **Máscaras de Digitação e Apagamento em Leitores:** Corrigidos os formatadores de **CPF**, **RG** (5 a 13 caracteres) e **Telefone** para aceitar todos os dígitos esperados e permitir apagar todo o conteúdo do campo sem travamentos.
- **Limpeza Visual em Relatórios e Rodapé de Paginação:** Removidos rótulos redundantes da **Central de Relatórios** (*"1. Escolha o Relatório"*, subtítulo e indicador *"Disponível"* em verde) e corrigido o rodapé de paginação no `MainWindow.xaml` (substituição de `Border` com `StrokeThickness` múltiplo por separador fino de 1px em fundo branco).

## [2.3.3] - 2026-12-02
Consolidação da arquitetura local com remoção do login Google, adição do Relatório de Leitores, exposição dos 4 endpoints de relatório na API, limpeza da tela de Login e correção visual de ícones no Windows 10.

### Adicionado & Melhorado
- **Relatório de Leitores (`GenerateReaderReportUseCase` / `ReaderReportGeneratorService`):** Adicionado o 4º relatório completo à Central de Relatórios (com pré-visualização idêntica ao PDF via QuestPDF), exibindo código, status de cadastro, nome completo, telefone formatado, e-mail, documentos (CPF/RG), endereço completo e situação na biblioteca (*Liberado*, *Com empréstimo*, *Bloqueado*), com filtros por **Nome/CPF/RG/Telefone**, **Status de Cadastro**, **Situação na Biblioteca**, **Cidade** e **UF**.
- **Endpoints REST de Relatórios na API:** Adicionados filtros via query string em `GET /books/report` (`BooksController`) e criados os endpoints `GET /authors/report` (`AuthorsController`), `GET /readers/report` (`ReadersController`) e `GET /rents/report` (`RentsController`), com testes automatizados em `UseCases.Tests`, `Desktop.Tests` e `WebApi.Tests`.
- **Tela de Login Otimizada (`LoginWindow.xaml`):** Layout enxuto e direto focado no fluxo local (e-mail, senha, *Permanecer conectado*, recuperação de senha e cadastro), removendo cabeçalhos redundantes.

### Removido
- **Login Social com Google:** Removido completamente do Frontend Desktop (`MauiGoogleLoginService`, `GoogleLoginWindow`, `LoginViewModel` e `ApiBaseUrl`), do Backend (`AuthenticationController`, `Program.cs`, pacote `Google.Apis.Auth.AspNetCore3`, UseCases `WithExternalProvider`, `ExternalLoginReturnUrlOptions`, `RequestExternalLoginJson`, `ExternalLoginInfo` e `appsettings*.json`) e dos testes obsoletos.

### Corrigido
- **Compatibilidade de Ícones no Windows 10 (`EyeIconView`):** Substituídos os glifos da fonte `Segoe Fluent Icons` (que não vem instalada no Windows 10 e renderizava como quadrados `□`) por ícones vetoriais nativos em `<Path>`/`<Ellipse>` nos botões de exibir/ocultar senha (**Login**, **Cadastro**, **Recuperação de Senha** e **Acesso Restrito**), **Ver Capa**, **Ver Autor** e na tela de **Configurações**.

## [2.3.1] - 2026-12-01
Atualização focada em correções de bugs reportados no uso em Desktop, edição de Tipos de Item e reconstrução completa da Central de Relatórios.

### Adicionado & Melhorado
- **Central de Relatórios Completa (3 Relatórios com Filtros Avançados):**
  - **Paridade Total entre Pré-visualização e PDF:** Os relatórios agora compartilham a mesma estrutura QuestPDF (`ReportPdfDocumentHelper`), exibindo na pré-visualização em tela todas as informações completas do PDF final (filtros aplicados, painel de totalizadores e todas as colunas sem omissões) com área de visualização ampliada.
  - **Relatório de Livros:** Novos filtros combinados por **Status** (*Todos*, *Ativos*, *Inativos*), **Autor**, **Editora**, **Gênero**, **Ano de Publicação**, **Tipo do Item** e **Idioma**, exibindo código, status, título, edição, páginas, autores (com Cutter), editora, gêneros, tipo, idioma, ano, ISBN, CDD, aquisição e tombos/exemplares.
  - **Relatório de Autores (`GenerateAuthorReportUseCase`):** Novo relatório com filtros por **Nome ou Cutter**, **Status**, **Vínculo com Obras**, **Editora** e **Gênero**, exibindo o código Cutter, quantidade de obras e títulos vinculados no acervo.
  - **Relatório de Empréstimos e Devoluções (`GenerateRentReportUseCase`):** Novo relatório unificado com modo **Todos**, **Em Aberto** (destacando data de retirada e **previsão de devolução** / atraso) ou **Devoluções** (exibindo data de retirada e **data real de devolução**), opção **Somente empréstimos em atraso** e filtros por **Leitor** e **Livro** (totalizando exatamente os 3 relatórios operacionais, sem relatório de publicadoras).
- **Seleção e Edição de Tipos de Item (Inclusão e Edição de Livros):** Novo modal **Selecionar / Gerenciar Tipos de Item** que já carrega imediatamente os tipos cadastrados ao clicar no botão ao lado de `Tipo de Item *`, permitindo selecionar, **incluir**, **editar** o nome de um tipo existente e **excluir** (com validação de vínculo), atualizando em tempo real o catálogo e a busca.
- **Máscaras Automáticas no Cadastro de Leitores:** Formatação automática em tempo real durante a digitação de **Telefone**, **CPF**, **RG** e **CEP**, removendo a pontuação na persistência para salvar apenas os caracteres limpos no banco de dados.

### Corrigido
- **Reativação de Leitores:** Corrigido o bug que exibia `"Leitor não encontrado."` ao desativar um leitor e tentar reativá-lo em seguida (`SetActiveStatus` em `ReaderRepository` e `ReadersViewModel`).
- **Consulta de CEP em Leitores:** Removida a referência explícita a "ViaCEP" no rótulo da tela e ajustado o foco automático após o preenchimento do CEP para posicionar o cursor no campo **Logradouro (Rua / Av.)** em vez de **Número**.

## [2.3.0] - 2026-12-01
Comparação em relação à versão `2.2.0`, trazendo refatoração completa de domínio/banco, módulos de configurações e relatórios PDF, filtros avançados e melhorias visuais e de escalabilidade no Desktop.

### Adicionado
- **Módulo de Configurações com Controle de Acesso (`SystemSetting`):**
  - Nova entidade `SystemSettings` (padrão inicial: `15` dias de empréstimo e limite de `5` livros simultâneos por leitor) com endpoints dedicados em `SystemSettingsController` (`GET`, `PATCH` e `POST /verify-password`).
  - Tela **Configurações** no Desktop protegida pelo modal **Acesso Restrito** (exige a senha do usuário conectado) e submenu lateral **Geral** com edição de prazo padrão e limite total de livros ativos por leitor, refletindo imediatamente no `RegisterRentUseCase` e no `RentsViewModel`.
- **Empréstimos Master-Detail (`Rent` / `RentItem`):** Suporte a empréstimo de **1 ou mais exemplares físicos (`TomboNumber`)** na mesma transação, devolução total ou individual por exemplar, registro da data real de devolução e bloqueio automático quando o leitor atinge o limite configurado de livros em aberto.
- **Catalogação Expandida (Tipos de Item, Idiomas, Cutter e Aquisição):**
  - Entidades e CRUD completo para **Tipos de Item** (`ItemTypes`, sob controle do bibliotecário) e **Idiomas** (`Languages`, com seed padrão *Português (Brasil)*, *Inglês* e *Espanhol*).
  - Novos metadados de obra: `Edition`, `PublicationYear` (`int`), `IsbnNumber`, `CddNumber`, `AcquisitionType` (*Compra* / *Doação*) e `CutterNumber` em autores.
- **Leitores com Endereço Completo e ViaCEP:** Novo Value Object `Address`, campo opcional `RgNumber`, `Email` e `CpfNumber` opcionais (com validação matemática do CPF quando informado) e endpoint `GET /address/{zipCode}` para preenchimento automático via **ViaCEP** no Desktop.
- **Central de Relatórios em PDF:** Geração de relatório de acervo com **QuestPDF** (`GenerateBookReportUseCase`), pré-visualização em tela no Desktop e exportação em PDF.
- **Versão Dinâmica e Identidade Visual Atualizada:** Leitura automática da versão do Assembly (`v2.3.0`) nas telas de Login, Cadastro e rodapé do Dashboard, além do novo ícone oficial da aplicação em Desktop e API.
- **Migrations MySQL e Upgrade SQLite:** Novas migrations EF Core para MySQL (`DomainAuditRefactor` e `AddSystemSettingsModule`) e rotina incremental `UpgradeSqliteSchemaAsync` garantindo criação e migração segura de bancos SQLite existentes.
- **Nova Suíte de Testes Desktop:** Adicionado projeto `tests/Desktop.Tests` com testes automatizados para ViewModels, fluxos de configuração/empréstimos/filtros e upgrade de schema SQLite legado.

### Corrigido & Melhorado
- **Dashboard & Menu Lateral:**
  - Remoção de logomarcas duplicadas no Dashboard (mantendo apenas uma logo centralizada com fundo transparente) e aplicação de desfoque moderado na imagem de fundo para preservar a privacidade dos leitores.
  - Renomeação dos botões laterais **"Incluir Livro"** → **"Livros"** e **"Incluir Leitores"** → **"Leitores"**, e do card **"Membros Ativos"** → **"Leitores Ativos"**.
- **Pesquisa e Cadastro de Livros:**
  - Novos filtros combinados na tela **Pesquisar** por *Tipo de Item*, *Idioma*, *Gênero*, *Somente disponíveis*, *Título*, *ISBN*, *CDD*, *Autor*, *Editora*, *Tombo* e *ID*.
  - Botão **Ver Registros** operacional no módulo de livros e substituição dos ícones de olho em emoji por glifos de `Segoe Fluent Icons`.
- **Modal "Selecionar / Gerenciar Autores" Escalável:** Janela ampliada (`840×650`) com tabela exibindo Código, Nome e Cutter, ações realocadas para a barra inferior e carregamento sob demanda (inicia vazia para não sobrecarregar com centenas de autores, filtra em tempo real por **Nome, Cutter ou ID** e lista todos ao clicar no botão azul **`Buscar`**).
- **Correção de Fuso Horário em Empréstimos:** Conversão correta de timestamps UTC do banco para horário local na listagem e resumo de empréstimos.
- **Empacotamento Windows Self-Contained:** Ajuste do fluxo de publicação para gerar binários `Release` autossuficientes (`win-x64`, `.NET 10` e `Windows App SDK` embutidos) prontos para instalação em máquinas limpas.

## [2.2.0] - 2026-11-06
### Adicionado
- **Submodal de Seleção e Edição de Leitores (Novo Empréstimo):** Substituição do dropdown simples por uma janela modal dedicada com busca dinâmica por **Nome**, **CPF**, **E-mail**, **Telefone** ou **ID**. Inclui bloqueio visual e funcional para leitores com status *Bloqueado* ou inativos, além de botão **Editar** integrado para corrigir dados cadastrais durante o atendimento.
- **Submodal de Seleção de Livro e Exemplar Físico (Novo Empréstimo):** Fluxo de seleção em duas etapas onde o operador busca o livro (por Título, Autor, Editora ou ID) e escolhe especificamente qual cópia física (`RegistrationNumber`) será emprestada, exibindo exclusivamente exemplares com status **Disponível**.
- **Expansão dos Filtros de Pesquisa de Livros:** Adicionados os seletores de filtro por **Autor**, **Editora** e **Gênero** tanto na tela **Pesquisar** quanto na barra de busca da aba **Livros** (complementando *Título* e *ID*).

### Corrigido & Melhorado
- **Reorganização Ergonométrica das Telas (UX):** Movimentação das barras de botões de ação (`+ Incluir`, `Editar`, `Ativar/Inativar`, `Prorrogar`, `Devolver`, `Excluir`) do topo para a parte inferior — posicionadas imediatamente acima da barra de pesquisa — nas abas **Livros**, **Leitores** e **Empréstimos**, ampliando significativamente a área vertical das grades de visualização.
- **Barra de Pesquisa Compacta:** Ajuste na largura do campo de digitação (`Entry`) e aproximação do botão **Pesquisar** logo ao lado direito do campo nas abas de busca e listagem, reduzindo o deslocamento do mouse.
- **Validação Rigorosa de E-mail:** Endurecimento das regras de validação no cadastro e edição de leitores e usuários para bloquear endereços e extensões de domínio malformadas (ex.: `.cokm`), exibindo o alerta de validação na interface.
- **Ícone da Barra Lateral:** Correção do glifo de lupa no botão **Pesquisar** da *Sidebar*, alinhando-o ao padrão visual dos demais ícones do menu.
- **Limpeza de Código (Front-end):** Remoção de comentários residuais de desenvolvimento nos arquivos `.cs` e `.xaml` do projeto `WestmarchBook.Desktop`.

## [2.1.5] - 2026-11-06
### Corrigido & Melhorado
- **Performance de Consultas e Banco de Dados (EF Core / SQLite):**
  - **Eliminação de *N+1 Queries* em Empréstimos:** Otimizada a verificação de leitores inadimplentes em `LoadRentsAsync`, reutilizando a navegação `Reader` já carregada em memória e eliminando consultas repetidas por registro no banco.
  - **Prevenção de Explosão Cartesiana:** Adicionado `.AsSplitQuery()` nas consultas de livros (`GetAllActive` e `GetById`) que carregam múltiplos autores e exemplares simultaneamente, além de `.AsNoTracking()` em consultas de leitura de autores.
  - **Cache de Serialização JSON:** `JsonOptionsHelper.Default` convertido para instância estática somente-leitura (`static readonly`), evitando recriações contínuas do `JsonSerializerOptions` e reduzindo alocação de CPU/GC na leitura de gêneros.
- **Fluidez da Interface e Gestão de Memória (.NET MAUI):**
  - **Mapeamento Assíncrono Fora da UI Thread:** A construção e formatação das listas de Livros, Leitores e Empréstimos agora ocorrem em segundo plano antes da atualização visual, eliminando travamentos na navegação entre abas.
  - **Correção de Vazamento de Memória (*Memory Leak*):** Implementado `IDisposable` na `MainViewModel` para encerrar adequadamente o `PeriodicTimer` do relógio da barra de status ao trocar de sessão via atalho `F2`, além de cachear o `Brush` inativo da barra lateral.
  - **Inicialização e Recargas Otimizadas:** Removidas verificações redundantes de criação do banco SQLite no startup (`App.xaml.cs`) e chamadas duplicadas de recarga da lista de leitores após operações de empréstimo.
- **Consistência Transacional na Troca de Senha:** Injetado `IUnitOfWork` em `ChangePasswordUseCase` com chamada explícita a `Commit()`, garantindo que a alteração de senha seja persistida diretamente na camada de aplicação.
- **Ajuste Visual em Seletores de Empréstimo:** Corrigido o dimensionamento vertical e espaçamento do seletor (`Picker`) de *Exemplar Disponível*, impedindo que o texto selecionado fique cortado.

## [2.1.4] - 2026-11-05
### Corrigido & Melhorado
- **Tratamento de Erros e Validação no Login:** Eliminação do alerta genérico `"Erro desconhecido."` ao submeter campos vazios. O fluxo no cliente Desktop agora desserializa corretamente o payload de exceções do backend (`ErrorOnValidationException`), exibindo mensagens claras e precisas enviadas pela API (ex: obrigatoriedade da senha).
- **Atalho F2 e Reutilização de Janela:** Removido o badge visual flutuante (KeyTip nativo do WinUI 3) que surgia sobre a tela. A execução do atalho global `F2` agora reaproveita a tela oficial de autenticação da instituição para bloqueio e troca de operador, eliminando a janela genérica duplicada.
- **Limpeza de Estado em Modais (Form Reset):**
  - **Inclusão de Empréstimos:** Correção da retenção de dados da última operação. A modal agora sempre inicializa limpa, com os seletores de leitor e exemplar desmarcados (`null`) e placeholders adequados.
  - **Inclusão de Livros:** Os campos de seleção de Editora e Gênero deixaram de vir pré-preenchidos com o primeiro item da lista, iniciando vazios com os textos de instrução padrão.
- **Renderização e Clipping de Pickers:** Correção de espaçamentos e dimensionamento vertical nos seletores de Gênero e Editora, resolvendo o corte visual da linha de texto quando um item era selecionado.
- **Padronização Terminológica (Editora):** Adequação do vocabulário técnico e visual de *Publicadora* para **Editora** nas telas de cadastro, listagens e seletores, alinhando a interface aos padrões do mercado bibliotecário.
- **Ordenação na Busca de Leitores:** Aplicação de ordenação padrão crescente por identificador único (`ID ASC`) na consulta e renderização da grade de leitores.
- **Navegação Segura:** Padronização do botão **"Voltar"** em todas as submodais de cadastro e edição, garantindo o cancelamento limpo da ação sem retenção de estado na tela pai.

### Adicionado
- **Submodal de Gestão de Autores (N:N):** Substituição do dropdown simples por uma interface modal dedicada com listagem, busca com filtro dinâmico e suporte a múltiplos autores por obra, além de ações diretas para incluir, editar e excluir registros de autores.

## [2.1.3] - 2026-11-05
### Adicionado
- **Nova Identidade Visual e Dashboard:** Redesign visual completo baseado nas cores oficiais azul e branco da Biblioteca Comunitária Filarmônica 30 de Junho. Inclusão da logomarca centralizada em alta resolução e barra lateral (*Sidebar*) escura com ícones amplos inspirados na usabilidade e fluidez do Docker Desktop.
- **Painel de Métricas Operacionais:** Dashboard inicial com 5 cards dinâmicos estruturados: *Total de Livros*, *Membros Ativos*, *Empréstimos Próximos ao Vencimento* (próximos 7 dias), *Empréstimos Vencidos* e *Leitores Bloqueados*.
- **Barra de Status (Status Bar):** Faixa de rodapé com monitoramento em tempo real contendo dados de conexão (`Servidor: 127.0.0.1`, nome da base de dados, usuário logado em caixa alta), exibição da versão `v.2.1.3` e relógio dinâmico à direita.
- **Navegação Inteligente por Foco (Enter):** Suporte global à navegação por teclado nos formulários (Login, Leitores, Livros e Pesquisa), permitindo transição contínua entre campos e disparo de ações automáticas ao pressionar a tecla `Enter`.
- **Módulo de Pesquisa com Filtros:** Nova tela de busca com seleção via seletores circulares (*RadioButtons*) por Nome ou ID, exibição categorizada de metadados/gênero e listagem modal de exemplares físicos com indicadores de disponibilidade por número de registro.
- **Empacotamento e Distribuição Standalone:** Configuração de publicação nativa via CLI (`net10.0-windows10.0.19041.0`, `self-contained`, sem empacotamento MSIX) e criação do script Inno Setup para geração do instalador executável `Instalador_Biblioteca_Filarmonica.exe`.

### Corrigido & Melhorado
- **Customização e Controle de Janelas:** Implementação de *Custom TitleBar* com o título centralizado `"USO EXCLUSIVO DA FILARMÔNICA 30 DE JUNHO"`, com bloqueio do botão nativo de maximizar/redimensionar (mantendo dimensões fixas com apenas minimizar e fechar).
- **Proteção e Encerramento Seguro:** Remoção do botão "X" nativo da tela de autenticação e interceptação do evento de fechamento da janela principal e de login, exigindo confirmação explícita do usuário (*"Deseja realmente sair do sistema?"*) antes de finalizar o processo.
- **Módulo de Empréstimos (Backend):** Conclusão das regras de negócio, contratos de repositório, validadores assíncronos e casos de uso para o fluxo de aluguel e retenção de leitores em atraso.

## [1.1.3] - 2026-10-30
### Adicionado
- **Cadastro de Exemplares Físicos:** Adicionada a entidade de domínio BookCopy e relacionamento 1:N com Book, permitindo o registro de múltiplos números de registro (RegistrationNumber) e controle de status (CopyStatus) para cada cópia física de uma mesma obra.
- **Submodal de Inclusão de Cópias (MAUI):** Nova interface interativa para inclusão sequencial de exemplares no cadastro de livros, com validações de unicidade, contador de cópias e feedback visual imediato.
- **Consultas Globais de Autores e Livros:** Implementação dos casos de uso e contratos de repositório GetAllAuthorsUseCase e GetAllBooksUseCase.

### Corrigido & Melhorado
- **Fluxo de Inicialização e Telas:** O sistema agora inicializa exclusivamente na tela de login (LoginWindow). A tela principal (MainWindow) só é instanciada e exibida maximizada após o primeiro login bem-sucedido, fechando a janela de autenticação de forma limpa.
- **Controle e Enquadramento de Janelas:** Bloqueio das opções de minimizar, maximizar e fechar livremente nas telas de diálogo (LoginWindow e RegisterWindow), forçando a interação com o formulário e padronizando as proporções e molduras em 440x640 px.
- **Reordenação e Renderização de Atalhos:** Atalhos principais da barra superior reorganizados na sequência lógica F2 (Senha/Trocar Usuário), F7 (Livros) e F9 (Leitores).
- **Correção Visual de Repintura (WinUI 3):** Resolução do problema onde botões, textos e rótulos de atalhos só apareciam após passar o mouse (hover); aplicação de estados visuais Normal explícitos e recalibração de espaçamentos para evitar cortes no DirectComposition.
- **Resiliência e Tratamento de Exceções:** Eliminação de NullReferenceException no retorno do cadastro de livros e de InvalidCastException durante atualizações da árvore visual nativa.
- **Estratégia de Migrações (MySQL vs SQLite):** Separação do provisionamento do banco de dados, mantendo MigrateAsync() para MySQL (Docker) e EnsureCreatedAsync() para o ambiente SQLite standalone empacotado.

## [1.1.0] - 2026-10-29
### Corrigido & Melhorado
- **Armazenamento Local:** Migração do banco SQLite para `%LocalAppData%\WestmarchBook`, eliminando erros de permissão (`Read-only database`) em `Program Files`.
- **Persistência de Livros:** Correção no fluxo de edição (`SaveBook`), garantindo gravação real no banco.
- **Validação de Leitores:** Adicionada validação de duplicidade de CPF e E-mail.
- **Arquitetura MAUI:** Divisão do `MainViewModel` em ViewModels especializadas.
