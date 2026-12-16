"""The media section: its sources, browsing drives and media servers, showing and playing.

The picture shown and the video played are made on the PC with ffmpeg and sent to the dashboard's Data folder, then
deleted; without ffmpeg, or where that folder can't be written, ones found on the drives and servers are used. The
formats suite plays every format.

A media server is looked for on the network; to test one that the search
doesn't reach (multicast blocked, or tests/dlna_server.py on a PC whose
firewall drops the answers), set SILVERDASH_DLNA to its description URL,
such as http://192.168.1.10:8200/description.xml.
"""

import contextlib
import os
import socket
import tempfile
import threading
import time
import urllib.request
from http.server import ThreadingHTTPServer

import dlna_server
from harness import Skip, test
from media_clips import PICTURE, PICTURE_SIZE, SHAPES, SUBTITLES, TRACKS, make
from transfer import app_folder, send

# Formats the console plays without the Optional Media Update first.
PREFERRED = ('.wmv', '.wma', '.mp3', '.asf', '.mp4', '.m4v', '.mov', '.m4a')


def find_media(t, kind, max_lists=40):
    """(source key, folder ID, index) of a media entry of a kind, looking through drives and servers."""
    t.library()
    sources = t.call('media.sources')
    keys = [d['key'] for d in sources['drives']] + [s['key'] for s in sources['servers']]
    found = []
    lists = 0
    for key in keys:
        queue = [None]
        while queue and lists < max_lists:
            folder = queue.pop(0)
            lists += 1
            try:
                entries = t.call('media.list', key, *([folder] if folder else []))['entries']
            except Exception:
                continue
            for index, entry in enumerate(entries):
                if entry['kind'] == kind:
                    found.append((key, folder or '-', index, entry))
                elif entry['kind'] == 'Folder' and len(queue) < 20:
                    queue.append(entry['id'])
            if found:
                break
        if found:
            break
    if not found:
        t.skip('no %s found on the drives or media servers' % kind.lower())

    def rank(item):
        name = item[3]['name'].lower()
        return next((i for i, ext in enumerate(PREFERRED) if name.endswith(ext)), len(PREFERRED))
    return sorted(found, key=rank)[0]


@contextlib.contextmanager
def media_entry(t, kind, clip):
    """What find_media gives, for the clip sent to the console, or for one found there."""
    remote = None
    try:
        with tempfile.TemporaryDirectory() as local:
            try:
                folder = app_folder(t) + '/Data'
                path = make(clip, local)
            except Skip:
                path = None
            if path:
                remote = folder + '/test-' + clip
                send(t, path, remote)
        if remote is None:
            yield find_media(t, kind)
            return
        source = 'drive:' + folder.split('/')[1]
        entries = t.call('media.list', source, folder)['entries']
        index = next((i for i, e in enumerate(entries) if e['name'] == 'test-' + clip), None)
        t.check(index is not None, '%s is not listed in %s' % (remote, source))
        t.equal(entries[index]['kind'], kind, 'kind of %s' % clip)
        yield source, folder, index, entries[index]
    finally:
        t.call('ui.navigate', 'hub')
        if remote:
            t.call('fs.delete', remote)


@test('media')
def sources_listed(t):
    sources = t.call('media.sources')
    t.check(sources['drives'], 'no drives with media listed')
    for drive in sources['drives']:
        t.check(drive['key'].startswith('drive:'), 'drive key %r' % drive['key'])
    t.note('drives: %s; disc: %s' % (', '.join(d['name'] for d in sources['drives']), sources['disc']))


@test('media')
def media_servers(t):
    found = t.call('media.search', 15000)
    url = os.environ.get('SILVERDASH_DLNA')
    if url:
        t.call('media.add', url)
        found = t.call('media.sources')
    if not found['servers']:
        t.skip('no media server found; set SILVERDASH_DLNA to add one')
    server = found['servers'][0]
    root = t.call('media.list', server['key'])
    t.check(root['count'] > 0, '%s lists nothing' % server['name'])
    for entry in root['entries']:
        if entry['kind'] != 'Folder':
            t.check(entry['url'], '%s has no URL' % entry['name'])
    t.note('%s: %d entries at the top, listed in %d ms' % (server['name'], root['count'], root['listMs']))


