r"""The update test a release must pass before it's published: the last release updates itself to the new version, and
the new version updates itself to a later one.

    python tests/release_update.py --from dist/Silverdash360-Windows-1.1.0.zip --to dist/Silverdash360-Windows-1.2.0.zip
                                   --next trial/Silverdash360-Windows-999.0.0.zip
    python tests/release_update.py --from dist/Silverdash360-Xbox360-1.1.0.zip --to dist/Silverdash360-Xbox360-1.2.0.zip
                                   --next trial/Silverdash360-Xbox360-999.0.0.zip --console 192.168.1.20
                                   --folder /Hdd1/Apps/Silverdash360-UpdateTest

tools\Test-ReleaseUpdate.ps1 builds the later version and runs this for both platforms.

--from is the last release's zip, --to the zip that's going out, --next a build of the same commit under a made-up
later version. Each is installed by the version before it, through that version's own updater and nothing else: a
server on this PC answers as GitHub does (release_server.py), the running build is told to look there (update.check)
and A is pressed on its update page. Two legs:

  1. --from, unpacked as a new install, finds --to, downloads it, installs it and starts it.
  2. --to, as that left it, finds --next, downloads it, installs it and starts it.

1.1.0 can't update itself on a console (its swap of default.xex fails there): --via-plugin has its first update made
as its users make it, through the store's updater plugin (Silverdash360-Updater's tests/console_test.py).

After each, the build that runs must be the new one: it names its version to the server, every file of the zip is
there as the zip has it, the version replaced is in bak, nothing of the swap is left, and files that aren't a build's
are kept. When both pass, the result is written to --proof under --to's name with its SHA-256, which
tools\Publish-Release.ps1 asks for. Anything else (a failure, a timeout, a leg not run) ends with a non-zero exit
code, and takes that zip's earlier result out of --proof.

A Windows zip is tried on this PC, with no window, in a temporary folder. An Xbox 360 zip needs a console (--console)
with a dashboard running and its debug server on: that one only carries the files over and starts the copy. The copy
goes to --folder, which must be new or one this test made (it leaves a file named update-test there); afterwards the
dashboard that was running is started again, and the folder stays, to be used again or deleted.
"""

import argparse
import datetime
import json
import os
import re
import shutil
import socket
import subprocess
import sys
import tempfile
import time
import zipfile
import zlib

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from debugclient import DEFAULT_PORT, CommandError, DebugClient, parse_address  # noqa: E402
from release_server import ReleaseServer, sha256_of  # noqa: E402
import transfer  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
NAME = re.compile(r'^Silverdash360-(Windows|Xbox360)-([0-9]+(?:\.[0-9]+)*)\.zip$')
HOSTS = {'Windows': 'Silverdash360.exe', 'Xbox360': 'default.xex'}
# In a release's zip, at its root, and not the dashboard's to install (UpdateService.NotInstalled): an install keeps the
# ones it came with.
NOT_INSTALLED = ('LICENSE.md', 'INSTALL.txt')
# Left in the dashboard's folder by this test: not a build's, so every update must keep them.
MARKER = 'update-test'
KEPT = {MARKER: b'made by tests/release_update.py', 'Data/update-test.txt': b'kept'}
# Beside default.xex, turns the debug server on for each run.
DEBUG_SERVER = 'debug-server'
# What a swap leaves while it goes on (UpdateService).
SWAP_LEFTOVERS = ('_release', 'updating.txt')


class Failed(Exception):
    pass


def check(condition, message):
    if not condition:
        raise Failed(message)


def say(text):
    print(text, flush=True)


def version_of(text):
    return tuple(int(part) for part in text.split('.')) + (0,) * (4 - len(text.split('.')))


def entries_of(path):
    """{name: (size, crc)} of a zip's files."""
    with zipfile.ZipFile(path) as z:
        return {i.filename: (i.file_size, i.CRC) for i in z.infolist() if not i.is_dir()}


