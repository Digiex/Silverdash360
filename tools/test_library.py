#!/usr/bin/env python3
"""Makes tests/library/TestLibrary.tsv, the test library's titles.

The test library (src/Silverdash360/Services/TestLibrary.cs) fills the
shelves with made-up packages for real titles, for trying the UI on a
console or in xenia with a library of any size: their names and kinds are
here, and their box art comes as any title's does, from x360db and xdb by
title ID.

  python tools/test_library.py [--apps <folder>] [--offline]

- Xbox 360 games, Arcade and Indie games: x360db's games.json
  (github.com/xenia-manager/x360db), every title in it. Title IDs starting
  5841 ("XA") are Arcade, 5855 ("XU") Indie and XNA, the rest games.
- Original Xbox games: every title in xdb (github.com/xemu-project/xdb) with
  a cover, named from its info.json.
- Apps: each folder of --apps (an extracted app dump, a folder of the
  console's Silverlight apps) with a default.xex, its title ID read with
  xextool (config.json's, or xextool on PATH). Without --apps, the apps
  already in the file stay.

Lines are kind<TAB>title ID<TAB>name, sorted by kind and name. --offline
keeps the games and original Xbox games already in the file, for updating
the apps alone.
"""

import argparse
import concurrent.futures
import json
import os
import re
import shutil
import subprocess
import sys
import urllib.request

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
OUT = os.path.join(ROOT, 'tests', 'library', 'TestLibrary.tsv')
X360DB = 'https://raw.githubusercontent.com/xenia-manager/x360db/main/games.json'
XDB_TREE = 'https://api.github.com/repos/xemu-project/xdb/git/trees/main?recursive=1'
XDB_INFO = 'https://raw.githubusercontent.com/xemu-project/xdb/main/{}/info.json'
KINDS = ('game', 'arcade', 'indie', 'xbox', 'app')
AGENT = {'User-Agent': 'Silverdash360-test-library'}


def fetch(url):
    with urllib.request.urlopen(urllib.request.Request(url, headers=AGENT), timeout=60) as response:
        return response.read()


def clean(name):
    return ' '.join((name or '').replace('\t', ' ').split())


def read_existing():
    titles = []
    if os.path.exists(OUT):
        with open(OUT, encoding='utf-8') as f:
            for line in f:
                parts = line.rstrip('\n').split('\t')
                if len(parts) == 3 and not line.startswith('#'):
                    titles.append(tuple(parts))
    return titles


def x360db_titles():
    titles = []
    for entry in json.loads(fetch(X360DB)):
        title_id = entry.get('id', '').upper()
        name = clean(entry.get('title'))
        if not re.fullmatch(r'[0-9A-F]{8}', title_id) or not name:
            continue
        kind = 'arcade' if title_id.startswith('5841') else 'indie' if title_id.startswith('5855') else 'game'
        titles.append((kind, title_id, name))
    return titles


def xdb_titles():
    tree = json.loads(fetch(XDB_TREE))
    # titles/<publisher>/<number>, as Silverdash360 reads xdb's covers; the
    # editions in folders under some are the same title.
    folders = sorted({p['path'].rsplit('/', 1)[0] for p in tree['tree']
                      if p['path'].endswith('/cover_front_thumbnail.jpg') and p['path'].count('/') == 3})

    def one(folder):
        try:
            info = json.loads(fetch(XDB_INFO.format(folder)))
        except Exception as e:
            print('%s: %s' % (folder, e), file=sys.stderr)
            return None
        title_id = (info.get('title_id') or '').upper()
        _, publisher, number = folder.split('/')
        if not re.fullmatch(r'[0-9A-F]{8}', title_id):
            title_id = '%02X%02X%04X' % (ord(publisher[0]), ord(publisher[1]), int(number))
        name = clean(info.get('name'))
        return ('xbox', title_id, name) if name else None

    with concurrent.futures.ThreadPoolExecutor(16) as pool:
        return [t for t in pool.map(one, folders) if t]


def xextool():
    config = os.path.join(ROOT, 'config.json')
    for candidate in ([json.load(open(config)).get('Xextool')] if os.path.exists(config) else []) + [shutil.which('xextool')]:
        if candidate and os.path.exists(candidate):
            return candidate
    sdk_config = os.path.join(ROOT, '..', 'XboxSilverlightSdk', 'config.json')
    if os.path.exists(sdk_config):
        candidate = json.load(open(sdk_config)).get('Xextool')
        if candidate and os.path.exists(candidate):
            return candidate
    sys.exit('xextool not found: put it on PATH')


def app_titles(folder):
    tool = xextool()
    titles = {}
    for name in sorted(os.listdir(folder)):
        path = os.path.join(folder, name)
        if not os.path.isdir(path):
            continue
        xex = next((os.path.join(d, f) for d, _, files in os.walk(path) for f in files if f.lower() == 'default.xex'), None)
        if not xex:
            continue
        listing = subprocess.run([tool, '-l', xex], capture_output=True, text=True, errors='replace').stdout
        match = re.search(r'Title Id:\s*([0-9A-Fa-f]{8})', listing, re.I)
        if match:
            # A folder per app; versions of one (Plex v0.0.1.7) share its ID: the shortest name wins.
            title_id = match.group(1).upper()
            shown = re.sub(r'\s*\([0-9A-Fa-f]{8}\)$', '', name)
            if title_id not in titles or len(shown) < len(titles[title_id]):
                titles[title_id] = shown
    return [('app', title_id, clean(name)) for title_id, name in titles.items()]


def main():
    parser = argparse.ArgumentParser(description=__doc__.split('\n')[0])
    parser.add_argument('--apps', help='A folder of extracted apps, each with a default.xex.')
    parser.add_argument('--offline', action='store_true', help="Keep the file's games; don't download.")
    args = parser.parse_args()
    existing = read_existing()
    titles = [t for t in existing if t[0] != 'app'] if args.offline else x360db_titles() + xdb_titles()
    titles += app_titles(args.apps) if args.apps else [t for t in existing if t[0] == 'app']
    seen = set()
    unique = []
    for title in sorted(titles, key=lambda t: (KINDS.index(t[0]), t[2].lower(), t[1])):
        if (title[0], title[1]) not in seen:
            seen.add((title[0], title[1]))
            unique.append(title)
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    with open(OUT, 'w', encoding='utf-8', newline='\n') as f:
        f.write('# The test library\'s titles (tools/test_library.py): kind, title ID, name.\n')
        for title in unique:
            f.write('\t'.join(title) + '\n')
    counts = {k: sum(1 for t in unique if t[0] == k) for k in KINDS}
    print('Wrote %s: %s' % (OUT, ', '.join('%d %s' % (counts[k], k) for k in KINDS)))


if __name__ == '__main__':
    main()
