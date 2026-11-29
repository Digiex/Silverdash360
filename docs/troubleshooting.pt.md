# Solução de problemas { #troubleshooting }

## Ele não inicia, ou volta para o painel do console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Verifique se a pasta tem tudo do pacote base (`default.xex`, `xcoreclr.dll`, `agcore.dll` e o resto) e, por cima, os arquivos da atualização (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Veja [Instalação](install.md).
- Um runtime que você mesmo criou tem que vir do Plex v0.0.0.7: veja [O runtime](development.md#the-runtime).
- O console tem que executar homebrew.

## Falta um jogo ou aplicativo { #a-game-or-app-is-missing }

- As estantes mostram só os títulos instalados. BACK na estante, **Mostrar**, **Tudo** mostra o resto também.
- **Atualizar biblioteca** nas configurações lê todos os pacotes de novo.
- O homebrew é procurado nas pastas `Apps` e `Games` de `Hdd1` e de `Usb0` a `Usb2`, uma pasta para cada um com um `default.xex` dentro. A pasta de um aplicativo em `Apps` sem ele precisa de um `.xex` com o nome da pasta (`Aurora\Aurora.xex`), ou de um único `.xex`.

## Falta um complemento, jogo salvo ou vídeo baixado { #an-add-on-save-or-downloaded-video-is-missing }

Ao iniciar, ele procura só jogos, aplicativos e temas novos. Os complementos, as atualizações e os jogos salvos de um título são lidos de novo quando você abre a página dele; **Atualizar biblioteca** nas configurações lê tudo, os vídeos baixados também.

## Faltam as capas ou o tema { #the-box-art-or-the-theme-is-missing }

- As capas vêm do x360db, ou então do Xbox Marketplace, na primeira vez em que um título é mostrado, então o console precisa da internet uma vez. Um título que não está em nenhum dos dois recebe uma capa do seu tipo.
- O tema em uso fica guardado, então ele aparece na hora ao iniciar. Na primeira vez, ou depois de escolher outro, ele aparece assim que o pacote dele é encontrado.
- Cada perfil tem o seu próprio tema, e o mesmo vale para quando ninguém está conectado: veja [Temas](settings.md#themes).

## Um vídeo não é reproduzido { #a-video-doesnt-play }

Veja [Mídia](media.md#formats) para os formatos que o console reproduz. Arquivos MKV e AVI aparecem, mas não podem ser reproduzidos.

## Um servidor de mídia não aparece { #a-media-server-isnt-listed }

Veja [Servidores de mídia](media.md#media-servers).

## Começar do zero { #starting-afresh }

O Silverdash360 guarda as configurações, a biblioteca que ele leu, as capas e os logs na pasta `Data`, ao lado do `default.xex` dele. Apague a pasta, ou um arquivo dentro dela, para começar sem ela:

| Em `Data` | |
|---|---|
| `settings.txt` | As opções das suas estantes e as outras configurações |
| `library.bin` | Os jogos, os aplicativos e os outros pacotes do console que ele leu, os mesmos para todos os perfis, para iniciar rápido |
| `Profiles` | Os pacotes próprios de cada perfil, como os jogos salvos e os temas dele, um arquivo por perfil |
| `ThemeChoice` | O tema que cada perfil escolheu, e o de quando ninguém está conectado |
| `CurrentTheme` | O tema em uso de cada perfil, para aparecer na hora |
| `CustomTheme` | Os temas criados no editor de temas, os de cada perfil e o de quando ninguém está conectado |
| `SavedThemes` | Os temas salvos com **Salvar como...**, para todos |
| `Art` | As capas e os detalhes da loja que ele baixou |
| `Logs` | O que ele fez: `silverdash.log` para esta execução, `silverdash.log.last` para a anterior |

Quando nada disso ajudar, [relate o problema](issues.md#reporting-a-problem) no GitHub; o `Logs\silverdash.log.last` da execução que deu errado ajuda.