class Pc:
    """A copy of the PC version in a temporary folder, run with no window."""

    kind = 'pc'
    bind = '127.0.0.1'
    install_timeout = 300

    def __init__(self, work):
        self.app = os.path.join(work, 'app')
        self.data = os.path.join(work, 'data')
        self.sources = os.path.join(work, 'sources')    # a made-up PC with no launchers: this one's aren't read
        self.output = os.path.join(work, 'output.txt')
        self.host = '127.0.0.1'
        self.port = DEFAULT_PORT
        self.process = None

    def stage(self, path):
        try:
            socket.create_connection((self.host, self.port), timeout=1).close()
        except OSError:
            pass
        else:
            raise Failed('something on this PC already listens on port %d: close the Silverdash360 that runs with its debug server' % self.port)
        for folder in (self.app, self.data, self.sources):
            os.makedirs(folder)
        with zipfile.ZipFile(path) as z:
            z.extractall(self.app)
        for name, content in KEPT.items():
            os.makedirs(os.path.dirname(os.path.join(self.app, name)), exist_ok=True)
            with open(os.path.join(self.app, name), 'wb') as f:
                f.write(content)

    def start(self):
        # --dry-run: nothing on this PC is started or opened. An update's restart takes the same arguments.
        self.log = open(self.output, 'w', encoding='utf-8', errors='replace')
        self.process = subprocess.Popen([os.path.join(self.app, HOSTS['Windows']), '--headless', '--dry-run', '--debug-server',
                                         '--data', self.data, '--sources', self.sources],
                                        stdout=self.log, stderr=subprocess.STDOUT, cwd=self.app)

    def size(self, name):
        path = os.path.join(self.app, name)
        return os.path.getsize(path) if os.path.isfile(path) else None

    def same(self, name, size, crc):
        path = os.path.join(self.app, name)
        if not os.path.isfile(path) or os.path.getsize(path) != size:
            return False
        with open(path, 'rb') as f:
            return zlib.crc32(f.read()) == crc

    def names(self, folder=''):
        path = os.path.join(self.app, folder)
        return set(os.listdir(path)) if os.path.isdir(path) else set()

    def read(self, name):
        path = os.path.join(self.app, name)
        if not os.path.isfile(path):
            return None
        with open(path, 'rb') as f:
            return f.read()

    def stop(self):
        try:
            with DebugClient(self.host, self.port, timeout=10) as client:
                client.raw('ui.exit')
        except (OSError, ConnectionError, ValueError):
            pass
        time.sleep(2)
        # The run an update started isn't this script's child: whatever still runs from the temporary folder goes.
        subprocess.run(['powershell', '-NoProfile', '-Command',
                        "Get-Process Silverdash360 -ErrorAction SilentlyContinue | Where-Object { $_.Path -like '%s*' } | Stop-Process -Force"
                        % self.app.replace("'", "''")], capture_output=True)
        if self.process is not None:
            self.log.close()


