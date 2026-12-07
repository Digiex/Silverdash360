"""MkDocs hook for the documentation site (mkdocs.yml).

The docs link to the tests, tools and other files outside docs/ with relative
paths, which work when reading them on GitHub. The site only contains docs/,
so this rewrites those links to the files on GitHub.
"""
import json
import os
import posixpath
import re

REPO = "https://github.com/Digiex/Silverdash360"
BRANCH = "master"
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

# [text](target) and [text](target#anchor), but not images or absolute URLs.
LINK = re.compile(r"(?<!!)\[([^\]]*)\]\(([^)\s#]+)(#[^)\s]*)?\)")


def on_page_markdown(markdown, page, config, files):
    page_dir = posixpath.dirname("docs/" + page.file.src_uri)

    def rewrite(match):
        text, target, anchor = match.group(1), match.group(2), match.group(3) or ""
        if re.match(r"^[a-z]+:", target) or target.startswith("/"):
            return match.group(0)
        path = posixpath.normpath(posixpath.join(page_dir, target))
        if path.startswith("docs/") or path.startswith(".."):
            return match.group(0)
        kind = "tree" if os.path.isdir(os.path.join(ROOT, path)) else "blob"
        return "[%s](%s/%s/%s/%s%s)" % (text, REPO, kind, BRANCH, path, anchor)

    return LINK.sub(rewrite, markdown)


# The readthedocs theme's words, for the pages in each language
# (mkdocs-static-i18n): its own translations leave some in English, and it
# has none for many of the docs' languages. docs_theme_words.json has each
# language's words, by the English ones.
with open(os.path.join(ROOT, "tools", "docs_theme_words.json"), encoding="utf-8") as _f:
    THEME_WORDS = json.load(_f)


def _replacements(words):
    """The theme's English in its HTML, and the language's in its place."""
    w = lambda key: words.get(key, key)
    return [
        ('placeholder="Search docs"', 'placeholder="%s"' % w("Search docs")),
        ('aria-label="Search docs"', 'aria-label="%s"' % w("Search docs")),
        ('title="Type search term here"', 'title="%s"' % w("Type search term here")),
        ("</span> Previous</a>", "</span> %s</a>" % w("Previous")),
        (">&laquo; Previous</a>", ">&laquo; %s</a>" % w("Previous")),
        (">« Previous</a>", ">« %s</a>" % w("Previous")),
        (">Next <span", ">%s <span" % w("Next")),
        (">Next &raquo;</a>", ">%s &raquo;</a>" % w("Next")),
        (">Next »</a>", ">%s »</a>" % w("Next")),
        ("> Edit on ", "> %s " % w("Edit on")),
        (">Edit on ", ">%s " % w("Edit on")),
        ('aria-label="Navigation menu"', 'aria-label="%s"' % w("Navigation menu")),
        ('aria-label="Mobile navigation menu"', 'aria-label="%s"' % w("Mobile navigation menu")),
        ("Built with <a", "%s <a" % w("Built with")),
        ("</a> using a <a", "</a> %s <a" % w("using a")),
        (">theme</a> provided by <a", ">%s</a> %s <a" % (w("theme"), w("provided by"))),
        ('aria-label="Docs"', 'aria-label="%s"' % w("Docs")),
        # The theme toggle's words (overrides/main.html).
        ('data-auto="Automatic theme"', 'data-auto="%s"' % w("Automatic theme")),
        ('data-light="Light theme"', 'data-light="%s"' % w("Light theme")),
        ('data-dark="Dark theme"', 'data-dark="%s"' % w("Dark theme")),
    ]


def on_post_page(output, page, config):
    locale = str(getattr(page.file, "locale", None) or "")
    words = THEME_WORDS.get(locale)
    if words:
        for english, translated in _replacements(words):
            output = output.replace(english, translated)
    return output


# The sitemap's language codes as the web has them (BCP 47), and English as
# the page for everyone else (x-default): mkdocs-static-i18n writes the
# site's own names, and the Chinese are zh_TW and zh_CN there.
WEB_CODES = {"zh_TW": "zh-Hant", "zh_CN": "zh-Hans"}
ENGLISH = re.compile(r'(\s*)<xhtml:link rel="alternate" hreflang="en" href="([^"]+)"/>')


def on_post_build(config):
    import gzip
    path = os.path.join(config["site_dir"], "sitemap.xml")
    if not os.path.exists(path):
        return
    with open(path, encoding="utf-8") as f:
        sitemap = f.read()
    for name, code in WEB_CODES.items():
        sitemap = sitemap.replace('hreflang="%s"' % name, 'hreflang="%s"' % code)
    if 'hreflang="x-default"' not in sitemap:
        sitemap = ENGLISH.sub(lambda m: m.group(0) + '%s<xhtml:link rel="alternate" hreflang="x-default" href="%s"/>'
                              % (m.group(1), m.group(2)), sitemap)
    with open(path, "w", encoding="utf-8") as f:
        f.write(sitemap)
    with gzip.open(path + ".gz", "wb") as f:
        f.write(sitemap.encode("utf-8"))
