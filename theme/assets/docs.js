// The docs' own behaviour: the language picked, the search's results, and the store's items on the home page.
(function () {
  "use strict";
  // The language picked is remembered, so English pages go to it from then on, and the store's page is in it.
  var pick = document.querySelector("[data-language]");
  if (pick) {
    pick.addEventListener("change", function () {
      try { localStorage.setItem("silverdash360-language", pick.options[pick.selectedIndex].dataset.locale); } catch (e) { /* not kept */ }
      location.href = pick.value;
    });
  }

  // On a phone the list of pages is closed until it's asked for.
  var side = document.querySelector(".side details");
  if (side && matchMedia("(max-width: 760px)").matches) { side.open = false; }

  // X on the home page, which has no search box: the docs' search, on the first page.
  var search = document.querySelector("[data-search]");
  if (search) {
    if (location.hash === "#search") { search.focus(); }
    document.addEventListener("keydown", function (e) { if (e.key === "Escape" && search.value) { search.value = ""; clear(); search.focus(); } });
    document.addEventListener("click", function (e) { if (!e.target.closest(".find")) { clear(); } });
  } else {
    document.querySelector("[data-do=search]").addEventListener("click", function () {
      var docs = document.querySelectorAll(".sections a")[2];
      location.href = docs.href.split("#")[0] + "#search";
    });
  }
  function clear() { document.getElementById("mkdocs-search-results").textContent = ""; }
  // The index has every language's pages: only this one's are shown (MkDocs' search/main.js calls this).
  if (search) {
    window.displayResults = function (results) {
      var box = document.getElementById("mkdocs-search-results"), mine = site_words.locale;
      clear();
      if (search.value.trim().length < min_search_length + 1) { return; }
      results = results.filter(function (r) {
        var first = /^([a-z]{2}(?:_[A-Z]{2})?)\//.exec(r.location);
        return (first ? first[1] : "en") === mine;
      }).slice(0, 12);
      results.forEach(function (r) { box.insertAdjacentHTML("beforeend", formatResult(r.location, r.title, r.summary)); });
      if (!results.length) { var p = document.createElement("p"); p.textContent = site_words.none; box.appendChild(p); }
    };
  }

  // Some of the store's items on the home page, those with a picture. Without the store, the row isn't there.
  var row = document.getElementById("in-store");
  if (!row || !window.fetch) { return; }
  var hues = ["#7a4038", "#5d3f7a", "#3d6b3a", "#2f5f86", "#7a5a2e", "#2f6f6a", "#7a3a5c", "#4b5560"];
  function make(tag, name, text) { var el = document.createElement(tag); if (name) { el.className = name; } if (text) { el.textContent = text; } return el; }
  fetch(site_words.index).then(function (r) { return r.json(); }).then(function (index) {
    var list = row.querySelector(".covers");
    index.apps.filter(function (a) { return (a.screenshots || []).length || a.icon; }).slice(0, 6).forEach(function (a) {
      var link = make("a", "cover"), strip = make("span", "strip " + a.platform), art = make("span", "art"), under = make("span", "under"),
          image = make("img"), shot = (a.screenshots || [])[0], hash = 7;
      link.href = site_words.store + "#" + encodeURIComponent(a.id);
      if (a.platform !== "windows") { strip.appendChild(make("span", "", "Xbox 360")); }
      if (a.platform !== "xbox360") { strip.appendChild(make("span", "", "Windows")); }
      Array.from(a.name).forEach(function (c) { hash = (hash * 31 + c.codePointAt(0)) >>> 0; });
      art.style.setProperty("--hue", hues[hash % hues.length]);
      image.src = shot || a.icon; image.alt = ""; image.loading = "lazy"; if (!shot) { image.className = "icon"; }
      art.appendChild(image);
      under.appendChild(make("b", "", a.name)); under.appendChild(make("small", "", a.author));
      link.append(strip, art, under);
      list.appendChild(make("li")).appendChild(link);
    });
    row.hidden = !list.children.length;
  }).catch(function () { /* the row stays hidden */ });
})();
