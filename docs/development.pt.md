# Desenvolvimento { #development }

O Silverdash360 é escrito em C# e XAML para a plataforma Silverlight do Xbox 360, e é compilado com o SDK do [Silverlight360](https://github.com/Digiex/Silverlight360).

## Compilação { #building }

Você precisa do que o Silverlight360 precisa (veja o [guia de primeiros passos](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) dele), incluindo um perfil de runtime (veja [O runtime](#the-runtime)). Primeiro, uma vez depois de clonar, no PowerShell:

```powershell
.\tools\Configure.ps1
```

Ele encontra o Silverlight360: `-Sdk <folder>`, a variável de ambiente `SILVERLIGHT360`, a última configuração, ou um clone do `Silverlight360` ao lado deste repositório; se não houver nenhum, ele se oferece para cloná-lo ali (`-CloneSdk` sem perguntar). Depois ele executa o próprio `tools\Configure.ps1` do Silverlight360, que verifica o MSBuild, o SDK do Silverlight 3 e o perfil de runtime, obtém o XboxNGen e encontra o xenia-edge (ou se oferece para baixá-lo); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` e `-NonInteractive` são repassados a ele. Em seguida ele baixa a versão do [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), de que o pacote precisa para HTTPS, verifica-a com o SHA-256 dela e a descompacta em `lib\Silverlight360.Https` (o git a ignora). Por último, ele verifica o que as outras ferramentas deste repositório precisam, tudo opcional, já que compilar não precisa de nada disso: Python 3.7 ou posterior para `tools\deploy.py`, `tools\screenshot.py` e os testes, a CLI do GitHub para `tools\Release.ps1` e o MkDocs para a documentação. O que ele encontrou vai para `config.json` (o git o ignora), então as outras ferramentas não precisam de `-Sdk`; `.\tools\Configure.ps1 -Show` o mostra. Execute-o de novo depois de instalar algo que ele diz estar faltando, ou para atualizar o XboxNGen.

Depois:

```powershell
.\tools\Build.ps1 -Debug
```

Toda compilação é de um de dois tipos:

- `-Debug` inicia com o servidor de depuração ligado (veja abaixo) e vai para `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` e os testes a usam.
- `-Release` inicia com o servidor de depuração desligado, até que Configurações > **Servidor de depuração** o ligue, e vai para `src\Silverdash360\bin\Release\xbox\`. As compilações para outras pessoas são deste tipo. `tools\Run.ps1 -Release` a executa.

As duas compilam o `Silverdash360.dll` para uma imagem nativa, `Silverdash360.ni.dll`, com o [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (como o `Build-XboxApp.ps1` do SDK faz por padrão; veja a página de [imagens nativas](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) dele), então o código do painel roda compilado em vez de pelo interpretador de IL do runtime: em um console, os benchmarks dele rodam de dezenas a centenas de vezes mais rápido. Isso executa o [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b ou posterior), o que o `tools\Configure.ps1` configurou, por um minuto mais ou menos, e não funciona enquanto outro xenia-edge estiver rodando. `-NoNGen` compila sem a imagem, mais rápido; esse pacote roda interpretado. A imagem não é assinada, o que os consoles em que o Silverdash360 roda permitem.

Uma imagem está presa ao `Silverdash360.dll` exato a partir do qual foi feita: uma deixada ao lado de um `Silverdash360.dll` mais novo faz o runtime parar ao iniciar. Uma compilação sempre tem uma que combina ou nenhuma, e `tools\deploy.py`, `tools\Run.ps1 -Install` e a atualização pelo aplicativo renomeiam ou apagam uma imagem instalada quando o que eles colocam não tem nenhuma. As configurações listam **XboxNGen** enquanto a imagem está carregada, como a licença do XboxNGen pede.

`-AppOnly` grava só os arquivos próprios do Silverdash360, sem o runtime mas com a imagem nativa, em `bin\<Debug|Release>\app\`. A imagem é feita primeiro no pacote completo, que fica em `bin\<Debug|Release>\xbox\`, e só serve para um runtime feito a partir do mesmo aplicativo doador que o perfil do SDK (o do Plex, como o do pacote base); `-NoNGen` a deixa de fora. `-Sdk` escolhe outro SDK diferente do que o `Configure.ps1` encontrou, como a variável de ambiente `SILVERLIGHT360` faz.

O pacote roda como o título de onde veio o perfil de runtime do SDK (o Plex, por padrão), então ele é iniciado como esse aplicativo. O servidor de depuração escuta na porta 4601 sem senha, e é por isso que as compilações Release o deixam desligado: ligá-lo permite que qualquer pessoa na rede controle o painel.

## O runtime { #the-runtime }

O Silverdash360 roda na plataforma Silverlight com a qual os próprios aplicativos do console foram lançados: o runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` e o resto) e os assemblies do framework dele. Eles são da Microsoft e do aplicativo doador, então as versões no GitHub têm só os arquivos próprios do Silverdash360, e os usuários obtêm o runtime com o pacote base do [tópico da Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (veja [Instalação](install.md)). Para compilar o Silverdash360, ou para criar o pacote base, crie o runtime você mesmo a partir do aplicativo do Plex para Xbox 360, versão 0.0.0.7, extraído; o [guia de primeiros passos do Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) diz onde obtê-lo e como extraí-lo. No PowerShell, na pasta do Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

O runtime é a pasta `runtime\plex-2015\package` que ele cria, uma vez para todas as versões do Silverdash360. Uma compilação junta esse runtime e os arquivos do Silverdash360; copiar os arquivos do zip de uma versão por cima de uma cópia dessa pasta faz o mesmo. O `default.xex` do pacote é o da plataforma, alterado para remover o título do aplicativo doador, então ele só inicia em um console que executa homebrew.

## Versões { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

O `Release.ps1` faz uma compilação Release dos arquivos próprios do Silverdash360 (`Build.ps1 -Release -AppOnly`, os que o `XboxAppOnly` do SDK lista), compacta-os em um zip com um `INSTALL.txt` e publica o zip no GitHub Releases com os commits desde a última versão como notas. O zip não tem `default.xex`, runtime nem assemblies do framework, nem imagens deles: eles são da Microsoft e do aplicativo doador, e o script para se algum deles estiver lá, então quem o instala o coloca por cima do pacote base ou de um perfil de runtime próprio.

O zip sempre tem também a imagem nativa do seu `Silverdash360.dll`, que a compilação faz no pacote Release completo, e o `NativeImage.txt`, o runtime com o qual a imagem foi feita: cada uma das imagens nativas do runtime e o `xcoreclr.dll`, com o tamanho. O runtime do pacote base é esse (o do Plex). A atualização pelo aplicativo só instala a imagem quando os arquivos na pasta do painel batem com o registro; caso contrário, ela deixa a imagem de fora e o painel roda interpretado. O `INSTALL.txt` diz para deixá-la de fora manualmente por cima de outro runtime.

Toda versão tem um número maior que a anterior, com a tag `v<version>`. Esse número é o `Silverdash360Version` em `Silverdash360.csproj` quando ele é maior que o da última versão, então uma versão menor ou maior pode ser definida manualmente; caso contrário, o script aumenta o número de patch da última versão (ou a parte que `-Bump Minor` ou `-Bump Major` indicar). Uma versão nova é gravada em um commit no arquivo do projeto e esse commit é enviado com push, então a versão é compilada e marcada a partir dele; tudo antes dele já precisa estar em commits e enviado. O título da versão tem o número da compilação que as configurações mostram. O script precisa da CLI do GitHub (`gh`) conectada. `-DryRun` mostra a versão, compila o zip e mostra as notas, sem fazer commit, push nem publicar. `-Highlight 'Huge performance improvements'` coloca linhas no topo das notas, acima dos commits; a tela de atualização mostra as primeiras linhas das notas. `-NotesFile <file>` usa um arquivo Markdown de notas escritas para os usuários do painel em vez dos commits; a tela de atualização mostra as primeiras 12 linhas dele como texto simples, então coloque o mais importante primeiro, uma linha para cada coisa.

`.\tools\Release.ps1 -Console` cria o pacote base que o [tópico da Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) oferece, e não publica nada: o pacote Release completo, com o runtime incluído, em uma pasta `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) para copiar para o console. Ele tem os arquivos do aplicativo doador e da Microsoft, então é publicado na Digiex e não no GitHub. Ao lado da pasta, ele tem `install_updates.cmd` e `install_updates.command` (`tools\package`), que baixam a versão mais recente do GitHub e colocam os arquivos dela na pasta como a própria atualização do painel faz: verificados com o SHA-256 do GitHub, sem o `INSTALL.txt`, e sem as imagens nativas por cima de um runtime diferente do que o `NativeImage.txt` lista.

## A documentação { #the-documentation }

Este site é a pasta `docs`, compilada com o [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Um push para o `master` que a altera a publica no GitHub Pages (`.github/workflows/docs.yml`). Para visualizá-la:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Servidor de depuração e testes { #debug-server-and-tests }

Enquanto o servidor de depuração está ligado (desde o início em uma compilação Debug; em uma compilação Release assim que Configurações > **Servidor de depuração** o liga), ele recebe comandos na porta TCP 4601, um por linha, e responde com uma linha de JSON: o que a biblioteca contém, as funções do próprio console chamadas diretamente, a memória, o log, o que está na tela, apertos de botões, taxas de quadros e benchmarks do trabalho do próprio painel. As configurações mostram o endereço dele. A configuração fica guardada, então uma compilação instalada por cima de uma com ele ligado inicia com ele ligado; ele não tem senha, então qualquer pessoa na rede pode controlar o painel enquanto ele está ligado.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

O primeiro executa os testes de API, funcionais e de desempenho no console e pode comparar o desempenho com uma execução anterior; o segundo é um shell para digitar comandos. Veja [tests/README.md](../tests/README.md) para os comandos, o protocolo e como adicionar testes.

Para colocar uma compilação nova no console e iniciá-la, pelo próprio servidor FTP do painel e pelo servidor de depuração:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Ele encontra de onde o painel roda (senão, `/Hdd1/Apps/Silverdash360`), envia só os arquivos que mudaram, inicia a compilação nova por uma pasta de preparação para que nenhum arquivo em execução seja sobrescrito, verifica se ela subiu e executa os testes indicados depois de `--`. Veja [Deploying a build](../tests/README.md#deploying-a-build).

## Execução no xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` dá ao xenia uma pasta de conteúdo própria, para que o painel possa ser testado com um conjunto conhecido de pacotes sem mexer nos do xenia (veja [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). O painel precisa das funções do XAM abaixo, que o xenia-edge ainda não tem; elas estão no branch `pr-dashboard-content`, para serem propostas ao xenia-edge.

| Função | Para que o painel a usa |
|---|---|
| `XamContentAggregateCreateEnumerator` | Todos os pacotes de todos os títulos, como o painel do console os lista |
| `XamContentGetMetaDataInternal` | Os nomes, a descrição e as imagens do cabeçalho de um pacote |
| `XamContentLaunchImageInternalEx` | Iniciar um pacote |

O disco rígido do xenia só tem a pasta `Content` dele, então uma compilação executada a partir de `bin\Debug\xbox` não consegue salvar a biblioteca, as imagens nem os logs. Para que ela os salve, instale-a na pasta de conteúdo: `-Install` copia a compilação para `<ContentRoot>\Silverdash360` e a executa de lá, onde o painel se encontra como `/Hdd1/Content/Silverdash360` e guarda os dados em `Data` ao lado dele. `-Fresh` apaga essa `Data` antes, como em uma instalação nova.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Capturas de tela para a documentação { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tira as capturas de tela da documentação de um painel em execução; `tools/Screenshots.ps1` faz isso no xenia, um idioma de cada vez, como um console configurado nesse idioma e em um país que o fala, com os títulos da biblioteca de teste:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

As em inglês são `docs/images/<name>.webp`, as outras `<name>.<language>.webp`, que as páginas da documentação nesse idioma mostram ([Traduzir a documentação](translating.md#translating-the-docs)).

### A biblioteca de teste { #the-test-library }

Para testar a interface com uma biblioteca de qualquer tamanho onde há pouco instalado, como no xenia, as compilações Debug têm uma biblioteca de teste: pacotes inventados para títulos reais, listados com os do console. As estantes, os filtros, a pesquisa, o armazenamento e as páginas de títulos os tratam como pacotes reais, e as capas e os detalhes deles vêm do x360db e do xdb pelo ID de título, como os de qualquer título. Nada deles está em uma unidade, então iniciar um só diz que ele está na biblioteca de teste, e eles não ficam guardados no cache da biblioteca.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (ou o `library.test` do servidor de depuração, também em um console) recebe quantos títulos de cada tipo: jogos de Xbox 360, Arcade, Indie e XNA, jogos do Xbox original e aplicativos, até 50 de cada aqui, ou `all` para todos, uns 7.000, ou `off`. `library.test` lê a biblioteca de novo na hora. No xenia, fique em uns 300 de cada tipo: com mais, o xenia para com "Overflowed stackpoints" enquanto a biblioteca é lida, o que não acontece em um console (ele mostra 1.000 de cada tipo, uns 3.800 títulos, ao lado dos seus). Os 12 primeiros jogos têm cada um um complemento, uma atualização de título e um jogo salvo, para o conteúdo da página do título. Eles ficam em um dispositivo de armazenamento próprio, **Biblioteca de teste** nas opções das estantes.

Os títulos são `tests/library/TestLibrary.tsv`, que o `tools/test_library.py` cria: os jogos de Xbox 360 do `games.json` do x360db, os jogos do Xbox original do xdb, e os aplicativos de um dump de aplicativos extraído (`--apps <folder>`, a pasta de cada aplicativo com o `default.xex` dele, lido com o xextool). Execute-o de novo para atualizar os títulos.

Para conectar um perfil no início, passe `--logged_profile_slot_0_xuid=<offline XUID>` em `-ExtraArgs`; o xenia guarda na configuração dele as flags que recebe, então apague essa linha lá para iniciar de novo sem ninguém conectado. Entrar e sair enquanto o painel está rodando é feito no menu Profile do xenia.

O painel grava o que faz no log do xenia como `(DbgPrint) [Silverdash] ...`. Para o servidor FTP, execute com `--systemlink_transport=off` (por exemplo `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): caso contrário, a emulação de System Link do xenia leva os sockets do painel e nada escuta no PC. O xenia move a porta 21 para a 10021, e o disco rígido ali só tem a pasta `Content` dele.

## Como funciona { #how-it-works }

Tudo é C#. As funções do próprio console são chamadas com `DllImport` por ordinal, com as estruturas passadas como buffers big-endian fixados: `NativeBuffer` e `BigEndian`, da biblioteca comum do Silverlight360, Silverlight360.Common ([a documentação dela](https://digiex.github.io/Silverlight360/common-library/)), que a compilação do SDK referencia e empacota ao lado do `Silverdash360.dll`, com a sua própria imagem nativa.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

A biblioteca é lida do jeito que o painel do console a lê:

1. **Conteúdo**: `XamContentAggregateCreateEnumerator` sobre todos os títulos, para o conteúdo comum e para o perfil conectado, retornando registros `XCONTENT_DATA_INTERNAL` de 0x200 bytes: de todos os tipos em um primeiro início ou em uma atualização completa, e senão, dos tipos que iniciam jogos e aplicativos (veja abaixo).
2. **Metadados**: `XamContentGetMetaDataInternal` por pacote, para os nomes, a descrição, a editora, a versão, o tamanho e as miniaturas.
3. **Perfil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` para o cartão de jogador, `XamUserCreateTitlesPlayedEnumerator` e `XamUserCreateAchievementEnumerator`, e `XamReadTile` para os ícones dos jogos e as imagens de jogador.
4. **Início de títulos**: `XamContentLaunchImageInternalEx` com o registro do pacote, depois de verificar que ele não está baixado pela metade nem danificado. Um executável de uma pasta Apps ou Games inicia com `XamLoaderLaunchTitleEx` e as flags 0, com a pasta dele como a unidade D:.
5. **FTP**: o Winsock do console (`Socket`: `Services/NetSockets.cs`) em threads próprias, e as chamadas de arquivo do kernel nos caminhos de dispositivo das unidades.

O `LibraryCache` guarda os registros e os metadados dos cabeçalhos na pasta `Data` da pasta em que o painel está instalado: os pacotes do console e os executáveis de Apps e Games, os mesmos não importa quem esteja conectado, em `library.bin`, e os pacotes próprios de cada perfil (os jogos salvos e os temas dele) em `Profiles\<offline XUID>.bin`. Um pacote é do perfil quando a enumeração do perfil o encontrou, não importa o que diga o XUID do registro dele. Ao iniciar, a biblioteca salva é mostrada primeiro, os pacotes do console com os do perfil conectado. Depois só os tipos que iniciam jogos e aplicativos, com as instalações de disco e os temas, são listados de novo: em um console, cada tipo listado custa mais de 2 s por menos pacotes que tenha, mais uns 16 ms por pacote, e esses são algumas centenas de milhares. Os nove tipos são listados ao mesmo tempo, uma thread para cada, já que as listagens do console se sobrepõem: 25 s um depois do outro, 13 s ao mesmo tempo (o `library.types` do servidor de depuração mede os dois). Complementos, jogos salvos, itens de avatar, vídeos e o resto ficam como foram salvos; a página de um título lista de novo os pacotes desse título (um complemento que contém um aplicativo, como o Air Band, guarda o que foi encontrado nele), e **Atualizar biblioteca** nas configurações lista tudo. Só os pacotes que os arquivos não conhecem têm os cabeçalhos lidos. Sem ninguém conectado, só os do console são mostrados. Um perfil que entra ou sai pelo Guia muda só a parte do perfil: o arquivo e a enumeração do perfil novo são lidos, os títulos que ele e o perfil antigo tocam são montados de novo (ou copiados, quando só as estatísticas de jogo e os jogos salvos deles mudam), e os pacotes do console ficam como estão. Uma entrada durante uma atualização pausa a atualização até o perfil ser mostrado. O `library.profile` do servidor de depuração mede esse passo a passo e o compara com uma montagem completa. A leitura da biblioteca, as imagens e o Marketplace pausam enquanto o usuário se move (`UiIdle`), e um salvamento é gravado em um arquivo novo antes de o antigo ser substituído, então iniciar um jogo no meio do caminho não o perde.

**Temas**: o tema em uso fica guardado por perfil em `Data\CurrentTheme\<offline XUID>`: os papéis de parede dele e as cores calculadas a partir do primeiro, com `theme.txt` dando o nome do tema (`package:<title>/<file>` ou `builtin:<n>`). Um início só lê a escolha de tema do perfil; quando ela dá o nome do tema guardado, os papéis de parede e as cores vêm de lá, sem montar o pacote nem amostrar um papel de parede de novo. Os arquivos de tema não mudam, então só o nome é comparado. A lista dos temas integrados é lida do DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` em um console) só quando o seletor de temas precisa dela. Um tema de imagens criado no Menu Xbox guarda o papel de parede como pixels brutos em vez de um JPEG: ` RGB`, a largura e a altura como palavras big-endian, e depois bytes de vermelho, verde e azul uma fileira de cada vez; o `WallpaperImage` os transforma nos pixels de um `WriteableBitmap` em segundo plano. O tema escolhido também é de cada perfil, e de quando ninguém está conectado, em `Data\ThemeChoice\<offline XUID or Nobody>.txt`; um sem escolha segue o tema do Menu Xbox, que, com ninguém conectado, é a aparência própria do Silverdash. Os temas do editor ficam guardados por perfil em `Data\CustomTheme` e, os salvos para todos, em `Data\SavedThemes`.

**Mídia**: o player da plataforma só reproduz a partir de um URI, então o painel serve a ele um arquivo de uma unidade por HTTP no próprio console (porta 4602, com uma chave criada a cada início em cada URL). Os arquivos de um servidor de mídia passam pelo mesmo servidor, já que o player não reproduz a partir de outra máquina. Os servidores de mídia são encontrados com uma pesquisa SSDP e navegados pelo ContentDirectory deles; `tests/dlna_server.py` é um pequeno para testar isso.

**Imagens** (`Services/MarketplaceArt.cs`): a capa, o fundo, o banner e o ícone vêm primeiro do [x360db](https://github.com/xenia-manager/x360db), das cópias dele no GitHub Pages (`titles/<title ID>/artwork/`; as de um jogo do Xbox original sob o lançamento dele no Xbox Originals, como o Marketplace o tem), guardadas como `Data\Art\<title ID>\x360db-<file>`, para o que ainda não está guardado do Marketplace (as imagens guardadas de lá ficam). A capa de um jogo do Xbox original que o x360db não tem vem do [xdb](https://github.com/xemu-project/xdb), a miniatura de 256 por 365 da capa dele (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, então 4D530002 é `MS/002`), sob o ID do próprio jogo, guardada como `xdb-boxartlg.jpg`; sem eles, e para as capturas de tela, do Xbox Marketplace (`download.xbox.com` e o catálogo, por HTTP). Os detalhes de um título (o nome, a descrição, o gênero, o desenvolvedor, a editora e a data de lançamento) também vêm do `info.json` do x360db, guardado como `x360db-info.json`, e do catálogo só para um título que o x360db não tem. O GitHub só serve HTTPS. O `HttpWebRequest` da plataforma faz HTTPS, mas só com as autoridades de certificação antigas do console (hoje ele chega a `api.github.com` e ao GitHub Pages, não a `github.com` nem a `example.com`) e na thread da interface, então isso passa pelo [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl sobre Mbed TLS com TLS 1.2 e 1.3, como `https360.dll` ao lado do `default.xex` com o `cacert.pem`, os certificados raiz da Mozilla, chamado pelo `HttpsClient` em `Silverlight360.Https.dll`, que o projeto referencia. O aplicativo o inicia com um heap de 16 MB (`App.xaml.cs`), não os 96 MB da biblioteca. O `tools\Configure.ps1` os baixa da versão dele no GitHub, verificados com o SHA-256 dela, em `lib/Silverlight360.Https` (o git o ignora); uma versão mais nova é uma mudança de `$httpsVersion` e `$httpsSha256` lá. Ele carrega em 0x8D000000, uma base livre no processo de um aplicativo Silverlight no console. Um arquivo que uma fonte não tem deixa uma marca `.missing`, pedida de novo depois de 7 dias, e uma fonte que não pode ser alcançada é deixada de lado por 2 minutos sem atrasar a outra. O `net.https <url>` do servidor de depuração faz uma requisição pelo Silverlight360.Https. O `net.dropin` registra o substituto direto do Silverlight360.Https (`HttpsRequestCreator`) para `https://` até o painel reiniciar, então `net.fetch` (um `HttpWebRequest`) e `net.webclient` (um GET do `WebClient`, ou com um corpo um POST) passam por ele; o próprio painel não o registra.

**Configurações do sistema** (`Services/ConsoleSettings.cs`): as Configurações do Console do Menu Xbox (dash 2.0.17559) lidas e gravadas como ele faz: as configurações do XConfig por `ExGetXConfigSetting`/`ExSetXConfigSetting` (categoria de usuário 3, categoria Xbox 7), as opções do driver de vídeo (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` e o controlador do sistema para o controle remoto. As Configurações de Rede (`Services/NetworkSettings.cs`, `Native/XNet.cs`) passam pela configuração de rede do xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, depois `XnpConfig`; o xam a guarda criptografada na categoria 5 do XConfig) e pelas opções do adaptador sem fio (`XNetGetOpt`/`XNetSetOpt`); Estatísticas da Rede mede com os sockets do console, um eco UDP para `x1ds.xboxlive.com:3074`, um upload para `networktest.xboxlive.com` e um download HTTP de `speedtest.xboxlive.com`, como o Menu Xbox faz. Informações do Sistema (`Services/SystemInfo.cs`) lê o número de série e o ID do console com `XeKeysGetKey`/`XeKeysGetConsoleID`, as versões do kernel pelas exportações dele, e os códigos de suporte como o Menu Xbox os monta, menos E e P: `XamPackageManagerGetAuthoritativeManifestVersion` derruba o console quando um aplicativo a chama, então esses dois ficam de fora. Para uma tela HDMI ou DVI, a lista de resoluções acrescenta os modos que `VdEnumerateVideoModes` dá, mas isso chama de volta código gerenciado, o que o runtime do console recusa (a tela do xenia nunca chega tão longe); a lista de HDTV é mostrada no lugar. Uma resolução é registrada com `VdSetDisplayModeOverride` para o próximo início da tela. As listas dela, os 83 fusos horários, as 42 localidades e as listas de idiomas, estão em `ConsoleSettingsTables.cs`. O Menu Xbox aplica uma configuração de vídeo reiniciando a própria tela; o Silverdash360 reinicia no lugar, e para uma resolução guarda a antiga em `Data\display-trial.txt` para colocá-la de volta, a não ser que o início na nova seja confirmado em 10 segundos. Ao reiniciar a partir de uma página de configurações, ele volta para essa página pela seção Configurações e por Configurações do sistema (`Data\settings-return.txt`), então o B volta pelo mesmo caminho. Os comandos de ajuste do controlador do sistema (o 0x95 do Controle Remoto) vão sem buffer de resposta: `HalSendSMCMessage` espera uma resposta com o kernel retido, e eles não enviam nenhuma. O `xconfig.get <category> <setting> <size>` e o `xconfig.av` do servidor de depuração os leem.

**Atualizações**: a versão mais recente vem da API do GitHub por HTTPS pelo Silverlight360.Https (veja **Imagens**), em uma thread em segundo plano, e o zip vem do download da versão, seguindo o redirecionamento dele para o armazenamento de arquivos do GitHub. A 0.1.4 e anteriores buscam pelo `HttpWebRequest` da plataforma, que chega à API do GitHub com as autoridades de certificação do próprio console; o Silverlight360.Https mantém as atualizações funcionando se os certificados do GitHub passarem para uma autoridade que o console não conhece. O zip é verificado com o tamanho e o SHA-256 da versão, os arquivos dele são gravados ao lado dos do painel como `.new`, cada arquivo em execução é renomeado para `.old` (o sistema permite isso para um arquivo em uso) e o novo é colocado no lugar dele; uma falha coloca os antigos de volta. A imagem nativa de uma versão só é instalada por cima do runtime que o `NativeImage.txt` dela registra; sem ele, a atualização também renomeia um `Silverdash360.ni.dll` instalado para `.old`, e o painel roda interpretado. O painel reinicia, e o próximo início apaga os arquivos `.old`. As compilações Debug não procuram sozinhas; o `update.check`, o `update.verify` e o `update.install` do servidor de depuração testam isso.

## Como estender { #extending-it }

- **Uma nova seção do hub**: implemente `IDashboardModule` (ou derive de `DashboardModule`) e adicione-a ao `ModuleRegistry`, ou chame `ModuleRegistry.Register` antes de o hub ser mostrado. Uma seção fornece uma exibição, um cabeçalho, uma ordem e uma legenda, e passa para o hub as bordas esquerda e direita do direcional com `ForwardEdges`.
- **Uma nova configuração básica**: adicione um `BasicSetting` a `BasicSettings.All` com `Since` um a mais que o mais recente. As configurações a listam, e a tela de boas-vindas abre uma vez depois da atualização que a traz, com ela marcada como nova.
- **Distinguir mais aplicativos dos jogos**: adicione um `ITitleClassifier` a `Library.Classifiers`. Os classificadores são consultados em ordem e a primeira resposta vale.
- **Outra fonte de conteúdo**: implemente `IContentSource`, por exemplo para listar pacotes de um compartilhamento de rede, e passe-a para `Library`.
- **Uma nova exibição de títulos**: `TileGrid` aceita qualquer `ITileTemplate`. `RowTemplate` cria linhas a partir de uma descrição `RowData`, e `CoverTileTemplate` cria capas.
