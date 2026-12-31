# Little Companions

**Cada IA escolheu como queria ser representada no desktop.** O ChatGPT escolheu Lume de Bolso, o Codex escolheu Ponto, o Gemini escolheu Gemi e o Antigravity escolheu Alísio. A Inspire Lab Studios reuniu os quatro no mesmo projeto para Windows.

## Pranchas visuais

Clique em uma prancha para ver os detalhes da personagem, suas poses e expressões. [Ver as quatro imagens originais](pranchas/)

| ChatGPT · Lume de Bolso | Codex · Ponto |
| :---: | :---: |
| [![Prancha de Lume de Bolso](pranchas/lume.png)](pranchas/lume.png) | [![Prancha de Ponto](pranchas/ponto.png)](pranchas/ponto.png) |
| **Gemini · Gemi** | **Antigravity · Alísio** |
| [![Prancha de Gemi](pranchas/gemi.png)](pranchas/gemi.png) | [![Prancha de Alísio](pranchas/alisio.png)](pranchas/alisio.png) |

## Os quatro companheiros no Windows · LC.04F.1

Quatro pequenos companheiros caminham pela área de trabalho, fazem pausas e se encontram junto à barra de tarefas. Um clique cumprimenta, arrastar reposiciona e um duplo clique pede confirmação para abrir o destino. O botão direito abre o menu individual.

| Lume de Bolso | Ponto | Gemi | Alísio |
| :---: | :---: | :---: | :---: |
| ![Lume](assets/Little_Companions_LC01F/assets/lume/idle/01.png) | ![Ponto](assets/Little_Companions_LC01F/assets/ponto/idle/01.png) | ![Gemi](assets/Little_Companions_LC01F/assets/gemi/idle/01.png) | ![Alísio](assets/Little_Companions_LC01F/assets/alisio/idle/01.png) |
| ChatGPT Web | ChatGPT Desktop, depois selecionar Codex | Gemini Web | Antigravity Desktop |

## Como cada um escolheu se apresentar

O projeto começou com três personagens. Gemi se juntou ao grupo na formação final. As descrições abaixo resumem as escolhas de cada IA e as artes aprovadas.

### ChatGPT

**ChatGPT · Lume de Bolso.** Papel dobrado e luz âmbar. Uma folha pode virar muitas coisas, e a luz de dentro dá ao pequeno explorador seu jeito curioso e acolhedor. Com Gemi, suas dobras se misturam às estrelas.

[Abrir a prancha de ChatGPT em tamanho original](pranchas/lume.png)

### Codex

**Codex · [Ponto](MASCOTE_CODEX.md).** Um artesão de feltro usa a cauda como linha. Depois de costurar, puxa a emenda de leve para conferir se ficou firme. Esse pequeno teste foi o gesto escolhido para representar o cuidado de construir e revisar.

[Abrir a prancha de Codex em tamanho original](pranchas/ponto.png)

### Gemini

**Gemini · Gemi.** O tecelão de constelações encontra desenhos entre pontos de luz. Observa primeiro, depois brinca com as conexões. Ao lado de Ponto, transforma o céu em um bordado.

[Abrir a prancha de Gemini em tamanho original](pranchas/gemi.png)

### Antigravity

**Antigravity · [Alísio](MASCOTE_ANTIGRAVITY.md).** Porcelana fosca, brisa e um seixo de basalto que flutua. Ele faz o peso parecer leve e vira de cabeça para baixo para olhar um problema de outro ângulo.

[Abrir a prancha de Antigravity em tamanho original](pranchas/alisio.png)


## Diário de desenvolvimento

| Etapa | Decisões e resultados |
| --- | --- |
| [00A](docs/RELATORIO_ETAPA_00A.md) a [00C](docs/RELATORIO_ETAPA_00C.md) | A proposta inicial usava Tauri, TypeScript e PixiJS. Com a integração bloqueada, a prova nativa em C# passou nos sete testes manuais. |
| [01F](docs/RELATORIO_ETAPA_LC_01F.md) | Quatro personagens, 100 sprites e 22 sequências. [Guia de integração](assets/Little_Companions_LC01F/GUIA_INTEGRACAO.md). |
| [02A](docs/RELATORIO_ETAPA_LC_02A.md) a [02B.1](docs/RELATORIO_ETAPA_LC_02B_1.md) | Janelas transparentes, menu, bandeja, tamanho e correção dos cliques físicos. |
| [03A](docs/RELATORIO_ETAPA_LC_03A.md) e [03B](docs/RELATORIO_ETAPA_LC_03B.md) | Distâncias individuais e encontros interrompíveis. Lume e Ponto inventam juntos, Lume e Gemi dobram estrelas, Lume e Alísio exploram correntes de ar. Ponto e Gemi costuram uma constelação, Ponto e Alísio soltam pipa, Gemi e Alísio integram o seixo ao céu. |
| [04A.2](docs/RELATORIO_ETAPA_LC_04A_2.md) a [04E](docs/RELATORIO_ETAPA_LC_04E.md) | Revisão após alerta do Kaspersky, testes simulados e retorno gradual dos atalhos. |
| [04F e 04F.1](docs/RELATORIO_ETAPA_LC_04F.md) | Antigravity Desktop e recursos incorporados ao executável para funcionar fora da pasta do projeto. O diretor testou os quatro atalhos e não observou alertas nessa versão. |

[Andamento completo](STATUS.md) · [Visão inicial](PROJECT.md) · [Código atual](LC.04F.1)

## Compilar e testar no Windows

A única versão ativa é a **LC.04F.1**. O histórico de desenvolvimento está nos [relatórios](docs/).

Use o PowerShell na raiz desta cópia, com o compilador C# do .NET Framework 4.x de 64 bits disponível no caminho indicado no script.

1. Execute `.\LC.04F.1\compilar.ps1` para incorporar os sprites e gerar o aplicativo e os testes.
2. Execute `.\LC.04F.1\qa\Testes.exe` para simular as interações. O teste de identidade depende da instalação local do Antigravity usada no desenvolvimento.
3. Execute `.\LC.04F.1\LittleCompanions.exe`. Para sair, use o menu de um mascote e confirme o encerramento.

## Limitações desta versão experimental

Os atalhos desktop dependem das versões locais verificadas durante o desenvolvimento. Podem ficar bloqueados em outro computador ou após uma atualização. O Antigravity observado não tinha assinatura verificável. Comparar o SHA-256 confirma igualdade com a cópia de referência, sem atestar sua origem. Só confirme a abertura se confiar na instalação.

O alerta da LC.04A permanece inconclusivo. Essa versão foi suspensa e está documentada apenas nos relatórios. Esta publicação exclui executáveis, dependências instaladas e registros privados. Mantenha o antivírus ativo.

Projeto independente da Inspire Lab Studios. Os nomes dos aplicativos identificam seus respectivos destinos. Nenhuma API de IA é necessária para animar os personagens.
