"""MkDocs hook for the documentation site (mkdocs.yml).

The docs link to the tests, tools and other files outside docs/ with relative
paths, which work when reading them on GitHub. The site only contains docs/,
so this rewrites those links to the files on GitHub.
"""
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


# The readthedocs theme's words its own Spanish and Portuguese translations
# leave in English, for the pages in those languages (mkdocs-static-i18n).
THEME_WORDS = {
    "es": [
        ('placeholder="Search docs"', 'placeholder="Buscar en la documentación"'),
        ('aria-label="Search docs"', 'aria-label="Buscar en la documentación"'),
        ('title="Type search term here"', 'title="Escriba lo que busca"'),
        ("</span> Previous</a>", "</span> Anterior</a>"),
        (">&laquo; Previous</a>", ">&laquo; Anterior</a>"),
        (">« Previous</a>", ">« Anterior</a>"),
        (">Next <span", ">Siguiente <span"),
        (">Next &raquo;</a>", ">Siguiente &raquo;</a>"),
        (">Next »</a>", ">Siguiente »</a>"),
        ("> Edit on ", "> Editar en "),
        (">Edit on ", ">Editar en "),
        ('aria-label="Navigation menu"', 'aria-label="Menú de navegación"'),
        ('aria-label="Mobile navigation menu"', 'aria-label="Menú de navegación móvil"'),
        ("Built with <a", "Hecho con <a"),
        ("</a> using a <a", "</a> con un <a"),
        (">theme</a> provided by <a", ">tema</a> de <a"),
    ],
    "pt": [
        ('placeholder="Search docs"', 'placeholder="Pesquisar na documentação"'),
        ('aria-label="Search docs"', 'aria-label="Pesquisar na documentação"'),
        ('title="Type search term here"', 'title="Digite o que procura"'),
        ("</span> Previous</a>", "</span> Anterior</a>"),
        (">&laquo; Previous</a>", ">&laquo; Anterior</a>"),
        (">« Previous</a>", ">« Anterior</a>"),
        (">Next <span", ">Próximo <span"),
        (">Next &raquo;</a>", ">Próximo &raquo;</a>"),
        (">Next »</a>", ">Próximo »</a>"),
        ("> Edit on ", "> Editar no "),
        (">Edit on ", ">Editar no "),
        ('aria-label="Navigation menu"', 'aria-label="Menu de navegação"'),
        ('aria-label="Mobile navigation menu"', 'aria-label="Menu de navegação móvel"'),
        ("Built with <a", "Feito com <a"),
        ("</a> using a <a", "</a> usando um <a"),
        (">theme</a> provided by <a", ">tema</a> fornecido por <a"),
    ],
}


def on_post_page(output, page, config):
    locale = getattr(page.file, "locale", None) or (config.get("theme") or {}).get("locale")
    locale = str(locale or "").split("_")[0]
    for english, translated in THEME_WORDS.get(locale, []):
        output = output.replace(english, translated)
    return output
