#!/usr/bin/env python3
"""Tests of the PC version that need no window and start nothing.

  python tests/pc_tests.py [path\\to\\Silverdash360.exe]

It makes up a PC in a temporary folder (launchers' install records with
made-up games: a registry in a text file and the folders the launchers keep),
and then:

1. asks the program what each source finds there (--sources, --list-sources),
   and checks the games, how each would be started and that a game two
   launchers have is listed once;
2. starts the program with no window (--headless), with nothing really started
   (--dry-run), on that made-up PC and a settings folder of its own, and drives
   it through the debug server: the sources' switches in settings, the right
   mouse button on a tile, a title's actions (box art, background, launch
   parameters, removing it and putting it back) and the links, which only
   record the page they'd open.

Nothing of the real PC's launchers is read, and no browser, launcher or game is
started. The program is the Release build by default (docs/pc.md).
"""

import base64
import gzip
import hashlib
import http.server
import json
import os
import re
import shutil
import ssl
import struct
import subprocess
import sys
import tempfile
import threading
import time
import urllib.parse
import zlib

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from debugclient import DebugClient, CommandError  # noqa: E402

DEFAULT_PROGRAM = os.path.join(HERE, '..', 'src', 'Silverdash360.Pc', 'bin', 'Release', 'net10.0-windows', 'Silverdash360.exe')

UNINSTALL = r'HKLM\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall'
USER_UNINSTALL = r'HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall'
PACKAGES = r'HKCU\Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages'
GAMING = r'HKLM\SOFTWARE\Microsoft\GamingServices\PackageRepository\Package'


def png(width=8, height=8, rgb=(40, 90, 160)):
    """A small PNG of one colour."""
    def chunk(kind, data):
        body = kind + data
        return struct.pack('>I', len(data)) + body + struct.pack('>I', zlib.crc32(body) & 0xffffffff)
    row = b'\x00' + bytes(rgb) * width
    return (b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', width, height, 8, 2, 0, 0, 0)) +
            chunk(b'IDAT', zlib.compress(row * height)) + chunk(b'IEND', b''))


def write(path, data=b''):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'wb') as out:
        out.write(data.encode('utf-8') if isinstance(data, str) else data)
    return path


def program(path, size=2048):
    """A file standing for a program: never run."""
    return write(path, b'MZ' + b'\x00' * size)


def package(root, registry, name, publisher_id, app_id, display, capabilities='', families='', game_config=False, gaming=False, store=True,
            manifest=None):
    """A packaged app as Windows keeps it: its folder with a manifest, and its line in the package repository. One from the Store has the
    Store's signature (here only the signer's name, which is what's looked for); a sideloaded one has a developer's."""
    full = '%s_1.0.0.0_x64__%s' % (name, publisher_id)
    folder = os.path.join(root, 'WindowsApps', full)
    write(os.path.join(folder, 'AppxSignature.p7x'), b'PKCX' + b'\x30\x82' + (b'Microsoft Marketplace CA G 027' if store else b'Made Up Developer CA') + b'\x00' * 64)
    if manifest is not None:
        write(os.path.join(folder, 'AppxManifest.xml'), manifest)
        registry.append((PACKAGES + '\\' + full, 'PackageRootFolder', folder))
        return None
    write(os.path.join(folder, 'Assets', 'Logo.png'), png())
    # A tile's logo at twice the size, a larger file than any other: a small mark in an empty square.
    write(os.path.join(folder, 'Assets', 'Logo.scale-200.png'), png(80, 80, (9, 9, 9)) + b'\x00' * 4096)
    # The app list's logo, which has the icon alone at 256 pixels.
    write(os.path.join(folder, 'Assets', 'List.targetsize-16.png'), png(4, 4))
    write(os.path.join(folder, 'Assets', 'List.targetsize-256.png'), png(64, 64, (1, 2, 3)) + b'\x00' * 64)
    write(os.path.join(folder, 'AppxManifest.xml'), '''<?xml version="1.0" encoding="utf-8"?>
<Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10" xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10">
  <Identity Name="%s" Publisher="CN=Made Up" Version="1.0.0.0" />
  <Properties><DisplayName>%s</DisplayName><Logo>Assets\\Logo.png</Logo></Properties>
  <Dependencies>%s</Dependencies>
  <Applications>
    <Application Id="%s" Executable="App.exe" EntryPoint="App">
      <uap:VisualElements DisplayName="%s" Square150x150Logo="Assets\\Logo.png" Square44x44Logo="Assets\\List.png" Description="Made up" BackgroundColor="transparent" />
    </Application>
  </Applications>
  <Capabilities>%s</Capabilities>
</Package>
''' % (name, display, ''.join('<TargetDeviceFamily Name="%s" MinVersion="10.0.0.0" MaxVersionTested="10.0.0.0" />' % f for f in families.split()),
       app_id, display, ''.join('<uap:Capability Name="%s" />' % c for c in capabilities.split())))
    if game_config:
        write(os.path.join(folder, 'MicrosoftGame.config'), '''<?xml version="1.0" encoding="utf-8"?>
<Game configVersion="1"><ShellVisuals DefaultDisplayName="%s" Square150x150Logo="Assets\\Logo.png" Square480x480Logo="Assets\\Logo.png" /></Game>
''' % display)
    registry.append((PACKAGES + '\\' + full, 'PackageRootFolder', folder))
    if gaming:
        registry.append((GAMING, full, '1'))
    return '%s_%s!%s' % (name, publisher_id, app_id)


def title_hash(id):
    """The 24 bits of a title ID a source's ID gives (PcTitles.Hash): FNV-1a, folded."""
    value = 2166136261
    for c in id.lower():
        value = ((value ^ ord(c)) * 16777619) & 0xffffffff
    return (value >> 24) ^ (value & 0xffffff)


def same_title_id(prefix):
    """Two numbers a store could know games by whose title IDs would be the same."""
    seen = {}
    for number in range(10 ** 8):
        id = '%s%08d' % (prefix, number)
        other = seen.setdefault(title_hash(id), id)
        if other != id:
            return other, id


