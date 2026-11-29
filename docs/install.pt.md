# Instalação

O Silverdash360 vem em duas partes: um pacote base com tudo o que ele precisa para rodar, do [tópico do Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), e os arquivos da atualização mais recente do [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), que vão por cima dele.

## O que você precisa

- **Um Xbox 360 que execute homebrew** (RGH ou JTAG). O Silverdash360 não é assinado para um console de varejo, então ele não inicia em um.
- **Uma forma de copiar arquivos para o console**, como um cliente FTP ou uma unidade USB.

## 1. Baixe o pacote base

Baixe o pacote base, como `Silverdash360-0.1.2-console.zip`, da primeira postagem do [tópico do Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) e extraia-o. Ele tem uma pasta `Silverdash360` com tudo o que o Silverdash360 precisa.

## 2. Adicione a atualização mais recente

O pacote base não é atualizado a cada versão, então adicione a ele os arquivos da mais nova. Ao lado da pasta `Silverdash360` há dois scripts que fazem isso: eles baixam a versão mais recente do GitHub, verificam-na e colocam os arquivos dela na pasta:

- **Windows 10 ou posterior**: clique duas vezes em `install_updates.cmd`.
- **macOS 12 ou posterior**: clique duas vezes em `install_updates.command`. Se o macOS disser que não pode verificá-lo quanto a software malicioso, clique nele com o botão direito, escolha **Abrir** e depois **Abrir** de novo; ou execute `bash install_updates.command` no Terminal.

Eles deixam as imagens nativas de fora, como faz a atualização feita no próprio console, quando o runtime do pacote não é aquele para o qual elas foram feitas. Execute um deles de novo sempre que houver uma versão mais nova, antes de copiar a pasta para o console.

Ou manualmente:

1. Baixe o zip da [versão mais recente](https://github.com/Digiex/Silverdash360/releases/latest) no GitHub, como `Silverdash360-0.1.2.zip`.
2. Extraia tudo o que há nele para a pasta `Silverdash360` do pacote base, substituindo os arquivos que estão lá. `LICENSE.md`, `INSTALL.txt` e `NativeImage.txt` podem ficar de fora.

Se a versão mais recente for a mesma do pacote base, não há nada a adicionar.

## 3. Copie-o para o console

Copie a pasta `Silverdash360` para o disco rígido do console, como para `Hdd1:\Apps\Silverdash360`, por FTP ou de uma unidade USB.

## 4. Inicie-o

Inicie o `default.xex` dessa pasta com o seu gerenciador de arquivos ou launcher. Na primeira vez, ele dá as boas-vindas com algumas configurações básicas, como iniciar o servidor FTP com o Silverdash360 (veja [Tela de boas-vindas](settings.md#welcome-screen)), e lê todos os pacotes do console, o que leva um ou dois minutos com uma coleção grande; os jogos e aplicativos vão aparecendo enquanto isso, e as próximas vezes são rápidas.

O Silverdash360 guarda as configurações, a biblioteca que ele leu e as capas que ele baixou em uma pasta `Data` ao lado do `default.xex`. Apagar a `Data` faz ele começar do zero.

## Próximos passos

- As versões novas se instalam sozinhas quando você quiser: veja [Atualização](updating.md).
- Para aprender a navegar, veja [Navegação](getting-around.md).
- Para compilar o Silverdash360 você mesmo, ou criar o pacote base a partir do aplicativo sobre o qual ele roda, veja [Desenvolvimento](development.md).
