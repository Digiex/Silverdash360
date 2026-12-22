# Instalação { #installing }

O Silverdash360 é um único download do [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): uma pasta com tudo o que ele precisa, que você copia para o console.

## O que você precisa { #what-you-need }

- **Um Xbox 360 que execute homebrew** (RGH ou JTAG). O Silverdash360 não é assinado para um console de varejo, então ele não inicia em um.
- **Uma forma de copiar arquivos para o console**, como um cliente FTP ou uma unidade USB.

## 1. Baixe-o { #1-download-it }

Na [versão mais recente](https://github.com/Digiex/Silverdash360/releases/latest), baixe o **`Silverdash360-Xbox360-<version>.zip`**, como `Silverdash360-Xbox360-1.0.0.zip`, e extraia-o em uma pasta nova chamada `Silverdash360`.

!!! note "Qual arquivo?"
    Cada versão tem vários zips. Para uma instalação nova no console, ou para atualizá-lo manualmente, você só precisa do `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` é para consoles que ainda rodam o Silverdash360 0.5.0 ou anterior: o atualizador deles o pega sozinho e passa para a versão nova (veja [Atualização](updating.md#from-050-or-older)). Não o instale manualmente.
    - `Silverdash360-<version>.zip` tem os mesmos arquivos, para os scripts `install_updates` do pacote base antigo. Você não precisa dele.
    - `Silverdash360-Windows-<version>.zip` é o Silverdash360 para PC: veja [Em um PC](pc.md).

    O pacote base da Digiex não é mais necessário: o zip tem tudo, com a licença dele em `LICENSE.md` e as dos softwares que ele contém em `THIRD-PARTY-NOTICES.md` e na pasta `licenses`.

## 2. Copie-o para o console { #2-copy-it-to-the-console }

Copie a pasta `Silverdash360` para o disco rígido do console, como para `Hdd1:\Apps\Silverdash360`, por FTP ou de uma unidade USB.

## 3. Inicie-o { #3-start-it }

Inicie o `default.xex` dessa pasta com o seu gerenciador de arquivos ou launcher. Na primeira vez, ele dá as boas-vindas com algumas configurações básicas, como iniciar o servidor FTP com o Silverdash360 (veja [Tela de boas-vindas](settings.md#welcome-screen)), e lê todos os pacotes do console, o que leva um ou dois minutos com uma coleção grande; os jogos e aplicativos vão aparecendo enquanto isso, e as próximas vezes são rápidas.

O Silverdash360 guarda as configurações, a biblioteca que ele leu e as capas que ele baixou em uma pasta `Data` ao lado do `default.xex`. Apagar a `Data` faz ele começar do zero.

## Próximos passos { #next }

- As versões novas se instalam sozinhas quando você quiser: veja [Atualização](updating.md).
- Para aprender a navegar, veja [Navegação](getting-around.md).
- Se algo não estiver certo, veja [Solução de problemas](troubleshooting.md).
- Para compilar o Silverdash360 você mesmo, veja [Desenvolvimento](development.md).
