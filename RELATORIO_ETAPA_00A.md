# Little Companions — Relatório da etapa 00A

30/12/2026 · Auditoria e estruturação documental

## Resultado da inspeção

A listagem inicial de `<projeto>`, incluindo itens ocultos, retornou zero entradas. Não havia código, recursos visuais, documentação, manifestos de dependências ou diretório local .git. A inspeção se limitou à pasta do projeto. A disponibilidade dos aplicativos e das ferramentas de desenvolvimento na máquina permanece desconhecida.

## Decisões registradas

- A primeira versão prevê três atalhos animados, um para ChatGPT, um para Codex e um para Antigravity.
- Tauri, TypeScript e PixiJS formam a proposta a avaliar. A escolha tecnológica continua aberta.
- AGENTS.md orienta o trabalho por etapas. PROJECT.md descreve a experiência e a proposta técnica. STATUS.md registra o andamento e a aprovação pendente.

O trabalho se limitou à criação desses três documentos e deste relatório. Não houve instalação, execução de comandos destrutivos ou implementação do aplicativo.

## Riscos a verificar

| Risco potencial | Verificação recomendada |
| --- | --- |
| A janela transparente pode bloquear cliques no desktop. | Verificar se as áreas vazias deixam o clique passar e se os três mascotes continuam clicáveis. |
| Cada aplicativo pode ter uma forma diferente de abertura. | Mapear os destinos no Windows e definir o comportamento para aplicativo fechado, aberto ou ausente. |
| Animações contínuas podem consumir recursos em segundo plano. | Planejar medições de CPU, GPU e memória com os três mascotes em repouso e em movimento. |

Esses riscos são hipóteses. Nenhum teste de execução foi realizado na etapa 00A.

## Próximo passo recomendado

**00B — Validação de viabilidade técnica. Pendente de aprovação.**

Após autorização, começar por uma análise documental dos recursos de janela, interação e abertura de aplicativos no Windows. Entregar uma matriz de viabilidade com evidências, dúvidas que exigem protótipo e recomendação sobre a combinação proposta. Apresentar o escopo de qualquer teste que exija instalação ou implementação antes de executá-lo.
