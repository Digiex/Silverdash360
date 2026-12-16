"""Updating: the built package installed over the dashboard that runs, as an update is, and the tidy-up after it.

It replaces the dashboard it's run against and starts it again, so it isn't run unless it's named, --suite upgrade, and
then only where the dashboard's folder has a file named upgrade-test in it: use a copy in a folder of its own. The
package is the Release build's, or SILVERDASH_PACKAGE.
"""

import os
import tempfile
import time
import zipfile

from harness import test
from transfer import app_folder, send

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PACKAGE = os.environ.get('SILVERDASH_PACKAGE') or os.path.join(ROOT, 'src', 'Silverdash360', 'bin', 'Release', 'xbox')
STRAY = 'Test.Stray.dll'
LEFT = 'Test.Left.dll.old'
# What bak holds after an update: the version replaced. These are in every version.
REPLACED = ('default.xex', 'Silverdash360.dll', 'files.txt')
# The longest name the console's drives take.
MAX_NAME = 42


def names(t, folder):
    return {e['name'] for e in t.call('fs.list', folder)['entries']}


def scratch_folder(t):
    folder = app_folder(t)
    if 'upgrade-test' not in names(t, folder):
        t.skip('%s has no upgrade-test file' % folder)
    return folder


def wait_restart(t, timeout=600):
    """Seconds until a run younger than the request answers."""
    asked = time.time()
    while time.time() < asked + timeout:
        time.sleep(3)
        try:
            t.reconnect()
            if t.call('app.location')['uptimeMs'] / 1000 < time.time() - asked - 2:
                return time.time() - asked
        except (OSError, ConnectionError):
            pass
    t.check(False, 'the updated dashboard did not answer in %d s' % timeout)


@test('upgrade')
def zip_without_a_build_refused(t):
    folder = scratch_folder(t)
    remote = folder + '/Data/upgrade-test.zip'
    with tempfile.TemporaryDirectory() as local:
        path = os.path.join(local, 'empty.zip')
        with zipfile.ZipFile(path, 'w') as z:
            z.writestr('readme.txt', 'not a build')
        send(t, path, remote)
    try:
        before = names(t, folder)
        t.call('update.install', remote)
        for _ in range(30):
            time.sleep(1)
            if any('not installed' in line for line in t.call('log', 50, 'Update')):
                break
        else:
            t.check(False, "the log doesn't say it was refused")
        t.equal(names(t, folder) ^ before, set(), "what changed in the dashboard's folder")
    finally:
        t.call('fs.delete', remote)


@test('upgrade')
def update_replaces_the_build_and_keeps_data(t):
    folder = scratch_folder(t)
    if not os.path.exists(os.path.join(PACKAGE, 'default.xex')):
        t.skip('no package at %s' % PACKAGE)
    files = []
    for parent, _, found in os.walk(PACKAGE):
        files += [os.path.relpath(os.path.join(parent, f), PACKAGE).replace(os.sep, '/') for f in found]
    for f in files:
        t.check(len(f.split('/')[-1]) <= MAX_NAME, '%s is too long a name for the console' % f)

    # A library no build has, a file a swap left behind, and something of the user's.
    send(t, b'stray', folder + '/' + STRAY)
    send(t, b'old', folder + '/' + LEFT)
    send(t, b'kept', folder + '/Data/upgrade-test.txt')
    before = {f: t.call('fs.stat', folder + '/' + f)['size'] for f in REPLACED}
    remote = folder + '/Data/upgrade-test.zip'
    try:
        with tempfile.TemporaryDirectory() as local:
            path = os.path.join(local, 'release.zip')
            with zipfile.ZipFile(path, 'w', zipfile.ZIP_DEFLATED) as z:
                for f in files:
                    z.write(os.path.join(PACKAGE, f), f)
            t.note('%d files, a %.1f MB zip' % (len(files), os.path.getsize(path) / 1e6))
            send(t, path, remote)
        t.call('update.install', remote)
        t.note('installed and up again in %d s' % wait_restart(t))

        # The tidy-up runs in the background after the start.
        for _ in range(60):
            now = names(t, folder)
            left = [n for n in now if n.endswith(('.old', '.new')) or n == '_release']
            if not left and STRAY not in now:
                break
            time.sleep(1)
        t.check(not left, 'left behind: %s' % ', '.join(left))
        t.check(STRAY not in now, '%s is still beside default.xex' % STRAY)
        kept = names(t, folder + '/bak')
        t.check(STRAY in kept, "%s isn't in bak" % STRAY)
        for f in REPLACED:
            t.check(f in kept, "%s of the version replaced isn't in bak" % f)
            t.equal(t.call('fs.stat', folder + '/bak/' + f)['size'], before[f], 'size of bak/%s' % f)
        missing = [f for f in files if '/' not in f and f not in now]
        t.check(not missing, 'not there after the update: %s' % ', '.join(missing))
        for f in files:
            if '/' not in f:
                t.equal(t.call('fs.stat', folder + '/' + f)['size'], os.path.getsize(os.path.join(PACKAGE, f)), 'size of %s' % f)
        t.equal(t.call('fs.read', folder + '/Data/upgrade-test.txt')['ascii'], 'kept', "the user's file")
    finally:
        for f in ('/Data/upgrade-test.txt', '/Data/upgrade-test.zip', '/bak/' + STRAY, '/' + STRAY, '/' + LEFT):
            t.raw('fs.delete "%s"' % (folder + f))
