# Mídia { #media }

A seção **mídia** mostra onde estão suas músicas, vídeos e fotos:

![Mídia](images/media.webp)


- **As unidades**: o disco rígido, as unidades USB e um disco de dados.
- **Servidores de mídia** na sua rede que compartilham por DLNA, como o Windows Media Player, o Plex e o Kodi. Eles são procurados enquanto você fica na seção de mídia.
- **Vídeos baixados**: os filmes, séries e trailers que você baixou do Xbox LIVE, com as imagens deles. Um vídeo baixado depois do último **Atualizar biblioteca** nas configurações aparece depois do próximo.
- **Reproduzir disco**, com um filme em DVD ou um jogo na unidade.

Uma fonte abre como pastas. LB e RB as filtram: tudo, músicas, vídeos ou fotos.

## Reprodução { #playing }

O A em uma música ou um vídeo o reproduz, e depois o resto do mesmo tipo na pasta. Durante a reprodução:

| Botão | |
|---|---|
| A | Reproduz e pausa |
| LB e RB | 10 segundos para trás e para a frente |
| X e Y | O anterior e o próximo na pasta |
| Esquerda e direita, o analógico esquerdo, ou LT e RT | Move pela barra, mais rápido quanto mais você empurra ou aperta; a reprodução segue dali quando você solta |
| Para baixo, depois esquerda e direita | Vai para os botões abaixo da barra; o A aperta um, para cima volta para a barra |
| Analógico direito, pressionado | Mostra e esconde os detalhes: formatos, taxas de bits e taxas de quadros |
| B | Volta |

Os controles aparecem quando você aperta um botão e somem depois de quatro segundos de vídeo. Enquanto um vídeo é reproduzido, a proteção de tela do console não entra. Um vídeo pausa enquanto o Guia está aberto e continua quando você o fecha; a música continua tocando.

**Um controle remoto** também funciona, o do Xbox ou um para o Windows Media Center: os botões de reproduzir, pausar, parar, pular, avançar e retroceder fazem o que dizem no player e em uma apresentação de slides. No resto do Silverdash360, reproduzir abre o que está selecionado, os botões de pular vão para a próxima seção ou a anterior, e avançar e retroceder movem uma tela ao longo de uma estante: veja [Controles](getting-around.md#controls).

### Faixas de áudio e legendas { #audio-tracks-and-subtitles }

Quando um vídeo tem mais de uma faixa de áudio, ou tem legendas, os botões para elas ficam depois dos outros, abaixo da barra. O A em um deles lista as faixas. O Silverdash360 lembra o idioma que você escolhe e o usa nos próximos vídeos que o tiverem; até você escolher um, o som fica no idioma do console quando há um, e só aparecem as legendas marcadas como forçadas.

As legendas podem estar no arquivo (SRT, ASS, SSA, WebVTT e texto MP4), ou em um arquivo próprio ao lado do vídeo com o mesmo nome, como `Film.srt` ou `Film.en.srt` para `Film.mkv`. Elas aparecem como texto simples. Legendas que são imagens, como em DVDs e Blu-rays, não são mostradas.

As fotos passam para a esquerda e para a direita, e o A inicia uma apresentação de slides.

## Formatos { #formats }

- **Vídeo**: arquivos MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV e OGV, com vídeo H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 e outros comuns.
- **Música**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 e DTS.
- **Fotos**: JPEG e PNG.

Nada precisa ser instalado no console para eles. Arquivos RealMedia aparecem esmaecidos e não são reproduzidos.

Vídeos 720p são bem reproduzidos, HEVC inclusive; 1080p depende do arquivo, e um com uma taxa de bits alta pode perder quadros ou engasgar. Os formatos do Windows Media foram pouco testados em um console até agora.

## Servidores de mídia { #media-servers }

Os arquivos de um servidor de mídia são reproduzidos direto do servidor. Quando o servidor oferece um arquivo em mais de uma forma, o Silverdash360 pega a primeira que o console consegue acompanhar. Se um servidor deixa de responder por 15 segundos, o Silverdash360 desiste dele, e se derruba a conexão, o pedido é feito de novo. Se o seu não aparecer:

- Verifique se o compartilhamento DLNA dele está ligado. No Plex, é **Settings, DLNA, Enable the DLNA server**.
- O console e o servidor precisam estar na mesma rede, e a rede tem que deixar passar multicast, que algumas configurações de Wi-Fi bloqueiam.
