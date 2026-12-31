# LC.04C — Gemi e Gemini

31/12/2026 · O diretor confirmou a abertura do Gemini. O resultado do Kaspersky nesta versão não foi informado.

O piloto em LC.04C/LittleCompanions.exe preserva a integração local de Lume da LC.04B. Como não foi encontrada entrada local do Gemini, Gemi oferece o endereço fixo https://gemini.google.com/ no navegador padrão. A confirmação aparece a cada solicitação, com Não selecionado inicialmente. Não são enviados parâmetros, conversas ou arquivos. O intervalo de 1,6 s após a resposta evita reativação imediata.

Ponto e Alísio permanecem animados, com abertura desabilitada. O manifesto local associa o protocolo codex à entrada do ChatGPT. O executável do Antigravity retornou NotSigned na verificação de assinatura. Nenhuma dessas observações comprova infecção.

## Evidências

LC.04C/qa/resultado.txt registra os testes simulados de menu, clique, arraste e duplo clique dos quatro mascotes, seis encontros em 300 segundos simulados, identidade local do ChatGPT e regras de Gemi. O teste separado não abriu os destinos. A interface de confirmação, a abertura no navegador e o resultado do antivírus na LC.04C ainda dependem da validação manual.

SHA-256 do piloto — 6676022D9041B16350BB7FFC280417E550FAF6DA86BF49A05D471A345773E81B.

## Checklist

1. Verifique o piloto com o Kaspersky antes de abrir. Se houver alerta, interrompa sem criar exceções.
2. Feche a LC.04B e abra LC.04C/LittleCompanions.exe. Confira se o clique simples saúda e o arraste só reposiciona.
3. Dê duplo clique em Gemi e escolha Não. Nenhuma página deve abrir.
4. Após dois segundos, clique com o botão direito em Gemi, selecione Abrir Gemini no navegador e confirme. Verifique se abre o Gemini uma única vez.
5. Confira Lume, Ponto, Alísio e os encontros. Encerre pelo menu. A versão LC.04B foi preservada.
