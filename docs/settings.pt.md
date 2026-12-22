# Configurações { #settings }

![Configurações](images/settings.webp)

| Configuração | |
|---|---|
| **Tema** | Os papéis de parede e as cores: veja [Temas](#themes) |
| **Estilo do painel** | O hub do próprio Silverdash360 ou outro estilo instalado, aparece quando há algum: veja [Estilo do painel](#dashboard-style) |
| As configurações dos próprios plugins | Como as do plugin Weather, para os plugins que têm alguma |
| **Plugins** | Os plugins instalados, aparece quando há algum: o que cada um acrescenta e as configurações dele, e uma chave para desativá-lo. Veja [A loja](store.md) para obtê-los |
| **Idioma** | O idioma em que o Silverdash360 está: o do console, como os próprios aplicativos dele o escolhem, ou outro para o qual haja uma tradução. O Silverdash360 reinicia no escolhido: veja [Tradução](translating.md#which-language-is-shown) |
| **Ajustar o relógio pela Internet** | Ajusta o relógio do console quando ele está claramente errado: veja [O relógio](#the-clock) |
| **Configurações do sistema** | As configurações do próprio console, como o Menu Xbox as tem: veja [Configurações do sistema](#system-settings) |
| **Armazenamento** | Tudo o que está armazenado, do maior para o menor |
| **Procurar** | Encontrar um jogo ou aplicativo |
| **Navegador de arquivos** | Todos os arquivos nas unidades do console |
| **Servidor FTP** | As unidades do console pela rede, ligado ou desligado agora: veja [Servidor FTP](#ftp-server) |
| **Iniciar o servidor FTP com o Silverdash** | Inicia o servidor sempre que o Silverdash360 inicia |
| **Nome de usuário do FTP**, **Senha do FTP** | Com o que os clientes FTP entram |
| **Tela de boas-vindas** | As configurações básicas, como no primeiro início: veja [Tela de boas-vindas](#welcome-screen) |
| **Pastas verificadas** | Mais pastas onde procurar jogos e aplicativos, além das `Games` e `Apps` de cada unidade: veja [Pastas verificadas](#scan-folders) |
| **Atualizar biblioteca** | Lê todos os pacotes de novo, complementos, jogos salvos e vídeos também, para quando algo estiver faltando ou desatualizado |
| **Entrar** | Conecta um perfil |
| **Versão do sistema**, **Hora do console** | As do console |
| **Executando como título**, **Executando de** | O ID de título com que o Silverdash360 roda, e a pasta dele |
| **Versão** | A versão, a compilação e o commit do Silverdash360. Também avisa quando faltam alguns dos arquivos do Silverdash360: nesse caso, instale-o de novo |
| **Procurar atualizações** | Procura uma versão nova: veja [Atualização](updating.md) |
| **Sobre o Silverdash360**, **Digiex**, **Feito com o Xbox360ADK** | Onde estão na web o Silverdash360, quem o faz e o kit com que ele é feito |
| **Voltar ao Menu Xbox** | Sai do Silverdash360 para o painel do próprio console, como faz o **Xbox Dashboard** nos aplicativos, mesmo quando o Silverdash360 é o painel padrão |
| **Servidor de depuração** | Para testes e desenvolvimento, desligado a não ser que você o ligue: veja [Servidor de depuração](#debug-server). Com ele ligado, qualquer pessoa na sua rede pode controlar o Silverdash360 |

## Configurações do sistema { #system-settings }

**Configurações do sistema** tem as Configurações do Console e as Configurações de Rede do Menu Xbox, página por página na ordem dele, com as opções dele, e as altera como ele faz:

| Página | Configurações |
|---|---|
| **Vídeo** | Configurações de HDTV (ou Resolução de Tela), Formato da Tela, Níveis de Referência (ou Nível de Cor Preta), Configurações PAL, Espaço de Cor HDMI, Configuração Automática de TV, Proteção de Tela, TV 3D, Tamanho da TV |
| **Áudio** | Saída Digital, Efeitos Sonoros, Som de Compilação de Índice |
| **Idioma e Localidade** | Idioma, Localidade |
| **Relógio** | Data e Hora, Formato de Hora, Fuso Horário, Horário de Verão |
| **Inicialização e Desligamento** | Inicialização, Desligamento Automático, Downloads em Segundo Plano |
| **Reprodução Automática**, **Download Automático**, **Controle Remoto** | Ligado ou desligado, e quais controles remotos |
| **Informações do Sistema** | O número de série e o ID do console, as versões e os códigos que o suporte pede |
| **Nome do Console** | Xbox 360, Living Room, Family Room, Game Room, Bedroom, ou um nome seu (Personalizar...) |
| **Configurações de Rede** | Configurar Rede (Configurações IP, Configurações DNS, Sem Fio, Configurações PPPoE, Configurações Avançadas, Restaurar Padrões de Fábrica), Testar Conexão do Xbox Live, Estatísticas da Rede, e o endereço, a máscara, o gateway e os servidores DNS em uso |

Só aparece o que o seu cabo, a sua TV e a sua região têm, como no Menu Xbox: as Configurações PAL, por exemplo, só em um console PAL. Tamanho da TV aparece para uma TV que informa o seu tamanho; o Menu Xbox só o mostra para uma TV 3D, já que os jogos 3D o usam. A maioria das alterações vale na hora.

- **Configurações de HDTV** lista o que a sua tela aceita, como o Menu Xbox faz: a melhor resolução dela primeiro como **Resolução Ótima**, 480p, 720p, 1080i e 1080p (em cinza quando uma TV HDMI não as aceita), e depois as outras que ela aceita. O Silverdash360 reinicia na escolhida e pergunta se deve mantê-la. Se você não disser sim em 10 segundos, como quando a TV não mostra nada, ele tenta a próxima temporização do console para essa resolução (HDMI, DVI e VGA), e quando não há nenhuma, volta para a resolução antiga.
- **Configurações PAL**: também só ficam se você disser sim em 10 segundos.
- **Formato da Tela**, **Níveis de Referência** e **Espaço de Cor HDMI**: o Silverdash360 reinicia para usá-los.
- **Configuração Automática de TV** e **TV 3D**: o console reinicia, assim que você disser sim para reiniciar agora. Desligar a Configuração Automática de TV muda para 640 x 480, formato de tela normal e estéreo digital, como o Menu Xbox faz.
- **Fuso Horário** e **Horário de Verão** mantêm o relógio na mesma hora local, a não ser que o Xbox Live acerte o relógio; nesse caso **Data e Hora** também não pode ser alterada.
- **Inicialização**: a partir do próximo início. Um painel configurado com o DashLaunch inicia no lugar do Menu Xbox.

- **Configurações de Rede**: o **Concluído** de cada página salva as configurações dela, e a rede as usa na hora. **Sem Fio** lista as redes encontradas, a mais forte primeiro; escolher uma pede a chave dela, e depois diz em até 20 segundos se o console se conectou a ela. O console usa um cabo de rede conectado no lugar, então com um conectado a rede só é salva. **Testar Conexão do Xbox Live** testa a rede, a Internet e o Xbox Live. **Estatísticas da Rede** também, e depois mede a latência e a perda de pacotes, as velocidades de upload e download com os servidores de teste do Xbox Live, e no sem fio a intensidade do sinal e a velocidade do Wi-Fi. Cada teste leva uns 10 segundos.

- **Informações do Sistema**: o **Reiniciar Configurações do Sistema** oculto do Menu Xbox também está aqui. Na página Informações do Sistema, aperte a sequência de botões do Menu Xbox (LT, RT, X, Y, LB, RB); depois que você disser sim, as configurações do console voltam às de fábrica e ele reinicia. Seus jogos, perfis e jogos salvos continuam lá.

Dispositivos Conectados ainda não está aqui, nem os testes de PC e Windows Media Center das Configurações de Rede, as redes ad hoc e as pontes sem fio.

## O relógio { #the-clock }

Um console que ficou sem energia pode voltar com o relógio errado por anos, e aí nenhuma conexão segura funciona: nada de capas, loja nem atualizações. Com **Ajustar o relógio pela Internet** ligado, como está a não ser que você o desligue, o Silverdash360 consulta um servidor de horário da Internet quando o relógio está antes da data da sua versão do Silverdash360, e o ajusta. Fora isso, ele não mexe no relógio. O fuso horário e o horário de verão são os das configurações do próprio console.

As horas e as datas são escritas como no seu idioma e no seu país, e o relógio do hub segue o **Formato de Hora** do console.

## Estilo do painel { #dashboard-style }

Um estilo do painel substitui o visual inteiro, com os mesmos jogos, aplicativos, mídia e configurações nele. **Estilo do painel** lista os que estão na pasta do Silverdash360, e o A em um deles reinicia o Silverdash360 nele. Um estilo novo é compilado antes para o console, o que demora um pouco, uma única vez. Se um estilo não iniciar, o Silverdash360 mostra o próprio hub, diz por quê e não tenta esse estilo de novo até você escolhê-lo outra vez ou ele ser atualizado.

## Tela de boas-vindas { #welcome-screen }

![Boas-vindas](images/welcome.webp)

A tela de boas-vindas, **Bem-vindo ao Silverdash360**, abre no primeiro início com as configurações básicas: o idioma, o ajuste do relógio pela Internet e se o servidor FTP inicia com o Silverdash360, com o nome de usuário e a senha dele quando ele inicia. Ela abre de novo depois de uma atualização que acrescenta configurações básicas, com elas marcadas como **novo**: é o que acontece depois de vir da 0.5.0 ou anterior. Continuar ou B segue para o Silverdash360. **Tela de boas-vindas** nas configurações a abre a qualquer momento.

## Temas { #themes }

![Tema](images/theme.webp)

Por padrão, o tema segue o do próprio painel do console (**Igual ao Menu Xbox**), então seus papéis de parede vêm junto. **Tema** lista os temas integrados ao painel do console e os instalados no console; o A usa um. Cada perfil guarda o tema que escolheu, e o mesmo vale para quando ninguém está conectado: sair mostra o escolhido com ninguém conectado, ou as cores próprias do Silverdash360 se nenhum foi escolhido. Os temas integrados (Spectrum, Day e Night) são lidos dos arquivos do próprio painel do console, então são os que a sua versão do painel tem; o tema Xbox 360 do painel não está entre esses arquivos, então o Silverdash360 mostra as próprias cores para ele. Os quatro papéis de parede de um tema vão para as seções como iam para as blades do primeiro painel: o primeiro (o do Xbox Live) para início, aplicativos e eu, o segundo para jogos, o terceiro para mídia e o quarto (o do Sistema) para configurações. As cores dele vão para as do Silverdash360. **Silverdash** são as cores próprias do Silverdash360, sem papel de parede. **Blades (Padrão)** e **Blades (Carbono)** são cores inspiradas nos dois estilos do primeiro painel do Xbox 360, sem papel de parede; como as blades dele, cada seção tem uma cor própria: eu é o laranja do Xbox Live, jogos verde, mídia azul, aplicativos a da blade do Marketplace e configurações a da blade do Sistema. Temas de imagens criados no Menu Xbox a partir das suas próprias fotos também funcionam. Se o tema do painel para o seu perfil for um pacote de tema que não está mais instalado, como um de um painel mais antigo, o Silverdash360 mostra as próprias cores e as configurações informam o nome do tema que falta.

## Editor de temas { #theme-editor }

**Editar tema atual**, a primeira linha de **Tema**, cria um tema seu, a partir do que está sendo mostrado:

![Editor de temas](images/theme-editor.webp)


- **Cores**: o destaque, o texto secundário, os painéis, o painel selecionado e as três cores do fundo. O A em uma delas abre uma grade de cores; o painel assume cada uma enquanto você se move, o A a mantém e o B coloca a antiga de volta.
- **Papel de parede 1 a 4**: para início, aplicativos e eu, para jogos, para mídia e para configurações, como os de um tema. Um papel de parede pode ser nenhum, uma imagem JPEG ou PNG nas unidades do console (de até 4 MB), ou qualquer papel de parede dos temas integrados e instalados, mostrado atrás da lista enquanto você escolhe.
- **Salvar** o torna o tema personalizado do perfil conectado (ou de quando ninguém está conectado, se ninguém estiver) e o usa. **Salvar também para quando ninguém está conectado** também o guarda para quando ninguém estiver conectado.
- **Salvar como...** pede um nome e o guarda no Silverdash360 para todos no console; ele aparece em **Tema** com esse nome. O X duas vezes em um tema salvo lá o apaga.

O B sai sem salvar e coloca as cores de volta. Depois de salvo, **Tema personalizado** na lista de temas o escolhe de novo; ele aparece para um perfil que tem um, ou para quando ninguém está conectado, se houver um para esse caso.

## Armazenamento { #storage }

![Armazenamento](images/storage.webp)

Tudo o que está armazenado no console, do maior para o menor, por tipo: jogos, aplicativos, complementos, atualizações de títulos, jogos salvos e mídia. LB e RB filtram. O A abre o título ao qual um pacote pertence. Os complementos e os jogos salvos estão como o Silverdash360 os leu da última vez: quando você abriu a página do título deles, ou no último **Atualizar biblioteca**.

## Navegador de arquivos { #file-browser }

Todas as pastas e arquivos nas unidades do console. O A abre uma pasta, reproduz uma música, um vídeo ou uma foto, ou inicia um `.xex`, ou um `.xbe` do Xbox original no emulador do console. Um pacote de conteúdo mostra o nome e a imagem dele. Um `.xex` ou `.xbe` mostra o ícone do jogo ou aplicativo dele: o próprio quando o arquivo pode ser lido, ou então o da biblioteca ou, com o console conectado à Internet, o do x360db. Os arquivos da maioria dos jogos são criptografados, então os ícones deles vêm desses dois últimos.

O Y em um `.xex` ou `.xbe` o adiciona à biblioteca, onde quer que ele esteja: escolha **Jogos** ou **Aplicativos** para a estante em que ele aparece. O Y em um adicionado antes o passa para a outra estante, ou **Remover da biblioteca** o tira de novo; o arquivo em si fica onde está. Veja [O que aparece](games-and-apps.md#whats-listed).

O Y em uma pasta faz a biblioteca verificá-la: veja [Pastas verificadas](#scan-folders).

## Pastas verificadas { #scan-folders }

O Silverdash360 procura jogos e aplicativos nas pastas `Games` e `Apps` de cada unidade. Se você os guarda em outro lugar, ou organizados em pastas próprias como `Games\360`, adicione essas pastas para serem verificadas:

1. No [navegador de arquivos](#file-browser), vá até a pasta que contém as pastas dos jogos, como `Hdd1\Games\360`.
2. Selecione-a (não a abra) e aperte Y.
3. Escolha **Procurar jogos** ou **Procurar aplicativos**.

Cada pasta dentro dela é então verificada como as de `Games`: o `default.xex` dela, ou, para aplicativos, também o `.xex` com o nome da pasta (`Aurora\Aurora.xex`), e aparece com os jogos ou com os aplicativos. Só as pastas diretamente dentro dela são verificadas, não as pastas dentro dessas. A biblioteca é lida de novo na hora, e um jogo já encontrado em outro lugar aparece uma vez só.

**Pastas verificadas** nas configurações lista as pastas verificadas, com **Adicionar uma pasta** para ir às unidades. O Y em uma da lista a verifica para a outra estante, ou **Parar de procurar** tira os jogos dela da biblioteca; os arquivos ficam onde estão. Uma pasta em uma unidade USB que não está conectada aparece como não conectada, e é verificada de novo quando volta.

Jogos do Xbox original guardados como pastas, com um `default.xbe` em vez de um `default.xex`, são encontrados do mesmo jeito, então `Games\OG` também pode ser verificada para jogos.

## Servidor FTP { #ftp-server }

O servidor FTP compartilha as unidades do console enquanto o Silverdash360 está rodando. **Servidor FTP** o liga e desliga com o A, e mostra o endereço, o nome de usuário e a senha enquanto está ligado. Com **Iniciar o servidor FTP com o Silverdash** ligado, ele inicia sozinho toda vez.

O nome de usuário é `xbox` e a senha são seis dígitos criados no primeiro início; os dois continuam os mesmos até você mudá-los. O A em **Nome de usuário do FTP** ou **Senha do FTP** abre o teclado do console para mudá-lo.

- Conecte com FTP simples, como o FileZilla com **Only use plain FTP**; não há TLS.
- Cada unidade é uma pasta: `Hdd1`, `Usb0` a `Usb2`, `Mu0`, `Mu1` e `Dvd` (somente leitura).
- Você pode baixar, enviar, renomear e apagar, e criar e remover pastas.
- O FTP envia a senha sem criptografia, então use-o em uma rede em que você confia.

## Servidor de depuração { #debug-server }

**Servidor de depuração**, a última configuração, liga uma porta TCP (4601) que recebe comandos de um PC: o que os testes, o `tools\deploy.py` e as outras ferramentas do [repositório](https://github.com/Digiex/Silverdash360) usam (veja [Servidor de depuração e testes](development.md#debug-server-and-tests)). O A o liga e desliga na hora, e ele fica como você deixou na próxima vez em que o Silverdash360 iniciar. Ele fica desligado a não ser que você o ligue; as compilações feitas para testes o têm ligado.

**Ele não tem senha.** Enquanto ele está ligado, qualquer pessoa na sua rede pode controlar o Silverdash360, ler os arquivos nas unidades do console e iniciar programas. Deixe-o desligado a não ser que esteja testando ou desenvolvendo, e nesse caso use-o em uma rede em que você confia.
