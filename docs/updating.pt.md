# Atualização { #updating }

O Silverdash360 procura uma versão nova no GitHub alguns segundos depois de iniciar, assim que você deixa o controle parado por um momento. Ele precisa que o console esteja conectado à Internet; não precisa do Xbox LIVE.

Quando há uma versão nova, ele mostra o que há de novo nela e pergunta:

| Opção | |
|---|---|
| **Atualizar agora** | Baixa a versão nova, instala e a inicia. |
| **Mais tarde** (ou B) | Pergunta de novo na próxima vez que o Silverdash360 iniciar. |
| **Ignorar esta versão** | Não pergunta sobre esta versão novamente. Uma mais nova é oferecida normalmente. |

**Procurar atualizações**, nas configurações, procura a qualquer momento e também oferece uma versão que você ignorou.

## Como uma atualização é instalada { #how-an-update-installs }

O Silverdash360 baixa o `Silverdash360-Xbox360-<version>.zip` da versão e o verifica com a versão no GitHub antes de qualquer alteração: o tamanho e o SHA-256 dele precisam coincidir. Ele então coloca cada arquivo novo ao lado do que ele substitui, troca os dois e inicia de novo. O zip é o Silverdash360 inteiro, incluindo o runtime em que ele roda e o código compilado dele, então todas as partes são substituídas juntas. Se uma etapa falhar, os arquivos antigos são colocados de volta e ele continua como estava. Suas configurações e a biblioteca na pasta `Data` ficam como estão.

Os arquivos que ele substitui, e as bibliotecas de código que a versão nova não usa mais, vão para uma pasta `bak` ao lado do `default.xex`. Ela guarda a versão que você tinha até a próxima atualização, então você pode [voltar para ela](troubleshooting.md#going-back-to-the-version-before). Você pode apagá-la.

## Da 0.5.0 ou anterior { #from-050-or-older }

As versões até a 0.5.0 rodam no Silverlight. O atualizador delas não consegue instalar a versão nova diretamente, então isso leva duas etapas, ambas automáticas:

1. A versão antiga oferece a atualização normalmente. **Atualizar agora** instala o `AutoUpdate.zip` da versão publicada, uma última versão Silverlight (0.5.2) cuja única função é passar para a nova, e a inicia.
2. Alguns segundos depois de o hub aparecer, a 0.5.2 baixa o `Silverdash360-Xbox360-<version>.zip`, instala-o sem perguntar e inicia a versão nova. Isso leva um ou dois minutos, mais em uma unidade USB.

Se você já tem a 0.5.1, ela não consegue baixar a versão nova: [atualize manualmente](#updating-by-hand). Suas configurações são mantidas.

Não mexa no console até a versão nova iniciar. Se algo der errado, como a rede cair, a 0.5.2 avisa e continua rodando. Na próxima vez que ela iniciar, ela mostra a tela de atualização, e **Atualizar agora** ali tenta de novo. Se o Silverdash360 fechar durante a mudança em vez de iniciar de novo, inicie-o você mesmo: ele continua de onde estava.

Se a tela ficar preta ou congelada por mais de dois minutos quando uma versão inicia a próxima, desligue o console e ligue-o de novo; a mudança continua sozinha. Isso já foi visto em consoles que iniciam o Silverdash360 com o DashLaunch e carregam um plugin de stealth (Proto).

Suas configurações, sua biblioteca e seus temas são mantidos. A versão antiga, incluindo o runtime dela, fica na pasta `bak`. A tela de boas-vindas aparece mais uma vez, com as configurações que são novas.

## Atualização manual { #updating-by-hand }

Sem o console na Internet, atualize com um PC e copie os arquivos para o console:

1. Baixe o `Silverdash360-Xbox360-<version>.zip` da [versão mais recente](https://github.com/Digiex/Silverdash360/releases/latest) no GitHub.
2. Extraia-o e copie os arquivos dele por cima da pasta `Silverdash360` no console, substituindo os arquivos que estão lá.

Suas configurações e sua biblioteca, na pasta `Data` dela, ficam como estão. Isso funciona a partir de qualquer versão anterior, inclusive as do Silverlight.

Os scripts `install_updates.cmd` e `install_updates.command` do pacote base antigo também continuam funcionando: eles pegam o `Silverdash360-<version>.zip` da versão, que tem os mesmos arquivos.

## Qual versão você tem { #which-version-you-have }

**Versão**, nas configurações, mostra qual é, como `1.0.0, compilação 120 (commit 7e1b3a3)`.
