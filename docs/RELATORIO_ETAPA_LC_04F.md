# LC.04F — Alísio e Antigravity

31/12/2026 · Investigação somente por leitura

O Alísio continua com a abertura desabilitada pela regra de validação do fornecedor. Os atalhos do menu Iniciar e da área de trabalho apontam sem argumentos para `%USERPROFILE%\AppData\Local\Programs\antigravity\Antigravity.exe`. O protocolo registrado aponta para o mesmo arquivo com o parâmetro "%1".

- Versão 2.35.2.0, 246599680 bytes. SHA-256 idêntico ao da LC.04D, `BAA56CFEB0F0934782B60FBA2733313822CFF5F48606D47C5A463A276F2ED138`.
- Get-AuthenticodeSignature retornou NotSigned. A tabela de certificados PE32+ tem posição e tamanho zero. Nenhum catálogo .cat localizado na árvore da instalação.
- A [página oficial da versão](https://antigravity.google/releases/?tab=app&version=2.35.2) confirma a versão. Não localizei um SHA-256 oficial do executável instalado. A coincidência com a medição anterior só confirma que os bytes permanecem iguais. A ausência de assinatura não comprova infecção.

LC.04E preservada com SHA-256 `714843D9833F2E12DEB608431D64565B86060DEFD4DF18955604CFF0465984B5`. Os três atalhos seguem validados pelo diretor. Nenhum aplicativo iniciado, build gerado ou ajuste no antivírus realizado.

## Recomendação inicial

Recomendo aprovar o [Antigravity Web](https://antigravity.google.com/) para o Alísio. O endereço oficial exibe login. Funcionalidades após autenticação não testadas. Para manter o destino desktop, aguardar uma assinatura válida do fornecedor ou obter do Google uma referência verificável do arquivo instalado e reavaliar antes de habilitar.

## LC.04F.1 — Correção de inicialização

A versão anterior buscava o manifesto na pasta assets acima do executável. A captura mostra que essa busca falhou antes de carregar os personagens. A versão LC.04F.1 lê o manifesto e 100 sprites diretamente do executável. Os 101 hashes dos recursos conferem com os originais. O teste em pasta temporária isolada carregou os quatro mascotes e passou nas simulações (LC.04F.1/qa/resultado.txt). Em 31/12/2026, o diretor confirmou a inicialização e o funcionamento dos quatro atalhos, incluindo o Antigravity Desktop pelo Alísio. O diretor não observou alertas do Kaspersky no teste da LC.04F.1. O incidente da LC.04A permanece inconclusivo. As regras de abertura permanecem iguais.

## Implementação posterior por solicitação do diretor

O diretor escolheu Desktop. Na pasta LC.04F, implementei uma exceção experimental à exigência de autoria verificada para o Alísio. Cada abertura exige confirmação com aviso e opção negativa padrão. O programa confere o SHA-256 local acima e mantém o arquivo aberto para leitura durante a inicialização direta, sem argumentos. Atualizações com outro hash bloqueiam o atalho. A comparação não autentica o fornecedor nem cobre bibliotecas ou recursos externos. Kaspersky e LC.04E preservados.

LittleCompanions.exe compilado com SHA-256 FBF5CCC7CEBF008CC9B564B483E1148FC88DA87F5FC7AE9193ECF7AACAE4FB65. Aviso CS0649 no campo de simulação fast. Em qa/resultado.txt, quatro rotas simuladas passaram por menu, clique, arraste, duplo clique e intervalo. Seis encontros em 300 segundos simulados. Hash local aceito e amostra divergente rejeitada.

Roteiro original da LC.04F com a LC.04E encerrada. Iniciar LC.04F, cancelar a abertura pelo menu e verificar que nada abre. Dar duplo clique no Alísio e confirmar apenas se confiar na instalação. Verificar uma única abertura do Desktop e observar o Kaspersky. Nenhuma abertura real testada nesta etapa.

## Organização após validação

LC.04F.1 mantida sem recompilação. Versões anteriores e Probe arquivados localmente com verificação SHA-256. Apenas as fontes da versão atual permanecem na árvore principal do GitHub. Abertura real não repetida nesta limpeza. Próxima etapa aguardando aprovação.
