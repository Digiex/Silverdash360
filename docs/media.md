# Media

The **media** section lists where your music, videos and pictures are:

![Media](images/media.webp)


- **The drives**: the hard drive, USB drives and a data disc.
- **Media servers** on your network that share over DLNA, such as Windows Media Player, Plex and Kodi. They're looked for when you stay on the media section.
- **Downloaded videos**: the movies, TV and trailers you downloaded from Xbox LIVE, with their pictures. A video downloaded since the last **Refresh library** in settings shows after the next one.
- **Play disc**, with a DVD movie or a game in the drive.

A source opens as folders. LB and RB filter them: everything, music, videos or pictures.

## Playing

A on a song or a video plays it, and then the rest of its kind in the folder. While it plays:

| Button | |
|---|---|
| A | Plays and pauses |
| LB and RB | 10 seconds back and on |
| X and Y | The previous and the next in the folder |
| Left and right, the left stick, or LT and RT | Moves along the bar, faster the further you push or pull; it plays from there once you let go |
| Down, then left and right | Goes to the buttons under the bar; A presses one, up goes back to the bar |
| Right stick, pressed | Shows and hides the details: formats, bit rates and frame rates |
| B | Goes back |

The controls show when you press a button and go away after four seconds of video. While a video plays, the console's screen saver stays off. A video pauses while the Guide is open and goes on when you close it; music keeps playing.

**A remote** works too, the Xbox's or one for Windows Media Center: its play, pause, stop, skip, fast forward and rewind buttons do what they say in the player and for a slideshow. Elsewhere in Silverdash360, play opens what's selected, the skip buttons go to the next or the previous section, and fast forward and rewind move a screen along a shelf: see [Controls](getting-around.md#controls).

### Audio tracks and subtitles

When a video has more than one audio track, or has subtitles, buttons for them are after the others under the bar. A on one lists the tracks. Silverdash360 remembers the language you pick and uses it for the next videos that have it; until you pick one, the sound is in the console's language when there is one, and subtitles show only for what's marked as forced.

Subtitles can be in the file (SRT, ASS, SSA, WebVTT and MP4 text), or in a file of their own beside the video with the same name, such as `Film.srt` or `Film.en.srt` for `Film.mkv`. They show as plain text. Subtitles that are pictures, as on DVDs and Blu-rays, aren't shown.

Pictures go left and right, and A starts a slideshow.

## Formats

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV and OGV files, with H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 and other common video in them.
- **Music**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 and DTS.
- **Pictures**: JPEG and PNG.

Nothing has to be installed on the console for them. RealMedia files are listed dimmed, and aren't played.

720p plays well, HEVC included; 1080p depends on the file, and one with a high bitrate can drop frames or stutter. The Windows Media formats have had little testing on a console so far.

## Media servers

A media server's files play straight from the server. When the server offers a file in more than one form, Silverdash360 takes the first the console can keep up with. A server that stops answering for 15 seconds is given up on, and one that drops the connection is asked again. If yours isn't listed:

- Check its DLNA sharing is on. In Plex it's **Settings, DLNA, Enable the DLNA server**.
- The console and the server need to be on the same network, and the network has to pass multicast, which some Wi-Fi setups block.