class Console:
    """A copy of the dashboard in a folder of its own on a console, put there through the dashboard that runs."""

    kind = 'console'
    bind = '0.0.0.0'
    install_timeout = 900

    def __init__(self, address, folder):
        self.host, self.port = parse_address(address)
        self.folder = '/' + folder.strip('/')
        self.carrier = None
        self.client = None

    def connect(self, timeout=120):
        self.client = DebugClient(self.host, self.port, timeout=timeout)
        return self.client

    def call(self, command, *args):
        try:
            return self.client.call(command, *args)
        except (OSError, ConnectionError):
            return self.connect().call(command, *args)

    def send(self, data, name):
        transfer.send(self, data, self.folder + '/' + name)

    def equal(self, actual, expected, what):    # transfer.send's check
        check(actual == expected, '%s: expected %r, got %r' % (what, expected, actual))

    def stage(self, path):
        self.connect()
        location = self.call('app.location')
        self.carrier = location.get('path')
        check(self.carrier, "the dashboard on the console doesn't know its folder: start it from a drive")
        check(not (self.folder.lower() + '/').startswith(self.carrier.lower() + '/') and
              not (self.carrier.lower() + '/').startswith(self.folder.lower() + '/'),
              "%s is the folder of the dashboard that runs, or inside it: give a folder of the test's own" % self.folder)
        there = self.names()
        check(not there or MARKER in there, '%s has files and no %s file: it is not this test\'s, give another folder' % (self.folder, MARKER))
        folders = set()
        with tempfile.TemporaryDirectory() as local, zipfile.ZipFile(path) as z:
            files = [i for i in z.infolist() if not i.is_dir()]
            for count, item in enumerate(files, 1):
                parent = os.path.dirname(item.filename)
                if parent not in folders:
                    self.call('fs.mkdir', self.folder + ('/' + parent if parent else ''))
                    folders.add(parent)
                self.send(z.extract(item, local), item.filename)
                if count % 20 == 0:
                    say('      %d of %d files on the console' % (count, len(files)))
        self.call('fs.mkdir', self.folder + '/Data')
        for name, content in list(KEPT.items()) + [(DEBUG_SERVER, b'on')]:
            self.send(content, name)

    def start(self):
        try:
            self.client.call('app.launch', self.folder)
        except (OSError, ConnectionError, CommandError, ValueError):
            pass    # this run ends as the copy starts
        self.wait_for(self.folder)

    def wait_for(self, folder, timeout=300):
        deadline = time.time() + timeout
        while time.time() < deadline:
            time.sleep(3)
            try:
                if (self.connect(timeout=20).call('app.location').get('path') or '').lower() == folder.lower():
                    return
            except (OSError, ConnectionError, CommandError, ValueError):
                pass
        raise Failed('the dashboard in %s did not answer in %d s' % (folder, timeout))

    def stat(self, name):
        try:
            return self.call('fs.stat', self.folder + '/' + name)
        except CommandError:
            return None

    def size(self, name):
        entry = self.stat(name)
        return entry.get('size') if entry else None

    def same(self, name, size, crc):
        return self.size(name) == size      # the console gives sizes, not checksums

    def names(self, folder=''):
        try:
            return {e['name'] for e in self.call('fs.list', self.folder + ('/' + folder if folder else ''))['entries']}
        except CommandError:
            return set()

    def read(self, name):
        try:
            return self.call('fs.read', self.folder + '/' + name)['ascii'].encode()
        except CommandError:
            return None

    def stop(self):
        if self.carrier is None:
            return
        try:
            if (self.connect(timeout=20).call('app.location').get('path') or '').lower() == self.carrier.lower():
                return
            self.client.call('app.launch', self.carrier)
        except (OSError, ConnectionError, CommandError, ValueError):
            pass
        try:
            self.wait_for(self.carrier)
            say('The dashboard in %s runs again; the copy stays in %s' % (self.carrier, self.folder))
        except Failed as e:
            say('Not put back: %s' % e)


def client_of(target, timeout=60):
    """A connection to the build that runs in the target, once it answers."""
    deadline = time.time() + timeout
    while True:
        try:
            return DebugClient(target.host, target.port, timeout=120)
        except OSError:
            if time.time() > deadline:
                raise Failed('no debug server on %s:%d within %d s' % (target.host, target.port, timeout))
            time.sleep(1)


def agent_of(server, since, path_part):
    """The User-Agent of the latest request since a count whose path has a part in it."""
    for path, agent in reversed(server.asked(since)):
        if path_part in path:
            return agent
    return None