def make_pc(root):
    """The made-up PC. Returns what the sources should list: (source, game or app, name) to what starts it."""
    registry = []
    expected = {}

    # Steam: two games; the second is also Epic's.
    steam = os.path.join(root, 'Steam')
    program(os.path.join(steam, 'steam.exe'))
    registry.append((r'HKCU\Software\Valve\Steam', 'SteamPath', steam.replace('\\', '/')))
    write(os.path.join(steam, 'steamapps', 'libraryfolders.vdf'),
          '"libraryfolders"\n{\n\t"0"\n\t{\n\t\t"path"\t\t"%s"\n\t}\n}\n' % steam.replace('\\', '\\\\'))
    for app, name in ((910001, 'Moon Base'), (910002, 'Night Racer')):
        write(os.path.join(steam, 'steamapps', 'appmanifest_%d.acf' % app),
              '"AppState"\n{\n\t"appid"\t\t"%d"\n\t"name"\t\t"%s"\n\t"StateFlags"\t\t"4"\n\t"installdir"\t\t"%s"\n\t"SizeOnDisk"\t\t"1048576"\n}\n' % (app, name, name))
        program(os.path.join(steam, 'steamapps', 'common', name, name.replace(' ', '') + '.exe'))
        expected[('steam', 'game', name)] = 'steam://rungameid/%d' % app
    write(os.path.join(steam, 'appcache', 'librarycache', '910001', 'library_600x900.jpg'), png())

    # Epic: a game of its own, the one Steam has too, an add-on and one half installed.
    epic = os.path.join(root, 'Epic')
    registry.append((r'HKCU\Software\Classes\com.epicgames.launcher\shell\open\command', '', '"%s" %%1' % program(os.path.join(epic, 'Launcher.exe'))))
    manifests = os.path.join(root, 'ProgramData', 'Epic', 'EpicGamesLauncher', 'Data', 'Manifests')

    def epic_item(file, app, name, **more):
        item = {'AppName': app, 'DisplayName': name, 'InstallLocation': os.path.join(epic, 'Games', name), 'LaunchExecutable': 'Game.exe',
                'CatalogNamespace': 'ns' + app, 'CatalogItemId': 'item' + app, 'MainGameAppName': app, 'AppCategories': ['public', 'games', 'applications'],
                'bIsIncompleteInstall': False, 'InstallSize': 2097152}
        item.update(more)
        write(os.path.join(manifests, file + '.item'), json.dumps(item))
    epic_item('A1', 'pier', 'Puzzle Pier')
    epic_item('A2', 'racer', 'Night Racer')
    epic_item('A3', 'pierdlc', 'Puzzle Pier: More Piers', MainGameAppName='pier')
    epic_item('A4', 'half', 'Half There', bIsIncompleteInstall=True)
    epic_item('A5', 'cove', 'Quiet Cove')
    expected[('epic', 'game', 'Puzzle Pier')] = 'com.epicgames.launcher://apps/nspier%3Aitempier%3Apier?action=launch&silent=true'
    expected[('epic', 'game', 'Quiet Cove')] = 'com.epicgames.launcher://apps/nscove%3Aitemcove%3Acove?action=launch&silent=true'

    # GOG: a game started by its own program, and an add-on.
    gog = os.path.join(root, 'GOG', 'Star Garden')
    garden = program(os.path.join(gog, 'garden.exe'))
    key = r'HKLM\SOFTWARE\WOW6432Node\GOG.com\Games\1900000001'
    registry += [(key, 'gameName', 'Star Garden'), (key, 'exe', garden), (key, 'path', gog), (key, 'workingDir', gog)]
    key = r'HKLM\SOFTWARE\WOW6432Node\GOG.com\Games\1900000002'
    registry += [(key, 'gameName', 'Star Garden: Night Bloom'), (key, 'exe', garden), (key, 'path', gog), (key, 'dependsOn', '1900000001')]
    expected[('gog', 'game', 'Star Garden')] = garden
    key = r'HKLM\SOFTWARE\WOW6432Node\GOG.com\Games\1900000003'
    registry += [(key, 'gameName', 'Not A Path'), (key, 'exe', '12345'), (key, 'path', '67890')]
    for id, name in zip(same_title_id('29'), ('Echo One', 'Echo Two')):
        folder = os.path.join(root, 'GOG', name)
        key = r'HKLM\SOFTWARE\WOW6432Node\GOG.com\Games\\'[:-1] + id
        registry += [(key, 'gameName', name), (key, 'exe', program(os.path.join(folder, 'echo.exe'))), (key, 'path', folder)]
        expected[('gog', 'game', name)] = os.path.join(folder, 'echo.exe')
    folder = os.path.join(root, 'GOG', 'Marks')
    key = r'HKLM\SOFTWARE\WOW6432Node\GOG.com\Games\1900000009'
    registry += [(key, 'gameName', '!!!'), (key, 'exe', program(os.path.join(folder, 'marks.exe'))), (key, 'path', folder)]
    expected[('gog', 'game', '!!!')] = os.path.join(folder, 'marks.exe')

    # The EA app: a game with its installer's data.
    town = os.path.join(root, 'EA', 'Tile Town')
    program(os.path.join(town, 'TileTown.exe'))
    write(os.path.join(town, '__Installer', 'installerdata.xml'),
          '<DiPManifest><contentIDs><contentID>Made.Up.50.0001</contentID></contentIDs><runtime><launcher>'
          '<filePath>[HKEY_LOCAL_MACHINE\\SOFTWARE\\Made Up\\Tile Town\\Install Dir]TileTown.exe</filePath></launcher></runtime></DiPManifest>')
    key = UNINSTALL + r'\{11111111-2222-3333-4444-555555555555}'
    registry += [(key, 'DisplayName', 'Tile Town'), (key, 'InstallLocation', town + '\\'),
                 (key, 'UninstallString', r'"C:\Program Files\Common Files\EAInstaller\Tile Town\Cleanup.exe" uninstall_game')]
    expected[('ea', 'game', 'Tile Town')] = 'origin2://game/launch?offerIds=Made.Up.50.0001'

    # Ubisoft Connect: its launcher and a game by number.
    ubisoft = os.path.join(root, 'Ubisoft')
    program(os.path.join(ubisoft, 'UbisoftConnect.exe'))
    harbor = os.path.join(ubisoft, 'games', 'Harbor Lights')
    program(os.path.join(harbor, 'Harbor Lights.exe'))
    registry += [(r'HKLM\SOFTWARE\WOW6432Node\Ubisoft\Launcher', 'InstallDir', ubisoft + '\\'),
                 (r'HKLM\SOFTWARE\WOW6432Node\Ubisoft\Launcher\Installs\4242', 'InstallDir', harbor.replace('\\', '/') + '/'),
                 (UNINSTALL + r'\Uplay Install 4242', 'DisplayName', 'Harbor Lights'),
                 (UNINSTALL + r'\Uplay Install 4242', 'InstallLocation', harbor)]
    expected[('ubisoft', 'game', 'Harbor Lights')] = 'uplay://launch/4242/0'
    lantern = os.path.join(ubisoft, 'games', 'Lantern Bay')
    program(os.path.join(lantern, 'Lantern.exe'))
    registry += [(r'HKLM\SOFTWARE\WOW6432Node\Ubisoft\Launcher\Installs\4343', 'InstallDir', lantern.replace('\\', '/') + '/'),
                 (r'HKLM\SOFTWARE\WOW6432Node\Ubisoft\Launcher\Installs\9999', 'InstallDir', '7')]
    expected[('ubisoft', 'game', 'Lantern Bay')] = 'uplay://launch/4343/0'

    # Battle.net: itself, a game it starts by a code it knows and one it only opens.
    battle = os.path.join(root, 'Battle.net')
    battle_program = program(os.path.join(battle, 'Battle.net.exe'))
    remover = r'"C:\ProgramData\Battle.net\Agent\Blizzard Uninstaller.exe" --lang=enUS --uid=%s --displayname="%s"'
    for key, name, uid in (('Battle.net', 'Battle.net', 'battle.net'), ('Comet Command', 'Comet Command', 's2'), ('Cloud Keep', 'Cloud Keep', 'cloudkeep')):
        folder = battle if key == 'Battle.net' else os.path.join(root, 'Blizzard', name)
        if key != 'Battle.net':
            program(os.path.join(folder, name + '.exe'))
        registry += [(UNINSTALL + '\\' + key, 'DisplayName', name), (UNINSTALL + '\\' + key, 'InstallLocation', folder),
                     (UNINSTALL + '\\' + key, 'UninstallString', remover % (uid, name))]
    expected[('battlenet', 'game', 'Comet Command')] = battle_program + ' --exec="launch S2"'
    expected[('battlenet', 'game', 'Cloud Keep')] = 'battlenet://cloudkeep'

    # Rockstar: its launcher starts the game in a folder, and takes the user's parameters.
    rockstar = os.path.join(root, 'Rockstar')
    rockstar_program = program(os.path.join(rockstar, 'Launcher', 'Launcher.exe'))
    desert = os.path.join(rockstar, 'Desert Run')
    program(os.path.join(desert, 'DesertRun.exe'))
    registry += [(r'HKLM\SOFTWARE\WOW6432Node\Rockstar Games\Launcher', 'InstallFolder', os.path.dirname(rockstar_program)),
                 (r'HKLM\SOFTWARE\WOW6432Node\Rockstar Games\Desert Run', 'InstallFolder', desert)]
    expected[('rockstar', 'game', 'Desert Run')] = '%s -launchTitleInFolder "%s"' % (rockstar_program, desert)
    for name, folder in (('Mesa Mile', 'Mesa1'), ('Mesa_Mile', 'Mesa2')):
        mesa = os.path.join(rockstar, folder)
        program(os.path.join(mesa, 'Mesa.exe'))
        registry.append((r'HKLM\SOFTWARE\WOW6432Node\Rockstar Games\\'[:-1] + name, 'InstallFolder', mesa))
        expected[('rockstar', 'game', name)] = '%s -launchTitleInFolder "%s"' % (rockstar_program, mesa)

    # Amazon Games: its launcher in the user's folder and a game with Amazon's remover.
    program(os.path.join(root, 'LocalAppData', 'Amazon Games', 'App', 'Amazon Games.exe'))
    river = os.path.join(root, 'Amazon', 'River Kingdom')
    program(os.path.join(river, 'River Kingdom.exe'))
    key = USER_UNINSTALL + r'\AmazonGames/River Kingdom'
    registry += [(key, 'DisplayName', 'River Kingdom'), (key, 'InstallLocation', river),
                 (key, 'UninstallString', r'"C:\Users\someone\AppData\Local\Amazon Games\App\Amazon Game Remover.exe" -m Game -p amzn1.adg.product.0000-made-up')]
    expected[('amazon', 'game', 'River Kingdom')] = 'amazon-games://play/amzn1.adg.product.0000-made-up'
    key = USER_UNINSTALL + r'\AmazonGames/Marks'
    registry += [(key, 'DisplayName', '???'), (key, 'InstallLocation', os.path.join(root, 'Amazon', 'Marks')),
                 (key, 'UninstallString', r'"C:\Users\someone\AppData\Local\Amazon Games\App\Amazon Game Remover.exe" -m Game -p amzn1.adg.product.0001-made-up')]
    expected[('amazon', 'game', '???')] = 'amazon-games://play/amzn1.adg.product.0001-made-up'

    # itch: a game in its apps folder, named by its receipt.
    boats = os.path.join(root, 'AppData', 'itch', 'apps', 'paper-boats')
    boats_program = program(os.path.join(boats, 'paper-boats.exe'))
    write(os.path.join(boats, '.itch', 'receipt.json.gz'), gzip.compress(json.dumps({'game': {'id': 778899, 'title': 'Paper Boats'}}).encode('utf-8')))
    expected[('itch', 'game', 'Paper Boats')] = boats_program
    pear = os.path.join(root, 'AppData', 'itch', 'apps', 'p\u00e4\u00e4ryn\u00e4-peli')
    pear_program = program(os.path.join(pear, 'p\u00e4\u00e4ryn\u00e4-peli.exe'))
    write(os.path.join(pear, '.itch', 'receipt.json.gz'), gzip.compress(json.dumps({'game': {'id': 778900, 'title': 'P\u00e4\u00e4ryn\u00e4peli'}}).encode('utf-8')))
    expected[('itch', 'game', 'P\u00e4\u00e4ryn\u00e4peli')] = pear_program

    # Packaged apps: a game of the Xbox app's, the Xbox app, two apps for a TV (one known by name, one by what its
    # manifest says) and a desktop tool that isn't listed.
    family = package(root, registry, 'MadeUp.SkyIslands', 'aaaabbbbcccc1', 'Game', 'Sky Islands', game_config=True, gaming=True)
    expected[('xbox', 'game', 'Sky Islands')] = 'shell:AppsFolder\\' + family
    package(root, registry, 'Microsoft.GamingApp', '8wekyb3d8bbwe', 'App', 'Xbox')
    family = package(root, registry, 'MadeUp.Kodi', 'aaaabbbbcccc2', 'App', 'Made-up Media Centre')
    expected[('store', 'app', 'Made-up Media Centre')] = 'shell:AppsFolder\\' + family
    family = package(root, registry, 'MadeUp.FilmNight', 'aaaabbbbcccc3', 'App', 'Film Night',
                     capabilities='backgroundMediaPlayback videosLibrary', families='Windows.Universal')
    expected[('store', 'app', 'Film Night')] = 'shell:AppsFolder\\' + family
    package(root, registry, 'MadeUp.SheetEditor', 'aaaabbbbcccc4', 'App', 'Sheet Editor', families='Windows.Desktop')
    # A media app known by what a part of its name starts with; a tool whose name only has such a name inside it, and one of Microsoft's
    # own with one in it, which aren't apps for a TV; and a player a developer installed, which no store is asked about.
    family = package(root, registry, 'MadeUp.SpotifyMusic', 'aaaabbbbcccc5', 'App', 'Tune Box')
    expected[('store', 'app', 'Tune Box')] = 'shell:AppsFolder\\' + family
    package(root, registry, 'MadeUp.UnSpotifyTools', 'aaaabbbbcccc6', 'App', 'Unrelated Tool')
    package(root, registry, 'Microsoft.NetflixHelper', '8wekyb3d8bbwe', 'App', 'Vendor Helper')
    family = package(root, registry, 'MadeUp.Zither', 'aaaabbbbcccc7', 'App', 'Zither Player',
                     capabilities='backgroundMediaPlayback musicLibrary', families='Windows.Universal', store=False)
    expected[('store', 'app', 'Zither Player')] = 'shell:AppsFolder\\' + family
    # A package whose manifest is cut short: the others are still listed.
    package(root, registry, 'MadeUp.Broken', 'aaaabbbbcccc8', 'App', 'Broken', manifest='<?xml version="1.0"?>\n<Package><Identity Name="MadeUp.Bro')

    write(os.path.join(root, 'registry.txt'), ''.join('%s\t%s\t%s\n' % line for line in registry))
    return expected


