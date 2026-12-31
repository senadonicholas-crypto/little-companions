# LC.01F — Recebimento e integração dos assets

30/12/2026 · Inspire Lab Studios · Validação técnica concluída. Aprovação visual pendente.

## Prévia offline

Abra PREVIA_LC_01F.html na raiz do projeto. Mantenha a pasta assets ao lado do HTML. Comece com 112 px e velocidade 1×. Alterne os fundos, compare movimento e sono, clique em cada personagem e teste os estados exclusivos nos menus individuais. A prévia não abre aplicativos.

## Recebimento

Usei a cópia de Little_Companions_LC01F.zip em Downloads com o mesmo nome e tamanho do anexo (16.732.782 bytes). CRC do ZIP válido. Os 115 arquivos extraídos em assets/Little_Companions_LC01F foram comparados byte a byte com o ZIP local, incluindo quatro folhas aprovadas em references. O guia, o relatório de origem e o manifesto permanecem no pacote. Nenhuma arte foi alterada.

| Mascote | Destino | Sprites | Sequências | Exclusiva |
| --- | --- | ---: | ---: | --- |
| Lume de Bolso | ChatGPT | 21 | 5 | — |
| Ponto | Codex | 25 | 6 | build |
| Gemi | Gemini | 28 | 6 | discover |
| Alísio | Antigravity | 26 | 5 | — |

## Evidências e limites

- O manifesto embutido coincide com manifest.json. Todos os 100 caminhos são únicos, com duração positiva e PNG RGBA8 de 288 × 288. O Edge decodificou todos. Cada imagem contém pixels transparentes, semitransparentes e corpo visível. Nenhum pixel visível toca a borda externa. Isso não exclui perdas anteriores no recorte da folha.
- O Edge abriu a prévia final offline com 100/100 quadros carregados. Em cópia instrumentada, um relógio controlado percorreu as 22 sequências na ordem do manifesto, verificou término, repetição e saudação por clique simulado. O teste não mede fluidez em tempo real.
- O pivô (144, 252) corresponde ao centro horizontal e a 87,5% da altura. O teste confirmou os quatro pontos de apoio a 24 px da base da área de exibição em 64, 96, 112, 144 e 192 px CSS. Escala física do desktop ainda pendente.
- Evidências em qa-01f/previa.png, quadros.png, sprites.csv e dom.txt (OK22). A prancha intercala fundos claros e escuros. O CSV usa alpha ≥ 128 para delimitar o corpo e alpha > 0 nas bordas.

## Ajustes e observações

1. Com janela de 800 px, a grade original comprimia os sprites na opção de 192 px. A cópia na raiz redistribui os cartões e preserva a dimensão. O novo teste passou nas cinco escalas.
2. Na prancha, há pequenas marcas à esquerda em gemi/sleep/04.png e ponto/work/04.png. Conferir a 192 px sobre fundo claro. Se forem resíduos da pose vizinha, ajustar só a máscara dessas cópias após autorização.
3. Alísio perde contraste no fundo claro e aparenta menor volume na saudação. Preservar a flutuação e avaliar a leitura a 96 e 112 px antes de ajustar a escala. As poses de sono mudam de volume sem deslocar o pivô.

## LC.02A — Plano sujeito à aprovação

Criar uma prova nativa em pasta separada. Reutilizar a lógica de janela do Probe com cache dos PNGs, relógio único, tempos do manifesto, pivô em coordenadas lógicas e conversão por DPI. Separar o deslocamento horizontal do ciclo de poses. Testar composição alpha e passagem de cliques em margens e partículas sem cortar o brilho. Repetir os sete testes manuais com os quatro personagens e medir consumo. Deixar os atalhos reais para LC.04.

O SHA-256 de poc/Probe.exe permaneceu C896050733D795C879D1F7F2EE6235DDD05477A93B855ACF514D7DF399D9AA40. Tauri continua bloqueado. Nenhuma instalação, integração nativa ou execução da LC.02A.
