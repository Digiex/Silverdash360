#!/usr/bin/env python3
"""Silverdash360's strings: checks, test translations and the SDK's templates.

The strings are in src/Silverdash360/Strings (see its README.md):
Strings.resx is English, built into Silverdash360.dll, and
Strings.<language>.resx is a translation, made into
Strings.<language>.resources beside default.xex.

  python tools/strings.py check
      Every key the code uses is in English, every English key is used, and
      each translation has only English's keys, with the same {0}, {1}...

  python tools/strings.py add <file.tsv>
      Adds the keys in a file of key<TAB>text<TAB>comment lines to English
      (\\n in the text is a new line). A key already there with other text
      is an error.

  python tools/strings.py pseudo <out-folder> [code]
      Writes Strings.<code>.resources (code: qps), a test language whose
      every string is English in brackets with accents, to put beside
      default.xex on a console or in xenia: text that stays plain English
      wasn't moved into the strings. Not a translation to ship. When the
      folder is a built package (src/Silverdash360/bin/Debug/xbox), the
      SDK's controls get one too, from the runtime's.

  python tools/strings.py sdk <runtime-package-folder>
      Writes the SDK's own strings, the runtime's
      Microsoft.Xbox.Strings.en-us.resources (its controls), as a .resx in
      Strings/Microsoft.Xbox/base, to start a translation of them from, and
      Microsoft.Xbox.DebugStrings.resources (its exceptions' messages), to
      read: the runtime has them in English alone, and an app can't pick
      another language for them. They're the runtime's, from your own donor app, so they
      aren't in the repository (base is ignored).

  python tools/strings.py compile <file.resx> [<out-folder>]
      Makes a .resx into the .resources file Silverdash360 reads (as the
      build does), to try a translation without building: copy it beside
      default.xex, such as over FTP.

  python tools/strings.py dump <file.resources>
      Lists a .resources file's strings.
"""

import os
import re
import struct
import sys
import xml.etree.ElementTree as ET
from xml.sax.saxutils import escape

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
PROJECT = os.path.join(ROOT, 'src', 'Silverdash360')
STRINGS = os.path.join(PROJECT, 'Strings')
ENGLISH = os.path.join(STRINGS, 'Strings.resx')
SDK = os.path.join(STRINGS, 'Microsoft.Xbox')

RESX_HEADER = '''<?xml version="1.0" encoding="utf-8"?>
<root>
  <resheader name="resmimetype">
    <value>text/microsoft-resx</value>
  </resheader>
  <resheader name="version">
    <value>2.0</value>
  </resheader>
  <resheader name="reader">
    <value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>
  </resheader>
  <resheader name="writer">
    <value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>
  </resheader>
'''

# What the code looks strings up with: Strings.Get("key"), Strings.Format("key", ...),
# Strings.Count("key", n) (key.One, key.Other...), and Strings.Key="key" in XAML.
USE = re.compile(r'Strings\.(Get|Format|Count|InEnglish)\(\s*"([^"]+)"')
XAML_USE = re.compile(r'Strings\.Key="([^"]+)"')
# A key built from parts, such as Strings.Get("Shelf.Sort." + key): its prefix
# marks every key under it as used.
PREFIX_USE = re.compile(r'Strings\.(Get|Format|Count)\(\s*"([^"]+\.)"\s*\+')
LITERAL = re.compile(r'"([A-Z][A-Za-z0-9]*(?:\.[A-Za-z0-9]+)+)"')
PLACEHOLDER = re.compile(r'(?<!\{)\{(\d+)(?:[,:][^}]*)?\}(?!\})')
PLURAL_FORMS = ('One', 'Few', 'Many', 'Other')


def read_resx(path):
    """A .resx file's strings, in order, with their comments."""
    entries = []
    for data in ET.parse(path).getroot().findall('data'):
        value = data.find('value')
        comment = data.find('comment')
        entries.append((data.get('name'), value.text or '' if value is not None else '',
                        comment.text if comment is not None else None))
    return entries