class Checks:
    def __init__(self):
        self.failed = 0
        self.count = 0

    def check(self, what, ok, detail=''):
        self.count += 1
        if not ok:
            self.failed += 1
        print('%s  %s%s' % ('ok  ' if ok else 'FAIL', what, ('  (%s)' % detail) if detail and not ok else ''))
        return bool(ok)


class Stores:
    """The launchers' servers, made up and on this PC: the pictures they have, and what was asked of them."""

    def __init__(self):
        stores = self
        self.asked = []
        self.later = False     # as a week later: the store has a poster it hadn't
        self.broken = False    # answers that aren't the catalogues': a sign-in page, say
        self.shape = False     # answers in JSON that isn't made as a catalogue's is
        self.status = None     # every answer is this error
        self.pictures = {'/epic/pier-tall.png': png(12, 18, (10, 120, 60)), '/epic/pier-wide.png': png(32, 18, (10, 60, 120)),
                         '/ms/poster.png': png(12, 18, (120, 10, 60)), '/ms/hero.png': png(32, 18, (60, 10, 120)),
                         '/gog/box.png': png(12, 18, (90, 90, 10)), '/steam/steam/apps/910002/abc/library_600x900.jpg': png(12, 18, (10, 90, 90)),
                         '/steam/steam/apps/920001/library_600x900.jpg': png(12, 18, (90, 10, 90)), '/ms/film.png': png(12, 18, (33, 66, 99))}

        class Handler(http.server.BaseHTTPRequestHandler):
            def do_GET(self):
                stores.asked.append(self.path)
                path = self.path.split('?')[0]
                body, kind = stores.pictures.get(path), 'image/png'
                moved = {'/epic/moved-wide.png': stores.url('/epic/pier-wide.png'),      # to the same server: followed
                         '/epic/away.png': 'https://example.invalid/away.png'}.get(path)   # to someone else's: not followed
                if stores.status or moved:
                    self.send_response(stores.status or 302)
                    if moved and not stores.status:
                        self.send_header('Location', moved)
                    self.send_header('Content-Length', '0')
                    self.end_headers()
                    return
                if path == '/ms/page.html':
                    # A page where a picture should be.
                    body, kind = b'<html><body>' + b'No picture here. ' * 40 + b'</body></html>', 'text/html'
                elif path == '/ms/huge.png':
                    # More than any picture is.
                    body = png() + b'\x00' * (9 * 1024 * 1024)
                elif path == '/ms/lookup' and 'value=Microsoft.GamingApp_8wekyb3d8bbwe' in self.path:
                    body, kind = json.dumps({'Products': [{'LocalizedProperties': [{'Images': [
                        {'ImagePurpose': 'Poster', 'Uri': stores.url('/ms/film.png')},
                        {'ImagePurpose': 'SuperHeroArt', 'Uri': stores.url('/ms/huge.png')}]}]}]}).encode(), 'application/json'
                elif path == '/ms/lookup' and 'value=MadeUp.FilmNight_aaaabbbbcccc3' in self.path:
                    body, kind = json.dumps({'Products': [{'LocalizedProperties': [{'Images': [
                        {'ImagePurpose': 'Logo', 'Uri': stores.url('/ms/logo.png')},
                        {'ImagePurpose': 'Poster', 'Uri': stores.url('/ms/film.png')},
                        {'ImagePurpose': 'SuperHeroArt', 'Uri': stores.url('/ms/page.html')}]}]}]}).encode(), 'application/json'
                elif path == '/ms/lookup' and 'value=MadeUp.SkyIslands_aaaabbbbcccc1' in self.path:
                    body, kind = json.dumps({'Products': [{'LocalizedProperties': [{'Images': [
                        {'ImagePurpose': 'Logo', 'Uri': stores.url('/ms/logo.png')},
                        {'ImagePurpose': 'Poster', 'Uri': stores.url('/ms/poster.png')},
                        {'ImagePurpose': 'SuperHeroArt', 'Uri': stores.url('/ms/hero.png')}]}]}]}).encode(), 'application/json'
                elif path == '/ms/lookup':
                    # An app the store shows with a logo only.
                    body, kind = json.dumps({'Products': [{'LocalizedProperties': [{'Images': [
                        {'ImagePurpose': 'Logo', 'Uri': stores.url('/ms/logo.png')}] + (
                        [{'ImagePurpose': 'Poster', 'Uri': stores.url('/ms/film.png')}] if stores.later else [])}]}]}).encode(), 'application/json'
                elif path == '/steamitems':
                    asked = json.loads(urllib.parse.unquote(self.path.split('input_json=')[1]))['ids'][0]['appid']
                    assets = {910002: {'asset_url_format': 'steam/apps/910002/${FILENAME}?t=1', 'library_capsule': 'abc/library_600x900.jpg'},
                              920001: {'asset_url_format': 'steam/apps/920001/${FILENAME}?t=1', 'library_capsule': 'library_600x900.jpg'}}.get(asked)
                    body, kind = json.dumps({'response': {'store_items': [{'appid': asked, 'assets': assets}] if assets else []}}).encode(), 'application/json'
                elif path == '/steamsearch':
                    # As Steam's search answers: an add-on and another release first, then the game.
                    body, kind = json.dumps({'total': 3, 'items': [
                        {'type': 'app', 'id': 920003, 'name': 'Desert Run - Night Pack'},
                        {'type': 'app', 'id': 920002, 'name': 'Desert Run 2'},
                        {'type': 'app', 'id': 920001, 'name': 'Desert Run\u2122 Enhanced Edition'}]}).encode(), 'application/json'
                elif path == '/gog/1900000001':
                    # A box front, and no background.
                    body, kind = json.dumps({'_links': {'boxArtImage': {'href': stores.url('/gog/box.png')}}}).encode(), 'application/json'
                if stores.broken and kind == 'application/json':
                    body, kind = b'<html><body>Sign in to this network</body></html>', 'text/html'
                if stores.shape and kind == 'application/json':
                    body = json.dumps({'Products': [5, 'x', {'LocalizedProperties': [7, {'Images': [3, {'ImagePurpose': 9}]}]}], 'response': [1],
                                       '_links': {'boxArtImage': 'here'}, 'items': {'a': 1}}).encode()
                self.send_response(200 if body else 404)
                self.send_header('Content-Type', kind)
                self.send_header('Content-Length', str(len(body or b'')))
                self.end_headers()
                self.wfile.write(body or b'')

            def log_message(self, *args):
                pass

        self.server = http.server.ThreadingHTTPServer(('127.0.0.1', 0), Handler)
        threading.Thread(target=self.server.serve_forever, daemon=True).start()

    def url(self, path):
        return 'http://127.0.0.1:%d%s' % (self.server.server_address[1], path)

    def close(self):
        self.server.shutdown()

    def fixture(self, pc):
        """What the made-up PC has of them: Epic's catalogue with its pictures' addresses, and where the others are asked."""
        catalogue = [{'id': 'itempier', 'title': 'Puzzle Pier', 'keyImages': [
            {'type': 'DieselGameBoxTall', 'url': self.url('/epic/pier-tall.png')}, {'type': 'DieselGameBox', 'url': self.url('/epic/moved-wide.png')}]},
            # A catalogue that names what isn't Epic's: an answer that sends on elsewhere, and an address not asked by https.
            {'id': 'itemcove', 'title': 'Quiet Cove', 'keyImages': [
                {'type': 'DieselGameBoxTall', 'url': self.url('/epic/away.png')}, {'type': 'DieselGameBox', 'url': 'http://cdn1.epicgames.com/cove.png'}]},
            {'id': 'itemelse', 'title': 'Not installed', 'keyImages': [{'type': 'DieselGameBoxTall', 'url': self.url('/epic/else.png')}]}]
        write(os.path.join(pc, 'ProgramData', 'Epic', 'EpicGamesLauncher', 'Data', 'Catalog', 'catcache.bin'),
              base64.b64encode(json.dumps(catalogue).encode()))
        write(os.path.join(pc, 'endpoints.txt'), 'microsoft\t%s\ngog\t%s\nsteam\t%s\nsteamitems\t%s\nsteamsearch\t%s\n' % (
            self.url('/ms/lookup?value='), self.url('/gog/'), self.url('/steam/'), self.url('/steamitems?input_json='), self.url('/steamsearch?term=')))


