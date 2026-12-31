# Relatório LC.01F — Preparação técnica dos sprites

Data: 30/12/2026  
Projeto: Little Companions — Inspire Lab Studios  
Resultado: **pacote técnico preparado; aguardando validação visual no Windows e aprovação do diretor.**

## Escopo e resultado

Extração técnica das folhas já aprovadas, sem gerar uma nova identidade ou alterar os arquivos originais. Padronização com preservação do canal alpha, recorte manual ajustado por pose e escala por sequência. Pivô comum escolhido em (144,252), canvas 288×288.

| Personagem | Repouso | Movimento | Trabalho | Saudação | Sono | Extra | Total |
|---|---:|---:|---:|---:|---:|---:|---:|
| Lume | 5 | 7 | 5 | 2 | 2 | 0 | 21 |
| Ponto | 4 | 4 | 5 | 5 | 4 | 3 (construção) | 25 |
| Gemi | 4 | 5 | 5 | 5 | 4 | 5 (descoberta) | 28 |
| Alísio | 6 | 6 | 6 | 4 | 4 | 0 | 26 |
| **Total** | **19** | **22** | **21** | **16** | **14** | **8** | **100** |

22 sequências, 20 essenciais e 2 adicionais. Todas descritas em manifest.json.

## Evidências

| Verificação | Resultado |
|---|---|
| 100 arquivos PNG decodificáveis | PASS |
| Dimensões 288×288 e alpha presente | PASS |
| Quadros com conteúdo visível e fundo transparente | PASS |
| Pixels alpha >=16 na borda externa do canvas | 0 — PASS |
| Estados essenciais e duração positiva de todos os quadros | PASS |
| Preservação das quatro fontes por SHA-256 | PASS |
| Inspeção das pranchas de contato | Realizada, recortes refinados |
| Lógica da prévia HTML (DOM simulado) | PASS: carregamento lógico, estados, pausa, sono, saudação, escala e tema |
| Reprodução visual em navegador real | PENDENTE — Chromium não executável no ambiente |
| Integração nativa e medidas de CPU/GPU/memória | PENDENTE — depende de teste no Windows |

A validação automatizada registrou 315 verificações unitárias de integridade/lógica — não são 315 testes de jogabilidade. Consultar qa/validacao.json. O mapa de recortes está em qa/crop-map.json.

## Limitações e decisões de preparação

- A arte original foi preservada integralmente em references/. Somente as cópias de trabalho foram recortadas e redimensionadas para uso como sprites.
- O brilho e a poeira próximos às divisões da folha podem apresentar pequenos cortes, especialmente em estados de voo. Pequenas variações de volume, perspectiva e poses permanecem. Ainda é necessário avaliar o ritmo e a legibilidade em tamanho real, com fundo claro e escuro.
- As durações, a escala proposta e o pivô foram definidos nesta preparação para facilitar a integração; não são escolhas definitivas de direção artística nem medições.
- A prévia permite abrir os quadros localmente no navegador e testar estados, mas não é um desktop pet executável.
- Os quatro mascotes ainda não foram conectados aos aplicativos. Nenhuma captura de conteúdo do usuário ou API externa foi implementada.
- Não foram alterados o projeto local, o Probe.exe ou o STATUS.md do Windows. O bloqueio do Tauri permanece conforme os relatórios anteriores.

## Recomendação

Validar PREVIA_ANIMACOES.html manualmente (principalmente move, sleep e click), aprovar a escala percebida e então autorizar LC.02A: prova nativa com as quatro imagens. Preservar o Probe existente e não instalar dependências nesta próxima etapa.
