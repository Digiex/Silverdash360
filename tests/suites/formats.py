"""The media formats, each played on the console through MediaService.Open, which the player page uses.

Makes short clips with the PC's ffmpeg, sends each to the dashboard's Data folder and deletes it again. To play them
where that folder can't be written (xenia), or over the network, serve them on the PC with

    python tests/media_clips.py build/clips --serve 8300

and set SILVERDASH_FORMATS_URL to that server, such as http://192.168.1.10:8300.
"""

import os
import tempfile

from harness import test
from media_clips import CLIPS, NO_VIDEO, VIDEO, make
from transfer import app_folder, send

PLAY_MS = 2500
MIN_FRAMES = 25


def opened(t, name, play=PLAY_MS, seek=None, data=None):
    """media.open's answer for a clip, sent to the console or from SILVERDASH_FORMATS_URL; or for a file of data."""
    extra = [play] if seek is None else [play, seek]
    t.call('ui.navigate', 'hub')
    url = os.environ.get('SILVERDASH_FORMATS_URL')
    if url and data is None:
        return t.call('media.open', url.rstrip('/') + '/' + name, *extra)
    remote = app_folder(t) + '/Data/test-' + name
    with tempfile.TemporaryDirectory() as local:
        path = data if data is not None else make(name, local)
        if not path:
            t.skip("this PC's ffmpeg can't make it")
        send(t, path, remote)
    try:
        return t.call('media.open', remote, *extra)
    finally:
        t.call('fs.delete', remote)


def clip_test(name):
    def run(t):
        result = opened(t, name)
        t.check(not result.get('error'), "doesn't open: %s" % result.get('error'))
        t.equal(result['state'], 'Playing', 'state')
        # Playing isn't enough, nor is its position: that goes on with the sound alone.
        t.check(result['positionMs'] >= PLAY_MS / 3, 'only got to %d ms in %d' % (result['positionMs'], PLAY_MS))
        t.check(result['audioFramesPlayed'] > 0, 'no sound was played')
        if CLIPS[name][:len(VIDEO)] == VIDEO:
            # The clips have 25 a second.
            t.check(result['framesDecoded'] >= MIN_FRAMES, 'only %d video frames decoded' % result['framesDecoded'])
        t.note('%s, opened in %d ms, at %d ms after %d, %d video frames decoded, %d of sound played' % (
            result['codecs'], result['openMs'], result['positionMs'], PLAY_MS, result['framesDecoded'],
            result['audioFramesPlayed']))
    return run


for clip in CLIPS:
    test('formats', 'plays ' + clip)(clip_test(clip))


@test('formats')
def seeking_moves_the_position(t):
    result = opened(t, 'h264-aac.mp4', 1500, 4000)
    t.check(not result.get('error'), 'not opened: %s' % result.get('error'))
    t.check(result['positionMs'] >= 4000, 'at %d ms after seeking to 4000' % result['positionMs'])


@test('formats')
def unknown_video_codec_plays_its_sound(t):
    result = opened(t, NO_VIDEO)
    t.check(not result.get('error'), 'not opened: %s' % result.get('error'))
    t.equal(result['framesDecoded'], 0, 'video frames decoded')
    t.check(result['audioFramesPlayed'] > 0, 'no sound was played')


@test('formats')
def broken_file_is_refused(t):
    result = opened(t, 'broken.mp4', 500, data=b'not a video' * 1000)
    t.check(result.get('error'), 'a file of text opened as a video')
    t.note(result['error'])