def test_dashlaunch(t, app):
    """DashLaunch's launch.ini as Silverdash edits it: made-up files, as text; no file is touched."""
    import base64
    b64 = lambda data: base64.b64encode(data).decode()

    def edit(text, name, section, value=''):
        r = app.call('dashlaunch.edit', b64(text), name, section, b64(value.encode('latin-1')))
        return base64.b64decode(r['file']) if r.get('file') else None, r

    ini = (b'; a comment, kept\r\n[Paths]\r\nDefault = Hdd:\\Apps\\Old\\default.xex ; why\r\nGuide =\r\n\r\n'
           b'[Plugins]\r\nplugin1 = Hdd:\\Proto\\Proto.xex\r\nplugin2 = \r\n; plugin3 = Hdd:\\off.xex\r\n\r\n'
           b'[Settings]\r\nNoHud = false\r\n\xe4 odd byte\r\n')
    after, r = edit(ini, 'default', 'Paths', 'Usb:\\New\\default.xex')
    lines, changed = ini.split(b'\r\n'), (after or b'').split(b'\r\n')
    different = [i for i in range(min(len(lines), len(changed))) if lines[i] != changed[i]]
    t.check('a value is changed on its own line, whatever the case of its name', different == [2] and len(lines) == len(changed), str(changed))
    t.check('and reads back', r.get('after') == 'Usb:\\New\\default.xex' and r.get('before', '').startswith('Hdd:\\Apps\\Old'), str(r))
    after, r = edit(ini, 'plugin2', 'Plugins', 'Hdd:\\DashLaunch\\Hud\\Hud.xex')
    t.check('an empty slot is filled where it stands', b'plugin2 = Hdd:\\DashLaunch\\Hud\\Hud.xex\r\n; plugin3' in (after or b''), str(after))
    after, r = edit(ini, 'plugin3', 'Plugins', 'Hdd:\\x.xex')
    t.check('a name only in a comment is added to its section, the comment kept',
            after is not None and b'; plugin3 = Hdd:\\off.xex' in after and after.index(b'plugin3 = Hdd:\\x.xex') < after.index(b'[Settings]')
            and after.index(b'plugin3 = Hdd:\\x.xex') > after.index(b'[Plugins]'), str(after))
    after, r = edit(ini, 'fahrenheit', 'Settings', 'true')
    t.check('a name the file hasn\'t got goes in its section', after is not None and after.index(b'fahrenheit = true') > after.index(b'[Settings]'), str(after))
    after, r = edit(ini, 'configapp', 'Externals', 'Hdd:\\a.xex')
    t.check('a section the file hasn\'t got is added with it', after is not None and after.index(b'[Externals]') < after.index(b'configapp = Hdd:\\a.xex')
            and after.startswith(ini.rstrip(b'\r\n')), str(after))
    t.check('bytes that aren\'t ASCII are written back as they were', after is not None and b'\xe4 odd byte' in after)
    after, r = edit(ini, 'plugin1', 'Plugins', '')
    t.check('a slot is emptied, its line kept', b'plugin1 = \r\n' in (after or b'') or b'plugin1 =\r\n' in (after or b''), str(after))
    after, r = edit(ini, 'default', 'Paths', 'Hdd:\\a+b.xex')
    t.check('a value DashLaunch wouldn\'t read whole is refused, the text unchanged', bool(r.get('problem')) and after == ini, str(r))
    after, r = edit(b'', 'plugin1', 'Plugins', 'Hdd:\\p.xex')
    t.check('an empty file gets the section and the line', after is not None and b'[Plugins]' in after and b'plugin1 = Hdd:\\p.xex' in after, str(after))
    # As DashLaunch: it refuses a file that starts as UTF-16.
    t.check('a file saved as UTF-16 isn\'t edited', edit(b'\xff\xfe[\x00P\x00', 'default', 'Paths', 'x')[1].get('readable') is False)
    unix = b'[Plugins]\nplugin1 = a.xex\nplugin2 = \n'
    after, r = edit(unix, 'plugin2', 'Plugins', 'Hdd:\\b.xex')
    t.check('a file with bare line feeds keeps them', after == b'[Plugins]\nplugin1 = a.xex\nplugin2 = Hdd:\\b.xex\n', str(after))

    def slots(text, path):
        return app.call('dashlaunch.slots', b64(text), b64(path.encode()))
    full = b''.join(b'plugin%d = Hdd:\\P%d\\p.xex\r\n' % (i, i) for i in range(1, 6))
    r = slots(ini, 'hdd:\\proto\\PROTO.xex')
    t.check('a plugin\'s slot is found whatever the case, and the first free one', (r['slot'], r['folderSlot'], r['free']) == (1, 1, 2), str(r))
    r = slots(ini, 'Hdd:\\Proto\\Proto2.xex')
    t.check('a plugin renamed in its folder has its folder\'s slot', (r['slot'], r['folderSlot']) == (0, 1), str(r))
    r = slots(ini, 'Hdd:\\Proto2\\Proto.xex')
    t.check('a folder whose name only starts the same has none', (r['slot'], r['folderSlot']) == (0, 0), str(r))
    r = slots(full, 'Hdd:\\New\\n.xex')
    t.check('five plugins leave no slot free', (r['slot'], r['folderSlot'], r['free']) == (0, 0, 0), str(r))
    t.check('an option the file doesn\'t state is DashLaunch\'s own', slots(b'', 'x')['livestrong'] == 'true' and slots(b'livestrong = false\r\n', 'x')['livestrong'] == 'false')


def test_store_apps(t, app):
    """The file browser's list of packaged apps, from which one no source took is added to the library."""
    def home():
        while app.call('ui.state')['canGoBack']:
            app.call('ui.back')
    app.call('ui.navigate', 'files', '/StoreApps')
    state = app.wait(lambda: app.call('ui.state') if (app.call('ui.state').get('grid') or {}).get('items', 0) >= 9 else None) or {}
    t.check('the file browser lists the packaged apps, but for one whose manifest is cut short', (state.get('grid') or {}).get('items') == 9, str(state.get('grid')))
    t.check('an app no source lists isn\'t in the library', 'Sheet Editor' not in app.titles())
    # By name: Film Night, Made-up Media Centre, Sheet Editor, Sky Islands, Tune Box, Unrelated Tool, Vendor Helper, Xbox, Zither Player.
    app.call('ui.press', 'down')
    app.call('ui.press', 'down')
    app.call('ui.press', 'y')
    time.sleep(0.5)
    app.call('ui.press', 'down')   # Games, then Apps
    app.call('ui.press', 'a')
    added = app.wait(lambda: app.titles('apps').get('Sheet Editor'), 30)
    t.check('one added from there is in the apps', bool(added), str(sorted(app.titles('apps'))))
    game = app.call('pc.game', (added or {}).get('path') or '/Microsoft Store/MadeUp.SheetEditor_aaaabbbbcccc4/MadeUp.SheetEditor_aaaabbbbcccc4')
    t.check('and starts as its package says', game['found'] and (game['target'] or '').startswith('shell:AppsFolder\\MadeUp.SheetEditor_aaaabbbbcccc4!'), str(game))
    # A on its row starts it from the browser.
    app.call('ui.press', 'a')
    started = app.wait(lambda: 'MadeUp.SheetEditor' in (app.call('pc.started')['last'] or '') or None, 10)
    t.check('A on its row starts it', bool(started), str(app.call('pc.started')))
    t.check('it has a title ID of its own', (added or {}).get('titleId') not in (None, '', '00000000'), str(added))
    # The next row is a game the Xbox app's source lists already: added from here too, it's still listed once.
    app.call('ui.press', 'down')
    app.call('ui.press', 'y')
    time.sleep(0.5)
    app.call('ui.press', 'a')
    time.sleep(1.5)
    app.call('library.wait', 60000)
    names = [title['name'] for title in app.call('library.titles', 'all', 0, 500)['titles']]
    t.check('an app added from there that a source lists too is listed once', names.count('Sky Islands') == 1 and names.count('Sheet Editor') == 1, str(sorted(names)))
    home()


