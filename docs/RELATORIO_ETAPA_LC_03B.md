# LC.03B — Personalidades e encontros exclusivos

30/12/2026 · Versão experimental para Windows · Aguardando aprovação

## Implementação

O executável LC.03B/LittleCompanions.exe reutiliza os sprites e as janelas nativas. Os efeitos são desenhados em uma camada passiva durante a atividade compartilhada. O relógio da dupla sincroniza poses e efeitos por 3,7 a 5 segundos. O repouso conjunto varia entre 2,3 e 3,8 segundos. A seleção favorece duplas menos frequentes e evita repetir a anterior quando há alternativa.

| Dupla | Cena e recurso utilizado |
| --- | --- |
| Lume e Ponto | Lume oferece uma engrenagem giratória enquanto Ponto monta o foguete de build. |
| Lume e Gemi | Um avião de papel sobe deixando estrelas enquanto Gemi explora a descoberta. |
| Lume e Alísio | A lanterna de Lume ilumina as correntes de ar douradas e azuis. |
| Ponto e Gemi | Um fio pontilhado liga progressivamente as estrelas entre as duas poses de trabalho. |
| Ponto e Alísio | Um fio vermelho prende a pipa ao lado de Ponto enquanto Alísio sobe. |
| Gemi e Alísio | A última ligação da constelação forma um halo na posição do seixo. |

Para parceiros separados por vizinhos, Gemi ou Alísio pode sobrevoá-los e retornar. O passeio horizontal dos demais fica suspenso durante essa visita. A rota é descartada se faltar espaço. Arrastar, pausar ou ocultar interrompe a dupla. Se o encontro for interrompido em voo, o viajante pode permanecer na altura da interrupção e ser reposicionado pelo usuário.

O seixo está incorporado ao sprite. O halo acompanha sua posição aproximada, sem levantar a pedra separadamente. A pipa e o avião são elementos procedurais. Não há articulação independente das patas. A naturalidade precisa de avaliação manual, principalmente com tamanhos distintos.

## QA

- Em qa/social.txt, os seis percursos controlados passaram pelas seis fases sem colisão, com os outros dois presentes e pausados. Três rotas usaram voo. A simulação livre de cinco minutos produziu cinco visitas, intervalo mínimo de 33,75 s e nenhuma interseção medida. Interrupção, exclusão e separação passaram.
- Em qa/duplas.png, seis composições feitas com os quadros e efeitos do aplicativo. A primeira execução revelou alpha negativo ao ultrapassar a duração do efeito. O tempo passou a ser limitado ao fim da fase.
- Em qa/LittleCompanions-bench.txt, WindowFromPoint ignorou a camada de efeitos em 872/872 pontos amostrados. O fundo recebeu 835 e os corpos, 37. Em qa/rota.txt, quatro saudações, quatro menus, quatro arrastes e quatro pontos de fundo passaram em teste simulado. A movimentação intermediária foi chamada diretamente. Falta confirmar mouse físico.

## Comparação de desenho

Medianas de três rodadas aceleradas de 900 passos de 30 ms, com cada dupla em atividade por 150 passos. A referência recompila uma cópia da LC.03A com o mesmo teste. Evidências em qa/Base03A-bench.txt e qa/LittleCompanions-bench.txt.

| Versão | CPU acumulada | Tempo decorrido | Memória privada |
| --- | ---: | ---: | ---: |
| LC.03A | 406 ms | 438 ms | 51,0 MiB |
| LC.03B | 328 ms | 352 ms | 53,1 MiB |

As durações e a quantidade de trocas de pose diferem entre versões. O resultado não estima FPS ou consumo contínuo no desktop. O executável LC.03A manteve o hash original. Não houve gravação nos assets, instalação de dependências ou integração com aplicativos. LC.04 aguarda autorização.
