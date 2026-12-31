# Little Companions — LC.00B

30/12/2026 · Inspire Lab Studios · Windows

**Parecer — viável com condições.** Recomendo testar Tauri 2, TypeScript e PixiJS 8. O principal risco é permitir cliques no desktop entre personagens sem perder o primeiro clique em um mascote. A compilação local ainda depende da confirmação das ferramentas abaixo.

## Evidências locais

Foram lidos os quatro documentos da LC.00A, únicos itens na pasta. As consultas refletem a sessão restrita do agente. Uma ferramenta ausente nessa sessão pode existir em outro perfil ou terminal.

| Verificação | Resultado observado |
| --- | --- |
| Sistema | Windows NT 10.0.26300, 64 bits. |
| Frontend | node --version retornou v26.13.1 e npm.cmd --version retornou 11.20.0. Sem manifesto local. tsc e cargo-tauri ausentes do PATH. Preferir ferramentas locais do projeto. |
| Rust | Get-Command não encontrou rustup, rustc ou cargo. Também não foi encontrado cargo.exe em ~/.cargo/bin. Confirmar ou instalar Rust estável para MSVC com Cargo. |
| C++ | vswhere encontrou Visual Studio 18 BuildTools com VC.Tools.x86.x64. cl.exe e link.exe presentes para x64. Compilação não testada. |
| Windows SDK | Registro Windows Kits aponta para Windows Kits/10 e lista 10.0.26100.0. Diretório Lib ausente na raiz indicada. Windows.h e kernel32.lib x64 não encontrados nos locais esperados. Confirmar SDK completo no host antes de instalar ou reparar. |
| WebView2 | Registro EdgeUpdate/Clients aponta Microsoft Edge WebView2 Runtime 159.0.4402.78. Inicialização e aceleração gráfica não testadas. |
| Tela | Windows Forms informou 1280 × 720 e área útil 1280 × 672 na sessão. AppliedDPI registrado em 120, equivalente a 125%. Esses dados não comprovam a resolução física ou escala ativa de cada monitor. |

## Arquitetura recomendada para o MVP

Uma janela Tauri compacta, uma WebView2 e um canvas PixiJS com WebGL. Usar TypeScript com Vite para empacotar o frontend, sem framework de interface adicional. Dependências previstas incluem CLI e API Tauri 2, crates tauri e tauri-build, TypeScript, Vite e pixi.js 8. Fixar versões compatíveis ao preparar a prova. A compatibilidade é arquitetural, sem build validado.

Cada personagem mantém posição, animação e destino próprios. Compartilhar relógio e renderizador reduz a duplicação de recursos. Começar com deslocamento independente em uma faixa junto à barra. Essa hipótese limita o alcance inicial e deve ser aprovada. O Rust recebe apenas um dos três identificadores permitidos e resolve o destino localmente. Sem serviços pagos.

## Matriz de viabilidade documental

Nenhum comportamento gráfico ou de abertura foi executado nesta etapa.

| Recurso | Parecer e teste decisivo |
| --- | --- |
| Transparência e ausência de bordas | Tauri oferece transparent e decorations. Usar fundo transparente também no HTML e backgroundAlpha zero no PixiJS. Verificar halos, sombras e fundo opaco no WebView2. |
| Sobreposição | alwaysOnTop permite propor uma janela flutuante acima de outras janelas comuns. Não equivale a fixar personagens apenas no papel de parede. Conferir foco e comportamento ao mostrar a área de trabalho. |
| Cliques no vazio | Risco alto. setIgnoreCursorEvents afeta a janela inteira. hitArea do PixiJS só seleciona objetos dentro da cena. Testar primeiro uma região nativa do Windows com SetWindowRgn, união dos contornos simplificados dos três corpos. O recorte também limita o desenho e pode cortar o brilho de Lume. Verificar o resultado com WebView2, inclusive durante o movimento. |
| Alternativa se o recorte falhar | Alternar a captura da janela conforme posição global do cursor e áreas interativas. Medir custo da consulta e cliques rápidos perdidos. Evitar essa complexidade até comprovar o impedimento. |
| Interação | Usar eventos de ponteiro e hitArea por personagem. Conferir que um clique aciona um único destino, inclusive quando os personagens se cruzam. |
| Barra de tarefas | Para caminhar logo acima da barra, usar a borda da workArea do monitor. Desenhar literalmente sobre a barra depende da ordem das janelas do sistema e segue incerto. Validar com ocultação automática e ícones clicáveis. |
| Escala e resolução | Converter coordenadas físicas com scaleFactor e recalcular posição e recorte após mudanças de monitor ou DPI. Testar 100%, 125% e 150%, inclusive com origem negativa em tela secundária quando disponível. |
| Consumo | Ainda desconhecido. Limitar animação a 30 FPS em movimento e 10 FPS em repouso como ponto de partida. Suspender renderização quando oculta. Medir também o custo de atualizar o recorte. |

## Destinos encontrados

| Destino | Evidência de Get-StartApps | Pendência |
| --- | --- | --- |
| ChatGPT | ChatGPT associado a OpenAI.Codex_2p2nqsd0c76g0!App | Confirmar a tela aberta por essa entrada. |
| Codex | Nenhuma entrada com nome Codex. O mesmo pacote também expõe Skydive, com sufixo !Skydive. | Identificar uma rota distinta e documentada. Não atribuir Skydive ao Codex por inferência. |
| Antigravity | Antigravity associado a electron.app.Antigravity | Confirmar o atalho resolvido pelo Windows e sua ativação. |

Get-AppxPackage retornou acesso negado. Os nomes do menu são evidências de registro, sem garantia de inicialização. Testar cada destino fechado, já aberto e indisponível. Evitar duplicatas e exibir aviso se faltar destino. Não substituir automaticamente por um navegador.

## Decisão solicitada para LC.00C

1. Aprovar a prova limitada à faixa junto à barra. Reconfirmar Rust e SDK no host e obter autorização específica antes de instalar componentes ausentes ou dependências do projeto.
2. Com o ambiente pronto, usar três formas geométricas provisórias. Exigir 20 cliques no vazio chegando à janela inferior e 20 nos corpos sem perdas ou duplicações, incluindo movimento. Confirmar separadamente os três destinos.
3. Medir em build de produção por 60 segundos por estado, após aquecimento, com app fechado, em repouso, em movimento e oculto. Registrar CPU, GPU e memória privada do aplicativo e dos processos WebView2 associados. Comparar com a linha de base antes de definir orçamento ou aprovar a arquitetura.

LC.00C permanece pendente. Não houve instalação, geração de arte, inicialização do projeto ou implementação.

## Referências oficiais consultadas

- [Pré-requisitos Tauri](https://v2.tauri.app/start/prerequisites/), [configuração](https://v2.tauri.app/reference/config/) e [janelas e monitores](https://v2.tauri.app/reference/javascript/api/namespacewindow/)
- [Aplicação PixiJS](https://pixijs.com/8.x/guides/components/application) e [eventos](https://pixijs.com/8.x/guides/components/events)
- [Microsoft — SetWindowRgn](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowrgn)