def test_covers(t, app, stores, data):
    """Covers the launchers don't keep on the PC, from their servers: here the made-up ones."""
    def art(source, id, *more):
        return app.call('pc.art', source, id, *more)
    epic = art('epic', 'pier')
    t.check('an Epic game\'s cover comes from the address in Epic\'s catalogue', epic['bytes'] == len(stores.pictures['/epic/pier-tall.png']), str(epic))
    t.check('and its backdrop', art('epic', 'pier', 'background')['bytes'] == len(stores.pictures['/epic/pier-wide.png']))
    xbox = art('xbox', 'MadeUp.SkyIslands_aaaabbbbcccc1')
    t.check('an Xbox app game\'s cover is the poster Microsoft\'s catalogue names', xbox['bytes'] == len(stores.pictures['/ms/poster.png']), str(xbox))
    t.check('and its backdrop the wide art', art('xbox', 'MadeUp.SkyIslands_aaaabbbbcccc1', 'background')['bytes'] == len(stores.pictures['/ms/hero.png']))
    t.check('the catalogue was asked once for both', len([p for p in stores.asked if p.startswith('/ms/lookup') and 'SkyIslands' in p]) == 1, str(stores.asked))
    film = art('store', 'MadeUp.FilmNight_aaaabbbbcccc3')
    t.check('a Microsoft Store app with a poster there gets it', film['bytes'] == len(stores.pictures['/ms/film.png']), str(film))
    launcher = art('xbox', 'launcher')
    t.check('the Xbox app among the launchers gets its poster too', launcher['found'] and launcher['bytes'] == len(stores.pictures['/ms/film.png']), str(launcher))
    t.check('one with only a logo there keeps its own', art('store', 'MadeUp.Kodi_aaaabbbbcccc2')['found'] and
            art('store', 'MadeUp.Kodi_aaaabbbbcccc2')['bytes'] == 0)
    t.check('a GOG game\'s cover is the box art GOG\'s catalogue names', art('gog', '1900000001')['bytes'] == len(stores.pictures['/gog/box.png']))
    t.check('and it has no backdrop there', art('gog', '1900000001', 'background')['bytes'] == 0)
    steam = art('steam', '910002')
    t.check('a Steam game with no cover in Steam\'s folder gets the one Steam\'s catalogue names', steam['bytes'] == len(stores.pictures['/steam/steam/apps/910002/abc/library_600x900.jpg']), str(steam))
    rockstar = art('rockstar', 'Desert Run')
    t.check('a Rockstar game gets the cover of the game Steam has under its name, not an add-on\'s or a sequel\'s',
            rockstar['found'] and rockstar['bytes'] == len(stores.pictures['/steam/steam/apps/920001/library_600x900.jpg']), str(rockstar))
    t.check('Steam was asked for it by its name', any(p.startswith('/steamsearch?term=Desert%20Run') for p in stores.asked), str(stores.asked))
    asked = len(stores.asked)
    again = art('epic', 'pier')
    t.check('a cover fetched is kept, not fetched again', again['bytes'] == epic['bytes'] and len(stores.asked) == asked, str(stores.asked[asked:]))
    art('gog', '1900000001', 'background')
    t.check('and one a store hasn\'t got isn\'t asked for again', len(stores.asked) == asked, str(stores.asked[asked:]))
    shot = app.call('ui.screenshot', 'test')
    file = os.path.join(data, 'Screenshots', 'test.png')
    t.check('ui.screenshot keeps a PNG of what\'s shown, without a window too',
            shot.get('png') and os.path.exists(file) and open(file, 'rb').read(8) == b'\x89PNG\r\n\x1a\n' and shot['width'] >= 640, str(shot))
    t.check('nothing failed', again['failed'] == 0 and again['fetched'] >= 8, str(again))

    def age(source, id):
        """A week passes for what's kept of a game with no cover."""
        folder = os.path.join(data, 'PcArt', source, id)
        old = time.time() - 8 * 86400
        for name in ('links.txt', 'cover.missing', 'cover.failed'):
            if os.path.exists(os.path.join(folder, name)):
                os.utime(os.path.join(folder, name), (old, old))

    def forget(source, id):
        """Nothing is kept of a game: it's asked about as the first time."""
        shutil.rmtree(os.path.join(data, 'PcArt', source, id), ignore_errors=True)

    def kept(source, id, name):
        return os.path.exists(os.path.join(data, 'PcArt', source, id, name))

    # Only the stores' own servers are asked, and by https, whatever a launcher's catalogue or an answer names.
    cove = art('epic', 'cove')
    t.check('an answer that sends on to a server that isn\'t the store\'s isn\'t followed', cove['found'] and cove['bytes'] == 0 and '/epic/away.png' in stores.asked, str(cove))
    t.check('an address that isn\'t asked by https isn\'t asked', art('epic', 'cove', 'background')['bytes'] == 0)
    t.check('an answer that sends on within the store is followed', '/epic/moved-wide.png' in stores.asked and '/epic/pier-wide.png' in stores.asked, str(stores.asked))
    # What's sent: nothing about an app a developer installed, and no folder's name.
    zither, lantern = art('store', 'MadeUp.Zither_aaaabbbbcccc7'), art('ubisoft', '4343')
    t.check('a packaged app that didn\'t come from the Store is never asked about', zither['found'] and zither['bytes'] == 0 and not any('Zither' in p for p in stores.asked),
            str([p for p in stores.asked if 'Zither' in p]))
    t.check('a game known only by its folder\'s name isn\'t searched for', lantern['found'] and lantern['bytes'] == 0 and not any('Lantern' in p for p in stores.asked),
            str([p for p in stores.asked if 'Lantern' in p]))

    # A week later the store has a poster of the app that had none.
    stores.later = True
    t.check('what a store hasn\'t got isn\'t asked about within the week', art('store', 'MadeUp.Kodi_aaaabbbbcccc2')['bytes'] == 0)
    age('store', 'MadeUp.Kodi_aaaabbbbcccc2')
    later = art('store', 'MadeUp.Kodi_aaaabbbbcccc2')
    t.check('and is asked about again after it', later['bytes'] == len(stores.pictures['/ms/film.png']), str(later))
    # An answer that isn't a catalogue's is a request that failed, not a game without a cover.
    stores.broken = True
    art('ubisoft', '4242')
    age('ubisoft', '4242')
    broken = art('ubisoft', '4242')
    t.check('an answer that isn\'t the catalogue\'s counts as one that failed', broken['bytes'] == 0 and broken['failed'] == later['failed'] + 1, str(broken))
    t.check('and leaves the game to be asked about again', not os.path.exists(os.path.join(data, 'PcArt', 'ubisoft', '4242', 'links.txt')) or
            os.path.getmtime(os.path.join(data, 'PcArt', 'ubisoft', '4242', 'links.txt')) < time.time() - 86400)
    stores.broken = False
    asked = len(stores.asked)
    t.check('but not at once: it\'s noted for that game alone', art('ubisoft', '4242')['bytes'] == 0 and len(stores.asked) == asked and kept('ubisoft', '4242', 'cover.failed'),
            str(stores.asked[asked:]))
    # Other games are asked about meanwhile. A page where a picture should be isn't kept as one.
    page = art('store', 'MadeUp.FilmNight_aaaabbbbcccc3', 'background')
    t.check('another game is still asked about; an answer that isn\'t a picture isn\'t kept as one',
            '/ms/page.html' in stores.asked[asked:] and page['bytes'] == 0 and page['failed'] == broken['failed'] + 1 and
            not kept('store', 'MadeUp.FilmNight_aaaabbbbcccc3', 'background') and kept('store', 'MadeUp.FilmNight_aaaabbbbcccc3', 'background.failed'), str(page))
    asked = len(stores.asked)
    huge = art('xbox', 'launcher', 'background')
    t.check('nor is one larger than any picture', any(p.startswith('/ms/huge.png') for p in stores.asked[asked:]) and huge['bytes'] == 0 and huge['failed'] == page['failed'] + 1, str(huge))
    # A server's error about one game.
    stores.status = 500
    age('ubisoft', '4242')
    error = art('ubisoft', '4242')
    stores.status = None
    t.check('a server\'s error about a game counts against that game', error['bytes'] == 0 and error['failed'] == huge['failed'] + 1 and
            os.path.getmtime(os.path.join(data, 'PcArt', 'ubisoft', '4242', 'cover.failed')) > time.time() - 3600, str(error))
    # JSON that isn't made as a catalogue's is.
    stores.shape = True
    odd = []
    for source, id in (('store', 'MadeUp.SpotifyMusic_aaaabbbbcccc5'), ('gog', '1900000001'), ('steam', '910002')):
        forget(source, id)
        try:
            odd.append(art(source, id)['bytes'])
        except CommandError as wrong:
            odd.append(str(wrong))
    stores.shape = False
    t.check('answers in JSON of another make are answers without a picture, not errors', odd == [0, 0, 0], str(odd))
    # A server that wants fewer requests is left alone for a while, and nothing is noted about the game.
    stores.status = 429
    forget('store', 'MadeUp.Kodi_aaaabbbbcccc2')
    busy = art('store', 'MadeUp.Kodi_aaaabbbbcccc2')
    stores.status = None
    asked = len(stores.asked)
    forget('gog', '1900000001')
    t.check('a server that wants fewer requests is left alone for a while', busy['bytes'] == 0 and not kept('store', 'MadeUp.Kodi_aaaabbbbcccc2', 'cover.failed') and
            art('gog', '1900000001')['bytes'] == 0 and len(stores.asked) == asked, '%s; %s' % (busy, stores.asked[asked:]))


def test_scan(t, app, pc):
    """A scan of the sources that takes its time doesn't hold up the window (scan-delay.txt makes one take as long as it says)."""
    garden = app.titles('games').get('Star Garden') or {}
    delay = write(os.path.join(pc, 'scan-delay.txt'), '8000')
    app.call('ui.navigate', 'hub')
    app.call('library.refresh', 'full')
    scanning = app.wait(lambda: app.call('pc.scan')['scanning'], 10)
    began = time.time()
    app.call('ui.navigate', 'title', garden.get('key'))
    actions = app.wait(lambda: app.actions() if garden.get('key') in app.call('ui.state')['uri'] else None, 5) or []
    app.call('title.action', 'play')
    started = app.wait(lambda: (app.call('pc.started')['last'] or '').endswith('garden.exe\t'), 3)
    took = time.time() - began
    still = app.call('pc.scan')['scanning']
    os.remove(delay)
    t.check('a scan that takes a while is going on', bool(scanning) and still, '%s, %s' % (scanning, still))
    t.check('a title\'s page, its menu and a start don\'t wait for it', 'parameters' in actions and bool(started) and took < 5,
            '%s; %s; %.1f s' % (actions, app.call('pc.started'), took))
    app.call('library.wait', 60000)
    app.call('ui.navigate', 'hub')