def write_resx(path, entries):
    lines = [RESX_HEADER]
    for name, value, comment in entries:
        lines.append('  <data name="%s" xml:space="preserve">\n' % escape(name, {'"': '&quot;'}))
        lines.append('    <value>%s</value>\n' % escape(value))
        if comment:
            lines.append('    <comment>%s</comment>\n' % escape(comment))
        lines.append('  </data>\n')
    lines.append('</root>\n')
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        f.write(''.join(lines))


def read_7bit(data, at):
    value = shift = 0
    while True:
        byte = data[at]
        at += 1
        value |= (byte & 0x7F) << shift
        shift += 7
        if byte < 0x80:
            return value, at


def read_resources(path):
    """A .resources file's strings (the format System.Resources.ResourceReader reads)."""
    with open(path, 'rb') as f:
        data = f.read()
    magic, = struct.unpack_from('<I', data, 0)
    if magic != 0xBEEFCACE:
        raise ValueError('%s is not a .resources file' % path)
    at = 4
    _, skip = struct.unpack_from('<II', data, at)
    at += 8 + skip
    _, count, types = struct.unpack_from('<III', data, at)
    at += 12
    for _ in range(types):
        length, at = read_7bit(data, at)
        at += length
    at += (-at) % 8
    at += 8 * count
    data_offset, = struct.unpack_from('<I', data, at)
    at += 4
    strings = {}
    for _ in range(count):
        length, at = read_7bit(data, at)
        name = data[at:at + length].decode('utf-16-le')
        at += length
        offset, = struct.unpack_from('<I', data, at)
        at += 4
        value_at = data_offset + offset
        kind, value_at = read_7bit(data, value_at)
        if kind == 1:
            length, value_at = read_7bit(data, value_at)
            strings[name] = data[value_at:value_at + length].decode('utf-8')
    return strings


def write_7bit(value):
    out = bytearray()
    while value >= 0x80:
        out.append((value & 0x7F) | 0x80)
        value >>= 7
    out.append(value)
    return bytes(out)


def name_hash(name):
    # FastResourceComparer.HashFunction, over the name's UTF-16 code units.
    h = 5381
    units = name.encode('utf-16-le')
    for i in range(0, len(units), 2):
        h = (((h << 5) + h) ^ (units[i] | units[i + 1] << 8)) & 0xFFFFFFFF
    return h


def write_resources(path, strings):
    """Strings as a .resources file, as ResourceWriter writes them."""
    reader = b'System.Resources.ResourceReader, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
    resource_set = b'System.Resources.RuntimeResourceSet'
    header = write_7bit(len(reader)) + reader + write_7bit(len(resource_set)) + resource_set
    out = bytearray(struct.pack('<III', 0xBEEFCACE, 1, len(header)) + header)
    # Sorted by hash as a signed int, as the reader's binary search wants.
    names = sorted(strings, key=lambda n: struct.unpack('<i', struct.pack('<I', name_hash(n)))[0])
    values = bytearray()
    name_section = bytearray()
    positions = []
    for name in names:
        positions.append(len(name_section))
        encoded = name.encode('utf-16-le')
        name_section += write_7bit(len(encoded)) + encoded + struct.pack('<I', len(values))
        text = strings[name].encode('utf-8')
        values += write_7bit(1) + write_7bit(len(text)) + text
    out += struct.pack('<III', 2, len(names), 0)
    pad = 0
    while len(out) % 8:
        out += b'PAD'[pad % 3:pad % 3 + 1]
        pad += 1
    for name in names:
        out += struct.pack('<I', name_hash(name))
    for position in positions:
        out += struct.pack('<I', position)
    data_offset = len(out) + 4 + len(name_section)
    out += struct.pack('<I', data_offset) + name_section + values
    with open(path, 'wb') as f:
        f.write(out)


def placeholders(text):
    return sorted(set(int(m) for m in PLACEHOLDER.findall(text)))


