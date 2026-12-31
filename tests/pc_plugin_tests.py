"""Plugins and shells loaded while Silverdash runs on a PC, with no window.

    python tests/pc_plugin_tests.py [the built Silverdash360.exe]

Builds two versions of a test plugin and of a test shell (tests/plugins/reload and hotshell) against the PC build, and
runs a copy of that build, made in a temporary folder so that the build's own Plugins folder isn't touched, with
--headless and --dry-run. Then, through the debug server and never restarting it:

- a plugin copied into Plugins is running a moment later; replaced by its second version (the same assembly name,
  the files written over while it runs) it's the second that runs, the first stopped, with the shelf the second
  declares; deleted, it's gone, and its page, which was shown, is left;
- a plugin turned off and on in settings stops and starts;
- the store installs, updates and removes a plugin at once (an index of the test's own, the packages from a server on
  this PC);
- a shell copied into Shells can be picked and is shown at once; replaced, the new one is; taken away, the hub is back.

Nothing is started and nothing is asked of the internet.
"""

import hashlib
import http.server
import json
import os
import shutil
import subprocess
import sys
import tempfile
import threading
import time
import zipfile

from pc_tests import App, Checks, DEFAULT_PROGRAM

HERE = os.path.dirname(os.path.abspath(__file__))
STORE_APP = 'tests/reload'


def build(project, version, bin_folder, out):
    """A test plugin's layout (plugin.dll, plugin.json), built against the PC build, copied to out."""
    path = os.path.join(HERE, 'plugins', project)
    csproj = next(f for f in os.listdir(path) if f.endswith('.csproj'))
    done = subprocess.run(['dotnet', 'build', '-c', 'Release', '-v', 'q', '-nologo', os.path.join(path, csproj),
                           '-p:Silverdash360Bin=' + bin_folder + os.sep, '-p:ReloadVersion=%d' % version],
                          capture_output=True, text=True, encoding='utf-8', errors='replace')
    if done.returncode:
        raise RuntimeError('%s did not build:\n%s' % (project, done.stdout[-3000:]))
    built = os.path.join(path, 'bin', 'Release', 'Plugins')
    shutil.copytree(os.path.join(built, os.listdir(built)[0]), out)


def manifest(folder, version, shelves=None):
    path = os.path.join(folder, 'plugin.json')
    with open(path, encoding='utf-8') as f:
        data = json.load(f)
    data['version'] = version
    if shelves:
        data['shelves'] = shelves
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        json.dump(data, f, indent=2)


def put(source, target):
    """Copies a plugin's files over the ones there, as a copy by hand or a build does, while it may be running."""
    os.makedirs(target, exist_ok=True)
    for name in os.listdir(source):
        shutil.copy2(os.path.join(source, name), os.path.join(target, name))


def plugin(app, id):
    return next((p for p in app.call('plugin.list') if p['id'] == id), None)


def running(app, id, version):
    found = plugin(app, id)
    return found if found and found['state'] == 'Running' and found['version'] == version and found['titles'] > 0 else None


def home(app):
    """Back to the first page."""
    for _ in range(10):
        if not app.call('ui.state')['canGoBack']:
            return
        app.call('ui.back')
        time.sleep(0.3)


def log_of(app):
    with open(app.log_path, encoding='utf-8', errors='replace') as log:
        return log.read()


def test_by_hand(t, app, stage, plugins):
    target = os.path.join(plugins, 'testreload')
    t.check('no plugin at the start', app.call('plugin.list') == [], str(app.call('plugin.list')))
    sections = app.call('shell.info')['sections']

    put(os.path.join(stage, 'plugin1'), target)
    first = app.wait(lambda: running(app, 'testreload', '1.0.0'), 20)
    t.check('a plugin copied into Plugins runs without a restart', bool(first), str(plugin(app, 'testreload')))
    games = app.wait(lambda: app.titles('games') if 'Zz Reload One' in app.titles('games') else None, 10) or {}
    t.check('and its title is in the library', 'Zz Reload One' in games)

    # Its files written over while it runs: nothing holds them.
    put(os.path.join(stage, 'plugin2'), target)
    second = app.wait(lambda: running(app, 'testreload', '2.0.0'), 20)
    t.check('written over by its second version, the second runs', bool(second), str(plugin(app, 'testreload')))
    games = app.wait(lambda: app.titles('games') if 'Zz Reload Two' in app.titles('games') else None, 10) or {}
    t.check('with the second\'s titles and not the first\'s', 'Zz Reload Two' in games and 'Zz Reload One' not in games, str(sorted(games)))
    t.check('the first was stopped', 'Plugin testreload: stopped version 1' in log_of(app))
    t.check('the second is what started', 'Plugin testreload: started version 2' in log_of(app))
    now = app.wait(lambda: app.call('shell.info')['sections'] if 'reloadshelf' in app.call('shell.info')['sections'] else None, 10) or []
    t.check('the shelf the second declares is a section', 'reloadshelf' in now and 'reloadshelf' not in sections, str(now))
    t.check('which the plugin is listed with', second and 'reloadshelf' in second['shelves'], str(second))
    t.check('and the title on it is in the library', 'Zz Reload Three' in app.titles(), str(sorted(app.titles())))

    app.call('plugin.page', 'testreload', 'page')
    t.check('its page opens', app.wait(lambda: app.page() == 'PluginPage', 5), app.page())
    shutil.rmtree(target)
    t.check('deleted, it is gone', app.wait(lambda: plugin(app, 'testreload') is None, 20), str(plugin(app, 'testreload')))
    t.check('its page is left', app.wait(lambda: app.page() != 'PluginPage', 5), app.page())
    games = app.wait(lambda: app.titles('games') if 'Zz Reload Two' not in app.titles('games') else None, 10)
    t.check('its titles are gone', games is not None)
    t.check('and its shelf', app.wait(lambda: 'reloadshelf' not in app.call('shell.info')['sections'], 10))
    t.check('the second was stopped', 'Plugin testreload: stopped version 2' in log_of(app))