def list_sources(exe, pc, data):
    out = subprocess.run([exe, '--data', data, '--sources', pc, '--list-sources', 'names'],
                         capture_output=True, text=True, encoding='utf-8', errors='replace', timeout=120).stdout
    found, duplicates = {}, None
    for line in out.splitlines():
        parts = line.split('\t')
        if len(parts) >= 5:
            found[(parts[0], parts[1], parts[2])] = {'start': parts[4].strip(), 'parameters': parts[-1].endswith('True'),
                                                     'art': parts[5] if len(parts) > 5 else '', 'line': line}
            continue
        match = re.match(r'(\d+) left out', line)
        if match:
            duplicates = int(match.group(1))
    return found, duplicates


def test_sources(t, exe, pc, data, expected):
    found, duplicates = list_sources(exe, pc, data)
    # The launchers themselves are apps of their sources; the Store's apps are the only other apps.
    games = {k: v for k, v in found.items() if k[1] == 'game' or k[0] == 'store'}
    t.check('the sources list the made-up games and apps, and nothing else', set(games) == set(expected),
            'missing %s, extra %s' % (sorted(set(expected) - set(games)), sorted(set(games) - set(expected))))
    for key, start in sorted(expected.items()):
        t.check('%s: %s starts by %s' % (key[0], key[2], start.replace(pc, '<pc>')), key in games and games[key]['start'] == start, games.get(key, {}).get('start', 'not listed'))
    t.check('a game two launchers have is listed once, the first source\'s',
            duplicates == 1 and ('epic', 'game', 'Night Racer') not in found, str(duplicates))
    t.check('an add-on, a half-installed game and a desktop tool aren\'t listed',
            not any(k[2] in ('Puzzle Pier: More Piers', 'Half There', 'Star Garden: Night Bloom', 'Sheet Editor') for k in found))
    for key, takes in ((('gog', 'game', 'Star Garden'), True), (('rockstar', 'game', 'Desert Run'), True), (('steam', 'game', 'Moon Base'), True),
                       (('epic', 'game', 'Puzzle Pier'), False), (('xbox', 'game', 'Sky Islands'), False)):
        t.check('%s %s the user\'s launch parameters' % (key[2], 'takes' if takes else 'takes none of'), key in found and found[key]['parameters'] == takes)
    t.check('two games whose IDs give one title ID are both listed', ('gog', 'game', 'Echo One') in found and ('gog', 'game', 'Echo Two') in found)
    t.check('games named by marks alone aren\'t taken for one another', ('gog', 'game', '!!!') in found and ('amazon', 'game', '???') in found)
    t.check('what\'s in the registry in place of a path lists no game', not any(k[2] in ('Not A Path', '7') for k in found))
    t.check('a tool with a media app\'s name inside its own, and one of Microsoft\'s own, aren\'t apps for a TV',
            not any(k[2] in ('Unrelated Tool', 'Vendor Helper') for k in found) and ('store', 'app', 'Tune Box') in found)
    launchers = sorted(k[2] for k in found if k[1] == 'app' and k[0] != 'store')
    t.check('the launchers themselves are listed as apps',
            all(name in launchers for name in ('Steam', 'Steam Big Picture', 'Epic Games Launcher', 'Xbox')), str(launchers))
    t.check('a packaged app\'s icon is its app list logo at 256 pixels, not a larger tile', 'List.targetsize-256.png' in found.get(('xbox', 'app', 'Xbox'), {}).get('line', ''),
            str(found.get(('xbox', 'app', 'Xbox'))))
    t.check('a Steam game has the cover Steam keeps', 'library_600x900.jpg' in found.get(('steam', 'game', 'Moon Base'), {}).get('art', ''),
            str(found.get(('steam', 'game', 'Moon Base'))))


class App:
    """The program running with no window, driven through its debug server."""

    def __init__(self, exe, pc, data):
        self.log_path = os.path.join(data, 'stdout.txt')
        self.log = open(self.log_path, 'w', encoding='utf-8', errors='replace')
        self.process = subprocess.Popen([exe, '--headless', '--dry-run', '--debug-server', '--data', data, '--sources', pc],
                                        stdout=self.log, stderr=subprocess.STDOUT)
        port, deadline = None, time.time() + 60
        while port is None and time.time() < deadline:
            time.sleep(0.5)
            with open(self.log_path, encoding='utf-8', errors='replace') as log:
                match = re.search(r'Debug server listening on port (\d+)', log.read())
            port = int(match.group(1)) if match else None
            if port is None and self.process.poll() is not None:
                raise RuntimeError('The program ended at once: see ' + self.log_path)
        if port is None:
            self.process.kill()
            raise RuntimeError('No debug server within a minute: see ' + self.log_path)
        self.client = DebugClient('127.0.0.1', port, timeout=90)

    def call(self, command, *args):
        return self.client.call(command, *args)

    def wait(self, what, seconds=15):
        """Until what() is true; its last value."""
        deadline = time.time() + seconds
        while True:
            value = what()
            if value or time.time() > deadline:
                return value
            time.sleep(0.2)

    def page(self):
        return self.call('ui.state')['page']

    def actions(self):
        """The shown title page's actions; none while another page is still shown."""
        try:
            return self.call('title.actions')['actions']
        except CommandError:
            return []

    def titles(self, which='all'):
        return {title['name']: title for title in self.call('library.titles', which, 0, 500)['titles']}

    def close(self):
        try:
            self.client.raw('ui.exit')
        except Exception:
            pass
        try:
            self.process.wait(10)
        except subprocess.TimeoutExpired:
            # Only the program this test started.
            self.process.kill()
        self.log.close()