@test('media')
def picture_shown(t):
    with media_entry(t, 'Picture', PICTURE) as (key, folder, index, entry):
        t.call('ui.navigate', 'hub')
        t.call('media.play', key, folder, index)
        for _ in range(20):
            time.sleep(0.5)
            state = t.call('media.state')
            picture = state.get('picture') or {}
            if picture.get('width'):
                break
        t.equal(state['page'], 'PicturePage', 'page')
        t.check(picture.get('width', 0) > 0, '%s was not shown: %s' % (entry['name'], picture.get('status')))
        if entry['name'] == 'test-' + PICTURE:
            # Decoded at the size it's shown at.
            t.equal(picture['width'] * PICTURE_SIZE[1], picture['height'] * PICTURE_SIZE[0], 'width by height, for its shape')
        t.note('%s: %dx%d' % (entry['name'], picture['width'], picture['height']))


@test('media')
def video_plays_in_the_player(t):
    with media_entry(t, 'Video', 'h264-aac.mp4') as (key, folder, index, entry):
        t.call('ui.navigate', 'hub')
        t.call('media.play', key, folder, index)
        # Playing with its position going on, not only opened or stuck buffering.
        first = None
        for _ in range(60):
            time.sleep(0.25)
            state = t.call('media.state')
            player = state.get('player') or {}
            if player.get('error'):
                break
            if player.get('state') == 'Playing' and player.get('positionMs', 0) > 0:
                if first is None:
                    first = player['positionMs']
                elif player['positionMs'] >= first + 1000:
                    break
        t.check(not player.get('error'), '%s: %s' % (entry['name'], player.get('error')))
        t.equal(player.get('state'), 'Playing', 'state of %s' % entry['name'])
        t.check(first is not None and player['positionMs'] >= first + 1000,
                '%s stays at %s ms' % (entry['name'], player.get('positionMs')))
        t.note('%s: at %d ms of %s' % (entry['name'], player['positionMs'], player.get('durationMs')))


def player_once(t, ready, seconds=15):
    """media.state's player once it's as asked, or as it is after that long."""
    deadline = time.time() + seconds
    while True:
        player = t.call('media.state').get('player') or {}
        if player.get('error') or ready(player) or time.time() > deadline:
            return player
        time.sleep(0.25)


@test('media')
def audio_tracks_and_subtitles(t):
    folder = app_folder(t) + '/Data'
    beside = folder + '/test-tracks.fr.srt'
    send(t, (SUBTITLES % 'Bonjour').encode(), beside)
    try:
        with media_entry(t, 'Video', TRACKS) as (key, parent, index, entry):
            if entry['name'] != 'test-' + TRACKS:
                t.skip("this PC's ffmpeg can't make %s" % TRACKS)
            t.call('media.play', key, parent, index)
            player = player_once(t, lambda p: p.get('state') == 'Playing')
            t.check(not player.get('error'), player.get('error'))
            t.equal(len(player['audioTracks']), 2, 'audio tracks')
            t.equal(len(player['subtitleTracks']), 3, 'subtitles, the one beside the video too: %s' % player['subtitleTracks'])
            t.check(player['screenSaverOff'], "the screen saver isn't held off")

            def index_of(tracks, language):
                return next(int(s.split()[0]) for s in tracks if language in s.split())
            for language, text in (('eng', 'Hello'), ('ger', 'Grüße'), ('fr', 'Bonjour')):
                t.call('media.track', 'subtitle', index_of(player['subtitleTracks'], language))
                shown = player_once(t, lambda p: p.get('subtitle') == text, 4)
                t.equal(shown.get('subtitle'), text, 'the %s subtitles' % language)
            t.call('media.track', 'subtitle', -1)
            t.check(not player_once(t, lambda p: not p.get('subtitle'), 2).get('subtitle'), 'subtitles still shown')
            other = next(int(s.split()[0]) for s in player['audioTracks'] if int(s.split()[0]) != player['audioTrack'])
            before = t.call('media.track', 'audio', other)['player']
            t.equal(before['audioTrack'], other, 'audio track')
            after = player_once(t, lambda p: p['audioFramesPlayed'] > before['audioFramesPlayed'] + 24000, 4)
            t.check(after['audioFramesPlayed'] > before['audioFramesPlayed'], 'no sound after changing the track')
        t.check(not (t.call('media.state').get('player') or {}).get('screenSaverOff'), 'the screen saver stays off after')
    finally:
        t.call('fs.delete', beside)


