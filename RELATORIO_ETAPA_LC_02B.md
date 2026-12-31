# LC.02B — Refinamento da experiência desktop

30/12/2026 · Inspire Lab Studios · Aguardando validação manual

## Entrega

Abra LC.02B/LittleCompanions.exe. O checklist fica em LC.02B/VALIDACAO_MANUAL.md. A pasta assets deve permanecer na raiz. Não é necessário compilar ou instalar nada.

Mantive WinForms e a composição nativa da LC.02A. Cada mascote agora tem duas camadas pequenas. A arte deixa o mouse passar. A camada interativa usa a maior região conectada com alpha de pelo menos 128. Isso exclui poeira e reflexos soltos, mas uma extremidade desconectada do corpo também pode ignorar cliques.

O clique simples aguarda o intervalo do Windows antes de saudar. Duplo clique gera apenas DoubleRequested, reservado para LC.04. O arraste usa o limiar do sistema e mantém a distância entre o ponteiro e o apoio. Ao soltar, o personagem repousa antes de seguir seu ciclo. O passeio usa aceleração e desaceleração suaves, conserva a orientação ao parar e parte da posição atual. Lume caminha, Ponto constrói, Gemi descobre e Alísio tem o maior alcance. As poses ainda mudam quadro a quadro.

O botão direito abre o menu individual. O ícone de informação na bandeja permite acessar os controles mesmo com todos ocultos. Encerrar exige confirmação com Não predefinido. Esc não encerra o grupo. Descansar é temporário. As escolhas valem para a sessão e o arraste se limita à área útil do monitor principal. Sobreposição voluntária entre personagens é possível.

## Evidências

Em LC.02B/qa, menu.png mostra o menu de Lume e teste.txt registra a execução final. QA.cs usa mensagens de mouse Win32 dirigidas às janelas, chamadas de menu e consultas WindowFromPoint. Não houve manipulação física do mouse.

| Teste | Resultado |
| --- | --- |
| Clique, duplo clique e arraste de 40 px | Uma saudação, um evento reservado e um deslocamento por personagem |
| Botão direito | Menu visível e abertura de aplicativo desabilitada |
| Descanso, pausa, ocultação e restauração | Quatro personagens passaram. Ícone marcado como visível pelo WinForms |
| Tamanhos com Windows a 150% | 20/20 combinações com a mesma âncora e camadas alinhadas |
| Seleção de janela | 80/80 pontos nos corpos, 80/80 pontos vazios e 400/400 amostras de brilho encaminhados à janela esperada |
| Saída | QA simula recusa e depois encerra o teste. Conferir a caixa real e as duas respostas manualmente |

Uma correção sincronizou os limites das janelas com o tamanho das superfícies. A divergência inicial está em primeiro.txt. A seleção de janela usou um fundo de teste no mesmo processo. O checklist cobre outro aplicativo, retomada, bandeja do Explorer, mouse físico e percepção de fluidez.

## Desempenho

Amostras de aproximadamente 20 segundos por estado. CPU relativa a um núcleo, memória privada no fim de cada amostra. Referência em LC.02A/qa/teste.txt. Na LC.02B, fases 4 e 5 representam repouso e movimento. O processo da LC.02B inclui a janela auxiliar de QA e já havia carregado os cinco tamanhos.

| Estado | CPU 02A | CPU 02B | Memória 02A | Memória 02B |
| --- | ---: | ---: | ---: | ---: |
| Repouso | 0,47% | 0,47% | 37,86 MiB | 54,31 MiB |
| Movimento simultâneo | 7,73% | 12,10% | 37,89 MiB | 54,38 MiB |

O custo aumentou principalmente com os quatro em movimento. O maior intervalo do relógio passou de 47 para 54 ms. As contagens de desenho agora são por mascote. As amostras curtas não isolam o efeito das máscaras, das janelas adicionais e do ambiente de teste.

## Alísio e preservação

No primeiro quadro de repouso, 30,6% dos pixels com alpha ≥ 128 ficaram a menos de 30 níveis de luminância aproximada do fundo branco após composição, contra 13,6% no cinza 40. Na primeira pose de saudação foram 24,7% e 11,6%. Cálculo exploratório com pesos RGB 0,2126/0,7152/0,0722 em escala de 0 a 255. O fundo claro reduz a separação visual. Se o diretor confirmar dificuldade de leitura, avaliar uma sombra externa na renderização em etapa posterior.

Os 115 arquivos do pacote continuam iguais ao ZIP. Os hashes do código e do executável da LC.02A foram preservados. Nenhuma integração externa, instalação ou retomada do Tauri. Aguardar aprovação.