def test_app(t, app, pc):
    app.call('library.wait', 60000)
    app.call('ui.navigate', 'hub')
    games = app.wait(lambda: app.titles('games') if 'Moon Base' in app.titles('games') else None, 30) or {}
    apps = app.titles('apps')
    t.check('the library has the sources\' games',
            all(n in games for n in ('Moon Base', 'Puzzle Pier', 'Star Garden', 'Desert Run', 'Sky Islands')), str(sorted(games)))
    t.check('TV apps and launchers are among the apps',
            all(n in apps for n in ('Film Night', 'Made-up Media Centre', 'Steam', 'Steam Big Picture')), str(sorted(apps)))

    # Settings: the links open the pages (recorded, not opened), the sources switch on and off.
    entries = {e['id']: e for e in app.call('settings.entries')['entries']}
    t.check('settings has the sources, what was removed and links that do something',
            all(i in entries and entries[i]['runs'] for i in ('sources', 'removed', 'about', 'digiex', 'builtwith')), str(sorted(entries)))
    t.check('links can open here', app.call('ui.links')['canOpen'])
    for entry, url in (('about', 'https://github.com/Digiex/Silverdash360'), ('digiex', 'https://digiex.net/'),
                       ('builtwith', 'https://github.com/Digiex/Xbox360ADK')):
        if t.check('settings has %s' % entry, entry in entries):
            app.call('settings.run', entry)
            t.check('Settings > %s opens %s' % (entries[entry]['title'], url), app.call('ui.links')['last'] == url, str(app.call('ui.links')['last']))

    app.call('settings.run', 'sources')
    choices = app.wait(lambda: app.call('ui.choices') if app.call('ui.choices')['open'] else None) or {'items': []}
    keys = [i['key'] for i in choices['items']]
    t.check('the sources page lists every source and the launchers',
            keys[:3] == ['steam', 'epic', 'gog'] and keys[-2:] == ['launchers', 'covers'] and len(keys) == 13, str(keys))
    # In whatever language the PC is: every row says the same, on.
    on = choices['items'][0]['detail'] if keys else None
    t.check('each source is on at first', bool(on) and all(i['detail'] == on for i in choices['items']), str(choices['items']))
    app.call('ui.press', 'a')   # Steam, the first row
    after = app.call('ui.choices')
    t.check('A on a source switches it off and the page stays open', after['open'] and after['items'][0]['detail'] != on and after['items'][1]['detail'] == on, str(after['items'][:2]))
    t.check('its games leave the library', app.wait(lambda: 'Moon Base' not in app.titles('games')))
    t.check('another source\'s copy of a game both had is then listed', app.wait(lambda: 'Night Racer' in app.titles('games')))
    app.call('ui.press', 'a')
    t.check('A again switches it back on', app.call('ui.choices')['items'][0]['detail'] == on)
    t.check('and its games come back', app.wait(lambda: 'Moon Base' in app.titles('games')))
    app.call('ui.back')

    # The right mouse button on a tile opens the page of the title under the cursor, not the selected one.
    app.call('ui.navigate', 'hub')
    app.call('ui.section', 'games')
    tiles = app.wait(lambda: app.call('ui.tiles') if len(app.call('ui.tiles')['tiles']) > 1 else None) or {'tiles': []}
    selected = (app.call('ui.state').get('grid', {}).get('selectedItem') or {})
    selected = selected.get('key') if isinstance(selected, dict) else None
    other = next((tile for tile in tiles['tiles'] if not tile['selected']), None)
    t.check('the games shelf shows tiles', other is not None, str(tiles))
    if other:
        clicked = app.call('ui.mouse', other['x'], other['y'], 'right')
        t.check('right click on a tile opens that title\'s page', clicked['page'] == 'TitlePage', str(clicked))
        t.check('the title under the cursor, not the selected one',
                selected is not None and clicked['page'] == 'TitlePage' and selected not in (clicked['uri'] or ''), '%s; %s' % (selected, clicked))
        if clicked['page'] == 'TitlePage':
            actions = app.wait(app.actions)
            t.check('its page has the item\'s actions', all(a in actions for a in ('rename', 'boxart', 'background', 'remove')), str(actions))
            # Where there's no item with a menu the right button is still Back.
            back = app.call('ui.mouse', 1240, 40, 'right')
            t.check('right click elsewhere goes back', back['page'] != 'TitlePage', str(back))
        time.sleep(1)
        t.check('the right button starts nothing', app.call('pc.started')['last'] is None, str(app.call('pc.started')['last']).replace(pc, '<pc>'))

    # A title's actions.
    garden, pier = games.get('Star Garden'), games.get('Puzzle Pier')
    if not t.check('the titles to test are listed', bool(garden and pier)):
        return
    app.call('ui.navigate', 'title', pier['key'])
    actions = app.wait(app.actions)
    t.check('a game started by its launcher\'s address has no launch parameters', 'parameters' not in actions and 'remove' in actions, str(actions))
    app.call('ui.navigate', 'title', garden['key'])
    actions = app.wait(lambda: app.actions() if garden['key'] in app.call('ui.state')['uri'] else None) or []
    t.check('a game started by its own program has launch parameters', 'parameters' in actions and 'no-parameters' not in actions, str(actions))

    picture = write(os.path.join(pc, 'pictures', 'front.png'), png(16, 16, (200, 60, 60)))
    for action, own, field, prompt in (('boxart', 'own-boxart', 'boxart', 'box art'), ('background', 'own-background', 'background', 'background')):
        app.call('title.action', action)
        state = app.wait(lambda: app.call('ui.state') if app.page() == 'FilesPage' else None) or {}
        t.check('%s opens the file browser to pick a picture' % action, state.get('page') == 'FilesPage' and 'pick=picture' in (state.get('uri') or ''),
                str(state.get('uri')))
        time.sleep(0.5)
        app.call('title.picture', picture)
        t.check('the picture picked is kept for the title', app.wait(lambda: app.call('title.options', garden['key'])[field]))
        app.wait(lambda: app.page() == 'TitlePage')
        t.check('and the title can go back to its own', app.wait(lambda: own in app.actions()))
    app.call('title.action', 'own-boxart')
    t.check('going back to its own box art forgets the picture', app.wait(lambda: not app.call('title.options', garden['key'])['boxart']))
    notes = write(os.path.join(pc, 'pictures', 'notes.png'), 'Only text, whatever its name says. ' * 8)
    app.call('title.action', 'boxart')
    app.wait(lambda: app.page() == 'FilesPage')
    time.sleep(0.5)
    app.call('title.picture', notes)
    app.wait(lambda: app.page() == 'TitlePage')
    time.sleep(1)
    t.check('a file that isn\'t a picture isn\'t kept as one', not app.call('title.options', garden['key'])['boxart'], str(app.call('title.options', garden['key'])))
    t.check('the background picked stays', app.call('title.options', garden['key'])['background'])

    # Launch parameters: typed on the keyboard the action opens, then given to the program.
    app.call('title.action', 'parameters')
    time.sleep(0.5)
    try:
        app.call('ui.type', '-windowed')
        app.call('ui.press', 'start')
    except CommandError as error:
        t.check('typing on the keyboard', False, str(error))
    t.check('launch parameters typed are kept', app.wait(lambda: app.call('title.options', garden['key'])['parameters'] == '-windowed'),
            str(app.call('title.options', garden['key'])['parameters']))
    app.call('title.action', 'play')
    started = app.wait(lambda: app.call('pc.started')['last'], 10) or ''
    t.check('the game starts with them (dry run)', started.endswith('garden.exe\t-windowed'), started.replace(pc, '<pc>'))
    t.check('they can be cleared', app.wait(lambda: 'no-parameters' in app.actions()))
    app.call('title.action', 'no-parameters')
    t.check('cleared', app.call('title.options', garden['key'])['parameters'] is None)

    # Removing from the library, and putting back from settings.
    app.call('title.action', 'remove')
    t.check('a removed title leaves the library', app.wait(lambda: 'Star Garden' not in app.titles('games')))
    t.check('and search', not any(r['name'] == 'Star Garden' for r in app.call('library.search', 'garden').get('titles', [])))
    # Back to what was shown before it (here another title's page).
    t.check('its page is left', app.wait(lambda: 'Star%20Garden' not in app.call('ui.state')['uri'] and garden['key'] not in app.call('ui.state')['uri']),
            app.call('ui.state')['uri'])
    app.call('library.refresh', 'full')
    time.sleep(1)
    app.call('library.wait', 60000)
    t.check('it stays out when the library is read again', 'Star Garden' not in app.titles('games') and 'Moon Base' in app.titles('games'))
    removed = {e['id']: e for e in app.call('settings.entries')['entries']}.get('removed', {})
    t.check('settings says one is removed', (removed.get('detail') or '').startswith('1 '), str(removed))
    app.call('settings.run', 'removed')
    choices = app.wait(lambda: app.call('ui.choices') if app.call('ui.choices')['open'] else None) or {'items': []}
    t.check('and lists it', [i['name'] for i in choices['items']] == ['Star Garden'], str(choices['items']))
    app.call('ui.press', 'a')
    t.check('A puts it back', app.wait(lambda: 'Star Garden' in app.titles('games')))
    t.check('the list, now empty, is left', app.wait(lambda: app.page() != 'ChoicePage'))

    # The update page's link.
    offered = app.call('update.offer', '99.0.0')
    app.wait(lambda: app.page() == 'UpdatePage')
    app.call('update.choose', 'readmore')
    t.check('the update page\'s Read more opens the release\'s page',
            app.call('ui.links')['last'] == 'https://github.com/Digiex/Silverdash360/releases/tag/v99.0.0',
            '%s; offered %s' % (app.call('ui.links')['last'], offered))
    t.check('and the page stays', app.page() == 'UpdatePage')
    app.call('ui.back')

    # Only a web page's address opens, and as it was understood.
    last = app.call('ui.links')['last']
    refused = [address for address in ('file:///C:/Windows/notepad.exe', '\\\\server\\share\\page.html', 'C:\\Windows\\notepad.exe', 'steam://run/1',
                                       'javascript:alert(1)', 'ms-settings:display', 'shell:AppsFolder\\Some.App!App', 'http:///nowhere')
               if app.call('ui.open', address)['opened']]
    t.check('a file, a share, a program and other kinds of address don\'t open', not refused and app.call('ui.links')['last'] == last, str(refused))
    opened = app.call('ui.open', 'HTTPS://Example.COM/a/../b')
    t.check('a web address opens as it was understood', opened['opened'] and opened['last'] == 'https://example.com/b', str(opened))
    releases, tag = 'https://github.com/Digiex/Silverdash360/releases/tag/', 'v9.9.9'
    t.check('a release\'s own page is the one opened', app.call('update.page', releases + 'v1.2.3', tag)['page'] == releases + 'v1.2.3')
    hostile = [named for named in (releases + '../../../../evil/page', releases + '%2e%2e/%2e%2e/evil', releases + 'v1/../../../evil', releases + 'v1/extra',
                                   'https://github.com.evil.example/Digiex/Silverdash360/releases/tag/v1', 'http://github.com/Digiex/Silverdash360/releases/tag/v1',
                                   'https://someone@github.com/Digiex/Silverdash360/releases/tag/v1', 'https://github.com:444/Digiex/Silverdash360/releases/tag/v1',
                                   'file:///C:/Digiex/Silverdash360/releases/tag/v1', releases)
               if app.call('update.page', named, tag)['page'] != releases + tag]
    t.check('a release that names another page as its own gets the tag\'s page', not hostile, str(hostile))


def openssl():
    """OpenSSL's program, Git for Windows' if it isn't on the path; None without one."""
    return shutil.which('openssl') or next((p for p in (r'C:\Program Files\Git\usr\bin\openssl.exe', r'C:\Program Files\Git\mingw64\bin\openssl.exe')
                                            if os.path.isfile(p)), None)