def leg(target, server, platform, have, zip_path, to):
    """The version that runs (have) updates itself to the zip's (to)."""
    host, started = HOSTS[platform], time.time()
    entries = entries_of(zip_path)
    old_host = target.size(host)
    server.offer(to, [zip_path])
    count = len(server.asked())
    client = client_of(target)

    found = client.call('update.check', have, server.latest)
    check(found.get('found') == 'v' + to, '%s found no update to %s: %s' % (have, to, found))
    check(agent_of(server, count, '/latest') == 'Silverdash360/' + have,
          'the build that asked calls itself %r, not Silverdash360/%s' % (agent_of(server, count, '/latest'), have))
    check(found.get('size') == os.path.getsize(zip_path) and found.get('sha256') == sha256_of(zip_path),
          "the update it found isn't the zip: %s" % found)
    deadline = time.time() + 30
    while client.call('ui.state').get('page') != 'UpdatePage':
        check(time.time() < deadline, 'the update page did not open: %s' % client.call('ui.state').get('page'))
        time.sleep(0.5)

    pressed = time.time()
    try:
        client.call('ui.press', 'a')
    except (OSError, ConnectionError, ValueError):
        pass    # on a PC the update can be in and this run over before the press is answered
    say('      %s is installing %s' % (have, to))
    while True:
        check(time.time() < pressed + target.install_timeout,
              'no run of the new version within %d s: %s' % (target.install_timeout, last_log(target)))
        time.sleep(3)
        try:
            with DebugClient(target.host, target.port, timeout=20) as other:
                if other.call('info')['uptimeMs'] / 1000 < time.time() - pressed - 2:
                    break
                failed = other.call('log', 20, 'not installed')
                check(not failed, 'the update was not installed: %s' % (failed[-1].splitlines()[0] if failed else ''))
        except (OSError, ConnectionError, ValueError):
            pass    # between the two runs
    seconds = time.time() - pressed

    # The zip was asked for by the old version, by the address GitHub would send it on to.
    check(agent_of(server, count, '/release-assets/') == 'Silverdash360/' + have, "the zip wasn't downloaded by %s" % have)
    # The swap's tidy-up runs in the background after the start.
    deadline = time.time() + 120
    while True:
        names = target.names()
        left = sorted(n for n in names if n in SWAP_LEFTOVERS or n.endswith(('.new', '.old')))
        if not left or time.time() > deadline:
            break
        time.sleep(2)
    check(not left, 'left behind by the swap: %s' % ', '.join(left))
    wrong = [name for name, (size, crc) in sorted(entries.items()) if name not in NOT_INSTALLED and not target.same(name, size, crc)]
    check(not wrong, "%d of the zip's %d files aren't there as the zip has them, such as %s" % (len(wrong), len(entries), ', '.join(wrong[:5])))
    check(target.size('bak/' + host) == old_host, 'bak/%s is not the %s of %s' % (host, host, have))
    for name, content in KEPT.items():
        check(target.read(name) == content, "%s, which isn't a build's, was not kept" % name)

    # The run that answers now is the new version: it says so when it asks.
    client, count = client_of(target), len(server.asked())
    again = client.call('update.check', to, server.latest)
    check(agent_of(server, count, '/latest') == 'Silverdash360/' + to,
          'after the update the build calls itself %r, not Silverdash360/%s' % (agent_of(server, count, '/latest'), to))
    check('found' not in again, '%s still finds an update to its own version: %s' % (to, again))
    say('PASS  %s updated itself to %s in %d s (%d files, %.1f MB)' % (have, to, seconds, len(entries), os.path.getsize(zip_path) / 1e6))
    return {'from': have, 'to': to, 'seconds': round(seconds), 'files': len(entries), 'total_seconds': round(time.time() - started)}


def last_log(target):
    try:
        with DebugClient(target.host, target.port, timeout=20) as client:
            return ' | '.join(client.call('log', 5, 'Update'))
    except (OSError, ConnectionError, ValueError, CommandError):
        return 'the dashboard does not answer'


def local_address(host):
    """This PC's address as the console sees it."""
    with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as s:
        s.connect((host, 9))
        return s.getsockname()[0]


def write_proof(path, name, entry):
    """Sets, or with no entry takes out, a zip's result in the proof file."""
    proof = {}
    if os.path.isfile(path):
        with open(path, encoding='utf-8') as f:
            proof = json.load(f)
    results = proof.setdefault('results', {})
    if entry is None:
        if results.pop(name, None) is None:
            return
    else:
        results[name] = entry
    os.makedirs(os.path.dirname(os.path.abspath(path)), exist_ok=True)
    with open(path, 'w', encoding='utf-8') as f:
        json.dump(proof, f, indent=2)
        f.write('\n')


