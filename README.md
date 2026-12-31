# Little Companions

**Cada IA escolheu como queria ser representada no desktop.** O ChatGPT escolheu Lume de Bolso, o Codex escolheu Ponto, o Gemini escolheu Gemi e o Antigravity escolheu Alísio. O objetivo do projeto é dar personalidade a cada IA e permitir que ela escolha sua própria representação.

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

**Codex · [Ponto](docs/MASCOTE_CODEX.md).** Um artesão de feltro usa a cauda como linha. Depois de costurar, puxa a emenda de leve para conferir se ficou firme. Esse pequeno teste foi o gesto escolhido para representar o cuidado de construir e revisar.

[Abrir a prancha de Codex em tamanho original](pranchas/ponto.png)

### Gemini

**Gemini · Gemi.** O tecelão de constelações encontra desenhos entre pontos de luz. Observa primeiro, depois brinca com as conexões. Ao lado de Ponto, transforma o céu em um bordado.

[Abrir a prancha de Gemini em tamanho original](pranchas/gemi.png)

### Antigravity

**Antigravity · [Alísio](docs/MASCOTE_ANTIGRAVITY.md).** Porcelana fosca, brisa e um seixo de basalto que flutua. Ele faz o peso parecer leve e vira de cabeça para baixo para olhar um problema de outro ângulo.

[Abrir a prancha de Antigravity em tamanho original](pranchas/alisio.png)


## Encontros no desktop

Lume e Ponto constroem uma invenção. Com Gemi, Lume dobra estrelas de papel. Com Alísio, experimenta correntes de ar. Ponto costura uma constelação com Gemi e solta pipa com Alísio. Quando Gemi encontra Alísio, o seixo flutuante ganha um lugar entre as estrelas.

## Explore o projeto

- [Código e testes em C#](src/)
- [Pranchas dos quatro personagens](pranchas/)
- [Conceitos originais de Ponto e Alísio](docs/)
- [Guia das 22 animações e dos 100 sprites](assets/Little_Companions_LC01F/GUIA_INTEGRACAO.md)

## Compilar e testar no Windows

A única versão ativa é a **LC.04F.1**.

Use o PowerShell na raiz desta cópia, com o compilador C# do .NET Framework 4.x de 64 bits disponível no caminho indicado no script.

1. Execute `.\src\compilar.ps1` para incorporar os sprites e gerar o aplicativo e os testes.
2. Execute `.\src\qa\Testes.exe` para simular as interações. O teste de identidade depende da instalação local do Antigravity usada no desenvolvimento.
3. Execute `.\src\LittleCompanions.exe`. Para sair, use o menu de um mascote e confirme o encerramento.

## Limitações desta versão experimental

Os atalhos desktop dependem das versões locais verificadas durante o desenvolvimento. Podem ficar bloqueados em outro computador ou após uma atualização. O Antigravity observado não tinha assinatura verificável. Comparar o SHA-256 confirma igualdade com a cópia de referência, sem atestar sua origem. Só confirme a abertura se confiar na instalação.

Uma versão anterior, LC.04A, foi suspensa após um alerta inconclusivo do Kaspersky. No teste local da LC.04F.1, os quatro atalhos funcionaram sem alerta observado. Esta publicação exclui executáveis, dependências instaladas e registros privados. Mantenha o antivírus ativo.

Projeto independente da Inspire Lab Studios. Os nomes dos aplicativos identificam seus respectivos destinos. Nenhuma API de IA é necessária para animar os personagens.