class ReleaseServer:
    """A release and its zip over HTTPS on this PC, with a certificate of its own making."""

    def __init__(self, folder, name, host, expired=False, digest=True):
        key, cert = os.path.join(folder, name + '.key'), os.path.join(folder, name + '.pem')
        request, names = os.path.join(folder, name + '.csr'), write(os.path.join(folder, name + '.ext'), 'subjectAltName=DNS:%s\n' % host)
        for args in (['req', '-newkey', 'rsa:2048', '-nodes', '-keyout', key, '-out', request, '-subj', '/CN=' + host],
                     ['x509', '-req', '-in', request, '-signkey', key, '-out', cert, '-extfile', names, '-days', '-1' if expired else '30']):
            subprocess.run([openssl()] + args, check=True, capture_output=True)
        body = os.urandom(200000)
        server = self

        class Handler(http.server.BaseHTTPRequestHandler):
            def do_GET(self):
                answer = body
                if self.path == '/latest':
                    asset = {'name': 'Silverdash360-Windows-99.0.0.zip', 'url': server.url + '/zip', 'size': len(body)}
                    if digest:
                        asset['digest'] = 'sha256:' + hashlib.sha256(body).hexdigest()
                    answer = json.dumps({'tag_name': 'v99.0.0', 'name': 'Silverdash360 99.0.0', 'body': 'Made up', 'assets': [asset]}).encode()
                self.send_response(200)
                self.send_header('Content-Length', str(len(answer)))
                self.end_headers()
                self.wfile.write(answer)

            def log_message(self, *args):
                pass

        class Server(http.server.ThreadingHTTPServer):
            def handle_error(self, request, client_address):
                pass    # a client that turns the certificate down

        self.server = Server(('127.0.0.1', 0), Handler)
        context = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
        context.load_cert_chain(cert, key)
        self.server.socket = context.wrap_socket(self.server.socket, server_side=True, do_handshake_on_connect=False)
        self.url = 'https://localhost:%d' % self.server.server_port
        threading.Thread(target=self.server.serve_forever, daemon=True).start()

    def close(self):
        self.server.shutdown()
        self.server.server_close()


def test_update_certificates(t, app, root):
    """An update from a server whose certificate can't be checked is found, said to be unchecked, and downloaded; one
    whose certificate is another server's isn't."""
    if openssl() is None:
        print('      no openssl: updates past a certificate that can\'t be checked not tested')
        return
    folder = os.path.join(root, 'certificates')
    for name, host, expired, digest, taken in (('from an unknown authority', 'localhost', False, True, True), ('from an unknown authority, for a zip with no SHA-256', 'localhost', False, False, True),
                                               ('out of its dates', 'localhost', True, True, True), ('for another server', 'example.com', False, True, False)):
        server = ReleaseServer(folder, re.sub(r'\W+', '-', name), host, expired, digest)
        try:
            found = app.call('update.check', '1.0.0', server.url + '/latest')
            if not taken:
                t.check('no update from a server with a certificate that\'s %s' % name, 'found' not in found and bool(found.get('none')), str(found))
                continue
            t.check('an update from a server with a certificate that\'s %s is offered, and said to be unchecked' % name,
                    found.get('found') == 'v99.0.0' and found.get('certificateUnchecked') is True, str(found))
            got = app.call('update.verify')
            t.check('and its zip is downloaded', got.get('bytes') == 200000 and not got.get('problem'), str(got))
            app.call('ui.back')
        finally:
            server.close()


def test_game_package(t, app, root):
    """A made-up game disc's volume written as a content package (the console's install of a disc as a package,
    whose writer runs here too), and read back as the console reads one (disc_image.py)."""
    import disc_image
    image, out = os.path.join(root, 'game.img'), os.path.join(root, 'package')
    files = disc_image.make(image)
    made = app.call('install.image', image, out, 'Made-up Game')
    t.check('a disc\'s volume is read: its title, its files and the sectors they use',
            made['titleId'] == '%08X' % disc_image.TITLE_ID and made['firstSector'] == 1001 and made['entries'] == len(files) + 3, str(made))
    t.check('a volume over 170 MB takes two data files, from the block its first file is in', made['files'] == 2 and made['startBlock'] == 500, str(made))
    problems, package = disc_image.check(image, os.path.join(out, made['header']))
    t.check('the package holds every file of the volume, each block under its hash up to the header\'s', not problems, '; '.join(problems[:5]))
    t.check('its header names the title and the disc', package.title_id == disc_image.TITLE_ID and package.media_id == disc_image.MEDIA_ID,
            '%08X %08X' % (package.title_id, package.media_id))
    # A damaged block is found by the reader, so the check above isn't one that passes anything.
    data = os.path.join(out, made['header'] + '.data', 'Data0001')
    with open(data, 'r+b') as f:
        f.seek(0x5000 + 123)
        byte = f.read(1)
        f.seek(0x5000 + 123)
        f.write(bytes([byte[0] ^ 0x40]))
    problems, package = disc_image.check(image, os.path.join(out, made['header']))
    t.check('and a byte changed in a data file is caught by the hashes', bool(problems), 'no problem found')
    # A disc that stops giving bytes before its last file's end isn't written as zeros under good hashes.
    with open(image, 'r+b') as f:
        f.truncate(os.path.getsize(image) - disc_image.SECTOR)
    try:
        cut = app.call('install.image', image, os.path.join(root, 'cut'), 'Cut short')
    except CommandError as e:
        cut = str(e)
    t.check('a volume that ends before its last file does is refused, its directories whole', isinstance(cut, str) and 'couldn\'t be read' in cut, str(cut)[:200])
    for path in (image, data):
        os.remove(path)


def test_log(t, path):
    """What the run logged: what the test started (the dry run's), and nothing that failed."""
    with open(path, encoding='utf-8', errors='replace') as log:
        lines = log.read().splitlines()
    started = [line for line in lines if ' Launching ' in line]
    t.check('only what the test started was started: a game, an app from the file browser, and the game again',
            len(started) == 3 and 'garden.exe -windowed' in started[0] and 'MadeUp.SheetEditor' in started[1] and 'garden.exe' in started[2], '%d started' % len(started))
    t.check('addresses that aren\'t the stores\' were refused, not asked', len([line for line in lines if 'isn\'t one of the stores\' servers' in line]) >= 2)
    # But for the refusal test_game_package asks for.
    bad = [line for line in lines if ('not saved' in line or 'Background work failed' in line or 'Exception' in line) and '"Cut short"' not in line]
    t.check('nothing failed in the log', not bad, '; '.join(bad[:3])[:400])


def main(argv):
    exe = os.path.abspath(argv[1] if len(argv) > 1 else DEFAULT_PROGRAM)
    if not os.path.isfile(exe):
        print('No program at %s: build it first (docs/pc.md).' % exe)
        return 2
    root = tempfile.mkdtemp(prefix='silverdash-pc-test-')
    pc, data = os.path.join(root, 'pc'), os.path.join(root, 'data')
    os.makedirs(data)
    t = Checks()
    app = None
    try:
        expected = make_pc(pc)
        stores = Stores()
        stores.fixture(pc)
        test_sources(t, exe, pc, data, expected)
        app = App(exe, pc, data)
        test_app(t, app, pc)
        test_store_apps(t, app)
        test_dashlaunch(t, app)
        test_covers(t, app, stores, data)
        test_scan(t, app, pc)
        test_game_package(t, app, root)
        # Set for the next run to find: a game's parameters, and a game taken out of the library.
        garden, pier = app.titles('games').get('Star Garden') or {}, app.titles('games').get('Puzzle Pier') or {}
        app.call('ui.navigate', 'title', garden.get('key'))
        app.wait(lambda: app.actions() if garden.get('key') in app.call('ui.state')['uri'] else None)
        app.call('title.action', 'parameters')
        time.sleep(0.5)
        app.call('ui.type', '-again')
        app.call('ui.press', 'start')
        app.wait(lambda: app.call('title.options', garden.get('key'))['parameters'] == '-again')
        app.call('ui.navigate', 'title', pier.get('key'))
        app.wait(lambda: app.actions() if pier.get('key') in app.call('ui.state')['uri'] else None)
        app.call('title.action', 'remove')
        app.wait(lambda: 'Puzzle Pier' not in app.titles('games'))
        stores.close()
        app.close()
        test_log(t, app.log_path)
        # Again with what that run saved: its library is shown before this run's scan, which here takes a while.
        delay = write(os.path.join(pc, 'scan-delay.txt'), '15000')
        app = App(exe, pc, data)
        app.wait(lambda: 'Star Garden' in app.titles('games'), 10)
        options = app.call('title.options', garden.get('key'))
        t.check('what was set for a title is read back in the next run', options['parameters'] == '-again' and options['background'] and not options['boxart'], str(options))
        t.check('a title taken out of the library stays out', 'Puzzle Pier' not in app.titles('games') and 'Star Garden' in app.titles('games'), str(sorted(app.titles('games'))))
        began = time.time()
        app.call('ui.navigate', 'title', garden.get('key'))
        actions = app.wait(lambda: app.actions() if garden.get('key') in app.call('ui.state')['uri'] else None, 5) or []
        app.call('title.action', 'play')
        took, scan = time.time() - began, app.call('pc.scan')
        os.remove(delay)
        t.check('before the first scan is done a title\'s page, its menu and a start don\'t wait for it', 'play' in actions and not scan['scanned'] and took < 5,
                '%s; %s; %.1f s' % (actions, scan, took))
        started = app.wait(lambda: (app.call('pc.started')['last'] or '').endswith('garden.exe\t-again'), 40)
        t.check('and the game starts as its launcher wants once the scan is', bool(started), str(app.call('pc.started')).replace(pc, '<pc>'))
        game = app.call('pc.game', '/Steam/910001/910001')
        t.check('a game of the saved library has its cover', game['found'] and 'library_600x900.jpg' in (game['cover'] or ''), str(game).replace(pc, '<pc>'))
        app.call('library.wait', 60000)
        t.check('the title taken out is still out after the scan', 'Puzzle Pier' not in app.titles('games') and 'Moon Base' in app.titles('games'))
        # In this run, as the refusal it asks for is an error in the log, which test_log has read already.
        test_update_certificates(t, app, root)
        app.close()
        app = None
    finally:
        if app is not None:
            app.close()
            test_log(t, app.log_path)
        if t.failed == 0:
            shutil.rmtree(root, ignore_errors=True)
        else:
            print('Left for a look: ' + root)
    print('%d checks, %d failed' % (t.count, t.failed))
    return 1 if t.failed else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv))
