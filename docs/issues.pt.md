# Problemas e ideias { #problems-and-ideas }

Problemas e pedidos de recursos vão para o [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), onde são acompanhados até serem corrigidos ou feitos. Você precisa de uma conta do GitHub, que é gratuita. Para perguntas e conversas sobre o Silverdash360, há o [tópico do Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Antes de abrir um, dê uma olhada nas [issues abertas](https://github.com/Digiex/Silverdash360/issues), caso ele já esteja lá. Um 👍 em uma issue diz que você também quer aquilo, e um comentário pode acrescentar o que é diferente no seu caso.

## Relatar um problema { #reporting-a-problem }

Veja primeiro a [Solução de problemas](troubleshooting.md). Se não estiver lá, [relate o problema](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). O formulário pede:

- **O que aconteceu**, e o que você esperava em vez disso.
- **Como fazer acontecer**: a seção, a página ou o título, e os botões que você apertou.
- **A versão**: **Versão** nas configurações, como `1.0.0, compilação 700 (commit 3c4fe74)`, e se isso começou depois de uma atualização da 0.5.0 ou anterior. Vale a pena atualizar antes para a [versão mais recente](updating.md), caso já tenha sido corrigido.
- **O console**: **Versão do sistema** nas configurações, e se é um console de varejo (RGH, JTAG), um kit de desenvolvimento ou o emulador xenia.
- **O estilo do painel e os plugins** que você tem, se houver: ambos estão nas configurações. Saber se ainda acontece sem eles ajuda muito: veja [Solução de problemas](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **O log**, se puder: `Data\Logs\silverdash.log.last` na pasta do Silverdash360, da execução que deu errado, ou `silverdash.log` enquanto ele ainda está rodando. Se o Silverdash360 se fechou sozinho ou não inicia, acrescente o `default.log` (ou o `default.log.last`, da execução anterior), ao lado do `default.xex`, e uma foto da mensagem que o console mostrou, se mostrou. Copie-os com o [servidor FTP](settings.md#ftp-server) e arraste-os para o formulário. Eles têm a sua gamertag e os nomes dos seus jogos e aplicativos.

Uma captura de tela ou uma foto da tela também ajuda.

## Pedir um recurso { #asking-for-a-feature }

[Peça um recurso](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): o que você gostaria que o Silverdash360 fizesse, e em que isso ajudaria você. É útil saber como o Menu Xbox ou outro painel faz.

Para corrigir ou fazer você mesmo, veja [Como contribuir](contributing.md): pull requests são bem-vindos.