@test('media')
def video_keeps_its_shape(t):
    for clip, (_, shape) in SHAPES.items():
        with media_entry(t, 'Video', clip) as (key, parent, index, entry):
            if entry['name'] != 'test-' + clip:
                t.skip("this PC's ffmpeg can't make %s" % clip)
            t.call('media.play', key, parent, index)
            player = player_once(t, lambda p: p.get('state') == 'Playing')
            t.check(not player.get('error'), player.get('error'))
            t.check(abs(player['aspect'] - shape) < 0.01, '%s is shown at %.3f, not %.3f' % (clip, player['aspect'], shape))


@test('media')
def lighter_copy_played_from_a_server(t):
    with tempfile.TemporaryDirectory() as folder:
        if not make('h264-aac.mp4', folder):
            t.skip('no ffmpeg on this PC')
        server = dlna_server.Server(folder, 'Silverdash360 heavy test', 0, heavy_first=True)
        http = ThreadingHTTPServer(('', 0), dlna_server.handler_for(server))
        server.port = http.server_address[1]
        # The dashboard keeps listing the servers of earlier runs.
        server.name += ' %d' % server.port
        threading.Thread(target=http.serve_forever, daemon=True).start()
        try:
            t.call('media.add', 'http://%s:%d/description.xml' % (dlna_server.local_address_for(t.host), server.port))
            key = next((s['key'] for s in t.call('media.sources')['servers'] if s['name'] == server.name), None)
            t.check(key, "the test's server isn't listed")
            entries = t.call('media.list', key)['entries']
            t.equal(len(entries), 1, 'entries')
            t.check('/media/' in (entries[0]['url'] or ''), 'plays %s' % entries[0]['url'])
        finally:
            http.shutdown()


@test('media')
def open_gives_up_on_a_silent_server(t):
    with socket.socket() as silent:
        silent.bind(('', 0))
        silent.listen(5)
        opened = t.call('media.open', 'http://%s:%d/nothing.mp4' % (dlna_server.local_address_for(t.host), silent.getsockname()[1]))
    t.check(opened.get('error'), 'it opened')
    t.check(opened['openMs'] < 25000, 'gave up after %d ms' % opened['openMs'])
    t.note('%s, after %d ms' % (opened['error'], opened['openMs']))


# A small text file over HTTPS, for the relay.
HTTPS_FILE = 'https://raw.githubusercontent.com/Digiex/Silverdash360-Store/main/LICENSE.md'


def fetched(t, url, byte_range=None):
    """The status and bytes the console's media server gives this PC for a URL it gave for itself."""
    request = urllib.request.Request(url.replace('127.0.0.1', t.host))
    if byte_range:
        request.add_header('Range', 'bytes=%d-%d' % byte_range)
    with urllib.request.urlopen(request, timeout=60) as answer:
        return answer.status, answer.read()


@test('media')
def drive_file_served(t):
    data = bytes(range(256)) * 1000
    remote = app_folder(t) + '/Data/test-served.mp3'
    send(t, data, remote)
    try:
        url = t.call('media.url', remote)
        t.equal(fetched(t, url), (200, data), 'the whole file')
        t.equal(fetched(t, url, (1000, 70999)), (206, data[1000:71000]), 'a range of it')
    finally:
        t.call('fs.delete', remote)


@test('media')
def https_relayed(t):
    answer = t.raw('net.https ' + HTTPS_FILE)
    if not answer['ok'] or answer['result'].get('status') != 200:
        t.skip("the console can't reach %s" % HTTPS_FILE)
    status, data = fetched(t, t.call('media.url', HTTPS_FILE))
    t.equal(status, 200, 'status')
    t.equal(len(data), answer['result']['length'], 'bytes through the relay')
