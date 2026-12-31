# LC.04B — Integração piloto de Lume

31/12/2026 · Aprovada em validação manual

Após o teste automatizado abaixo, o diretor confirmou que Lume abriu o ChatGPT, os quatro mascotes funcionaram normalmente e não houve alerta observado do Kaspersky na LC.04B. O erro de acesso ficou restrito à experiência registrada na sessão de testes. O relato não determina a causa do incidente anterior.

O diretor autorizou retomar a integração. O piloto usa a versão nativa LC.03B e somente o destino local cuja assinatura pôde ser validada. A LC.04A segue suspensa e o alerta anterior permanece inconclusivo.

## Escopo

- LC.04B/LittleCompanions.exe contém o menu Abrir ChatGPT e o evento de duplo clique de Lume. A primeira tentativa solicita consentimento, com Não predefinido. A autorização só permanece na sessão após sucesso. O bloqueio de repetição dura 1,6 s após a tentativa.
- A verificação inicial pelo Windows retornou assinatura válida de OpenAI OpCo, LLC. Cada ativação exige o mesmo nome, identificador, diretório da versão instalada e SHA-256 do ChatGPT.exe verificado. Mudanças de versão exigem nova validação. A checagem em execução compara identidade e hash, sem reavaliar a cadeia de certificados.
- A ativação usa exclusivamente OpenAI.Codex_2p2nqsd0c76g0!App, sem argumentos. Sem seletor de arquivos, atalhos arbitrários, protocolos livres, configuração JSON de destinos ou alternativa automática pelo navegador.
- Ponto segue sem entrada própria confirmada. Gemi não teve instalação local identificada. Alísio segue sem assinatura confirmada. Preservadas as animações e interações sociais.

## Evidências

O teste separado em LC.04B/qa/resultado.txt validou por simulação o estado dos menus, a saudação, o arraste e o reconhecimento de duplo clique nos quatro personagens. O teste de gesto contou eventos, sem acionar o aplicativo. Seis encontros ocorreram em 300 segundos simulados.

Na verificação de integração, o código confirmou a identidade do destino. A criação de IApplicationActivationManager retornou 0x80070005 (E_ACCESSDENIED) antes da chamada ActivateApplication. Nenhum pedido chegou ao aplicativo por esse teste. Causa não atribuída. A interface final, confirmação e abertura física não foram validadas. Nenhuma autorização elevada foi solicitada.

SHA-256 do piloto compilado — E5DB610DCA778853BE7EB36089728CC084C43B53514E8B8ED82A63E81D083EFD. A LC.03B manteve o hash registrado. A existência do novo executável não certifica sua segurança. O projeto não alterou o Kaspersky nem recuperou a LC.04A.

## Validação pendente

Manter a LC.03B como referência. Antes de testar o piloto, verificar o arquivo pelo Kaspersky e interromper diante de qualquer alerta. Não restaurar arquivos detectados, criar exceções ou elevar permissões. Em sessão normal, conferir recusa da confirmação, clique simples, arraste, duplo clique, menu e se a janela correta aparece. Registrar eventual erro. Não avançar para os demais destinos sem revisão.