def test_switch(t, app, stage, plugins):
    target = os.path.join(plugins, 'testreload')
    put(os.path.join(stage, 'plugin1'), target)
    t.check('there again', bool(app.wait(lambda: running(app, 'testreload', '1.0.0'), 20)))
    stops = log_of(app).count('stopped version 1')
    app.call('plugin.enable', 'testreload', 'off')
    off = app.wait(lambda: plugin(app, 'testreload') if (plugin(app, 'testreload') or {}).get('state') == 'Off' else None, 15)
    t.check('turned off, it stops at once', bool(off) and log_of(app).count('stopped version 1') == stops + 1, str(plugin(app, 'testreload')))
    t.check('and its title goes', app.wait(lambda: 'Zz Reload One' not in app.titles('games'), 10))
    app.call('plugin.enable', 'testreload', 'on')
    t.check('turned on, it runs again', bool(app.wait(lambda: running(app, 'testreload', '1.0.0'), 15)), str(plugin(app, 'testreload')))

    # The same on its page in settings, whose first row is the switch.
    app.call('plugin.page', '""', 'settings', 'id=testreload')
    t.check('its page in settings opens', app.wait(lambda: app.page() == 'PluginPage', 5), app.page())
    time.sleep(0.5)
    app.call('ui.press', 'a')
    off = app.wait(lambda: (plugin(app, 'testreload') or {}).get('state') == 'Off', 15)
    t.check('A on its switch turns it off at once', off, str(plugin(app, 'testreload')))
    time.sleep(0.5)
    app.call('ui.press', 'a')
    t.check('and A again turns it on', bool(app.wait(lambda: running(app, 'testreload', '1.0.0'), 15)), str(plugin(app, 'testreload')))
    t.check('with its page still shown', app.page() == 'PluginPage', app.page())
    app.call('ui.back')
    shutil.rmtree(target)
    t.check('gone again', app.wait(lambda: plugin(app, 'testreload') is None, 20))


class Packages:
    """The store's packages, served from this PC."""

    def __init__(self, folder):
        self.folder = folder
        handler = lambda *args: Quiet(*args, directory=folder)
        self.server = http.server.ThreadingHTTPServer(('127.0.0.1', 0), handler)
        self.port = self.server.server_address[1]
        threading.Thread(target=self.server.serve_forever, daemon=True).start()

    def package(self, name, source):
        path = os.path.join(self.folder, name)
        with zipfile.ZipFile(path, 'w', zipfile.ZIP_DEFLATED) as archive:
            for file in os.listdir(source):
                archive.write(os.path.join(source, file), file)
        with open(path, 'rb') as f:
            digest = hashlib.sha256(f.read()).hexdigest()
        return {'url': 'http://127.0.0.1:%d/%s' % (self.port, name), 'size': os.path.getsize(path), 'sha256': digest}

    def close(self):
        self.server.shutdown()


class Quiet(http.server.SimpleHTTPRequestHandler):
    def log_message(self, *args):
        pass


def index(data, version, package):
    """The store's index as Data keeps it, with the one test plugin."""
    with open(os.path.join(data, 'store-index.json'), 'w', encoding='utf-8', newline='\n') as f:
        json.dump({'schema': 1, 'generated': '2026-01-01T00:00:00Z', 'apps': [{
            'id': STORE_APP, 'repoId': 1, 'name': 'Test: reload', 'version': version, 'category': 'plugins', 'format': 'plugin',
            'install': 'Plugins/testreload', 'api': 1, 'author': 'tests', 'summary': 'For the tests.', 'package': package,
        }]}, f)


