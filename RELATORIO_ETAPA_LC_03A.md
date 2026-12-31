# LC.03A — Convivência e percepção espacial

30/12/2026 · Experimental · Aguardando aprovação

Cada personagem reserva o espaço das suas poses com alpha de pelo menos 128, considerando escala, altura, cauda e espelhamento. A margem horizontal passa de 16 px lógicos no passeio para 4 px entre parceiros. O passeio para antes de atravessar outro corpo. Quando o usuário solta um personagem sobre outro, o sistema procura uma posição livre e desliza até ela. Durante o arraste, o ponteiro tem prioridade.

Uma dupla próxima, em alturas semelhantes e com caminho livre, se aproxima, saúda, trabalha lado a lado, repousa, despede-se e se afasta. As poses são as existentes. A primeira tentativa ocorre após 12 segundos. Após cada encontro há 30 a 50 segundos de intervalo. Outra dupla tem preferência quando disponível. O clique interrompe o encontro antes do arraste. Ocultos, pausados, adormecidos e personagens sob manipulação ficam fora da seleção.

## QA

- LC.03A/qa/social.txt — cinco minutos simulados em 10 mil passos de 30 ms, escala 150%. Seis encontros, nenhuma interseção das áreas medidas no passeio automático, menor intervalo de 33,75 s e deslocamento máximo de 3 px físicos por passo. Passaram interrupção, separação após soltura, exclusão de indisponíveis e agrupamento forçado com tamanhos mistos.
- LC.03A/qa/encontro.png — composição de seis momentos de Ponto e Gemi com os quadros do aplicativo. Folga mínima de 6 px físicos entre as áreas reservadas.
- LC.03A/qa/rota.txt — lógica espacial ativa. Seleção de janela e mensagens simuladas confirmaram quatro saudações, quatro menus e quatro pontos de fundo. Arraste com movimento simulado diretamente, 35 px por mascote. Mouse físico e naturalidade ainda dependem da validação manual.

Brilhos semitransparentes podem se tocar. Um grupo sem espaço livre ou com todos os membros imóveis pode exigir reposicionamento manual. O teste acelerado não mede fluidez em tempo real. LC.02B.1 preservada, sem novos sprites, dependências ou interações especiais definitivas.
