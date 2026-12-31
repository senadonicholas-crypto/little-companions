# Little Companions — LC.00C

30/12/2026 · Inspire Lab Studios · Prova nativa aprovada · Tauri bloqueado

## Encerramento da validação nativa

O diretor do projeto executou os sete testes manuais de `poc/Probe.exe` e aprovou todos. Os resultados abaixo registram seu relato.

| Teste manual | Resultado |
| --- | --- |
| Exibição correta dos três quadrados | Aprovado |
| Movimento independente | Aprovado |
| Clique nos quadrados | Aprovado |
| Clique nos espaços entre os quadrados | Aprovado |
| Uso de outros aplicativos sem interferência | Aprovado |
| Ausência de travamentos durante o teste | Aprovado |
| Encerramento normal | Aprovado |

**Resultado final nativo — 7/7.** Preservar o executável aprovado. A validação integrada de Tauri e WebView2 permanece bloqueada. O diretor suspendeu novas tentativas de instalação.

**A janela compacta passou no teste nativo de seleção de pontos. A arquitetura completa ainda precisa de validação.** Mantivemos a proposta de uma janela compartilhada. O executável auxiliar isola a região clicável do Windows e não substitui a integração com Tauri.

## Preparação e bloqueio

Os cinco documentos foram consultados. O usuário aprovou LC.00A, LC.00B e a instalação das ferramentas e dependências. Alterações restritas ao Little Companions.

- Node 26.13.1, npm 11.20.0, WebView2 159.0.4402.78 e Visual Studio 18 BuildTools presentes.
- Get-Command não localizou rustup, rustc ou cargo. Sem binários no diretório padrão. Na raiz registrada de Windows Kits/10 faltaram Windows.h, kernel32.lib x64, ucrt.lib x64 e rc.exe. A sessão não permite concluir se existem em outra instalação.
- A resolução de nomes falhou para static.rust-lang.org, index.crates.io, developer.microsoft.com e registry.npmjs.org. O npm retornou ENOTFOUND e a instalação offline retornou ENOTCACHED. Não foram instalados Rust, SDK ou Tauri.
- O cache do perfil continha arquivos de pacotes. A recuperação local em poc/cache.cjs verificou integridade pelo índice do cache e extraiu 27 pacotes sem scripts de instalação. TypeScript 5.9.3, Vite 7.3.8 e PixiJS 8.23.0 compilaram. Não há lockfile completo. Para uma instalação limpa, usar npm install com acesso ao registro.

## O que foi executado

| Verificação | Resultado | Evidência em poc |
| --- | --- | --- |
| Tipos e build | tsc e Vite saíram com código 0. Build repetido via npm run build | qa-build.txt e qa-npm.txt |
| Janela nativa | Probe.exe compilado com o compilador .NET do Windows. Janela sem bordas com três quadrados em movimento, junto ao limite inferior da área útil | Probe.cs |
| Região clicável | WindowFromPoint identificou 60/60 centros na janela superior e 60/60 pontos vazios na janela inferior do mesmo processo | qa-native.txt |
| Interação individual | Chamadas diretas ao manipulador registraram 20 eventos por forma. Sem injeção de cliques reais | qa-native.txt |
| Saída | Descarte automático confirmado. O diretor aprovou a saída manual sem especificar o comando utilizado | qa-native.txt e relato do diretor |

O teste mede qual janela o Windows seleciona. Não confirma composição visual transparente, entrega de cliques físicos a outro aplicativo, reprodução no WebView2 ou ausência de recorte nas bordas. O auxiliar usa pixels da área útil primária. O código Tauri calcula escala e região em pixels físicos. Troca de monitor, alteração de resolução, escalas e ocultação automática da barra continuam pendentes.

## Consumo exclusivo do auxiliar nativo

Medição em poc/qa-perf.txt. CPU em relação a um núcleo, calculada pelo tempo de processador dividido pelo intervalo. Memória privada ao final de cada período.

| Estado | Duração | CPU acumulada | CPU média | Memória privada |
| --- | ---: | ---: | ---: | ---: |
| Repouso | 60,01 s | 0,094 s | 0,16% | 21,35 MiB |
| Movimento | 60,04 s | 1,266 s | 2,11% | 24,49 MiB |

Execução contínua por dois minutos sem falha observada, com descarte confirmado. Sem amostra de GPU atribuível ao processo. Uma única execução curta não permite concluir estabilidade prolongada ou estimar o custo de Tauri e PixiJS.

## Execução manual

Na pasta do projeto, abra o PowerShell e execute abaixo.

```powershell
cd .\poc
.\Probe.exe
```

Clique em cada quadrado para alternar a cor. Após clicar, use Espaço para pausar ou retomar. Clique com o botão direito em uma forma ou pressione Esc com foco para sair. Para repetir os testes automáticos, use `.\Probe.exe qa` e `.\Probe.exe perf`. O segundo leva cerca de dois minutos.

## Retomada futura do Tauri, suspensa até nova orientação

Em sessão com downloads disponíveis, concluir a preparação de Rust estável MSVC, Cargo e Windows SDK x64. Na pasta poc, instalar a CLI com `cargo install tauri-cli --version "^2" --locked`, executar `npm install` e `npm run desktop`. O destino esperado é `src-tauri\target\release\lc00c.exe`. Esses comandos de integração ainda não foram validados.

Na versão Tauri, conferir 20 cliques por forma e 20 nos espaços sobre outro aplicativo, comparar 100%, 125% e 150%, testar saída e medir CPU, GPU e memória incluindo subprocessos WebView2. Verificar especialmente a sincronização entre o recorte nativo e a pintura PixiJS.