def store_done(app):
    def result():
        status = app.call('store.status')
        return status['result'] if status['result'] and not status['working'] else None
    return app.wait(result, 60) or 'nothing after a minute'


def test_store(t, app, stage, data, plugins, served):
    packages = Packages(served)
    try:
        index(data, '1.0.0', packages.package('one.zip', os.path.join(stage, 'plugin1')))
        t.check('the store takes the test\'s index', app.call('store.saved') is True)
        app.call('store.install', STORE_APP)
        result = store_done(app)
        t.check('the store installs the plugin', result.startswith('installed in') and 'restart' not in result, result)
        t.check('which runs at once', bool(app.wait(lambda: running(app, 'testreload', '1.0.0'), 20)), str(plugin(app, 'testreload')))
        t.check('with no restart asked for', app.call('store.status')['restart'] is False and not os.path.exists(os.path.join(os.path.dirname(plugins), 'StorePending')))

        index(data, '2.0.0', packages.package('two.zip', os.path.join(stage, 'plugin2')))
        app.call('store.saved')
        state = next((a for a in app.call('store.list', STORE_APP) if a['id'] == STORE_APP), {})
        t.check('the store offers the update', state.get('state') == 'Update', str(state))
        # From a page that isn't the home, as the store's own pages are: the update brings a shelf, so the shell is
        # made again under the page shown.
        home(app)
        app.call('ui.navigate', 'search')
        t.check('a page over the home is shown', app.wait(lambda: app.page() == 'SearchPage', 5), app.page())
        app.call('store.install', STORE_APP)
        result = store_done(app)
        t.check('the store updates it', result.startswith('installed in'), result)
        t.check('and the new version runs at once', bool(app.wait(lambda: running(app, 'testreload', '2.0.0'), 20)), str(plugin(app, 'testreload')))
        t.check('with its titles', app.wait(lambda: 'Zz Reload Two' in app.titles('games') and 'Zz Reload One' not in app.titles('games'), 10))
        t.check('its shelf is a section', app.wait(lambda: 'reloadshelf' in app.call('shell.info')['sections'], 10), str(app.call('shell.info')))
        t.check('the page shown stays', app.page() == 'SearchPage', app.page())
        app.call('ui.back')
        state = app.wait(lambda: app.call('ui.state') if app.call('ui.state')['page'] == 'HubPage' else None, 5) or app.call('ui.state')
        t.check('and back is the new home, the first page', state['page'] == 'HubPage' and not state['canGoBack'], str(state))
        t.check('which has the shelf', 'reloadshelf' in app.call('ui.state').get('sections', app.call('shell.info')['sections']))

        app.call('store.uninstall', STORE_APP)
        t.check('the store removes it at once', app.wait(lambda: plugin(app, 'testreload') is None, 20), str(plugin(app, 'testreload')))
        t.check('its folder is gone', app.wait(lambda: not os.path.exists(os.path.join(plugins, 'testreload')), 10))
        t.check('and its titles', app.wait(lambda: 'Zz Reload Two' not in app.titles('games'), 10))
        t.check('with no restart asked for', app.call('store.status')['restart'] is False)

        # What's only for older versions (maxSilverdash) isn't listed by a later one, and says why.
        package = packages.package('one.zip', os.path.join(stage, 'plugin1'))
        with open(os.path.join(data, 'store-index.json'), 'w', encoding='utf-8', newline='\n') as f:
            json.dump({'schema': 1, 'generated': '2026-01-01T00:00:00Z', 'apps': [
                {'id': 'tests/' + name, 'repoId': 10 + number, 'name': 'Test: ' + name, 'version': '1.0.0', 'category': 'plugins',
                 'format': 'plugin', 'install': 'Plugins/testreload', 'api': 1, 'author': 'tests', 'summary': 'For the tests.',
                 'package': package, **more}
                for number, (name, more) in enumerate((('older', {'maxSilverdash': '0.9'}), ('still', {'maxSilverdash': '9999.0'}),
                                                       ('any', {})))]}, f)
        app.call('store.saved')
        listed = {a['id']: a for a in app.call('store.list', 'tests/')}
        t.check('an entry for older versions only is hidden', listed['tests/older']['fits'] is False and '0.9' in (listed['tests/older']['cant'] or ''), str(listed['tests/older']))
        t.check('one for versions up to a later one is listed', listed['tests/still']['fits'] is True and not listed['tests/still']['cant'], str(listed['tests/still']))
        t.check('as is one that names no highest version', listed['tests/any']['fits'] is True, str(listed['tests/any']))
    finally:
        packages.close()


