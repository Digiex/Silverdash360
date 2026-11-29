#!/usr/bin/env python3
"""Puts a translation review's screenshots side by side in one page.

    python tools/review_sheet.py <review folder>

The folder is what tools/Screenshots.ps1 -Review writes: a folder per
language (en, es, fi...) of screenshots (docs_screenshots.py --review) and
their clipped.json, the texts cut off on each screen. index.html in it has
a row per screen and a column per language, English first, with the texts
that don't fit listed under each picture, and a summary of them at the top.
"""

import html
import json
import os
import re
import sys


def main(folder):
    languages = sorted((d for d in os.listdir(folder) if os.path.isdir(os.path.join(folder, d))),
                       key=lambda d: (d != 'en', d))
    screens, clipped = [], {}
    for language in languages:
        path = os.path.join(folder, language, 'clipped.json')
        if os.path.exists(path):
            with open(path, encoding='utf-8') as f:
                clipped[language] = json.load(f)['screens']
        for name in sorted(os.listdir(os.path.join(folder, language))):
            match = re.match(r'(.+?)(?:\.[a-z]{2}(?:-[a-z]+)?)?\.png$', name)
            if match and match.group(1) not in screens:
                screens.append(match.group(1))

    def image(language, screen):
        for name in (screen + '.png', '%s.%s.png' % (screen, language)):
            if os.path.exists(os.path.join(folder, language, name)):
                return '%s/%s' % (language, name)
        return None

    out = ['<!doctype html><meta charset="utf-8"><title>Translation review</title>',
           '<style>body{font-family:Segoe UI,sans-serif;margin:16px;background:#1b1f24;color:#ddd}'
           'table{border-collapse:collapse}td,th{vertical-align:top;padding:6px;border:1px solid #333}'
           'img{width:320px;display:block}a{color:#8cf}.cut{color:#f88;font-size:12px;max-width:320px}'
           'th{position:sticky;top:0;background:#1b1f24}h2{margin-top:24px}</style>',
           '<h1>Translation review</h1>']
    # The summary: every text cut off, by language.
    out.append('<h2>Texts that don\'t fit</h2><ul>')
    for language in languages:
        items = [(screen, item) for screen, cut in clipped.get(language, {}).items() for item in cut]
        out.append('<li><b>%s</b>: %d' % (language, len(items)))
        if items:
            out.append('<ul>')
            for screen, item in items:
                out.append('<li>%s: %s <i>(%s)</i>, %d of %d px</li>' % (
                    html.escape(screen), html.escape(item['text']), html.escape(', '.join(item['keys'] or ['?'])),
                    item['wants'], item['room']))
            out.append('</ul>')
        out.append('</li>')
    out.append('</ul><table><tr><th>screen</th>%s</tr>' % ''.join('<th>%s</th>' % l for l in languages))
    for screen in screens:
        out.append('<tr><th>%s</th>' % html.escape(screen))
        for language in languages:
            src = image(language, screen)
            cell = '<a href="%s"><img src="%s" loading="lazy"></a>' % (src, src) if src else '<i>none</i>'
            for item in clipped.get(language, {}).get(screen, []):
                cell += '<div class="cut">cut: %s <i>(%s)</i> %d/%d px</div>' % (
                    html.escape(item['text']), html.escape(', '.join(item['keys'] or ['?'])), item['wants'], item['room'])
            out.append('<td>%s</td>' % cell)
        out.append('</tr>')
    out.append('</table>')
    path = os.path.join(folder, 'index.html')
    with open(path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(out))
    total = sum(len(cut) for screens_cut in clipped.values() for cut in screens_cut.values())
    print('%s: %d screens in %d languages, %d texts cut off' % (path, len(screens), len(languages), total))


if __name__ == '__main__':
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(sys.argv[1])