def main():
    parser = argparse.ArgumentParser(description='The update test a release must pass: the last release to the new one, and the new one to a later one.')
    parser.add_argument('--from', dest='old', required=True, help="The last release's zip.")
    parser.add_argument('--to', dest='new', required=True, help="The zip that's going out.")
    parser.add_argument('--next', dest='later', required=True, help='A build of the same commit under a later, made-up version.')
    parser.add_argument('--console', help="For an Xbox 360 zip: the console, host or host:port of a running dashboard's debug server.")
    parser.add_argument('--folder', default='/Hdd1/Apps/Silverdash360-UpdateTest', help="On the console: the folder for the test's copy (default: %(default)s).")
    parser.add_argument('--proof', help="Where the result goes (default: Silverdash360-<version>-update-test.json beside --to).")
    parser.add_argument('--server-port', type=int, default=0, help="The port this PC's stand-in for GitHub listens on (any free one by default): name one the firewall lets a console reach.")
    parser.add_argument('--keep', action='store_true', help='On a PC: keep the temporary folder, to look at.')
    parser.add_argument('--via-plugin', help="For an Xbox 360 zip whose --from can't update itself on a console (1.1.0): a checkout of "
                        "Silverdash360-Updater, whose plugin that version installs from the store and updates through, as its users do.")
    args = parser.parse_args()

    zips = []
    for path in (args.old, args.new, args.later):
        match = NAME.match(os.path.basename(path))
        if not match or not os.path.isfile(path):
            parser.error('%s is not a Silverdash360-Windows-<version>.zip or Silverdash360-Xbox360-<version>.zip that exists' % path)
        zips.append((os.path.abspath(path), match.group(1), match.group(2)))
    platform = zips[0][1]
    if any(z[1] != platform for z in zips):
        parser.error('the three zips are not for the same platform')
    versions = [z[2] for z in zips]
    if not version_of(versions[0]) < version_of(versions[1]) < version_of(versions[2]):
        parser.error('the versions must rise: %s, %s, %s' % tuple(versions))
    if platform == 'Xbox360' and not args.console:
        parser.error('an Xbox 360 zip is tried on a console: give --console')
    new_name = os.path.basename(zips[1][0])
    proof = args.proof or os.path.join(os.path.dirname(zips[1][0]), 'Silverdash360-%s-update-test.json' % versions[1])

    work = tempfile.mkdtemp(prefix='silverdash-update-test-')
    target = Console(args.console, args.folder) if platform == 'Xbox360' else Pc(work)
    server = None
    try:
        say('%s: %s, then %s, then %s, on %s' % (platform, versions[0], versions[1], versions[2],
                                                'the console' if target.kind == 'console' else 'this PC'))
        first = None
        if args.via_plugin and platform == 'Xbox360':
            # The first update as that version's users make it: through the store's updater plugin, by that
            # repository's own test, which puts --from in the folder, installs the plugin and checks what it leaves.
            started = time.time()
            say('      %s updates through the plugin in %s' % (versions[0], args.via_plugin))
            done = subprocess.run([sys.executable, os.path.join(args.via_plugin, 'tests', 'console_test.py'), '--silverdash', ROOT,
                                   '--console', args.console, '--folder', args.folder, '--from', zips[0][0], '--to', zips[1][0]] +
                                  (['--port', str(args.server_port)] if args.server_port else []))
            check(done.returncode == 0, "%s didn't update to %s through the plugin" % (versions[0], versions[1]))
            first = {'from': versions[0], 'to': versions[1], 'through': 'Silverdash360-Updater', 'total_seconds': round(time.time() - started)}
        else:
            target.stage(zips[0][0])
        server = ReleaseServer(bind=target.bind, host=local_address(target.host) if target.kind == 'console' else None, port=args.server_port)
        if first:
            # The plugin's test put the dashboard that carries the files back: the copy starts again from it.
            target.connect()
            target.carrier = target.call('app.location').get('path')
            check(target.carrier and target.carrier.lower() != target.folder.lower(), 'the dashboard that carries the files runs in %s' % target.carrier)
        target.start()
        if not first:
            first = leg(target, server, platform, versions[0], zips[1][0], versions[1])
        legs = [first, leg(target, server, platform, versions[1], zips[2][0], versions[2])]
        commit = subprocess.run(['git', '-C', ROOT, 'rev-parse', 'HEAD'], capture_output=True, text=True).stdout.strip()
        write_proof(proof, new_name, {
            'sha256': sha256_of(zips[1][0]), 'version': versions[1], 'platform': platform, 'on': target.kind,
            'from': {'name': os.path.basename(zips[0][0]), 'version': versions[0], 'sha256': sha256_of(zips[0][0])},
            'next': {'name': os.path.basename(zips[2][0]), 'version': versions[2], 'sha256': sha256_of(zips[2][0])},
            'legs': legs, 'commit': commit, 'passed': datetime.datetime.now(datetime.timezone.utc).strftime('%Y-%m-%dT%H:%M:%SZ'),
        })
        say('Both updates passed: written to %s' % proof)
        return 0
    except (Failed, CommandError, OSError, ConnectionError, zipfile.BadZipFile) as e:
        write_proof(proof, new_name, None)
        say('FAIL  %s' % e)
        return 1
    finally:
        try:
            target.stop()
        finally:
            if server is not None:
                server.close()
            if args.keep:
                say('Kept: %s' % work)
            else:
                shutil.rmtree(work, ignore_errors=True)


if __name__ == '__main__':
    sys.exit(main())
