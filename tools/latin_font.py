#!/usr/bin/env python3
"""Makes the font for the Latin letters the console's own font hasn't.

    python tools/latin_font.py <selawk.ttf>

The console's Silverlight runtime shows text in Segoe Xbox, which has no
Turkish ğ, Ğ or İ (nor some other Latin Extended-A letters), so they'd be
boxes. This makes a font of just those letters from Selawik
(github.com/microsoft/Selawik, SIL Open Font License 1.1), which is drawn
to Segoe's metrics: its regular weight, cut down to the Latin Extended-A
letters Segoe Xbox Regular hasn't, into
src/Silverdash360/Assets/Fonts/Silverdash360Latin.ttf, which the build puts
into Silverdash360.dll and Core/Languages.cs puts after Segoe Xbox for the
languages that need it. Selawik is a Reserved Font Name, so the cut-down
font is named Silverdash360 Latin. tools/strings.py check says when a
language has a letter none of its fonts has.

Needs fontTools (pip install fonttools) and a build or the SDK (for Segoe Xbox).
"""

import os
import sys

from fontTools import subset
from fontTools.ttLib import TTFont

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
sys.path.insert(0, os.path.join(ROOT, 'tools'))
import strings  # noqa: E402

OUT = os.path.join(ROOT, 'src', 'Silverdash360', 'Assets', 'Fonts', 'Silverdash360Latin.ttf')
NAME = 'Silverdash360 Latin'

# Latin-1 Supplement, Latin Extended-A and the punctuation Segoe Xbox may lack.
RANGES = [(0xA0, 0x17F), (0x2000, 0x206F)]


def main(source):
    place = strings.runtime_fonts()
    if not place:
        sys.exit("The runtime's fonts weren't found: build first")
    segoe = TTFont(os.path.join(place, strings.RUNTIME_FONTS['segoe']), lazy=True).getBestCmap()
    font = TTFont(source)
    has = font.getBestCmap()
    wanted = set(c for low, high in RANGES for c in range(low, high + 1) if c not in segoe and c in has)
    names = font['name']
    for record in list(names.names):
        if record.nameID in (16, 17, 21, 22, 25):
            names.removeNames(nameID=record.nameID)
    for nameID, text in ((1, NAME), (2, 'Regular'), (3, 'Silverdash360Latin-Regular'),
                         (4, NAME + ' Regular'), (6, 'Silverdash360Latin-Regular')):
        names.setName(text, nameID, 3, 1, 0x409)
        names.setName(text, nameID, 1, 0, 0)
    options = subset.Options()
    options.layout_features = ['*']
    options.name_IDs = ['*']
    options.notdef_outline = True
    subsetter = subset.Subsetter(options)
    subsetter.populate(unicodes=sorted(wanted))
    subsetter.subset(font)
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    font.save(OUT)
    print('Wrote %s: %d characters (%s), %d KB' % (OUT, len(wanted), ''.join(chr(c) for c in sorted(wanted)),
                                                   os.path.getsize(OUT) // 1024))


if __name__ == '__main__':
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