def used_keys():
    keys, prefixes, where, literals = set(), set(), {}, set()
    for folder, dirs, files in os.walk(PROJECT):
        dirs[:] = [d for d in dirs if d not in ('bin', 'obj')]
        for name in files:
            # Strings.cs is the lookup itself, its examples no keys.
            if not name.endswith(('.cs', '.xaml')) or name == 'Strings.cs':
                continue
            path = os.path.join(folder, name)
            with open(path, encoding='utf-8-sig') as f:
                text = f.read()
            for kind, key in USE.findall(text):
                if kind == 'Count':
                    for form in ('One', 'Other'):
                        keys.add(key + '.' + form)
                        where.setdefault(key + '.' + form, path)
                else:
                    keys.add(key)
                    where.setdefault(key, path)
            for key in XAML_USE.findall(text):
                keys.add(key)
                where.setdefault(key, path)
            for _, prefix in PREFIX_USE.findall(text):
                prefixes.add(prefix)
            # Keys picked in code before the lookup ("Settings.On" : "Settings.Off").
            literals.update(LITERAL.findall(text))
    return keys, prefixes, where, literals


def check():
    english = read_resx(ENGLISH)
    english_keys = {}
    problems = 0
    for name, value, _ in english:
        if name in english_keys:
            print('English has %s twice' % name)
            problems += 1
        english_keys[name] = value
    used, prefixes, where, literals = used_keys()
    for key in sorted(used - set(english_keys)):
        print('%s is used (%s) but not in English' % (key, os.path.relpath(where[key], ROOT)))
        problems += 1
    plural_bases = set()
    for key in english_keys:
        parts = key.rsplit('.', 1)
        if len(parts) == 2 and parts[1] in PLURAL_FORMS:
            plural_bases.add(parts[0])
    for key in sorted(set(english_keys) - used):
        parts = key.rsplit('.', 1)
        if len(parts) == 2 and parts[1] in PLURAL_FORMS and (parts[0] + '.Other' in used or parts[0] in literals):
            continue
        if key in literals:
            continue
        # Strings.cs uses Format.*; every language names itself with Language.Name.
        if any(key.startswith(p) for p in prefixes) or key == 'Language.Name' or key.startswith('Format.'):
            continue
        print('%s is in English but not used' % key)
        problems += 1
    for name in sorted(os.listdir(STRINGS)):
        match = re.match(r'Strings\.(.+)\.resx$', name)
        if not match:
            continue
        code = match.group(1)
        translation = read_resx(os.path.join(STRINGS, name))
        for key, value, _ in translation:
            if key not in english_keys:
                parts = key.rsplit('.', 1)
                if not (len(parts) == 2 and parts[1] in PLURAL_FORMS and parts[0] in plural_bases):
                    print('%s: %s is not in English' % (code, key))
                    problems += 1
                continue
            if placeholders(value) != placeholders(english_keys[key]):
                print('%s: %s has %s, English %s' % (code, key, placeholders(value), placeholders(english_keys[key])))
                problems += 1
        have = set(k for k, _, _ in translation)
        # A regional variant (es-es) has only what it says differently from its
        # language (es), whose strings it shows for the rest.
        parent = code.split('-')[0] if '-' in code else None
        parent_path = os.path.join(STRINGS, 'Strings.%s.resx' % parent) if parent else None
        if parent_path and os.path.exists(parent_path):
            parent_keys = set(k for k, _, _ in read_resx(parent_path))
            missing = set(english_keys) - have - parent_keys
            print('%s: %d strings of its own over %s' % (code, len(have), parent))
        else:
            missing = set(english_keys) - have
        if missing:
            print('%s: %d of %d strings not translated (shown in English)' % (code, len(missing), len(english_keys)))
    problems += check_font()
    print('%d strings in English, %d keys used; %s' % (len(english_keys), len(used),
                                                       'no problems' if problems == 0 else '%d problems' % problems))
    return 1 if problems else 0


# The runtime's fonts, beside default.xex: its default font is Segoe Xbox
# with Xbox JK for the characters Segoe Xbox hasn't (npctrl.dll's
# "Portable User Interface"); Core/Languages.cs puts Traditional Chinese
# in Segoe Xbox with Xbox TC, Turkish in Segoe Xbox with Silverdash360 Latin
# (tools/latin_font.py), and Simplified Chinese in Noto Sans SC.
RUNTIME_FONTS = {'segoe': 'SegoeXbox-Regular.ttf', 'tc': 'XenonCLatin.ttf', 'jk': 'XenonJKLatin.ttf'}
FONTS_OF = {'zh-hans': ['noto'], 'zh-hant': ['segoe', 'tc'], 'tr': ['segoe', 'latin', 'jk']}
DEFAULT_FONTS = ['segoe', 'jk']


