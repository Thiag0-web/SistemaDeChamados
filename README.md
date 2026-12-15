# Sistema de Chamados de Suporte Técnico

Projeto final da disciplina **Clean Code e Padrões de Projeto**, desenvolvido em **C# (.NET 8)** com arquitetura em camadas, aplicando práticas de **Clean Code**, **Princípios SOLID** e **Padrões de Projeto GoF**.

---

## Sobre o Projeto (Estudo de Caso)

Em órgãos públicos, como secretarias de saúde, solicitações de suporte técnico frequentemente chegam por canais informais (ligações, mensagens e conversas presenciais), gerando chamados esquecidos, falta de histórico e dificuldade para priorizar demandas críticas — como um computador parado em uma unidade de atendimento a pacientes.

Este sistema centraliza a gestão de chamados de TI permitindo:
- **Abertura de chamados** com validação de título, descrição, solicitante e unidade de saúde;
- **Triagem automática por IA** (via adaptador) para classificar a urgência (`Baixa`, `Media`, `Alta` ou `Critica`) e estimar o tempo de resolução em horas;
- **Fila priorizada automaticamente** pela urgência e ordem de abertura;
- **Registro de histórico de atendimento** pelos técnicos até o encerramento;
- **Notificações automáticas** a cada mudança de status (`Aberto`, `EmAtendimento`, `Encerrado`).

---

## Tecnologias Utilizadas

- **Linguagem:** C#
- **Plataforma:** .NET 8 SDK
- **Interfaces:** Aplicação Console (`ConsoleApp`) e Interface Gráfica Desktop em Windows Forms (`DesktopApp`)

---

## Arquitetura em Camadas e Estrutura do Repositório

A solução foi organizada em camadas desacopladas para isolar as regras de negócio de detalhes técnicos e interface:

```text
SistemaDeChamados/
├── SistemaDeChamados.sln
├── README.md
└── src/
    ├── SistemaDeChamados.Domain/          # Entidades, Value Objects, Enums, Interfaces e regras puras
    ├── SistemaDeChamados.Application/     # Orquestração dos casos de uso (ChamadoAppService)
    ├── SistemaDeChamados.Infrastructure/  # Repositório em memória, Adapter de IA e Observer Push
    ├── SistemaDeChamados.ConsoleApp/      # Execução via terminal (demonstração do fluxo completo)
    └── SistemaDeChamados.DesktopApp/      # Interface gráfica Windows Forms (MainForm e Observer de tela)
```

---

## Princípios e Padrões Aplicados

### Clean Code
- Nomes significativos alinhados ao domínio (`ChamadoAppService`, `NivelUrgencia`, `PriorizacaoPorUrgenciaIaStrategy`);
- Funções pequenas, focadas em responsabilidade única e com no máximo 2 parâmetros nos métodos de negócio (encapsulados em Objetos de Valor como `ChamadoInformacoes` e `AtualizacaoAtendimentoInformacoes`);
- Código sem duplicação, sem estruturas condicionais aninhadas e livre de comentários desnecessários.

### Princípios SOLID
- **SRP:** Separação clara entre `Chamado` (regras da entidade), `ChamadoAppService` (orquestração) e `InMemoryChamadoRepository` (persistência);
- **OCP & LSP:** Novas estratégias de ordenação, repositórios ou adaptadores de IA podem ser adicionados sem alterar o núcleo existente;
- **ISP & DIP:** Contratos segregados no Domínio (`IChamadoRepository`, `IChamadoBuilder`, `IClassificadorIaAdapter`, `IPriorizacaoChamadoStrategy`, `INotificacaoObserver`), dos quais a camada de Aplicação depende por abstração.

### Padrões de Projeto GoF
| Categoria | Padrão | Contrato e Implementação |
| :--- | :--- | :--- |
| **Criacional** | **Builder** | `IChamadoBuilder` e `ChamadoBuilder` |
| **Estrutural** | **Adapter** | `IClassificadorIaAdapter` e `IaClassificadorAdapter` |
| **Comportamental** | **Strategy** | `IPriorizacaoChamadoStrategy` e `PriorizacaoPorUrgenciaIaStrategy` |
| **Comportamental** | **Observer** | `INotificacaoObserver`, `NotificacaoPushObserver` e `NotificacaoTelaObserver` |

*(Padrão arquitetural complementar: **Repository** com `IChamadoRepository` e `InMemoryChamadoRepository`.)*

---

## Como Executar o Projeto

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.

### 1. Pelo Terminal (ConsoleApp)
Na raiz do repositório, execute:

```bash
dotnet build
dotnet run --project src/SistemaDeChamados.ConsoleApp
```

### 2. Interface Gráfica (DesktopApp — Windows)
Para rodar a versão com interface visual (Windows Forms), execute no Windows:

```bash
dotnet run --project src/SistemaDeChamados.DesktopApp
```
*(Ou abra o arquivo `SistemaDeChamados.sln` no Visual Studio, defina `SistemaDeChamados.DesktopApp` ou `SistemaDeChamados.ConsoleApp` como projeto de inicialização e pressione **F5**.)*

---

## Uso de Ferramentas de IA

Em conformidade com as diretrizes da disciplina, este projeto contou com o apoio das ferramentas **Gemini** e **Gemini Notebook** para revisão arquitetural, apoio na estruturação em camadas e documentação. Todo o código-fonte foi revisado, compilado e validado quanto às rubricas de Clean Code, SOLID e Padrões GoF.

---

**Autor:** Thiago Oliveira da Rocha
