# Solução de problemas { #troubleshooting }

## Ele não inicia, ou volta para o painel do console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Verifique se a pasta tem todos os arquivos do `Silverdash360-Xbox360-<version>.zip`, como `default.xex`, `Silverdash360.dll`, os arquivos que terminam em `.ni.dll` e as pastas `Fonts` e `ssl`. Copiar de novo todo o conteúdo do zip por cima da pasta resolve quando um arquivo sumiu. Veja [Instalação](install.md).
- O console tem que executar homebrew.
- Se ele iniciava antes de você adicionar um plugin ou mudar o estilo do painel, veja a próxima seção. Se ele só não mostra nada, veja [Sem imagem](#no-picture-after-changing-the-display-mode).
- O `default.log`, ao lado do `default.xex`, diz até onde ele chegou: veja [Logs](#logs).

## Ele parou de iniciar depois de um plugin ou estilo do painel { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Coloque um arquivo vazio com um destes nomes ao lado do `default.xex`, por FTP ou em um PC, e inicie-o de novo:

| Arquivo | |
|---|---|
| `plugins-off` | Inicia sem nenhum plugin |
| `shell-hub` | Inicia com o hub do próprio Silverdash360, seja qual for o **Estilo do painel** |

Depois desative o plugin ou escolha outro estilo nas configurações, ou remova o plugin na loja, e apague o arquivo. Até ele ser apagado, toda vez que o Silverdash360 inicia é sem eles.

Os nomes não têm extensão: o Windows pode acrescentar `.txt` a um arquivo novo, então ative **Extensões de nomes de arquivos** no Explorador de Arquivos para vê-la.

## Ele inicia duas vezes depois de adicionar um plugin { #it-starts-twice-after-adding-a-plugin }

Plugins e estilos do painel novos e atualizados são compilados para o console na primeira vez em que são usados. O Silverdash360 diz quais, compila todos e inicia de novo sozinho. Deixe o console ligado até ele terminar. Isso acontece uma vez para cada versão de um plugin, e uma vez para todos eles depois que o próprio Silverdash360 é atualizado.

Cada um é tentado no máximo duas vezes. Um que não possa ser compilado ainda roda, só que mais devagar.

## Sem imagem depois de mudar o modo de vídeo { #no-picture-after-changing-the-display-mode }

Uma resolução nova volta para a antiga depois de 10 segundos, a não ser que você diga que consegue vê-la, então espere primeiro.

Um modo que você manteve é usado sempre que o Silverdash360 inicia, também depois que o console é levado para outra TV. Se essa TV não puder mostrá-lo, a imagem some quando o Silverdash360 inicia e volta em outros aplicativos. Apague o `display-mode.txt` da pasta `Data` dele para voltar à configuração do próprio console. Com o [servidor de depuração](settings.md#debug-server) ligado, `display.clear` faz o mesmo a partir de um PC.

## Falta um jogo ou aplicativo { #a-game-or-app-is-missing }

- As estantes mostram só os títulos instalados. BACK na estante, **Mostrar**, **Tudo** mostra o resto também.
- **Atualizar biblioteca** nas configurações lê todos os pacotes de novo.
- O homebrew é procurado nas pastas `Apps` e `Games` de `Hdd1` e de `Usb0` a `Usb2`, uma pasta para cada um com um `default.xex` dentro. A pasta de um aplicativo em `Apps` sem ele precisa de um `.xex` com o nome da pasta (`Aurora\Aurora.xex`), ou de um único `.xex`.

## Falta um complemento, jogo salvo ou vídeo baixado { #an-add-on-save-or-downloaded-video-is-missing }

Ao iniciar, ele procura só jogos, aplicativos e temas novos. Os complementos, as atualizações e os jogos salvos de um título são lidos de novo quando você abre a página dele; **Atualizar biblioteca** nas configurações lê tudo, os vídeos baixados também.

## As capas, a loja ou as atualizações não carregam { #art-the-store-or-updates-dont-load }

- Verifique a data e a hora do console. As conexões seguras são recusadas quando o relógio está errado por anos, o que acontece quando um console ficou sem energia. **Ajustar o relógio pela Internet** nas configurações, ligado por padrão, o ajusta quando ele está antes da data da sua versão do Silverdash360; um relógio errado que esteja depois dela não é percebido, então ajuste-o nas configurações do console.
- O console precisa estar na Internet. Ele não precisa do Xbox LIVE, e o Xbox LIVE pode continuar bloqueado.

## Faltam as capas ou o tema { #the-box-art-or-the-theme-is-missing }

- As capas vêm do x360db, ou então do Xbox Marketplace, na primeira vez em que um título é mostrado, então o console precisa da internet uma vez. Um título que não está em nenhum dos dois recebe uma capa do seu tipo.
- O tema em uso fica guardado, então ele aparece na hora ao iniciar. Na primeira vez, ou depois de escolher outro, ele aparece assim que o pacote dele é encontrado.
- Cada perfil tem o seu próprio tema, e o mesmo vale para quando ninguém está conectado: veja [Temas](settings.md#themes).

## Um vídeo não é reproduzido { #a-video-doesnt-play }

- **Este vídeo é protegido contra cópia**: alguns vídeos comprados no Xbox LIVE são criptografados, e só o painel do próprio console pode reproduzi-los.
- Veja [Mídia](media.md#formats) para os formatos. Um arquivo que aparece esmaecido está em um que o Silverdash360 não consegue reproduzir, como RealMedia.
- O console decodifica o vídeo sem a ajuda do chip gráfico, então arquivos 1080p com uma taxa de bits alta podem engasgar. Uma versão 720p do arquivo é reproduzida com mais fluidez.

## Um servidor de mídia não aparece { #a-media-server-isnt-listed }

Veja [Servidores de mídia](media.md#media-servers).

## Começar do zero { #starting-afresh }

O Silverdash360 guarda as configurações, a biblioteca que ele leu, as capas e os logs na pasta `Data`, ao lado do `default.xex` dele. Apague a pasta, ou um arquivo dentro dela, para começar sem ela:

| Em `Data` | |
|---|---|
| `settings.txt` | As opções das suas estantes e as outras configurações |
| `library.bin` | Os jogos, os aplicativos e os outros pacotes do console que ele leu, os mesmos para todos os perfis, para iniciar rápido |
| `Profiles` | Os pacotes próprios de cada perfil, como os jogos salvos e os temas dele, um arquivo por perfil |
| `recent.txt` | O que você jogou recentemente pelo Silverdash360 |
| `Plugins` | O que cada plugin guarda, uma pasta por plugin |
| `store-index.json` | A lista de aplicativos da loja, como foi baixada pela última vez |
| `display-mode.txt` | Um modo de vídeo que você manteve e que as configurações do próprio console não conseguem guardar |
| `ThemeChoice` | O tema que cada perfil escolheu, e o de quando ninguém está conectado |
| `CurrentTheme` | O tema em uso de cada perfil, para aparecer na hora |
| `CustomTheme` | Os temas criados no editor de temas, os de cada perfil e o de quando ninguém está conectado |
| `SavedThemes` | Os temas salvos com **Salvar como...**, para todos |
| `Art` | As capas e os detalhes da loja que ele baixou |
| `Screenshots` | As capturas de tela feitas pelo servidor de depuração |
| `Logs` | O que ele fez: veja [Logs](#logs) |

## Logs { #logs }

- `Data\Logs\silverdash.log` é o que o Silverdash360 fez nesta execução, e `silverdash.log.last` na anterior. Eles são escritos durante a execução, então uma falha os deixa completos até aquele ponto.
- O `default.log`, ao lado do `default.xex`, tem as mesmas linhas e as do próprio runtime, desde antes de o Silverdash360 estar rodando. É ele que se deve olhar quando o Silverdash360 não inicia. O da execução anterior é o `default.log.last`.
- Quando o Silverdash360 se encerra sozinho por causa de um erro, o console mostra uma mensagem com o que deu errado, o código de saída e em qual log olhar: na hora, ou quando o Silverdash360 for iniciado de novo. Uma foto dela ajuda ao relatar um problema. Algumas falhas não deixam mensagem, só o log.

## O que há na pasta { #whats-in-the-folder }

A pasta tem o Silverdash360 e tudo em que ele roda. Além dos arquivos do zip, ela pode ter:

| Na pasta | | Pode apagar |
|---|---|---|
| `Data` | Suas configurações, a biblioteca e as capas: veja [Começar do zero](#starting-afresh) | Sim, mas ele começa do zero |
| `bak` | A versão antes da última atualização: veja [Voltar para a versão anterior](#going-back-to-the-version-before) | Sim |
| `last-exit.txt` | Por que a última execução se encerrou sozinha, para a mensagem do próximo início, que o apaga | Sim |
| `default.log.last` | O `default.log` da execução anterior | Sim |
| `_release` | Uma atualização sendo descompactada | Sim, enquanto nenhuma atualização estiver em andamento. Ela é apagada a cada início |
| `_update` | Uma compilação enviada pelas ferramentas dos desenvolvedores | Sim |
| `aot` | Plugins compilados para este console | Sim. Eles são compilados de novo no próximo uso |
| `Plugins`, `Shells` | Plugins e estilos do painel | Só para removê-los. A loja faz isso com os que ela instalou |

Mantenha o resto: os arquivos `.dll`, incluindo os `.ni.dll`, `Assets`, `Fonts`, `ssl` (os certificados com que as conexões seguras são verificadas), e `files.txt` e `ni.txt`, as listas pelas quais uma atualização se guia.

## Voltar para a versão anterior { #going-back-to-the-version-before }

Uma atualização coloca a versão que ela substitui na pasta `bak`, ao lado do `default.xex`. Para voltar para ela, por FTP a partir de um PC ou com um gerenciador de arquivos no console, enquanto o Silverdash360 não está rodando:

1. Na pasta `Silverdash360`, apague o `default.xex` e todos os arquivos `.dll` ao lado dele.
2. Copie tudo o que há em `bak` para a pasta `Silverdash360`, substituindo os arquivos que estão lá.
3. Inicie o `default.xex`.

Suas configurações em `Data` ficam. `bak` guarda só a última versão, até a próxima atualização. Uma atualização feita copiando arquivos de um PC deixa ali só as bibliotecas de código que sobraram, então copie antes a pasta para fora do console se você talvez queira voltar.

### Para a 0.5.0, a versão Silverlight { #going-back-to-050 }

Depois da mudança da 0.5.0 ou anterior, `bak` tem a 0.5.2, a última versão Silverlight, inteira: os passos acima a iniciam de novo. Ela oferece a versão nova na tela de atualização, onde **Ignorar esta versão** faz ela parar de perguntar. Ela some de `bak` depois da primeira atualização da própria versão nova. Depois disso, copie o pacote base antigo com o `Silverdash360-0.5.0.zip` das [versões publicadas](https://github.com/Digiex/Silverdash360/releases) para uma pasta só dele, não por cima da versão nova.

## No xenia { #in-xenia }

O emulador xenia roda o Silverdash360 para dar uma olhada, mas nem tudo funciona nele: ninguém está conectado, a loja não tem unidade onde instalar, o teclado do console não abre, e a página Vídeo em **Configurações do sistema** pode encerrar a execução.

## Ainda com problemas { #still-stuck }

Quando nada disso ajudar, [relate o problema](issues.md#reporting-a-problem) no GitHub; o `Logs\silverdash.log.last` da execução que deu errado ajuda.