def runtime_fonts():
    """The folder with the runtime's fonts: a build's, else the SDK's."""
    places = [os.path.join(PROJECT, 'bin', c, 'xbox') for c in ('Debug', 'Release')]
    sdk = os.environ.get('SILVERLIGHT360') or os.path.join(os.path.dirname(ROOT), 'XboxSilverlightSdk')
    runtime = os.path.join(sdk, 'runtime')
    if os.path.isdir(runtime):
        places += sorted((os.path.join(runtime, d, 'package') for d in os.listdir(runtime)), reverse=True)
    for place in places:
        if all(os.path.exists(os.path.join(place, f)) for f in RUNTIME_FONTS.values()):
            return place
    return None


def check_font():
    # A character none of a language's fonts has is shown as a box.
    try:
        from fontTools.ttLib import TTFont
    except ImportError:
        print('fontTools is not installed, so the fonts are not checked (pip install fonttools)')
        return 0
    cmaps = {}
    noto = os.path.join(PROJECT, 'Assets', 'Fonts', 'NotoSansSC-Silverdash360.ttf')
    if os.path.exists(noto):
        cmaps['noto'] = set(TTFont(noto).getBestCmap())
    latin = os.path.join(PROJECT, 'Assets', 'Fonts', 'Silverdash360Latin.ttf')
    if os.path.exists(latin):
        cmaps['latin'] = set(TTFont(latin).getBestCmap())
    place = runtime_fonts()
    if place:
        for name, file in RUNTIME_FONTS.items():
            cmaps[name] = set(TTFont(os.path.join(place, file), lazy=True).getBestCmap())
    else:
        print("The runtime's fonts weren't found (build first), so only zh-hans's font is checked")
    problems = 0
    for name in sorted(os.listdir(STRINGS)):
        match = re.match(r'Strings(?:\.(.+))?\.resx$', name)
        if not match:
            continue
        language = match.group(1) or 'en'
        path = os.path.join(STRINGS, name)
        fonts = FONTS_OF.get(language, DEFAULT_FONTS)
        if not all(f in cmaps for f in fonts):
            continue
        has = set().union(*(cmaps[f] for f in fonts))
        missing = sorted(set(c for _, v, _ in read_resx(path) for c in v if ord(c) not in has and not c.isspace()))
        if missing:
            problems += 1
            if language == 'zh-hans':
                print('zh-hans: the font has no %s: run tools/cjk_font.py again' % ''.join(missing))
            else:
                print('%s: the fonts (%s) have no %s' % (language, ', '.join(RUNTIME_FONTS.get(f, f) for f in fonts), ''.join(missing)))
    return problems


def add(path):
    english = read_resx(ENGLISH)
    known = {name: value for name, value, _ in english}
    added = 0
    problems = 0
    with open(path, encoding='utf-8-sig') as f:
        for number, line in enumerate(f, 1):
            line = line.rstrip('\r\n')
            if not line.strip() or line.startswith('#'):
                continue
            parts = line.split('\t')
            if len(parts) < 2:
                print('%s:%d: not key<TAB>text' % (path, number))
                problems += 1
                continue
            key, text = parts[0].strip(), parts[1].replace('\\n', '\n')
            comment = parts[2].strip() if len(parts) > 2 and parts[2].strip() else None
            if key in known:
                if known[key] != text:
                    print('%s:%d: %s is already "%s", not "%s"' % (path, number, key, known[key], text))
                    problems += 1
                continue
            english.append((key, text, comment))
            known[key] = text
            added += 1
    english.sort(key=lambda e: e[0].lower())
    write_resx(ENGLISH, english)
    print('Added %d strings, %d now' % (added, len(english)))
    return 1 if problems else 0


ACCENTS = str.maketrans('aceinosuyACEINOSUY', 'àçéîñöšûýÀÇÉÎÑÖŠÛÝ')


# The buttons a legend's items start with (Controls/ButtonLegend.cs), which
# stay as they are in every language.
BUTTONS = ('A', 'B', 'X', 'Y', 'LB', 'RB', 'LT', 'RT', 'START', 'BACK')


