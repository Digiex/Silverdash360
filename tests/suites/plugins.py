"""Plugins: the pages Silverdash has for them, and how it takes ones that don't work.

Most of it needs the package tests/plugin_package.py makes, and is skipped without it. It changes nothing.
"""

import time

from harness import test
from transfer import app_folder

# The broken plugins of that package, and a part of what each says is wrong.
FAILS = {
    'testthrows': 'thrown by the test plugin',
    'testbadjson': None,
    'testwrongid': "isn't its folder's name",
    'testapi': '99',
    'testnodll': 'plugin.dll',
    'testtaken': 'SharpCompress',
}


def plugins(t, settle=60):
    """The plugins by id, once none is still starting."""
    deadline = time.time() + settle
    while True:
        found = {p['id']: p for p in t.call('plugin.list')}
        if not any(p['state'] in ('Found', 'Loaded') for p in found.values()) or time.time() > deadline:
            return found
        time.sleep(1)


def package_plugins(t):
    t.library()
    found = plugins(t)
    if 'testgood' not in found:
        t.skip('not the package tests/plugin_package.py makes')
    return found


def leave(t, what):
    t.call('ui.back')
    time.sleep(0.5)
    t.equal(t.call('ui.state')['page'], 'HubPage', 'page after leaving %s' % what)


@test('plugins')
def plugins_settled(t):
    t.library()
    found = plugins(t)
    for p in found.values():
        t.check(p['state'] in ('Running', 'Failed', 'Off'), '%s is still %s' % (p['id'], p['state']))
        t.check(p['state'] != 'Failed' or p['error'], '%s failed without saying why' % p['id'])
    t.note(', '.join('%s %s' % (p['id'], p['state']) for p in found.values()) or 'no plugins')


@test('plugins')
def plugin_pages_open(t):
    t.call('ui.navigate', 'hub')
    for page in ('plugins', 'settings'):
        t.call('plugin.page', '""', page)
        time.sleep(1)
        t.equal(t.call('ui.state')['page'], 'PluginPage', "page for Silverdash's own %s" % page)
        leave(t, page)


@test('plugins')
def good_plugin_runs(t):
    good = package_plugins(t)['testgood']
    t.equal(good['state'], 'Running', 'state (%s)' % good['error'])
    t.equal(good['pages'], 'page', 'pages')
    for _ in range(30):
        titles = {x['key'] for x in t.call('plugin.titles', 'testgood')}
        if titles:
            break
        time.sleep(1)
    t.equal(titles, {'testgood:game', 'testgood:app'}, 'titles')
    shown = [x['key'] for x in t.call('library.titles', 'all', 0, 100000)['titles']]
    t.check('testgood:game' in shown and 'testgood:app' in shown, "its titles aren't in the library")
    found = [x['key'] for x in t.call('library.search', 'Zz Test Game')['titles']]
    t.check('testgood:game' in found, "search doesn't find its game: %s" % found)


@test('plugins')
def good_plugin_page_opens(t):
    package_plugins(t)
    t.call('ui.navigate', 'hub')
    t.call('plugin.page', 'testgood', 'page')
    time.sleep(1)
    t.equal(t.call('ui.state')['page'], 'PluginPage', 'page')
    leave(t, "the plugin's page")


@test('plugins')
def broken_plugins_fail_alone(t):
    found = package_plugins(t)
    for plugin, why in FAILS.items():
        t.check(plugin in found, "%s isn't listed" % plugin)
        p = found[plugin]
        t.equal(p['state'], 'Failed', 'state of %s' % plugin)
        t.check(p['error'] and (why is None or why in p['error']), '%s says %r' % (plugin, p['error']))
        t.note('%s: %s' % (plugin, p['error']))


@test('plugins')
def package_dll_kept(t):
    package_plugins(t)
    if not t.call('app.location')['path']:
        t.skip('in xenia, where the package is a folder of the PC')
    folder = app_folder(t)

    def size(path, name):
        return {e['name']: e['size'] for e in t.call('fs.list', path)['entries']}.get(name)

    package, plugin = size(folder, 'SharpCompress.dll'), size(folder + '/Plugins/testtaken', 'plugin.dll')
    t.check(package and plugin and package != plugin, "SharpCompress.dll is %s bytes, the plugin's %s" % (package, plugin))


@test('plugins')
def throwing_shell_gives_the_hub(t):
    package_plugins(t)
    if not t.call('app.location')['path']:
        t.skip("in xenia, where the settings aren't the package's")
    lines = t.call('log', 1000, 'Shell:')
    t.check(any('testshell' in line and 'the hub instead' in line for line in lines),
            "the log doesn't say the test shell failed: %s" % lines)
    t.equal(t.call('ui.navigate', 'hub')['page'], 'HubPage', 'home')
