"""MkDocs hook for the documentation site (mkdocs.yml).

The docs link to the tests, tools and other files outside docs/ with relative
paths, which work when reading them on GitHub. The site only contains docs/,
so this rewrites those links to the files on GitHub.
"""
import json
import os
import posixpath
import re
import sys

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


# The site's words in each language, as w in the templates (theme/): the design's, shared with the store's page
# (tools/site_words.py), and those of the docs alone, from docs_theme_words.json by the English ones.
sys.path.insert(0, os.path.join(ROOT, "tools"))
import site_words  # noqa: E402

with open(os.path.join(ROOT, "tools", "docs_theme_words.json"), encoding="utf-8") as _f:
    THEME_WORDS = json.load(_f)


def _words(locale):
    own = THEME_WORDS.get(locale, {})
    return dict(site_words.words(locale if locale in site_words.WORDS else "en"),
                search_docs=own.get("Search docs", "Search docs"), previous=own.get("Previous", "Previous"),
                next=own.get("Next", "Next"), edit=own.get("Edit on", "Edit on"),
                no_results=own.get("No results found", "No results found"))


def on_env(env, config, files):
    # The page with no language of its own (404.html).
    env.globals["w"] = _words("en")
    return env


def on_page_context(context, page, config, nav):
    context["w"] = _words(str(getattr(page.file, "locale", None) or "en"))
    if _is_home(page):
        def named(name):
            return next(p for p in nav.pages if p.file.src_uri.split(".")[0] == name)
        page.home.update(pc=named("pc"), help=named("getting-around"), store=named("store").title)
    return context


def _is_home(page):
    return page.file.src_uri.split(".")[0] == "index"


# The home page's Markdown reads well on GitHub too: a title, what Silverdash360 is, a table of pictures over their
# captions, then the text. The template shows the parts each in its place: the games shelf in the first tile, the other
# pictures in a grid, and the text under them.
def on_page_content(html, page, config, files):
    if not _is_home(page):
        # A wide table scrolls on its own.
        return html.replace("<table>", '<div class="scroll"><table>').replace("</table>", "</table></div>")
    table = re.search(r"<table>.*?</table>", html, re.S)
    lead = re.search(r"<p>(.*?)</p>", html, re.S)
    cells = re.findall(r"<td[^>]*>(.*?)</td>", table.group(0), re.S)
    shots, big = [], ""
    for i in range(0, len(cells), 4):
        for picture, caption in zip(cells[i:i + 2], cells[i + 2:i + 4]):
            if "games-covers" in picture:
                big = picture
            else:
                shots.append("<figure>%s<figcaption>%s</figcaption></figure>" % (picture, caption))
    if not big or len(shots) < 3:
        raise ValueError("%s: its table of pictures isn't as the home page shows it" % page.file.src_uri)
    page.home = {"lead": lead.group(1), "big": big, "shots": "".join(shots)}
    return html[table.end():]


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