def pseudo_words(text):
    parts = re.split(r'(\{\d+[^}]*\})', text)
    return ''.join(p if PLACEHOLDER.fullmatch(p) else p.translate(ACCENTS) for p in parts)


def pseudo_text(value):
    # A legend ("A select   B back"): each item's buttons stay, its words change.
    items = value.split('   ')
    out = []
    for item in items:
        words = item.split(' ')
        buttons = []
        while words and words[0] in BUTTONS and len(words) > 1:
            buttons.append(words.pop(0))
        rest = ' '.join(words)
        # An item that's only a value put in ("{0}   LB RB sections") stays as it is.
        out.append(' '.join(buttons + [rest if PLACEHOLDER.fullmatch(rest) else '[' + pseudo_words(rest) + ']']))
    return '   '.join(out)


def pseudo(folder, code='qps'):
    strings = {}
    for name, value, _ in read_resx(ENGLISH):
        if name == 'Language.Name':
            strings[name] = 'Pseudo [%s]' % code
            continue
        # Placeholders and format strings stay as they are.
        if name.startswith('Format.'):
            strings[name] = value
            continue
        # The keyboard's letters stay letters, with some a translation adds.
        if name == 'Controls.Keyboard.Letters':
            strings[name] = value[:26] + 'ÄÖÜ' + value[26:]
            continue
        strings[name] = pseudo_text(value)
    os.makedirs(folder, exist_ok=True)
    out = os.path.join(folder, 'Strings.%s.resources' % code)
    write_resources(out, strings)
    print('Wrote %s: %d strings' % (out, len(strings)))
    # The SDK's controls too, from the runtime's English in the package, as
    # <code>-<code>: the culture Languages picks for a language without a
    # country of its own.
    for source, target in (('Microsoft.Xbox.Strings.en-us.resources', 'Microsoft.Xbox.Strings.%s-%s.resources'),):
        path = os.path.join(folder, source)
        if os.path.exists(path):
            sdk_strings = read_resources(path)
            # The letters the search keyboard (Rune) offers stay letters.
            translated = {k: (v if k.startswith('Rune_') and k.endswith('Runes') else pseudo_text(v))
                          for k, v in sdk_strings.items()}
            name = target % (code, code)
            write_resources(os.path.join(folder, name), translated)
            print('Wrote %s: %d strings' % (name, len(translated)))
    return 0


def sdk(package):
    base = os.path.join(SDK, 'base')
    os.makedirs(base, exist_ok=True)
    for source, target in (('Microsoft.Xbox.Strings.en-us.resources', 'Microsoft.Xbox.Strings.en-us.resx'),
                           ('Microsoft.Xbox.DebugStrings.resources', 'Microsoft.Xbox.DebugStrings.resx')):
        path = os.path.join(package, source)
        if not os.path.exists(path):
            print('%s is not in %s' % (source, package))
            return 1
        strings = read_resources(path)
        write_resx(os.path.join(base, target), [(k, strings[k], None) for k in sorted(strings)])
        print('Wrote %s: %d strings' % (os.path.join(base, target), len(strings)))
    return 0


def compile_resx(path, folder=None):
    name = os.path.splitext(os.path.basename(path))[0] + '.resources'
    out = os.path.join(folder or os.path.dirname(os.path.abspath(path)), name)
    strings = {key: value for key, value, _ in read_resx(path)}
    write_resources(out, strings)
    print('Wrote %s: %d strings' % (out, len(strings)))
    return 0


def dump(path):
    strings = read_resources(path)
    for key in sorted(strings):
        print('%s = %s' % (key, strings[key].replace('\n', '\\n')))
    return 0


def main(args):
    if not args:
        print(__doc__)
        return 1
    command, rest = args[0], args[1:]
    if command == 'check' and not rest:
        return check()
    if command == 'add' and len(rest) == 1:
        return add(rest[0])
    if command == 'pseudo' and len(rest) in (1, 2):
        return pseudo(*rest)
    if command == 'sdk' and len(rest) == 1:
        return sdk(rest[0])
    if command == 'compile' and len(rest) in (1, 2):
        return compile_resx(*rest)
    if command == 'dump' and len(rest) == 1:
        return dump(rest[0])
    print(__doc__)
    return 1


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
