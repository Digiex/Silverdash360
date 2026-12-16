#!/usr/bin/env python3
"""Makes the fonts Silverdash360 on Avalonia shows its text in.

    python tools/avalonia_fonts.py <folder>

The folder holds the fonts they're made from, each under the SIL Open Font
License 1.1:

    NotoSans.ttf              Noto Sans, NotoSans[wdth,wght].ttf (github.com/google/fonts, ofl/notosans)
    NotoSansSC.ttf            Noto Sans SC, NotoSansSC[wght].ttf (ofl/notosanssc)
    NotoSansTC.ttf            Noto Sans TC, NotoSansTC[wght].ttf (ofl/notosanstc)
    NotoSansJP.ttf            Noto Sans JP (ofl/notosansjp)
    NotoSansKR.ttf            Noto Sans KR (ofl/notosanskr)

Silverlight on the console draws text in the runtime's fonts (Segoe Xbox,
Xbox JK, Xbox TC); on Avalonia the app brings its own, into
src/Silverdash360/Assets/Fonts/Avalonia/, which Silverdash360.csproj
puts into the app's Fonts folder and Program.UseFonts hands to Avalonia:

    NotoSans-Regular.ttf, NotoSans-Bold.ttf
        Noto Sans's regular and bold weights, a little narrowed (WIDTH), cut to Latin (Basic, Latin-1,
        Extended-A and -B, Extended Additional), Greek, Cyrillic, punctuation, currency and the
        symbols the strings use. Every language's text starts here.
    NotoSansSymbols-Avalonia.ttf
        Symbols such as arrows, circled numbers, Roman numerals, stars and notes (SYMBOLS), from Noto Sans JP: small,
        so that one in a name doesn't have a CJK font read.
    NotoSansSC-Avalonia.ttf, NotoSansTC-Avalonia.ttf, NotoSansJP-Avalonia.ttf, NotoSansKR-Avalonia.ttf
        The Noto Sans CJK fonts' regular weight, cut to the characters the
        strings of their languages and the code use, CJK punctuation, and the
        characters most text uses, for the names of games and files:
        GB 2312's first level (3,755 hanzi), Big5's common characters
        (5,401 hanzi, for Traditional Chinese), JIS X 0208's first level
        (2,965 kanji) and the kana, and KS X 1001's 2,350 hangul. Text in
        rarer characters shows boxes. They're read when a text first needs
        them, not as the app starts.

Bold text in the CJK fonts is made bold by Avalonia. Run it again after the
strings change; it says which characters the strings use that no font has.

Needs fontTools (pip install fonttools).
"""

import glob
import io
import os
import re
import sys

from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
sys.path.insert(0, os.path.join(ROOT, 'tools'))
import strings  # noqa: E402

OUT = os.path.join(ROOT, 'src', 'Silverdash360', 'Assets', 'Fonts', 'Avalonia')
SOURCES = [os.path.join(ROOT, 'src', 'Silverdash360')]

# With Latin Extended Additional, which Vietnamese needs.
LATIN = [(0x20, 0x7E), (0xA0, 0x24F), (0x1E00, 0x1EFF), (0x2000, 0x206F), (0x20A0, 0x20CF), (0x2100, 0x214F)]
# Symbols the names of games and files use: number forms, arrows, mathematics, enclosed numbers, box drawing,
# geometric shapes, and stars, suits and notes. Noto Sans has none; Noto Sans JP has the ones JIS and Adobe-Japan1 do.
SYMBOLS = [(0x2150, 0x218F), (0x2190, 0x21FF), (0x2200, 0x22FF), (0x2300, 0x23FF), (0x2460, 0x24FF), (0x2500, 0x257F),
           (0x2580, 0x259F), (0x25A0, 0x25FF), (0x2600, 0x26FF), (0x2700, 0x27BF)]
GREEK_CYRILLIC = [(0x300, 0x36F), (0x370, 0x3FF), (0x400, 0x52F)]
CJK_PUNCTUATION = [(0x3000, 0x303F), (0xFF00, 0xFFEF)]
# Noto Sans's width axis: at 92.5 its letters take Segoe's (and Selawik's) widths, which the layout was made for;
# at 100 the hub's section names ran wider than the screen.
WIDTH = 92.5
KANA = [(0x3040, 0x30FF), (0x31F0, 0x31FF)]


def chars_in(ranges):
    return set(chr(c) for low, high in ranges for c in range(low, high + 1))


def two_byte(codec, rows):
    """The characters an EUC-coded set has in the given rows (GB 2312, JIS X 0208, KS X 1001)."""
    chars = set()
    for row in rows:
        for cell in range(0xA1, 0xFF):
            try:
                chars.add(bytes([row, cell]).decode(codec))
            except UnicodeDecodeError:
                pass
    return chars


def wide(chars):
    """Those past the symbols: Greek, Cyrillic and the symbols come from the fonts before."""
    return set(c for c in chars if ord(c) >= 0x2E80)


def big5_common():
    """Big5's common characters, its lead bytes A4 to C6 (5,401 hanzi, as Traditional Chinese text uses them)."""
    chars = set()
    for lead in range(0xA4, 0xC7):
        for trail in list(range(0x40, 0x7F)) + list(range(0xA1, 0xFF)):
            try:
                chars.add(bytes([lead, trail]).decode('big5'))
            except UnicodeDecodeError:
                pass
    return chars


