# LC.04A.3 — Validação simulada das associações

31/12/2026 · Inspire Lab Studios

**Resultado — 212 verificações aprovadas, nenhuma falha.** O modelo isolado registra pedidos em memória. Nenhum aplicativo associado foi aberto. Os resultados avaliam a proposta da LC.04A.2 e não certificam o executável detectado pelo Kaspersky.

| Mascote | Destino representado | Verificações aprovadas |
| --- | --- | ---: |
| Lume | ChatGPT e site oficial | 54/54 |
| Ponto | Codex fictício com entrada exclusiva | 52/52 |
| Gemi | Gemini e site oficial | 54/54 |
| Alísio | Antigravity fictício | 52/52 |

## Decisões exercitadas

- Ações explícitas de abrir pelo menu e duplo clique confirmado geraram um pedido para o destino correto. Clique simples, arraste, cancelamento, gesto social, abertura do menu e inicialização geraram zero.
- A janela de 1.600 ms por mascote foi herdada da proposta anterior. Repetições aos 10 e 1.599 ms foram bloqueadas. Um novo pedido aos 1.600 ms foi aceito.
- Configuração malformada, chaves repetidas, caminhos, atalhos, argumentos, protocolos livres, troca de editor, produto incorreto e entrada compartilhada foram bloqueados. O modelo exige nova confirmação após perder a identidade autorizada.
- Na ausência do aplicativo, a opção web só foi aceita para Lume e Gemi, após confirmação e novo gesto. Foram comparados os endereços completos, sem navegação.
- A preferência carregada do JSON não equivale a consentimento. Por decisão conservadora do modelo, cada reinício exige reconfirmação. Restaurar pela bandeja na mesma sessão revalida sem abrir.

## Evidências e limites

Em LC.04A.3 ficam simulacao.py, validar.py e resultados.csv. A planilha CSV registra cenário, expectativa, resultado e pedidos acumulados por sequência. Repetir com `python -B validar.py` nessa pasta. O teste usa apenas a biblioteca padrão e grava o CSV local.

Identidades, assinaturas, horários e gestos são entradas fictícias. Não foram testados o mouse físico, a validação de assinatura do Windows, a persistência real por usuário ou a abertura de aplicativos. Os testes não importam a LC.04A. A LC.03B segue preservada. O incidente permanece inconclusivo.

**Decisão pendente** — revisar os resultados e a política de reconfirmação. Antes de considerar testes reais, tratar o incidente com o suporte do fabricante e obter autorização específica do diretor. Nenhuma recompilação ou envio de arquivos nesta etapa.