def test_shell(t, app, stage, shells):
    file = os.path.join(shells, 'testhotshell.dll')
    os.makedirs(shells, exist_ok=True)
    shutil.copy2(os.path.join(stage, 'shell1', 'plugin.dll'), file)
    info = app.wait(lambda: app.call('shell.info') if 'testhotshell' in app.call('shell.info')['ids'] else None, 10) or {}
    t.check('a shell copied into Shells can be picked', 'testhotshell' in info.get('ids', []) and info.get('current') == 'hub', str(info))
    # Picked as in settings: Dashboard style, then A on it in the list of choices.
    home(app)
    app.call('settings.run', 'shell')
    choices = app.wait(lambda: app.call('ui.choices') if app.call('ui.choices')['open'] else None, 5) or {'items': []}
    keys = [item['key'] for item in choices['items']]
    t.check('settings lists it', 'testhotshell' in keys and 'hub' in keys, str(keys))
    if 'testhotshell' in keys and 'hub' in keys:
        time.sleep(0.5)
        app.call('ui.press', 'down', keys.index('testhotshell') - keys.index('hub'))
        time.sleep(0.3)
        app.call('ui.press', 'a')
    app.wait(lambda: app.call('shell.info')['current'] == 'testhotshell', 10)
    info = app.call('shell.info')
    t.check('picked, it is the shell at once', info['current'] == 'testhotshell' and info['sections'] == ['one'] and info['problem'] is None, str(info))
    state = app.call('ui.state')
    t.check('and its home is shown, with nothing to go back to', state['page'] == 'AppPage' and not state.get('canGoBack'), str(state))

    shutil.copy2(os.path.join(stage, 'shell2', 'plugin.dll'), file)
    info = app.wait(lambda: app.call('shell.info') if app.call('shell.info')['sections'] == ['one', 'two'] else None, 20)
    t.check('its file replaced, the new one is the shell', bool(info), str(app.call('shell.info')))

    os.remove(file)
    info = app.wait(lambda: app.call('shell.info') if app.call('shell.info')['current'] == 'hub' else None, 20)
    t.check('its file taken away, the hub is back', bool(info) and 'games' in info['sections'], str(app.call('shell.info')))
    t.check('and says why', bool(info) and info['problem'], str(info))
    t.check('with the hub\'s page shown', app.wait(lambda: app.page() == 'HubPage', 5), app.page())
    app.call('shell.pick', 'hub')
    info = app.call('shell.info')
    t.check('the hub picked, nothing is wrong', info['current'] == 'hub' and info['problem'] is None, str(info))


def main(argv):
    exe = os.path.abspath(argv[1] if len(argv) > 1 else DEFAULT_PROGRAM)
    if not os.path.isfile(exe):
        print('No program at %s: build it first (docs/pc.md).' % exe)
        return 2
    root = tempfile.mkdtemp(prefix='silverdash-pc-test-')
    stage, copy, data = os.path.join(root, 'stage'), os.path.join(root, 'app'), os.path.join(root, 'data')
    served = os.path.join(root, 'served')
    os.makedirs(data)
    os.makedirs(served)
    t = Checks()
    app = None
    try:
        build('reload', 1, os.path.dirname(exe), os.path.join(stage, 'plugin1'))
        build('reload', 2, os.path.dirname(exe), os.path.join(stage, 'plugin2'))
        manifest(os.path.join(stage, 'plugin2'), '2.0.0', [{'id': 'reloadshelf', 'name': 'Reload shelf', 'order': 36}])
        build('hotshell', 1, os.path.dirname(exe), os.path.join(stage, 'shell1'))
        build('hotshell', 2, os.path.dirname(exe), os.path.join(stage, 'shell2'))
        # A copy of the build with no plugins of its own: the tests write in its Plugins and Shells.
        shutil.copytree(os.path.dirname(exe), copy, ignore=shutil.ignore_patterns('Plugins', 'Shells', 'StorePending', 'plugins-off', 'shell-hub'))
        app = App(os.path.join(copy, os.path.basename(exe)), os.path.join(root, 'pc'), data)
        app.call('library.wait', 60000)
        app.call('ui.navigate', 'hub')
        time.sleep(2)
        test_by_hand(t, app, stage, os.path.join(copy, 'Plugins'))
        test_switch(t, app, stage, os.path.join(copy, 'Plugins'))
        test_store(t, app, stage, data, os.path.join(copy, 'Plugins'), served)
        test_shell(t, app, stage, os.path.join(copy, 'Shells'))
        bad = [line for line in log_of(app).splitlines() if 'Background work failed' in line or 'Unhandled' in line or ' Launching ' in line]
        t.check('nothing failed or was started in the log', not bad, '; '.join(bad[:3])[:400])
    finally:
        if app is not None:
            app.close()
        if t.failed == 0:
            shutil.rmtree(root, ignore_errors=True)
        else:
            print('Left for a look: ' + root)
    print('%d checks, %d failed' % (t.count, t.failed))
    return 1 if t.failed else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv))