def strings_of(*languages):
    """The characters the string tables of the languages use; all of them when none are given."""
    chars = set()
    for path in glob.glob(os.path.join(strings.STRINGS, 'Strings*.resx')):
        language = os.path.basename(path)[len('Strings'):-len('.resx')].strip('.') or 'en'
        if not languages or language in languages:
            for _, value, _ in strings.read_resx(path):
                chars.update(c for c in value if not c.isspace())
    return chars


def code_chars():
    """The characters past ASCII in the code and XAML: language names in their own script, search's letter tables."""
    chars = set()
    for source in SOURCES:
        for path in glob.glob(os.path.join(source, '**', '*.*'), recursive=True):
            if re.search(r'[\\/](bin|obj)[\\/]', path) or not path.endswith(('.cs', '.xaml', '.axaml')):
                continue
            with io.open(path, encoding='utf-8', errors='ignore') as f:
                chars.update(c for c in f.read() if ord(c) > 0x7E and c != '﻿')
    return chars


def cut(source, out, family, style, chars, axes=None):
    font = TTFont(source)
    if 'fvar' in font:
        font = instancer.instantiateVariableFont(font, axes or {'wght': 400})
    has = font.getBestCmap()
    wanted = sorted(ord(c) for c in chars if ord(c) in has)
    bold = style == 'Bold'
    os2 = font['OS/2']
    os2.usWeightClass = 700 if bold else 400
    # Normal width, whatever the axis made it: Avalonia matches the width a text asks for (normal), and a font of
    # another width it only finds by its nearest match, which took the bold.
    os2.usWidthClass = 5
    os2.fsSelection = (os2.fsSelection & ~0x61) | (0x20 if bold else 0x40)
    font['head'].macStyle = 1 if bold else 0
    names = font['name']
    for record in list(names.names):
        if record.nameID in (16, 17, 21, 22, 25):
            names.removeNames(nameID=record.nameID)
    postscript = family.replace(' ', '') + '-' + style
    for nameID, text in ((1, family), (2, style), (3, postscript + '-Silverdash360'), (4, family + ' ' + style),
                         (6, postscript)):
        names.setName(text, nameID, 3, 1, 0x409)
        names.setName(text, nameID, 1, 0, 0)
    options = subset.Options()
    options.layout_features = ['*']
    options.name_IDs = ['*']
    options.notdef_outline = True
    subsetter = subset.Subsetter(options)
    subsetter.populate(unicodes=wanted)
    subsetter.subset(font)
    path = os.path.join(OUT, out)
    font.save(path)
    print('%-32s %-20s %6d characters %6d KB' % (out, family + ' ' + style, len(wanted), os.path.getsize(path) // 1024))
    return set(chr(c) for c in font.getBestCmap())


def main(folder):
    def source(name):
        path = os.path.join(folder, name)
        if not os.path.exists(path):
            sys.exit('No %s in %s' % (name, folder))
        return path

    os.makedirs(OUT, exist_ok=True)
    used = strings_of() | code_chars()
    covered = set()
    # Latin, Greek and Cyrillic, in both weights.
    western = chars_in(LATIN) | chars_in(GREEK_CYRILLIC) | set(c for c in used if ord(c) < 0x2E80)
    covered |= cut(source('NotoSans.ttf'), 'NotoSans-Regular.ttf', 'Noto Sans', 'Regular', western,
                   {'wght': 400, 'wdth': WIDTH})
    covered |= cut(source('NotoSans.ttf'), 'NotoSans-Bold.ttf', 'Noto Sans', 'Bold', western,
                   {'wght': 700, 'wdth': WIDTH})
    covered |= cut(source('NotoSansJP.ttf'), 'NotoSansSymbols-Avalonia.ttf', 'Noto Sans JP Symbols', 'Regular',
                   chars_in(SYMBOLS))
    # Each CJK font has its languages' strings; all of them, the code's (the languages' names).
    code = set(c for c in code_chars() if ord(c) >= 0x2E80)

    def cjk(*languages):
        return set(c for c in strings_of(*languages) if ord(c) >= 0x2E80) | code | chars_in(CJK_PUNCTUATION)

    covered |= cut(source('NotoSansSC.ttf'), 'NotoSansSC-Avalonia.ttf', 'Noto Sans SC', 'Regular',
                   cjk('zh-hans') | two_byte('gb2312', range(0xB0, 0xD8)))
    # Traditional Chinese in its own shapes, first for zh-hant (0.5.0 had the runtime's Xbox TC font).
    covered |= cut(source('NotoSansTC.ttf'), 'NotoSansTC-Avalonia.ttf', 'Noto Sans TC', 'Regular',
                   cjk('zh-hant') | big5_common())
    covered |= cut(source('NotoSansJP.ttf'), 'NotoSansJP-Avalonia.ttf', 'Noto Sans JP', 'Regular',
                   cjk('ja') | chars_in(KANA) | two_byte('euc_jp', range(0xB0, 0xD0)) | wide(two_byte('euc_jp', range(0xA1, 0xA9))))
    covered |= cut(source('NotoSansKR.ttf'), 'NotoSansKR-Avalonia.ttf', 'Noto Sans KR', 'Regular',
                   cjk('ko') | two_byte('euc_kr', range(0xB0, 0xC9)) | wide(two_byte('euc_kr', range(0xA1, 0xAD))))
    missing = sorted(c for c in used if c not in covered and not c.isspace() and ord(c) >= 0x20)
    print('%d characters the strings and code use; %d in no font %s' % (
        len(used), len(missing), ' '.join('U+%04X' % ord(c) for c in missing)))


if __name__ == '__main__':
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
