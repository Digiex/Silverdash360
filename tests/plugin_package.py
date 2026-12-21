"""Makes a package with plugins that work and plugins that don't, for the plugins suite.

    python tests/plugin_package.py build/plugin-package

Builds the test plugins in tests/plugins against Silverdash's build, then copies the built package to the folder given
and adds to it: the plugins, some with a broken plugin.json, a shell that throws and is picked in the settings, and the
debug-server file. Run that package in xenia or on a console (a folder of its own there), and then:

    python tests/run_tests.py <address> --suite plugins

On a console each good assembly is compiled at the first start, so it starts again a few times before it's up.
"""

import argparse
import json
import os
import shutil
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
PACKAGE = os.path.join(ROOT, 'src', 'Silverdash360', 'bin', 'Release', 'xbox')

# Folders with only a plugin.json.
BROKEN = {
    'testbadjson': '{ "id": "testbadjson", ',
    'testwrongid': json.dumps({'id': 'another', 'name': 'Test: wrong id', 'version': '1.0.0', 'api': 1}),
    'testapi': json.dumps({'id': 'testapi', 'name': 'Test: newer api', 'version': '1.0.0', 'api': 99}),
    'testnodll': json.dumps({'id': 'testnodll', 'name': 'Test: no plugin.dll', 'version': '1.0.0', 'api': 1}),
}


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        f.write(text)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('out', help='The folder to make; one made before is replaced.')
    parser.add_argument('--package', default=PACKAGE, help='The built package (default: the Release build).')
    args = parser.parse_args()
    out = os.path.abspath(args.out)
    if not os.path.exists(os.path.join(args.package, 'default.xex')):
        parser.error('No package at %s: build it first.' % args.package)
    if os.path.exists(out) and not os.path.exists(os.path.join(out, 'Plugins', 'testgood')):
        parser.error("%s is there and isn't a package this made." % out)

    for project in ('good/Good', 'throws/Throws', 'shell/Shell'):
        path = os.path.join(HERE, 'plugins', *project.split('/')) + '.csproj'
        if subprocess.call(['dotnet', 'build', '-c', 'Release', '-v', 'q', '-nologo', path]):
            return 1

    if os.path.exists(out):
        shutil.rmtree(out)
    shutil.copytree(args.package, out)
    for name, plugin in (('good', 'testgood'), ('throws', 'testthrows')):
        shutil.copytree(os.path.join(HERE, 'plugins', name, 'bin', 'Release', 'Plugins', plugin),
                        os.path.join(out, 'Plugins', plugin))
    # One whose assembly has the name of a DLL of the package that isn't loaded at the start.
    taken = os.path.join(out, 'Plugins', 'testtaken')
    write(os.path.join(taken, 'plugin.json'), json.dumps(
        {'id': 'testtaken', 'name': 'Test: taken name', 'version': '1.0.0', 'api': 1, 'assembly': 'SharpCompress'}))
    shutil.copy(os.path.join(out, 'Plugins', 'testgood', 'plugin.dll'), os.path.join(taken, 'plugin.dll'))
    for plugin, text in BROKEN.items():
        write(os.path.join(out, 'Plugins', plugin, 'plugin.json'), text)
    os.makedirs(os.path.join(out, 'Shells'), exist_ok=True)
    shutil.copy(os.path.join(HERE, 'plugins', 'shell', 'bin', 'Release', 'Plugins', 'testshell', 'plugin.dll'),
                os.path.join(out, 'Shells', 'testshell.dll'))
    write(os.path.join(out, 'Data', 'settings.txt'), 'Shell=testshell\n')
    write(os.path.join(out, 'debug-server'), '')
    print('package: ' + out)
    return 0


if __name__ == '__main__':
    sys.exit(main())
