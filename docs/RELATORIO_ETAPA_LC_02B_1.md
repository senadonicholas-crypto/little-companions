# LC.02B.1 — Interação física

O diretor confirmou que a LC.02B exibe os quatro mascotes e permite usar outros aplicativos, mas os cliques falham. Os testes anteriores enviavam mensagens diretamente ao destino e não provavam entrega física.

Na LC.02A, o corpo recebia os eventos com alpha global 255. Na LC.02B, o desenho ignorava cliques e a camada receptora usava alpha global 1/255 e WS_EX_NOACTIVATE. Essa diferença é uma hipótese de falha, sem confirmação causal.

Mantive as duas camadas. A receptora agora desenha os pixels originais do corpo com alpha global 255 e permite ativação. Só os efeitos ficam na camada passiva. A captura perdida é reavaliada após o evento, o arraste exige botão pressionado e o menu abre ao soltar o direito. Nenhum PNG alterado.

## Evidências e limites

O cursor não pôde ser posicionado de forma confiável na sessão. Em LC.02B.1/qa/rota.txt, WindowFromPoint escolheu o destino e SendMessage simulou pressionar e soltar. Quatro saudações, quatro menus, quatro deslocamentos de 35 px e quatro cliques recebidos pelo fundo de teste. No arraste, a movimentação intermediária foi chamada diretamente. Não comprova entrada física, captura fora da janela ou uso com outro programa.

## Validação manual

1. Feche a versão anterior pela bandeja. Abra LC.02B.1/LittleCompanions.exe.
2. Clique no centro de cada corpo e aguarde o intervalo de duplo clique. Confirme a saudação.
3. Pressione e solte o botão direito. Confira o nome do menu. Feche-o clicando fora.
4. Arraste cada corpo para cima, solte e mova o mouse sem pressionar. Verifique se o personagem se solta.
5. Com um editor atrás, clique nos espaços transparentes e nos brilhos. Confira se o editor recebe os cliques.

Se falhar, feche a instância e abra LC.02B.1/Diagnostico.cmd. Repita os cliques e confira qa/mouse.txt. O registro opcional acompanha somente eventos recebidos pelos mascotes, sem posição global ou conteúdo de outros aplicativos. A execução normal não grava esses eventos.
