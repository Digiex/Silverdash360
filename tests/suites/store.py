"""The store: its list, and installing, updating and removing its own small test app.

It needs a console on the internet, and isn't run unless it's named: --suite store. It installs only TEST_APP, and not
at all when that's there already, however it got there; nothing else is touched.
"""

import time

from harness import test

TEST_APP = 'jessenic/Adk360-StoreTest'
DRIVE = 'Hdd1'


def ready(t, timeout=60):
    """The store's status once its index is read; skips where it can't be."""
    deadline = time.time() + timeout
    status = t.call('store.status')
    while (status['loading'] or status['apps'] < 0) and time.time() < deadline:
        time.sleep(1)
        status = t.call('store.status')
    if status['apps'] < 0:
        t.skip('no store index: %s' % status['problem'])
    return status


def finish(t, timeout=240):
    """What the install or removal under way ends with."""
    deadline = time.time() + timeout
    while time.time() < deadline:
        status = t.call('store.status')
        if status['result'] and not status['working']:
            return status['result']
        time.sleep(1)
    t.check(False, 'still working after %d s: %s' % (timeout, status['text']))


def entry(t):
    return next((a for a in t.call('store.list', TEST_APP) if a['id'] == TEST_APP), None)


def installed(t):
    return next((a for a in t.call('store.installed') if a['id'] == TEST_APP), None)


@test('store')
def index_read(t):
    t.call('store.refresh')
    time.sleep(1)
    status = ready(t)
    apps = t.call('store.list')
    t.equal(len(apps), status['apps'], 'apps listed')
    ids = [a['id'] for a in apps]
    t.equal(len(set(ids)), len(ids), 'distinct ids')
    for app in apps:
        t.check(app['name'] and app['category'], '%s has no name or category' % app['id'])
        t.check(app['cant'] or app['install'], "%s says neither where it goes nor why it can't" % app['id'])
    t.note('%d apps, %d of them installable, %d installed' % (
        len(apps), sum(not a['cant'] for a in apps), status['installed']))


@test('store')
def drives_listed(t):
    t.check(DRIVE in t.call('store.drives'), '%s is not a drive to install on' % DRIVE)


@test('store')
def install_update_and_remove(t):
    ready(t)
    app = entry(t)
    if app is None or app['cant']:
        t.skip('%s is not offered' % TEST_APP)
    if DRIVE not in t.call('store.drives'):
        t.skip('no %s' % DRIVE)
    kind, name = app['install'].split('/')
    parent, folder = '/%s/%s' % (DRIVE, kind), '/%s/%s' % (DRIVE, app['install'])

    def there():
        return any(e['name'].lower() == name.lower() for e in t.call('fs.list', parent)['entries'])

    if installed(t) or there():
        t.skip("%s is there already: it isn't this test's to remove" % folder)
    others = sorted(a['id'] for a in t.call('store.installed'))
    t.call('store.install', TEST_APP, DRIVE)
    try:
        result = finish(t)
        t.check(result.startswith('installed in ' + folder), 'installing: %s' % result)
        mine = installed(t)
        t.check(mine is not None, "it isn't among what's installed")
        t.equal((mine['folder'], mine['version']), (folder, app['version']), 'folder and version')
        t.equal(entry(t)['state'], 'Installed', 'state once installed')
        t.check(any(e['name'] == 'default.xex' for e in t.call('fs.list', folder)['entries']), 'no default.xex')

        t.call('store.age', TEST_APP)
        # Read again in the background.
        for _ in range(20):
            if installed(t)['version'] == '0.0.0':
                break
            time.sleep(0.5)
        t.equal(installed(t)['version'], '0.0.0', 'version once aged')
        t.check(TEST_APP in t.call('store.status')['updates'], 'no update offered for the aged copy')
        t.call('store.install', TEST_APP, DRIVE)
        result = finish(t)
        t.check(result.startswith('installed in ' + folder), 'updating: %s' % result)
        t.equal(installed(t)['version'], app['version'], 'version once updated')
        t.check(TEST_APP not in t.call('store.status')['updates'], 'the update is still offered')
    finally:
        if installed(t):
            t.call('store.uninstall', TEST_APP)
            t.equal(finish(t), 'removed', 'removing')
    t.check(not there(), '%s is still there' % folder)
    t.check(installed(t) is None, 'it still counts as installed')
    t.equal(sorted(a['id'] for a in t.call('store.installed')), others, "the other apps' entries")


@test('store')
def install_can_be_cancelled(t):
    ready(t)
    app = entry(t)
    if app is None or app['cant'] or installed(t) or DRIVE not in t.call('store.drives'):
        t.skip('%s is there already or not offered' % TEST_APP)
    name = app['install'].split('/')[1]
    t.call('store.install', TEST_APP, DRIVE)
    t.call('store.cancel')
    result = finish(t, 30)
    try:
        t.equal(result, 'cancelled', 'result')
        t.check(installed(t) is None, 'it counts as installed')
        parent = '/%s/%s' % (DRIVE, app['install'].split('/')[0])
        left = [e['name'] for e in t.call('fs.list', parent)['entries'] if e['name'].lower() == name.lower()]
        t.equal(left, [], 'left on the drive')
    finally:
        if installed(t):
            t.call('store.uninstall', TEST_APP)
            finish(t)


@test('store')
def free_space_known(t):
    free = t.call('store.space', DRIVE)
    t.check(free > 0, '%s bytes free on %s' % (free, DRIVE))
    t.note('%.1f GB free on %s' % (free / 1e9, DRIVE))


@test('store')
def unknown_app_refused(t):
    ready(t)
    t.equal(t.raw('store.install no/such-app')['ok'], False, 'installing an app there is not')
    t.equal(t.raw('store.uninstall no/such-app')['ok'], False, 'removing an app there is not')
