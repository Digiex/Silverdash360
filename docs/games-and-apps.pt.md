# Jogos e aplicativos { #games-and-apps }

As seções **jogos** e **aplicativos** são estantes com tudo o que está instalado no disco rígido e nas unidades USB do console. Cada título tem a sua capa do [x360db](https://github.com/xenia-manager/x360db), um arquivo das imagens do Xbox Marketplace, ou então do próprio Xbox Marketplace, de onde o painel do console as tira, ou a imagem do próprio pacote.

**Xbox Dashboard** está sempre entre os aplicativos: ele inicia o painel do próprio console a partir da memória flash dele. Ele inicia esse painel mesmo quando o Silverdash360 está configurado como o painel padrão, como com o DashLaunch, o que sair para o painel padrão não faria.

| | |
|---|---|
| ![Jogos como capas](images/games-covers.webp) | ![Jogos como lista](images/games-list.webp) |
| ![Aplicativos como capas](images/apps-covers.webp) | ![Aplicativos como lista](images/apps-list.webp) |

## O que aparece { #whats-listed }

- **Jogos de Xbox 360**: discos instalados, Games on Demand e Arcade, jogos e demos Indie e XNA.
- **Jogos do Xbox original**, cada um como um título próprio: os instalados, e os guardados como uma pasta com um `default.xbe` em `Games` ou em uma [pasta verificada](settings.md#scan-folders), como `Games\OG\Halo`. Um jogo em pasta recebe o nome do `default.xbe` dele, e inicia no emulador de Xbox original do próprio console, como o Menu Xbox inicia um disco: ele precisa do emulador instalado, e roda os jogos que o emulador suporta.
- **Aplicativos**, como os aplicativos de mídia, que se distinguem dos jogos pelo ID de título.
- **Homebrew**: um `default.xex` em cada pasta das pastas `Apps` e `Games` de uma unidade (`Hdd1`, `Usb0` a `Usb2`), e arquivos `.xex` direto em `Apps`. Uma pasta de `Apps` sem `default.xex` inicia pelo `.xex` com o nome da pasta, como `Aurora\Aurora.xex`, ou então pelo seu único `.xex`; uma com vários e nenhum com o nome dela não aparece. Cada um recebe o nome da sua pasta, a não ser que um pacote ou o seu perfil dê um nome a ele, ou que você dê um nome com as [suas próprias imagens](#your-own-art-and-details).
- **Pastas que você escolheu verificar** em [Pastas verificadas](settings.md#scan-folders), como `Games\360`, onde se procura como em `Games` e `Apps`.
- **Executáveis que você adicionou** no [navegador de arquivos](settings.md#file-browser) com o Y, onde quer que estejam, na estante que você escolheu: **Jogos** ou **Aplicativos**. Um que já está em `Apps` ou `Games` passa para a estante que você escolheu. Um `default.xex` recebe o nome da pasta dele, outro `.xex` o seu próprio nome, e qualquer um deles pode ter [suas próprias imagens](#your-own-art-and-details) ao lado.
- **Atalhos do QuickBoot** aparecem como o aplicativo ou o jogo que eles iniciam; um atalho e a pasta que ele inicia aparecem uma vez só.
- **Títulos sem nada para iniciar**, como um jogo do qual só restaram jogos salvos ou complementos, ficam ocultos até você mostrá-los com as opções da estante.

O Silverdash360 guarda o que leu, então ele inicia rápido. Ao iniciar, ele mostra a biblioteca que salvou e procura só o que inicia jogos e aplicativos, e os temas, conforme eles aparecem e somem; os complementos, as atualizações e os jogos salvos de um título são listados de novo quando você abre a página dele. **Atualizar biblioteca** nas configurações lê tudo de novo.

As capas e os detalhes da loja são baixados em segundo plano e guardados na pasta `Data\Art`, então depois eles estão lá sem a internet. A capa, o fundo, o banner e o ícone vêm primeiro do x360db, a não ser que já estejam guardados do Marketplace, e a capa de um jogo do Xbox original que o x360db não tem, do [xdb](https://github.com/xemu-project/xdb). Os detalhes da loja, a descrição, o gênero, o desenvolvedor, a editora e a data de lançamento, também vêm do x360db, ou do Marketplace para um título que o x360db não tem; as capturas de tela vêm do Marketplace. Um título que nenhum dos dois conhece recebe uma capa do seu tipo com o ícone ou as iniciais dele.

## Suas próprias imagens e detalhes { #your-own-art-and-details }

Um jogo ou aplicativo guardado como pasta, um `default.xex` (ou o `.xex` próprio de um aplicativo, como `Aurora.xex`) em uma pasta de `Apps` ou `Games`, pode ter imagens, um nome e uma descrição seus. Crie uma pasta chamada `Silverdash360Art` ao lado do `.xex` dele, organizada como a pasta de um título no [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Arquivo | O que é | Tamanho |
|---|---|---|
| `artwork\boxart.jpg` | A frente da caixa na página do título | 219 por 300 (ou nessa proporção) |
| `artwork\background.jpg` | O fundo atrás da página do título | 1280 por 720 |
| `artwork\icon.png` | O ícone nas estantes | 64 por 64 ou maior, quadrado |
| `info.json` | O nome, a descrição, a editora, o desenvolvedor, o gênero e a data de lançamento | |

Todos os arquivos são opcionais, e as imagens podem ficar direto em `Silverdash360Art` em vez de em `artwork`. As imagens são JPEG ou PNG, de até 8 MB cada. A pasta de um título do x360db pode ser copiada como está: o `info.json` e a pasta `artwork` dela são o que o Silverdash360 lê.

O `info.json` é o do x360db: só o `title` é necessário, e todo o resto pode ficar de fora.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

O que está em `Silverdash360Art` vem antes de qualquer coisa baixada e antes do nome e da descrição que os arquivos do jogo dão. O Silverdash360 só lê a pasta, e o jogo nunca olha nela, então ela não atrapalha os arquivos do próprio jogo. Um nome novo aparece assim que a biblioteca é lida de novo, no próximo início ou com **Atualizar biblioteca**; as imagens aparecem na próxima vez em que o título é mostrado.

## Capas e listas { #covers-and-lists }

O Y alterna uma estante entre capas, duas fileiras que rolam para os lados, e uma lista com tamanhos e progresso de conquistas. LT e RT movem uma tela de cada vez.

Uma estante ordenada por nome e longa o bastante tem um bloco de letra encabeçando os títulos de cada letra. O A em uma letra mostra só as letras, para pular pela estante; o A em uma letra de novo mostra tudo, com essa letra onde estava.

## As opções da estante { #the-shelfs-options }

BACK em uma estante abre as opções dela. O A muda uma opção, o X a volta, e o B termina; a estante muda na hora e as guarda:

| Opção | |
|---|---|
| **Mostrar** | Os títulos instalados (o padrão), um tipo (Jogos Xbox 360, Arcade, Independentes e XNA, Demos, Xbox original, Homebrew), os títulos não instalados, ou tudo |
| **Armazenado em** | Uma unidade, ou todas |
| **Ordenar por** | Nome, tamanho ou jogado por último |
| **Exibição** | Capas ou uma lista |
| **Botão A** | Se o A inicia um título ou mostra os detalhes dele; o START faz o outro |

## Os detalhes de um título { #a-titles-details }

A página de um título tem o fundo dele, a descrição da loja, o desenvolvedor, o gênero e a data de lançamento, e duas listas entre as quais LB e RB alternam: **conquistas**, o seu progresso nele, quando você está conectado e já o jogou, e **conteúdo**, o que está armazenado para ele (o jogo, as atualizações do título, os complementos, os jogos salvos) com os tamanhos. **Iniciar** o inicia, com **Iniciar do disco** quando o disco dele está na unidade e um **Iniciar disco** para cada disco de um jogo com vários, e um **Iniciar versão** para cada versão mais antiga de um jogo guardada ao lado da mais nova, como os jogos Arcade podem ter; **Conquistas** e **Conteúdo armazenado** vão para as listas. Um título sem conquistas, como um jogo do Xbox original ou um aplicativo, não tem lista de conquistas.

**Renomear** dá ao título um nome seu com o teclado do console, que as estantes, a pesquisa e a página dele mostram a partir de então, no lugar de qualquer outro. **Usar o nome original** devolve o nome que ele tinha. Os nomes ficam guardados em `Data\names.txt`.

| | |
|---|---|
| ![Conquistas](images/title-details.webp) | ![Conteúdo armazenado](images/title-content.webp) |

## Discos { #discs }

Um disco na unidade vem primeiro em continuar jogando, com um pequeno disco na capa. Um disco de jogo inicia; um disco de arquivos abre em mídia; um filme em DVD, um CD de áudio ou um disco do Xbox original é reproduzido no player do próprio console. Para um jogo com vários discos, a página dele tem um **Iniciar disco** para cada um. O Y no início abre e fecha a bandeja.
