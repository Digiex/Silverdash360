# The website's theme

The docs (`docs/`, `mkdocs.yml`) and the [store's page](https://digiex.github.io/Silverdash360-Store/) have one design,
the dashboard's own. Its shared parts are here:

- `assets/site.css`: the colours, the sections across the top, the covers, the footer and the button legend.
- `assets/site.js`: the legend's buttons, and Xbox controllers in the browser.
- `../tools/site_words.py`: the design's words in every language. Most are the dashboard's own strings.

After changing any of them, copy them to the store's repository and commit there too:

```
python tools/site_words.py ../Silverdash360-Store
```

The rest is the docs' alone: `base.html` (the frame), `main.html` (the home page and the others), `404.html`,
`assets/docs.css` and `assets/docs.js`. `tools/mkdocs_hooks.py` takes the home page's parts out of `docs/index.md`: its
first paragraph, its table of pictures and the text after it. The store's own are in its repository's `store/web` and
`store/web.py`.

A new language for the site needs its words in `tools/site_words.py` and `tools/docs_theme_words.json`, its entry in
`mkdocs.yml`, and one in the store's `store/web.py`.
