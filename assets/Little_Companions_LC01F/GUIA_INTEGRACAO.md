# Guia técnico de integração — LC.01F

## Contrato dos assets

- Formato: PNG RGBA, 8 bits por canal, 288 × 288 pixels.
- Pivô compartilhado: (144, 252) em coordenadas da imagem, origem no canto superior esquerdo.
- Para tamanho lógico D, escala = D/288, canto superior esquerdo = (x - 144×escala, y - 252×escala). O ponto (x,y) é a ancoragem de chão/apoio, não o centro do PNG.
- Tamanho inicial proposto: D=112 px lógicos; testar 64, 96, 112 e 144. São dimensões da tela do sprite, não altura do corpo. Escala física precisa considerar DPI.
- Use interpolação de alta qualidade, preserve aspecto e alpha premultiplicado conforme o renderizador. Não use chroma key.
- Caminhos em manifest.json são relativos ao próprio arquivo. IDs estáveis: lume, ponto, gemi, alisio.
- Duração individual em milissegundos, por quadro. Acumule tempo real em um único relógio; não crie um timer por imagem.
- Estados: idle, move, work, click, sleep. Estados adicionais: ponto/build, gemi/discover.
- loop=true: reinicia a sequência. completion=return-idle: retorna a idle no último quadro. completion=hold-last: exibe a pose final até receber outra transição.
- Os tempos são propostas ajustáveis, não medições do jogo. Não adicione interpolação ou morph artístico nesta prova.

## Comportamentos e integração

A sequência move anima o personagem, mas não altera automaticamente sua posição no desktop. A lógica nativa deve atualizar a posição e orientação separadamente. Priorizar deslocamento horizontal, respeitando a área útil da tela. Usar estados autônomos simbolicamente, sem consumir tokens.

Separe o hit-test da geometria de desenho: a textura tem margem transparente e partículas; o clique deve atingir o corpo principal (ex.: máscara de alpha com limiar e/ou região corporal, não simplesmente o retângulo de 288 pixels). Não assuma que transparência visual implica click-through no Windows. Aproveite o mecanismo validado pelo Probe, depois valide com os assets reais. Evite que o brilho ou partículas bloqueiem outros aplicativos.

Reduza atualizações quando não há mudança de estado; diminua a frequência em repouso. Evite recarregar imagens do disco a cada quadro. Se todo o conjunto for decodificado em RGBA, são ~31,6 MiB só para os pixels; o processo pode ocupar mais que isso. Medir CPU, memória e GPU na implementação real. Não inferir desempenho a partir do Probe geométrico.

## Destinos previstos (não integrados nesta etapa)

- Lume: ChatGPT, URL proposta https://chatgpt.com/
- Gemi: Gemini, URL proposta https://gemini.google.com/
- Ponto: Codex, definir o destino local autorizado pelo diretor.
- Alísio: Antigravity, definir o executável ou protocolo autorizado pelo diretor.

Não pressupor caminho de instalação dos aplicativos. O launch.target null significa "configurar posteriormente", não erro e não autorização para procurar indiscriminadamente arquivos. Evitar abrir múltiplas instâncias involuntárias. A LC.04 será responsável por verificar a associação real.

## Limites da arte

As folhas aprovadas não são atlases produzidos manualmente em grid: variam em escala, organização, enquadramento, poses e efeitos. A preparação extraiu as poses com caixas ajustadas; em Gemi/move houve recorte poligonal nas margens para evitar partículas de poses adjacentes. Efeitos que se sobrepõem podem ter pequenas perdas de brilho. Alguns quadros mudam discretamente proporção/posição pela própria geração; não foram redesenhados. Não há camadas rigadas independentes para caudas, asas, estrelas ou lanternas.

O pacote não contempla animações em dupla, física entre mascotes ou sincronização real com aplicações. Todas são etapas futuras, após o MVP.
