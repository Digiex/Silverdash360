# Atualização

O Silverdash360 procura uma versão nova no GitHub alguns segundos depois de iniciar, assim que você deixa o controle parado por um momento. Ele precisa que o console esteja conectado à Internet; não precisa do Xbox LIVE.

Quando há uma versão nova, ele mostra o que há de novo nela e pergunta:

| Opção | |
|---|---|
| **Atualizar agora** | Baixa a versão nova, instala e a inicia. Leva alguns segundos. |
| **Mais tarde** (ou B) | Pergunta de novo na próxima vez que o Silverdash360 iniciar. |
| **Ignorar esta versão** | Não pergunta sobre esta versão novamente. Uma mais nova é oferecida normalmente. |

**Procurar atualizações**, nas configurações, procura a qualquer momento e também oferece uma versão que você ignorou.

## Como uma atualização é instalada

A atualização é verificada com a versão no GitHub antes de qualquer alteração: o tamanho e o SHA-256 dela precisam coincidir. O Silverdash360 então coloca cada arquivo novo ao lado do que ele substitui, troca os dois e inicia de novo. A imagem nativa da versão, `Silverdash360.ni.dll` (o código do Silverdash360 compilado com o [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), que roda bem mais rápido), só é instalada quando o console tem o runtime para o qual ela foi compilada, o do pacote base; caso contrário, o Silverdash360 a deixa de fora e roda sem ela, mais devagar. Se uma etapa falhar, os arquivos antigos são colocados de volta e ele continua como estava. Suas configurações e a biblioteca na pasta `Data` ficam como estão.

## Atualização manual

Sem o console na internet, ou para manter atualizada uma cópia do Silverdash360 em um PC, atualize o pacote base em um PC e copie-o para o console. Nem toda versão tem um pacote base novo, então um pacote base recém-baixado também precisa ser atualizado.

Automaticamente, com os scripts do pacote base: ao lado da pasta `Silverdash360` dele estão `install_updates.cmd` e `install_updates.command`, que baixam a versão mais recente do GitHub, verificam-na e colocam os arquivos dela na pasta.

- **Windows 10 ou posterior**: clique duas vezes em `install_updates.cmd`.
- **macOS 12 ou posterior**: clique duas vezes em `install_updates.command`. Se o macOS disser que não pode verificá-lo quanto a software malicioso, clique nele com o botão direito, escolha **Abrir** e depois **Abrir** de novo; ou execute `bash install_updates.command` no Terminal.

Ou manualmente:

1. Baixe o zip da [versão mais recente](https://github.com/Digiex/Silverdash360/releases/latest) no GitHub, como `Silverdash360-0.5.0.zip`.
2. Extraia tudo o que há nele para a pasta `Silverdash360`, substituindo os arquivos que estão lá. `LICENSE.md`, `INSTALL.txt` e `NativeImage.txt` podem ficar de fora.

Depois copie a pasta `Silverdash360` para o console por cima da antiga, substituindo os arquivos dela. Suas configurações e sua biblioteca, na pasta `Data` dela, ficam como estão. Os arquivos do runtime são os mesmos em todos os pacotes base, então um pacote base mais antigo atualizado assim é tão bom quanto um novo.

Se você instalou o Silverdash360 sobre um runtime que você mesmo criou, e não sobre o pacote base, e ele não for igual ao que o `NativeImage.txt` indica, deixe o `Silverdash360.ni.dll` de fora: o Silverdash360 não inicia com ele sobre outro runtime. Os scripts já o deixam de fora.

A versão 0.1.0 não procura atualizações, então atualizar dela para a 0.1.1 ou posterior é feito manualmente uma vez.

## Qual versão você tem

**Versão**, nas configurações, mostra qual é, como `0.1.1, build 50 (commit 80c3ccc)`.
