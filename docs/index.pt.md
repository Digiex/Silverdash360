# Silverdash360

O Silverdash360 é um painel para o Xbox 360: ele lista os jogos e aplicativos do seu console, com as capas, e os inicia. Ele também reproduz suas músicas, vídeos e fotos, das unidades do console e de servidores de mídia na sua rede, e compartilha as unidades do console por FTP. Ele é escrito em C# na própria plataforma Silverlight do console, com o [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Início](images/home.webp) | ![Jogos como capas](images/games-covers.webp) |
| Início: jogados recentemente e os aplicativos | Uma estante de capas, com uma letra encabeçando cada grupo |
| ![Jogos como lista](images/games-list.webp) | ![Detalhes do título](images/title-details.webp) |
| A mesma estante como lista | Os detalhes e as conquistas de um título |
| ![Mídia](images/media.webp) | ![Perfil](images/profile.webp) |
| As unidades, os servidores de mídia e os vídeos baixados | Seu perfil e os títulos que você jogou |
| ![Pesquisar](images/search.webp) | ![Configurações](images/settings.webp) |
| Pesquisa enquanto você digita | Configurações |
| ![Tema](images/theme.webp) | ![Editor de temas](images/theme-editor.webp) |
| Temas | O editor de temas |

## O que ele faz

- **Jogos e aplicativos**: tudo o que está instalado no disco rígido e nas unidades USB, Games on Demand, Arcade, Indie e demos, jogos do Xbox original e homebrew nas pastas `Apps` e `Games`, com capas e detalhes da loja do Xbox Marketplace. [Jogos e aplicativos](games-and-apps.md)
- **Continuar jogando**: os últimos títulos que você jogou e o disco na unidade, na página inicial.
- **Mídia**: músicas, vídeos e fotos das unidades, de discos de dados e de servidores de mídia DLNA como o Plex, e os vídeos que você baixou do Xbox LIVE. [Mídia](media.md)
- **Seu perfil**: gamertag, gamerscore e conquistas. Cada perfil tem seus próprios jogos salvos, tema e títulos jogados, e o Silverdash360 acompanha quando você entra e sai pelo Guia. Ele também funciona sem ninguém conectado. [Navegação](getting-around.md#me)
- **Temas**: os temas do painel do console com seus papéis de parede, os temas Spectrum, Day e Night que vêm com ele, as cores Blades do primeiro painel e um editor de temas para criar o seu, cada perfil com o seu. [Configurações](settings.md#themes)
- **Servidor FTP, navegador de arquivos e armazenamento**: as unidades do console pela rede, todos os arquivos nelas e o que ocupa o espaço. [Configurações](settings.md)
- **Atualizações**: ele avisa quando há uma versão nova e a instala. [Atualização](updating.md)
- **Tela de boas-vindas**: as configurações básicas na primeira vez que ele inicia, e as novas depois de uma atualização. [Configurações](settings.md#welcome-screen)

## Primeiros passos

1. [Instale-o](install.md): ele precisa de um Xbox 360 que execute homebrew, do pacote base da Digiex e da atualização mais recente do GitHub.
2. Aprenda a navegar: [Navegação](getting-around.md) mostra os controles.
3. Se algo não estiver certo, veja a [Solução de problemas](troubleshooting.md), e [relate o problema](issues.md) no GitHub se ele não estiver lá. Ideias de recursos também vão lá.

O Silverdash360 é feito pela [Digiex](https://digiex.net). O código-fonte está no [GitHub](https://github.com/Digiex/Silverdash360); veja [Desenvolvimento](development.md) para compilá-lo você mesmo. Contribuições e pull requests são bem-vindos: veja [Como contribuir](contributing.md).
