#!/usr/bin/env python3
"""Makes the splash screen Silverdash360 shows itself, until the hub is ready.

    python tools/splash_levels.py [black white]

The console draws its own splash screen (SplashScreenImage.jpg) in the
full range of levels, but what Silverlight draws reaches the TV in video
levels, black at 16 and white at 235, so the same picture drawn by the
dashboard looks washed out beside it. This writes
src/Silverdash360/Assets/SplashScreenShell.png, the picture stretched from
black..white (16..235 by default) to 0..255, which App.xaml.cs shows over
the frame, so the hand-over from the console's splash doesn't show. Run it
again after SplashScreenImage.jpg changes.

Needs Pillow (pip install pillow).
"""

import os
import sys

from PIL import Image

ASSETS = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'src', 'Silverdash360', 'Assets')


def main(black=16, white=235):
    source = Image.open(os.path.join(ASSETS, 'SplashScreenImage.jpg')).convert('RGB')
    table = [max(0, min(255, round((v - black) * 255 / (white - black)))) for v in range(256)] * 3
    # PNG: a JPEG's own steps, stretched, show as bands in the dark gradient.
    out = os.path.join(ASSETS, 'SplashScreenShell.png')
    source.point(table).save(out, 'PNG', optimize=True)
    print('Wrote %s (%d..%d to 0..255), %d KB' % (os.path.normpath(out), black, white, os.path.getsize(out) // 1024))


if __name__ == '__main__':
    if len(sys.argv) not in (1, 3):
        sys.exit(__doc__)
    main(*[int(a) for a in sys.argv[1:]])
