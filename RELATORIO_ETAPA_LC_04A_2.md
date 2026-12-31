# LC.04A.2 — Plano de segurança para os atalhos

31/12/2026 · Inspire Lab Studios · Little Companions

**Decisão proposta ao diretor** — preservar a LC.03B e validar as regras de associação em testes isolados antes de considerar qualquer abertura real. Esta etapa é exclusivamente documental.

## Evidências e limites

- O CSV de 30/12 registrou HEUR:Trojan.Win32.Generic às 18h31 no executável da LC.04A. Às 19h18min39s, a verificação informou ausência de ameaças ativas. O CSV não identifica a destinação do arquivo nem demonstra falso positivo.
- Em 31/12, o executável da LC.04A continuava ausente. O hash SHA-256 da LC.03B coincide com o registro anterior, BEEA5160044061C647979A0467BFC2D432C11ADEA23BDBF6D290BE68BCE1AD3B. Esse hash identifica somente a versão anterior.
- A auditoria LC.04A.1 encontrou mudanças em Companions.cs e testar.ps1 e dois arquivos novos, Destinations.cs e LinkTests.cs. Não encontrou indício direto de coleta de credenciais. A correspondência entre o código disponível e o binário detectado não pôde ser comprovada. A causa da detecção permanece aberta.

## Decisões de projeto propostas

1. Separar o gesto, a associação e a abertura. Somente o menu ou o duplo clique confirmado podem gerar um pedido. Saudação, arraste, animação social, inicialização e restauração da bandeja nunca geram pedidos.
2. Gravar por usuário apenas o identificador do mascote e uma opção permitida para ele. Ignorar caminhos, argumentos, URLs livres e protocolos vindos do JSON. Ausência, alteração inválida ou erro de leitura desativam a associação afetada até nova escolha. Um valor válido em JSON não comprova a intenção do usuário.
3. Preservar a configuração manual por seleção de destinos verificados. Mostrar o nome e o destino antes da confirmação. Não executar arquivos escolhidos apenas pela extensão nem aceitar atalhos pelo nome. Um arquivo .lnk pode incluir argumentos. Na primeira versão excluir atalhos genéricos e executáveis arbitrários.
4. Para aplicativos locais, exigir identidade verificada do pacote e editor esperado ou assinatura válida do fornecedor e produto correspondente. Revalidar antes de abrir. Divergência, troca de fornecedor ou associação ambígua exige nova confirmação. Não solicitar elevação.
5. Manter testes e diagnósticos fora do executável distribuído. Nos testes, substituir o componente de abertura por um contador local de pedidos. Não gravar dados de sessão, conteúdo das janelas ou histórico de navegação.

## Contrato por mascote

| Mascote | Destino elegível após validação | Se indisponível |
| --- | --- | --- |
| Lume | ChatGPT instalado com identidade confirmada | Oferecer https://chatgpt.com/ por escolha explícita |
| Ponto | Codex com destino próprio confirmado | Manter desativado. O registro codex: pelo pacote ChatGPT não comprova uma tela distinta |
| Gemi | Gemini instalado, se identificado e verificado | Oferecer https://gemini.google.com/ por escolha explícita |
| Alísio | Antigravity com produto e fornecedor verificados | Solicitar configuração. O nome do atalho não basta |

Nenhuma troca automática de aplicativo por navegador. No modo web, aceitar somente o endereço fixo correspondente, sem anexar parâmetros, conversas ou arquivos.

## LC.04A.3 proposta — critérios de aceite

| Cenário simulado | Resultado exigido |
| --- | --- |
| Clique simples, arraste, clique cancelado, estado social | Zero pedidos de abertura |
| Duplo clique ou menu em associação válida | Um pedido para o mascote correto. Repetição imediata não duplica |
| Configuração inválida, destino removido, editor divergente ou caminho livre | Zero pedidos e aviso específico |
| Codex apontando para a mesma entrada do ChatGPT | Bloquear a associação ambígua |
| Aplicativo ausente com alternativa web | Nenhum pedido antes de confirmação. Após escolha, somente o endereço previsto |
| Reinício, restauração ou alteração de preferência | Revalidar sem abrir nada |

Registrar resultado por cenário e por mascote. Só propor testes reais após revisão das evidências, avaliação do incidente e nova aprovação do diretor. Uma nova detecção interrompe a validação. Manter o antivírus ativo, sem exceções ou restauração do arquivo sinalizado.

## Consulta opcional ao fabricante

Rascunho para o [suporte brasileiro do Kaspersky](https://support.kaspersky.com.br/b2c/br). Nenhum chamado ou arquivo foi enviado.

> Em 30/12/2026 às 18h31, o Kaspersky Premium detectou HEUR:Trojan.Win32.Generic em LittleCompanions.exe, compilação local de um aplicativo experimental para Windows. Solicitei desinfecção e reiniciei. A verificação das 19h18min39s indicou ausência de ameaças ativas. O executável não está mais na pasta. Como posso confirmar a ação aplicada ao arquivo e solicitar revisão da detecção a partir dos registros disponíveis, sem restaurá-lo?

Antes de compartilhar qualquer registro, remover nome de usuário, nome do computador e caminhos pessoais. Não enviar o hash da LC.03B como se fosse o arquivo detectado.

Referência técnica — [Microsoft, argumentos armazenados em atalhos do Windows](https://learn.microsoft.com/en-us/windows/win32/api/shobjidl_core/nf-shobjidl_core-ishelllinkw-getarguments).
