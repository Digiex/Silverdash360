# Desenvolvimento { #development }

O Silverdash360 é escrito em C# e XAML sobre o .NET 10 e o Avalonia, e é compilado para o Xbox 360 com o [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Compilação { #building }

Você precisa do Windows, do [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) e do Xbox360ADK em uma pasta chamada `Xbox360ADK` ao lado deste repositório, ou em qualquer outro lugar se a variável de ambiente `ADK360` indicar a pasta dele. O zip do kit nas [versões](https://github.com/Digiex/Xbox360ADK/releases) dele já traz o runtime do console compilado; um clone do repositório dele precisa de um [compilado a partir do código-fonte](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). A compilação antecipada também precisa do [xenia-edge](https://github.com/has207/xenia-edge), cujo local é informado ao kit uma única vez, a partir da pasta dele no PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Depois, na mesma pasta:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

O pacote fica em `src\Silverdash360\bin\Release\xbox\`: tudo de que o Silverdash360 precisa para rodar está nele, então copie a pasta para o console e inicie o `default.xex` dela.

- `-Aot` compila o código antecipadamente em imagens nativas, os arquivos `.ni.dll`. O compilador é o do próprio console, então ele roda no xenia, ou em um kit de desenvolvimento com `-CompileOn Devkit`. `aot-assemblies.txt` lista os assemblies que ele compila e `app.aotprofile`, os métodos. Veja a página [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) do kit.
- Sem essa opção, a compilação é mais rápida e não precisa do xenia, mas o console compila o código enquanto o executa: assim, o Silverdash360 levava 18 segundos para iniciar, contra uns 5.
- O servidor de depuração fica desligado até que Configurações > **Servidor de depuração** o ligue. Um arquivo chamado `debug-server` ao lado do `default.xex` o liga em cada execução enquanto estiver lá, para testes. Ele não tem senha, então deixe esse arquivo de fora das compilações para outras pessoas.

A versão para PC é um projeto à parte: veja [Em um PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) tem notas sobre como a versão do console surgiu e o que foi medido, e [PLUGINS.md](../PLUGINS.md) trata de como criar plugins e estilos do painel.

## Lançar uma versão { #releasing }

1. Os testes passam em um console, também nos retail (`tests/run_tests.py`), com a compilação que vai ser lançada.
2. `docs` e as imagens dela mostram o que a versão nova faz, e `Silverdash360Version` no arquivo do projeto é a versão nova. Faça um commit.
3. O `AutoUpdate.zip` é o do branch `silverlight-autoupdate` (veja o `AUTOUPDATE.md` dele), a última versão para o Silverlight, que passa para esta os consoles com a 0.5.0 ou uma anterior; ele é o mesmo em todas as versões.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` cria os zips em `dist` e os verifica: tudo em commits, a versão maior que a última lançada, o pacote deste commit, as imagens nativas e as licenças dele presentes, e nada que tenha sobrado de um teste nele. `-Trial` transforma o que ele encontra em avisos, para zips que ficam no seu PC. `.\tools\Release-Windows.ps1` cria o do PC, `Silverdash360-Windows-<version>.zip` (Windows de 64 bits com o seu próprio .NET, e `files.txt` com o nome de cada arquivo), com as mesmas verificações; o atualizador da versão para PC só aceita esse.
5. Preencha `dist\release-notes.md`. A tela de atualização da 0.5.0 mostra as 12 primeiras linhas como texto simples, então como a atualização é feita vem primeiro.
6. Execute o teste de atualização, pelo qual toda versão precisa passar: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Para o zip do Xbox 360 e o zip do Windows em `dist`, ele faz a última versão lançada atualizar a si mesma para a nova, e a nova atualizar a si mesma para uma posterior (o mesmo commit compilado de novo como 999.0.0), cada uma pelo seu próprio atualizador a partir de um servidor no PC que responde como o GitHub. O zip do Windows é testado no PC, sem janela; o zip do Xbox 360, em um console com um painel em execução e o servidor de depuração dele ligado, em uma pasta própria do teste (`-Folder`). O que passou vai para `dist\Silverdash360-<version>-update-test.json` com o SHA-256 de cada zip, então um zip criado de novo precisa do teste de novo. Os detalhes estão em `tests/README.md`.
7. Marque o commit com a tag `v<version>`, envie a tag com push e publique com `.\tools\Publish-Release.ps1`: um pré-lançamento (pre-release) com os quatro zips e os arquivos `.sha256` deles. Ele não publica nada a menos que os dois zips, como estão agora, tenham passado no teste de atualização (`-Check` só verifica). Verifique se o `AutoUpdate.zip` é o primeiro pelo nome: a 0.5.0 pega o primeiro zip que houver.
8. Teste a partir dos próprios arquivos do GitHub antes que ela seja oferecida a todos os painéis: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` em um console (`update.url` na 0.5.2, veja `AUTOUPDATE.md`). Depois, torne-a a mais recente: `gh release edit v<version> --prerelease=false --latest`. Guarde o `Silverdash360-<version>-build.txt`: ele tem os commits e o runtime com que a versão foi compilada.

## A documentação { #the-documentation }

Este site é a pasta `docs`, compilada com o [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Um push para o `master` que a altera a publica no GitHub Pages (`.github/workflows/docs.yml`). Para visualizá-la:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Servidor de depuração e testes { #debug-server-and-tests }

Enquanto o servidor de depuração está ligado (assim que Configurações > **Servidor de depuração** o liga, ou desde o início com um arquivo `debug-server` ao lado do `default.xex`), ele recebe comandos na porta TCP 4601, um por linha, e responde com uma linha de JSON: o que a biblioteca contém, as funções do próprio console chamadas diretamente, a memória, o log, o que está na tela, apertos de botões, taxas de quadros e benchmarks do trabalho do próprio painel. As configurações mostram o endereço dele. A configuração fica guardada, então uma compilação instalada por cima de uma com ele ligado inicia com ele ligado; ele não tem senha, então qualquer pessoa na rede pode controlar o painel enquanto ele está ligado.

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

Com uma compilação feita, a partir da pasta do kit:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Ele mostra o log do painel conforme é gravado e para o xenia depois dos segundos indicados. O painel lê os pacotes com funções do console que versões mais antigas do xenia-edge não têm, então use uma atual. As Configurações do sistema não conseguem ler as configurações do console lá.

O xenia dá ao título que inicia uma unidade própria, então o painel não consegue saber de onde está rodando, e o disco rígido do xenia só tem a pasta `Content` dele. Para que ele guarde as configurações, a biblioteca e as imagens, copie o pacote para `Content\Silverdash360` na pasta de conteúdo do xenia e execute-o de lá: o painel se encontra como `/Hdd1/Content/Silverdash360` e guarda os dados em `Data` ao lado dele. Apague `Data` para começar como em uma instalação nova.

### Capturas de tela para a documentação { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tira as capturas de tela da documentação de um painel em execução com o servidor de depuração ligado, em um console ou no xenia, um idioma de cada vez. `--test-library` enche as estantes com os títulos da biblioteca de teste para elas:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

As em inglês são `docs/images/<name>.webp`, as outras `<name>.<language>.webp`, que as páginas da documentação nesse idioma mostram ([Traduzir a documentação](translating.md#translating-the-docs)).

### A biblioteca de teste { #the-test-library }

Para testar a interface com uma biblioteca de qualquer tamanho onde há pouco instalado, como no xenia, há uma biblioteca de teste: pacotes inventados para títulos reais, listados com os do console. As estantes, os filtros, a pesquisa, o armazenamento e as páginas de títulos os tratam como pacotes reais, e as capas e os detalhes deles vêm do x360db e do xdb pelo ID de título, como os de qualquer título. Nada deles está em uma unidade, então iniciar um só diz que ele está na biblioteca de teste, e eles não ficam guardados no cache da biblioteca.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Ela precisa do `tests/library/TestLibrary.tsv` copiado para o lado do `default.xex`, já que os pacotes não o têm. O `library.test` do servidor de depuração recebe quantos títulos de cada tipo: jogos de Xbox 360, Arcade, Indie e XNA, jogos do Xbox original e aplicativos, até 50 de cada aqui, ou `all` para todos, uns 7.000, ou `off`. `library.test` lê a biblioteca de novo na hora. No xenia, fique em uns 300 de cada tipo: com mais, o xenia para com "Overflowed stackpoints" enquanto a biblioteca é lida, o que não acontece em um console (ele mostra 1.000 de cada tipo, uns 3.800 títulos, ao lado dos seus). Os 12 primeiros jogos têm cada um um complemento, uma atualização de título e um jogo salvo, para o conteúdo da página do título. Eles ficam em um dispositivo de armazenamento próprio, **Biblioteca de teste** nas opções das estantes.

Os títulos são `tests/library/TestLibrary.tsv`, que o `tools/test_library.py` cria: os jogos de Xbox 360 do `games.json` do x360db, os jogos do Xbox original do xdb, e os aplicativos de um dump de aplicativos extraído (`--apps <folder>`, a pasta de cada aplicativo com o `default.xex` dele, lido com o xextool). Execute-o de novo para atualizar os títulos.

Para conectar um perfil no início, inicie o xenia com `--logged_profile_slot_0_xuid=<offline XUID>`; o xenia guarda na configuração dele as flags que recebe, então apague essa linha lá para iniciar de novo sem ninguém conectado. Entrar e sair enquanto o painel está rodando é feito no menu Profile do xenia.

Para o servidor de depuração e o servidor FTP, inicie o xenia com `--systemlink_transport=off`, se ele tiver essa opção: caso contrário, a emulação de System Link do xenia leva os sockets do painel e nada escuta no PC. O xenia move a porta 21 para a 10021, e o disco rígido ali só tem a pasta `Content` dele.

## Como funciona { #how-it-works }

Tudo é C#. As funções do próprio console são chamadas com `DllImport` por ordinal, com as estruturas passadas como buffers big-endian fixados: `NativeBuffer` e `BigEndian`, em `Common/`. O que o console tem em comum para qualquer aplicativo, a tela, os controles, o Guia, as grades de blocos, o teclado na tela e o player de mídia, é do Xbox360ADK.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

A biblioteca é lida do jeito que o painel do console a lê:

1. **Conteúdo**: `XamContentAggregateCreateEnumerator` sobre todos os títulos, para o conteúdo comum e para o perfil conectado, retornando registros `XCONTENT_DATA_INTERNAL` de 0x200 bytes: de todos os tipos em um primeiro início ou em uma atualização completa, e senão, dos tipos que iniciam jogos e aplicativos (veja abaixo).
2. **Metadados**: `XamContentGetMetaDataInternal` por pacote, para os nomes, a descrição, a editora, a versão, o tamanho e as miniaturas.
3. **Perfil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` para o cartão de jogador, `XamUserCreateTitlesPlayedEnumerator` e `XamUserCreateAchievementEnumerator`, e `XamReadTile` para os ícones dos jogos e as imagens de jogador.
4. **Início de títulos**: `XamContentLaunchImageInternalEx` com o registro do pacote, depois de verificar que ele não está baixado pela metade nem danificado. Um executável de uma pasta Apps ou Games inicia com `XamLoaderLaunchTitleEx` e as flags 0, com a pasta dele como a unidade D:.
5. **FTP**: os `Socket`s bloqueantes do .NET (`Services/NetSockets.cs`, sobre os sockets do xsdk no Winsock do console) em threads próprias, com cada espera feita por um `Poll` de no máximo 250 ms para que fechar um socket a interrompa, e as chamadas de arquivo do kernel nos caminhos de dispositivo das unidades.

O `LibraryCache` guarda os registros e os metadados dos cabeçalhos na pasta `Data` da pasta em que o painel está instalado: os pacotes do console e os executáveis de Apps e Games, os mesmos não importa quem esteja conectado, em `library.bin`, e os pacotes próprios de cada perfil (os jogos salvos e os temas dele) em `Profiles\<offline XUID>.bin`. Um pacote é do perfil quando a enumeração do perfil o encontrou, não importa o que diga o XUID do registro dele. Ao iniciar, a biblioteca salva é mostrada primeiro, os pacotes do console com os do perfil conectado. Depois só os tipos que iniciam jogos e aplicativos, com as instalações de disco e os temas, são listados de novo: em um console, cada tipo listado custa mais de 2 s por menos pacotes que tenha, mais uns 16 ms por pacote, e esses são algumas centenas entre milhares. Os nove tipos são listados ao mesmo tempo, uma thread para cada, já que as listagens do console se sobrepõem: 25 s um depois do outro, 13 s ao mesmo tempo (o `library.types` do servidor de depuração mede os dois). Complementos, jogos salvos, itens de avatar, vídeos e o resto ficam como foram salvos; a página de um título lista de novo os pacotes desse título (um complemento que contém um aplicativo, como o Air Band, guarda o que foi encontrado nele), e **Atualizar biblioteca** nas configurações lista tudo. Só os pacotes que os arquivos não conhecem têm os cabeçalhos lidos. Sem ninguém conectado, só os do console são mostrados. Um perfil que entra ou sai pelo Guia muda só a parte do perfil: o arquivo e a enumeração do perfil novo são lidos, os títulos que ele e o perfil antigo tocam são montados de novo (ou copiados, quando só as estatísticas de jogo e os jogos salvos deles mudam), e os pacotes do console ficam como estão. Uma entrada durante uma atualização pausa a atualização até o perfil ser mostrado. O `library.profile` do servidor de depuração mede esse passo a passo e o compara com uma montagem completa. A leitura da biblioteca, as imagens e o Marketplace pausam enquanto o usuário se move (`UiIdle`), e um salvamento é gravado em um arquivo novo antes de o antigo ser substituído, então iniciar um jogo no meio do caminho não o perde.

**Temas**: o tema em uso fica guardado por perfil em `Data\CurrentTheme\<offline XUID>`: os papéis de parede dele e as cores calculadas a partir do primeiro, com `theme.txt` dando o nome do tema (`package:<title>/<file>` ou `builtin:<n>`). Um início só lê a escolha de tema do perfil; quando ela dá o nome do tema guardado, os papéis de parede e as cores vêm de lá, sem montar o pacote nem amostrar um papel de parede de novo. Os arquivos de tema não mudam, então só o nome é comparado. A lista dos temas integrados é lida do DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` em um console) só quando o seletor de temas precisa dela. Um tema de imagens criado no Menu Xbox guarda o papel de parede como pixels brutos em vez de um JPEG: ` RGB`, a largura e a altura como palavras big-endian, e depois bytes de vermelho, verde e azul uma fileira de cada vez; o `WallpaperImage` os transforma nos pixels de um `WriteableBitmap` em segundo plano. O tema escolhido também é de cada perfil, e de quando ninguém está conectado, em `Data\ThemeChoice\<offline XUID or Nobody>.txt`; um sem escolha segue o tema do Menu Xbox, que, com ninguém conectado, é a aparência própria do Silverdash. Os temas do editor ficam guardados por perfil em `Data\CustomTheme` e, os salvos para todos, em `Data\SavedThemes`.

**Mídia**: as músicas e os vídeos são reproduzidos pelo `MediaPlayer` do kit (FFmpeg, em `adkmedia.dll`, carregada quando algo é reproduzido pela primeira vez), que abre um arquivo de uma unidade pelo caminho de dispositivo dele e um de um servidor de mídia pela URL. O `LocalMediaServer`, um servidor HTTP no próprio console (porta 4602, com uma chave criada a cada início em cada URL), serve as imagens e as transmissões que os plugins retransmitem. Os servidores de mídia são encontrados com uma pesquisa SSDP e navegados pelo ContentDirectory deles; `tests/dlna_server.py` é um pequeno para testar isso.

**Imagens** (`Services/MarketplaceArt.cs`): a capa, o fundo, o banner e o ícone vêm primeiro do [x360db](https://github.com/xenia-manager/x360db), das cópias dele no GitHub Pages (`titles/<title ID>/artwork/`; as de um jogo do Xbox original sob o lançamento dele no Xbox Originals, como o Marketplace o tem), guardadas como `Data\Art\<title ID>\x360db-<file>`, para o que ainda não está guardado do Marketplace (as imagens guardadas de lá ficam). A capa de um jogo do Xbox original que o x360db não tem vem do [xdb](https://github.com/xemu-project/xdb), a miniatura de 256 por 365 da capa dele (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, então 4D530002 é `MS/002`), sob o ID do próprio jogo, guardada como `xdb-boxartlg.jpg`; sem eles, e para as capturas de tela, do Xbox Marketplace (`download.xbox.com` e o catálogo, por HTTP). Os detalhes de um título (o nome, a descrição, o gênero, o desenvolvedor, a editora e a data de lançamento) também vêm do `info.json` do x360db, guardado como `x360db-info.json`, e do catálogo só para um título que o x360db não tem. O HTTPS passa pelo `HttpClient` do .NET (`Compat/Https.cs`), com o TLS do OpenSSL no `default.xex` e os certificados raiz da Mozilla em `ssl\cert.pem`. Um arquivo que uma fonte não tem deixa uma marca `.missing`, pedida de novo depois de 7 dias, e uma fonte que não pode ser alcançada é deixada de lado por 2 minutos sem atrasar a outra. O `net.https <url>` do servidor de depuração faz uma requisição do mesmo jeito.

**Configurações do sistema** (`Services/ConsoleSettings.cs`): as Configurações do Console do Menu Xbox (dash 2.0.17559) lidas e gravadas como ele faz: as configurações do XConfig por `ExGetXConfigSetting`/`ExSetXConfigSetting` (categoria de usuário 3, categoria Xbox 7), as opções do driver de vídeo (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` e o controlador do sistema para o controle remoto. As Configurações de Rede (`Services/NetworkSettings.cs`, `Native/XNet.cs`) passam pela configuração de rede do xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, depois `XnpConfig`; o xam a guarda criptografada na categoria 5 do XConfig) e pelas opções do adaptador sem fio (`XNetGetOpt`/`XNetSetOpt`); Estatísticas da Rede mede com os sockets do console, um eco UDP para `x1ds.xboxlive.com:3074`, um upload para `networktest.xboxlive.com` e um download HTTP de `speedtest.xboxlive.com`, como o Menu Xbox faz. Informações do Sistema (`Services/SystemInfo.cs`) lê o número de série e o ID do console com `XeKeysGetKey`/`XeKeysGetConsoleID`, as versões do kernel pelas exportações dele, e os códigos de suporte como o Menu Xbox os monta, menos E e P: `XamPackageManagerGetAuthoritativeManifestVersion` derruba o console quando um aplicativo a chama, então esses dois ficam de fora. Para uma tela HDMI ou DVI, a lista de resoluções acrescenta os modos que `VdEnumerateVideoModes` dá, e quando eles não podem ser listados, a lista de HDTV é mostrada no lugar. Uma resolução é registrada com `VdSetDisplayModeOverride` como modo forçado, e `VdSetDisplayMode` então coloca a saída no modo que resulta das configurações e desse modo forçado. O kernel esquece o modo forçado quando um título termina e calcula o modo só pelas configurações, e em HDMI elas só dão modos de 60 Hz; então um modo que elas não dão (576p, 720p ou 1080p a 50 Hz, ou uma temporização em teste) fica guardado em `Data\display-mode.txt` e é definido de novo a cada início antes de a tela abrir (`Services/DisplayModes.cs`), e é descartado quando o cabo muda. As listas dela, os 83 fusos horários, as 42 localidades e as listas de idiomas, estão em `ConsoleSettingsTables.cs`. O Silverdash360 então reinicia, para abrir a tela no tamanho novo, e para uma resolução guarda a antiga em `Data\display-trial.txt` para colocá-la de volta, a não ser que o início na nova seja confirmado em 10 segundos. Ao reiniciar a partir de uma página de configurações, ele volta para essa página pela seção Configurações e por Configurações do sistema (`Data\settings-return.txt`), então o B volta pelo mesmo caminho. Os comandos de ajuste do controlador do sistema (o 0x95 do Controle Remoto) vão sem buffer de resposta: `HalSendSMCMessage` espera uma resposta com o kernel retido, e eles não enviam nenhuma. O `xconfig.get <category> <setting> <size>` e o `xconfig.av` do servidor de depuração os leem. `display.state` dá o modo da saída, o cabo, as flags de vídeo e os modos que a tela aceita; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` define qualquer modo para o qual o kernel tenha uma temporização nessa frequência, como as configurações de vídeo fazem (a configuração de resolução e a temporização do cabo, 0x2B), diz se as configurações sozinhas o dão, passa a usá-lo e reinicia (com `test`, só pergunta); `display.state` mostra o modo forçado em vigor; `display.regs <index> [count]` lê os registradores do controlador de vídeo; `display.clear` apaga o modo forçado e o modo salvo.

**Atualizações**: a versão mais recente vem da API do GitHub por HTTPS, em uma thread em segundo plano, e o `Silverdash360-Xbox360-<version>.zip` dela é baixado para `_release` na pasta do painel, verificado com o tamanho e o SHA-256 da versão, e descompactado lá. Depois cada arquivo é renomeado para o seu lugar e o que ele substitui é movido para `bak` (o sistema permite isso para um arquivo em uso), junto com as DLLs que o `files.txt` da versão nova não cita, já que o runtime do console carrega todas as DLLs da pasta; uma falha coloca os antigos de volta. O painel então reinicia. O `update.check`, o `update.verify` e o `update.install` do servidor de depuração testam isso.

## Como estender { #extending-it }

- **Outra aparência**: implemente `IDashboardShell` e adicione-o com `ShellRegistry.Register` sob um id; a configuração `Shell` o escolhe no próximo início (se ela não conhecer o id, o hub inicia). Um shell tem a sua página inicial e quaisquer páginas próprias, e dá nome às suas seções por id para o servidor de depuração e o `ShellFlows`; ele desenha do seu jeito as listas de `Lists/` e abre as páginas compartilhadas pelo `DashboardContext`. Crie um `ShellFlows` e informe a ele quando a página inicial é mostrada e quando se sai dela, para que a tela de boas-vindas, o teste de vídeo e as atualizações sejam oferecidos como no hub. Um shell também pode ser compilado à parte, como plugin: um assembly em `Shells\` ao lado do `default.xex` com `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, que referencie a compilação do Silverdash sem copiá-la (o repositório Silverdash360-Blades é um). As configurações então oferecem "Estilo do painel"; um arquivo chamado `shell-hub` ao lado do `default.xex` inicia o hub, não importa o que diga a configuração.
- **Uma nova seção do hub**: implemente `IDashboardModule` (ou derive de `DashboardModule`) e adicione-a ao `ModuleRegistry`, ou chame `ModuleRegistry.Register` antes de o hub ser mostrado. Uma seção fornece uma exibição, um cabeçalho, uma ordem e uma legenda, e passa para o hub as bordas esquerda e direita do direcional com `ForwardEdges`.
- **Uma nova configuração básica**: adicione um `BasicSetting` a `BasicSettings.All` com `Since` um a mais que o mais recente. As configurações a listam, e a tela de boas-vindas abre uma vez depois da atualização que a traz, com ela marcada como nova.
- **Distinguir mais aplicativos dos jogos**: adicione um `ITitleClassifier` a `Library.Classifiers`. Os classificadores são consultados em ordem e a primeira resposta vale.
- **Outra fonte de conteúdo**: implemente `IContentSource`, por exemplo para listar pacotes de um compartilhamento de rede, e passe-a para `Library`.
- **Uma nova exibição de títulos**: o `TileGrid` do kit aceita qualquer `ITileTemplate`. O `RowTemplate` dele cria linhas a partir de uma descrição `RowData`, e o `CoverTileTemplate` daqui cria capas.
