# Little Companions — LC.02A

30/12/2026 · Versão experimental nativa para Windows

## Execução

Abra LC.02A/LittleCompanions.exe. Mantenha a pasta assets na raiz. Clique em cada mascote para uma saudação individual. O botão direito sobre qualquer um encerra o grupo. Esc também funciona com foco. Roteiro em LC.02A/VALIDACAO_MANUAL.md.

## Implementação

Reutilizei WinForms, o temporizador, a área útil do monitor principal e os controles do Probe em uma compilação independente. A janela sem bordas usa UpdateLayeredWindow com transparência por pixel. Os quatro personagens ocupam faixas próprias para não se sobreporem. Cada um percorre seu ciclo com pausas, deslocamento horizontal, trabalho, sono e saudação. Ponto também constrói e Gemi descobre. Sono mantém a última pose até o despertar programado.

Os 100 PNGs são carregados uma vez. As 22 sequências usam os tempos do manifesto e o relógio monotônico. O movimento horizontal é independente dos quadros desenhados. Não há abertura de aplicativos, telemetria, Tauri ou IA.

## Inspeção visual

A prancha LC.02A/qa/poses.png usa as imagens do cache nativo. Mostra repouso em dois fundos, movimento, trabalho, sono e saudação. As proporções se mantêm e os quatro são distinguíveis na escala testada. A 150%, 112 px lógicos viraram 168 físicos. O pivô (144, 252) passou a (84, 147), três pixels acima do limite inferior da área útil.

- Alísio permanece reconhecível pelos olhos e contorno azul. O brilho e partes claras da cauda se perdem sobre branco. O salto da saudação altera a altura aparente.
- A marca isolada à esquerda de Gemi em sleep/04 permanece visível. A marca de Ponto em work/04 é discreta e não aparece na pose final da prancha. Conferir durante a animação em fundo claro. Não alterei as artes.
- Os pixels totalmente transparentes deixam passar cliques. Brilhos e resíduos com alpha maior que zero ainda podem interceptá-los. Registrar casos reais antes de ajustar a área clicável.

## QA do executável final

Em LC.02A/qa/teste.txt, fase 0 indica repouso animado e fase 1, quatro deslocamentos simultâneos. CPU relativa a um núcleo, memória privada ao fim de cada intervalo.

| Estado | Duração | CPU | Memória privada | Atualizações da janela |
| --- | ---: | ---: | ---: | ---: |
| Repouso | 20,019 s | 0,47% | 37,86 MiB | 164 |
| Movimento | 20,003 s | 7,73% | 37,89 MiB | 631 |

Em movimento foram 31,5 atualizações/s, com intervalo máximo de 47 ms entre chamadas do relógio. Não equivale à taxa de quadros percebida. As oito amostras da GTX 1650 em gpu-validacao.csv indicaram 0% global. O contador por processo ficou indisponível por restrição de acesso. Não é possível concluir consumo nulo de GPU.

WindowFromPoint selecionou a janela dos mascotes em 80/80 pontos sobre os corpos e a janela de outro processo de teste em 80/80 pontos transparentes. Quatro eventos simulados no manipulador geraram uma saudação por mascote e quatro retornos ao repouso. O botão direito simulado encerrou a janela com descarte confirmado. Permanecem manuais os cliques físicos, Esc, outras escalas, fluidez percebida e uso prolongado com aplicativos cotidianos.

### Três ciclos de correção

1. A primeira leitura obteve identificador zero para a janela inferior. O segundo processo passou a comunicar o identificador ao aparecer. O resultado inicial de passagem é inválido.
2. Reutilizei a superfície gráfica em memória. A CPU em movimento passou de 22,8% para 15,2% de um núcleo no primeiro reteste. Houve dez saudações nessa rodada, com origem de seis não determinada. O custo varia entre execuções.
3. Separei eventos externos dos simulados apenas em modo QA. O teste final confirmou 1/1 por personagem sem eventos externos. Registros anteriores em inicial.txt, antes-otimizacao.txt e otimizacao.txt.

## Preservação

O código e o executável do Probe mantiveram os hashes SHA-256 anteriores. Os 115 arquivos extraídos continuam idênticos ao ZIP. Nenhuma dependência instalada. O Tauri permanece suspenso. Aguardar validação manual do diretor.
