# Multimedia { #media }

Sekcja **multimedia** pokazuje, gdzie są twoja muzyka, wideo i obrazy:

![Multimedia](images/media.webp)


- **Dyski**: dysk twardy, dyski USB i płyta z danymi.
- **Serwery multimediów** w twojej sieci, które udostępniają przez DLNA, takie jak Windows Media Player, Plex i Kodi. Są wyszukiwane, gdy pozostajesz w sekcji multimediów.
- **Pobrane wideo**: filmy, programy telewizyjne i zwiastuny pobrane z Xbox LIVE, z ich obrazami. Wideo pobrane po ostatnim **Odśwież bibliotekę** w ustawieniach pojawia się po następnym.
- **Odtwórz dysk**, gdy w napędzie jest film DVD lub gra.

Źródło otwiera się jako foldery. LB i RB je filtrują: wszystko, muzyka, filmy wideo lub obrazy.

## Odtwarzanie { #playing }

A na utworze lub wideo odtwarza go, a potem resztę plików tego rodzaju w folderze. Podczas odtwarzania:

| Przycisk | |
|---|---|
| A | Odtwarza i wstrzymuje |
| LB i RB | 10 sekund wstecz i naprzód |
| X i Y | Poprzedni i następny w folderze |
| W lewo i w prawo, lewy drążek albo LT i RT | Przesuwa po pasku, tym szybciej, im mocniej wychylisz lub naciśniesz; po puszczeniu odtwarza od tego miejsca |
| W dół, potem w lewo i w prawo | Przechodzi do przycisków pod paskiem; A naciska przycisk, a w górę wraca na pasek |
| Prawy drążek, wciśnięty | Pokazuje i ukrywa szczegóły: formaty, przepływności i liczbę klatek na sekundę |
| B | Wraca |

Elementy sterujące pojawiają się, gdy naciśniesz przycisk, i znikają po czterech sekundach wideo. Podczas odtwarzania wideo wygaszacz ekranu konsoli się nie włącza. Wideo wstrzymuje się, gdy otwarty jest Przewodnik, i rusza dalej, gdy go zamkniesz; muzyka gra dalej.

**Pilot** też działa, konsoli Xbox lub do Windows Media Center: jego przyciski odtwarzania, pauzy, zatrzymania, pomijania oraz przewijania do przodu i do tyłu robią w odtwarzaczu i w pokazie slajdów to, co mówi ich nazwa. W innych miejscach Silverdash360 przycisk odtwarzania otwiera to, co jest wybrane, przyciski pomijania przechodzą do następnej lub poprzedniej sekcji, a przewijanie do przodu i do tyłu przesuwa półkę o ekran: zobacz [Sterowanie](getting-around.md#controls).

### Ścieżki dźwiękowe i napisy { #audio-tracks-and-subtitles }

Gdy wideo ma więcej niż jedną ścieżkę dźwiękową lub ma napisy, przyciski do nich są za pozostałymi pod paskiem. A na jednym z nich pokazuje listę ścieżek. Silverdash360 pamięta wybrany język i używa go w następnych wideo, które go mają; dopóki żadnego nie wybierzesz, dźwięk jest w języku konsoli, jeśli taki jest, a napisy pokazują się tylko tam, gdzie są oznaczone jako wymuszone.

Napisy mogą być w pliku (SRT, ASS, SSA, WebVTT i tekst MP4) albo we własnym pliku obok wideo, o tej samej nazwie, na przykład `Film.srt` lub `Film.en.srt` dla `Film.mkv`. Są pokazywane jako zwykły tekst. Napisy będące obrazami, jak na płytach DVD i Blu-ray, nie są pokazywane.

Obrazy przewija się w lewo i w prawo, a A rozpoczyna pokaz slajdów.

## Formaty { #formats }

- **Wideo**: pliki MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV i OGV, z obrazem H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 i w innych popularnych formatach.
- **Muzyka**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 i DTS.
- **Obrazy**: JPEG i PNG.

Nie trzeba do nich niczego instalować na konsoli. Pliki RealMedia są pokazywane przyciemnione i nie są odtwarzane.

720p odtwarza się dobrze, także HEVC; 1080p zależy od pliku, a taki o dużej przepływności może gubić klatki lub się zacinać. Formaty Windows Media były jak dotąd mało testowane na konsoli.

## Serwery multimediów { #media-servers }

Pliki serwera multimediów są odtwarzane bezpośrednio z serwera. Gdy serwer udostępnia plik w więcej niż jednej postaci, Silverdash360 bierze pierwszą, za którą konsola nadąża. Jeśli serwer przestanie odpowiadać na 15 sekund, Silverdash360 rezygnuje z niego, a jeśli zerwie połączenie, jest pytany ponownie. Jeśli twojego nie ma na liście:

- Sprawdź, czy jego udostępnianie DLNA jest włączone. W Plex to **Settings, DLNA, Enable the DLNA server**.
- Konsola i serwer muszą być w tej samej sieci, a sieć musi przepuszczać multicast, co niektóre konfiguracje Wi-Fi blokują.
