"""Short test clips, made with the PC's ffmpeg: a moving test picture and a tone, so nobody's media is needed.

    python tests/media_clips.py build/clips                 makes them all
    python tests/media_clips.py build/clips --serve 8300    and serves them over HTTP, for the formats suite
"""

import argparse
import functools
import http.server
import os
import shutil
import subprocess
import sys

SECONDS = 8
VIDEO = ['-f', 'lavfi', '-i', 'testsrc2=size=640x360:rate=25:duration=%d' % SECONDS]
TONE = ['-f', 'lavfi', '-i', 'sine=frequency=440:sample_rate=48000:duration=%d' % SECONDS, '-ac', '2']
BOTH = VIDEO + TONE + ['-pix_fmt', 'yuv420p']

# A file's name and what ffmpeg makes it with: the containers and codecs docs/media.md names.
CLIPS = {
    'h264-aac.mp4': BOTH + ['-c:v', 'libx264', '-c:a', 'aac'],
    'h264-ac3.mkv': BOTH + ['-c:v', 'libx264', '-c:a', 'ac3'],
    'h264-aac.mov': BOTH + ['-c:v', 'libx264', '-c:a', 'aac'],
    'h264-ac3.ts': BOTH + ['-c:v', 'libx264', '-c:a', 'ac3'],
    'h264-mp3.flv': BOTH + ['-c:v', 'libx264', '-c:a', 'libmp3lame', '-ar', '44100'],
    'hevc-aac.mkv': BOTH + ['-c:v', 'libx265', '-c:a', 'aac'],
    'mpeg4-mp3.avi': BOTH + ['-c:v', 'mpeg4', '-q:v', '4', '-c:a', 'libmp3lame'],
    'mpeg2-mp2.mpg': BOTH + ['-c:v', 'mpeg2video', '-q:v', '4', '-c:a', 'mp2'],
    'vp8-vorbis.webm': BOTH + ['-c:v', 'libvpx', '-b:v', '1M', '-c:a', 'libvorbis'],
    'vp9-opus.webm': BOTH + ['-c:v', 'libvpx-vp9', '-b:v', '1M', '-c:a', 'libopus'],
    'theora-vorbis.ogv': BOTH + ['-c:v', 'libtheora', '-q:v', '6', '-c:a', 'libvorbis'],
    'wmv2-wmav2.wmv': BOTH + ['-c:v', 'wmv2', '-q:v', '4', '-c:a', 'wmav2'],
    'mp3.mp3': TONE + ['-c:a', 'libmp3lame'],
    'aac.m4a': TONE + ['-c:a', 'aac'],
    'wma.wma': TONE + ['-c:a', 'wmav2'],
    'flac.flac': TONE + ['-c:a', 'flac'],
    'vorbis.ogg': TONE + ['-c:a', 'libvorbis'],
    'opus.opus': TONE + ['-c:a', 'libopus'],
    'pcm.wav': TONE + ['-c:a', 'pcm_s16le'],
    'pcm.aiff': TONE + ['-c:a', 'pcm_s16be'],
    'ac3.ac3': TONE + ['-c:a', 'ac3'],
}
# Video in a codec the player hasn't, with sound it has.
NO_VIDEO = 'prores-aac.mkv'
# Two audio tracks, English and German, and two of subtitles, English and forced German.
TRACKS = 'tracks.mkv'
SUBTITLES = '''1
00:00:00,000 --> 00:00:08,000
%s
'''
# PAL's 720 by 576 with the pixels of a 4:3 picture, and of a 16:9 one.
SHAPES = {'shape43.mp4': ('16/15', 4 / 3), 'shape169.mp4': ('64/45', 16 / 9)}
PICTURE = 'picture.jpg'
PICTURE_SIZE = (640, 360)


def recipe(name, folder):
    if name == PICTURE:
        return ['-f', 'lavfi', '-i', 'testsrc2=size=%dx%d' % PICTURE_SIZE, '-frames:v', '1']
    if name == TRACKS:
        return (VIDEO + TONE + ['-f', 'lavfi', '-i', 'sine=frequency=880:sample_rate=48000:duration=%d' % SECONDS,
                                '-i', os.path.join(folder, 'en.srt'), '-i', os.path.join(folder, 'de.srt'),
                                '-map', '0', '-map', '1', '-map', '2', '-map', '3', '-map', '4', '-pix_fmt', 'yuv420p',
                                '-c:v', 'libx264', '-c:a', 'aac', '-c:s', 'srt',
                                '-metadata:s:a:0', 'language=eng', '-metadata:s:a:1', 'language=ger',
                                '-metadata:s:s:0', 'language=eng', '-metadata:s:s:1', 'language=ger',
                                '-disposition:s:0', '0', '-disposition:s:1', 'forced'])
    if name in SHAPES:
        return BOTH + ['-vf', 'scale=720:576,setsar=' + SHAPES[name][0], '-c:v', 'libx264', '-c:a', 'aac']
    if name == NO_VIDEO:
        return VIDEO + TONE + ['-c:v', 'prores', '-c:a', 'aac']
    return CLIPS[name]


def make(name, folder):
    """The clip's path, made in the folder unless it's there; None when this PC's ffmpeg can't."""
    path = os.path.join(folder, name)
    if os.path.exists(path):
        return path
    ffmpeg = shutil.which('ffmpeg')
    if not ffmpeg:
        return None
    os.makedirs(folder, exist_ok=True)
    if name == TRACKS:
        for language, text in (('en', 'Hello'), ('de', 'Grüße')):
            with open(os.path.join(folder, language + '.srt'), 'w', encoding='utf-8') as f:
                f.write(SUBTITLES % text)
    made = subprocess.run([ffmpeg, '-v', 'error', '-y'] + recipe(name, folder) + [path], stdin=subprocess.DEVNULL, capture_output=True)
    if made.returncode:
        if os.path.exists(path):
            os.remove(path)
        return None
    return path


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('folder')
    parser.add_argument('--serve', type=int, metavar='PORT')
    args = parser.parse_args()
    for name in CLIPS:
        print('%-20s %s' % (name, 'made' if make(name, args.folder) else "not made: this ffmpeg can't"))
    if args.serve:
        handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=args.folder)
        http.server.ThreadingHTTPServer(('', args.serve), handler).serve_forever()
    return 0


if __name__ == '__main__':
    sys.exit(main())
