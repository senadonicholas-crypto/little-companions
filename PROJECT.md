# Little Companions

## Visão

Little Companions é um jogo experimental de desktop para Windows. Três mascotes animados se movem de forma independente. Ao clicar em cada um, o usuário acessa o aplicativo correspondente.

| Mascote | Destino do clique |
| --- | --- |
| Lume de Bolso | ChatGPT |
| Identidade original a definir | Codex |
| Identidade original a definir | Antigravity |

Lume de Bolso é uma criatura de papel dobrado e luz âmbar, curiosa e criativa. A etapa artística terá liberdade para explorar formas, movimento e personalidade dos três mascotes.

O escopo inicial se limita à animação e ao acesso aos aplicativos. Compartilhar conversas, ler dados das ferramentas e executar tarefas em nome do usuário ficam fora desse escopo.

## Proposta técnica em avaliação

| Tecnologia | Papel proposto | Questão a validar |
| --- | --- | --- |
| Tauri | Gerenciar a janela e o acesso aos aplicativos | Como manter a transparência e encaminhar cliques fora dos mascotes à área de trabalho? |
| TypeScript | Coordenar interações e associar cada mascote ao destino | Como tratar destinos indisponíveis e evitar aberturas duplicadas? |
| PixiJS | Renderizar e animar os três mascotes | Qual é o consumo de recursos em repouso e durante as animações? |

LC.00B recomenda testar uma janela compacta compartilhada junto à barra de tarefas, com três personagens independentes em uma cena. A decisão técnica depende de comprovar a passagem de cliques, distinguir os destinos e medir consumo. Consulte RELATORIO_ETAPA_00B.md.
