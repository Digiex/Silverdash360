#!/usr/bin/env python3
"""Makes the font Silverdash360 shows Simplified Chinese in.

    python tools/cjk_font.py <NotoSansSC[wght].ttf>

The console's Silverlight runtime has fonts for Japanese, Korean and
Traditional Chinese (Xbox JK, Xbox TC) but not for Simplified Chinese,
whose own characters it shows as boxes. This makes one from Noto Sans SC
(github.com/google/fonts, ofl/notosanssc, SIL Open Font License 1.1):
its regular weight, cut down to the characters Strings.zh-hans.resx uses,
with Latin and punctuation, into
src/Silverdash360/Assets/Fonts/NotoSansSC-Silverdash360.ttf, which the
build puts into Silverdash360.dll. Run it again after the Simplified
Chinese strings change; tools/strings.py check says when one has a
character the font hasn't.

Needs fontTools (pip install fonttools).
"""

import os
import sys

from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
sys.path.insert(0, os.path.join(ROOT, 'tools'))
import strings  # noqa: E402

OUT = os.path.join(ROOT, 'src', 'Silverdash360', 'Assets', 'Fonts', 'NotoSansSC-Silverdash360.ttf')
SOURCE = os.path.join(strings.STRINGS, 'Strings.zh-hans.resx')

# Besides the strings' own characters: Latin, punctuation, and CJK and
# full-width punctuation, for names and what's typed.
RANGES = [(0x20, 0x7E), (0xA0, 0x17F), (0x2000, 0x206F), (0x2100, 0x214F), (0x3000, 0x303F), (0xFF00, 0xFFEF)]


def characters():
    chars = set()
    for _, value, _ in strings.read_resx(SOURCE):
        chars.update(value)
    for low, high in RANGES:
        chars.update(chr(c) for c in range(low, high + 1))
    return chars


def main(source):
    font = TTFont(source)
    if 'fvar' in font:
        font = instancer.instantiateVariableFont(font, {'wght': 400})
    # Named as the regular weight it now is (the variable font's names are
    # its default instance's, Thin).
    font['OS/2'].usWeightClass = 400
    names = font['name']
    for record in list(names.names):
        if record.nameID in (16, 17, 21, 22, 25):
            names.removeNames(nameID=record.nameID)
    for nameID, text in ((1, 'Noto Sans SC'), (2, 'Regular'), (3, 'NotoSansSC-Regular-Silverdash360'),
                         (4, 'Noto Sans SC Regular'), (6, 'NotoSansSC-Regular')):
        names.setName(text, nameID, 3, 1, 0x409)
        names.setName(text, nameID, 1, 0, 0)
    chars = characters()
    options = subset.Options()
    options.layout_features = ['*']
    options.name_IDs = ['*']
    options.notdef_outline = True
    subsetter = subset.Subsetter(options)
    subsetter.populate(unicodes=[ord(c) for c in chars])
    subsetter.subset(font)
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    font.save(OUT)
    cmap = font.getBestCmap()
    used = set(c for _, v, _ in strings.read_resx(SOURCE) for c in v if ord(c) > 0x2FFF)
    missing = sorted(c for c in used if ord(c) not in cmap)
    print('Wrote %s: %d characters, %d KB; %d of the strings\' CJK characters, %d missing %s' % (
        OUT, len(cmap), os.path.getsize(OUT) // 1024, len(used), len(missing), ''.join(missing)))


if __name__ == '__main__':
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
