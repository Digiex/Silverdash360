"""The words of the website's design, shared by the docs (theme/) and the store's page.

    python tools/site_words.py <Silverdash360-Store>

copies the shared files (theme/assets/site.css, site.js and the icon) and the words into the store repository's
store/web, which its page is made from. Run it after changing any of them.

The words are the dashboard's own where it has them (src/Silverdash360/Strings), and the rest are WORDS below, in the
order of KEYS: English, then every language of the docs. words(locale) gives a language's, with English for any it
lacks.
"""
import json
import os
import re
import shutil
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

KEYS = ('make_app', 'on_page', 'get_xbox', 'get_windows', 'any_platform', 'everything', 'every_source',
        'pictures_first', 'by_name', 'by_size', 'lead', 'more', 'none', 'close', 'add_app', 'platform', 'category',
        'sort', 'size')

WORDS = {
    'en': ('make an app', 'On this page', 'Get it for the Xbox 360', 'Get it for Windows', 'Any platform',
           'Everything', 'Every source', 'With pictures first', 'By name', 'By size',
           'Homebrew from its developers. Install it from the store section of Silverdash360, on the console or a PC.',
           'Show more', 'Nothing matches. Try another platform, or clear the search.', 'Close', 'Add your own app',
           'Platform', 'Category', 'Sort', 'Size'),
    'es': ('crear una app', 'En esta página', 'Obtener para Xbox 360', 'Obtener para Windows', 'Cualquier plataforma',
           'Todo', 'Todas las fuentes', 'Primero con imagen', 'Por nombre', 'Por tamaño',
           'Homebrew de sus desarrolladores. Instálalo desde la sección tienda de Silverdash360, en la consola o en una PC.',
           'Mostrar más', 'No hay resultados. Prueba otra plataforma o borra la búsqueda.', 'Cerrar', 'Agrega tu app',
           'Plataforma', 'Categoría', 'Ordenar', 'Tamaño'),
    'pt': ('criar um app', 'Nesta página', 'Obter para Xbox 360', 'Obter para Windows', 'Qualquer plataforma',
           'Tudo', 'Todas as fontes', 'Com imagem primeiro', 'Por nome', 'Por tamanho',
           'Homebrew direto dos desenvolvedores. Instale pela seção loja do Silverdash360, no console ou em um PC.',
           'Mostrar mais', 'Nada encontrado. Tente outra plataforma ou limpe a pesquisa.', 'Fechar',
           'Adicione seu app', 'Plataforma', 'Categoria', 'Ordenar', 'Tamanho'),
    'de': ('App entwickeln', 'Auf dieser Seite', 'Für die Xbox 360 holen', 'Für Windows holen', 'Jede Plattform',
           'Alles', 'Alle Quellen', 'Mit Bild zuerst', 'Nach Name', 'Nach Größe',
           'Homebrew von den Entwicklern selbst. Installiert wird es im Store-Bereich von Silverdash360, auf der Konsole oder einem PC.',
           'Mehr anzeigen', 'Nichts gefunden. Versuchen Sie eine andere Plattform oder leeren Sie die Suche.',
           'Schließen', 'Eigene App hinzufügen', 'Plattform', 'Kategorie', 'Sortieren', 'Größe'),
    'nl': ('een app maken', 'Op deze pagina', 'Download voor Xbox 360', 'Download voor Windows', 'Elk platform',
           'Alles', 'Alle bronnen', 'Met afbeelding eerst', 'Op naam', 'Op grootte',
           'Homebrew van de ontwikkelaars zelf. Installeer het via de winkel in Silverdash360, op de console of een pc.',
           'Meer tonen', 'Niets gevonden. Probeer een ander platform of wis de zoekopdracht.', 'Sluiten',
           'Voeg je eigen app toe', 'Platform', 'Categorie', 'Sorteren', 'Grootte'),
    'fr': ('créer une app', 'Sur cette page', 'Télécharger pour Xbox 360', 'Télécharger pour Windows',
           'Toutes les plateformes', 'Tout', 'Toutes les sources', 'Avec image d’abord', 'Par nom', 'Par taille',
           'Du homebrew proposé par ses développeurs. Installez-le depuis la section boutique de Silverdash360, sur la console ou un PC.',
           'Afficher plus', 'Aucun résultat. Essayez une autre plateforme ou effacez la recherche.', 'Fermer',
           'Ajouter votre app', 'Plateforme', 'Catégorie', 'Trier', 'Taille'),
    'it': ('crea un’app', 'In questa pagina', 'Scarica per Xbox 360', 'Scarica per Windows', 'Qualsiasi piattaforma',
           'Tutto', 'Tutte le fonti', 'Prima con immagine', 'Per nome', 'Per dimensione',
           'Homebrew direttamente dagli sviluppatori. Si installa dalla sezione negozio di Silverdash360, sulla console o su un PC.',
           'Mostra altro', 'Nessun risultato. Prova un’altra piattaforma o cancella la ricerca.', 'Chiudi',
           'Aggiungi la tua app', 'Piattaforma', 'Categoria', 'Ordina', 'Dimensione'),
    'ja': ('アプリを作る', 'このページの内容', 'Xbox 360 版を入手', 'Windows 版を入手', 'すべてのプラットフォーム',
           'すべて', 'すべての提供元', '画像のあるものから', '名前順', 'サイズ順',
           '開発者が公開している Homebrew です。本体または PC の Silverdash360 のストア セクションからインストールできます。',
           'さらに表示', '見つかりませんでした。別のプラットフォームを選ぶか、検索をクリアしてください。', '閉じる',
           '自分のアプリを追加', 'プラットフォーム', 'カテゴリ', '並べ替え', 'サイズ'),
    'ko': ('앱 만들기', '이 페이지의 내용', 'Xbox 360용 받기', 'Windows용 받기', '모든 플랫폼', '전체', '모든 출처',
           '이미지 있는 항목 먼저', '이름순', '크기순',
           '개발자가 직접 공개한 홈브루입니다. 본체나 PC의 Silverdash360 스토어 섹션에서 설치하세요.', '더 보기',
           '결과가 없습니다. 다른 플랫폼을 선택하거나 검색어를 지워 보세요.', '닫기', '내 앱 추가', '플랫폼', '범주',
           '정렬', '크기'),
    'zh_TW': ('製作應用程式', '本頁內容', '取得 Xbox 360 版', '取得 Windows 版', '所有平台', '全部', '所有來源',
              '有圖片的優先', '依名稱', '依大小',
              '由開發者直接提供的自製軟體。請在主機或 PC 上，從 Silverdash360 的商店區段安裝。', '顯示更多',
              '沒有符合的項目。請試試其他平台，或清除搜尋。', '關閉', '新增你的應用程式', '平台', '類別', '排序', '大小'),
    'zh_CN': ('制作应用', '本页内容', '获取 Xbox 360 版', '获取 Windows 版', '所有平台', '全部', '所有来源',
              '有图片的优先', '按名称', '按大小',
              '由开发者直接提供的自制软件。请在主机或 PC 上，从 Silverdash360 的商店部分安装。', '显示更多',
              '没有匹配的项目。请尝试其他平台，或清除搜索。', '关闭', '添加你的应用', '平台', '类别', '排序', '大小'),
    'pl': ('stwórz aplikację', 'Na tej stronie', 'Pobierz na Xbox 360', 'Pobierz na Windows', 'Dowolna platforma',
           'Wszystko', 'Wszystkie źródła', 'Najpierw z obrazem', 'Według nazwy', 'Według rozmiaru',
           'Homebrew prosto od twórców. Zainstalujesz je w sekcji sklepu w Silverdash360, na konsoli lub komputerze PC.',
           'Pokaż więcej', 'Brak wyników. Wybierz inną platformę lub wyczyść wyszukiwanie.', 'Zamknij',
           'Dodaj swoją aplikację', 'Platforma', 'Kategoria', 'Sortuj', 'Rozmiar'),
    'ru': ('создать приложение', 'На этой странице', 'Скачать для Xbox 360', 'Скачать для Windows', 'Любая платформа',
           'Все', 'Все источники', 'Сначала с картинками', 'По названию', 'По размеру',
           'Homebrew от самих разработчиков. Устанавливайте его из раздела магазина в Silverdash360, на консоли или ПК.',
           'Показать ещё', 'Ничего не найдено. Выберите другую платформу или очистите поиск.', 'Закрыть',
           'Добавить своё приложение', 'Платформа', 'Категория', 'Сортировка', 'Размер'),
    'sv': ('gör en app', 'På den här sidan', 'Hämta för Xbox 360', 'Hämta för Windows', 'Alla plattformar', 'Allt',
           'Alla källor', 'Med bild först', 'Efter namn', 'Efter storlek',
           'Homebrew direkt från utvecklarna. Installera det från butiken i Silverdash360, på konsolen eller en dator.',
           'Visa fler', 'Inget matchar. Prova en annan plattform eller rensa sökningen.', 'Stäng',
           'Lägg till din egen app', 'Plattform', 'Kategori', 'Sortera', 'Storlek'),
    'nb': ('lag en app', 'På denne siden', 'Hent for Xbox 360', 'Hent for Windows', 'Alle plattformer', 'Alt',
           'Alle kilder', 'Med bilde først', 'Etter navn', 'Etter størrelse',
           'Homebrew rett fra utviklerne. Installer det fra butikken i Silverdash360, på konsollen eller en PC.',
           'Vis flere', 'Ingen treff. Prøv en annen plattform, eller tøm søket.', 'Lukk', 'Legg til din egen app',
           'Plattform', 'Kategori', 'Sorter', 'Størrelse'),
    'tr': ('uygulama yap', 'Bu sayfada', 'Xbox 360 için edinin', 'Windows için edinin', 'Tüm platformlar', 'Tümü',
           'Tüm kaynaklar', 'Önce resimliler', 'Ada göre', 'Boyuta göre',
           'Doğrudan geliştiricilerinden homebrew. Konsolda ya da PC’de Silverdash360’ın mağaza bölümünden yükleyin.',
           'Daha fazla göster', 'Eşleşme yok. Başka bir platform deneyin ya da aramayı temizleyin.', 'Kapat',
           'Kendi uygulamanızı ekleyin', 'Platform', 'Kategori', 'Sırala', 'Boyut'),
    'da': ('lav en app', 'På denne side', 'Hent til Xbox 360', 'Hent til Windows', 'Alle platforme', 'Alt',
           'Alle kilder', 'Med billede først', 'Efter navn', 'Efter størrelse',
           'Homebrew direkte fra udviklerne. Installer det fra butikken i Silverdash360, på konsollen eller en pc.',
           'Vis flere', 'Intet matcher. Prøv en anden platform, eller ryd søgningen.', 'Luk', 'Tilføj din egen app',
           'Platform', 'Kategori', 'Sorter', 'Størrelse'),
    'fi': ('tee sovellus', 'Tällä sivulla', 'Hanki Xbox 360:lle', 'Hanki Windowsille', 'Kaikki alustat', 'Kaikki',
           'Kaikki lähteet', 'Kuvalliset ensin', 'Nimen mukaan', 'Koon mukaan',
           'Homebrewta suoraan kehittäjiltä. Asenna se Silverdash360:n kaupasta, konsolilla tai PC:llä.',
           'Näytä lisää', 'Mikään ei täsmää. Kokeile toista alustaa tai tyhjennä haku.', 'Sulje',
           'Lisää oma sovelluksesi', 'Alusta', 'Luokka', 'Järjestä', 'Koko'),
    'el': ('φτιάξε εφαρμογή', 'Σε αυτή τη σελίδα', 'Λήψη για Xbox 360', 'Λήψη για Windows', 'Όλες οι πλατφόρμες',
           'Όλα', 'Όλες οι πηγές', 'Πρώτα με εικόνα', 'Κατά όνομα', 'Κατά μέγεθος',
           'Homebrew απευθείας από τους δημιουργούς του. Εγκαταστήστε το από την ενότητα καταστήματος του Silverdash360, στην κονσόλα ή σε PC.',
           'Εμφάνιση περισσότερων', 'Δεν βρέθηκε τίποτα. Δοκιμάστε άλλη πλατφόρμα ή καθαρίστε την αναζήτηση.',
           'Κλείσιμο', 'Προσθέστε τη δική σας εφαρμογή', 'Πλατφόρμα', 'Κατηγορία', 'Ταξινόμηση', 'Μέγεθος'),
    'hu': ('készíts appot', 'Ezen az oldalon', 'Letöltés Xbox 360-ra', 'Letöltés Windowsra', 'Bármely platform',
           'Minden', 'Minden forrás', 'Képpel rendelkezők elöl', 'Név szerint', 'Méret szerint',
           'Homebrew közvetlenül a fejlesztőktől. Telepítsd a Silverdash360 áruház részéből, a konzolon vagy PC-n.',
           'Több megjelenítése', 'Nincs találat. Próbálj másik platformot, vagy töröld a keresést.', 'Bezárás',
           'Saját app hozzáadása', 'Platform', 'Kategória', 'Rendezés', 'Méret'),
    'sk': ('vytvoriť aplikáciu', 'Na tejto stránke', 'Získať pre Xbox 360', 'Získať pre Windows', 'Všetky platformy',
           'Všetko', 'Všetky zdroje', 'Najprv s obrázkom', 'Podľa názvu', 'Podľa veľkosti',
           'Homebrew priamo od vývojárov. Nainštalujete ho zo sekcie obchodu v Silverdash360, na konzole alebo PC.',
           'Zobraziť viac', 'Nič sa nenašlo. Skúste inú platformu alebo vymažte hľadanie.', 'Zavrieť',
           'Pridať vlastnú aplikáciu', 'Platforma', 'Kategória', 'Zoradiť', 'Veľkosť'),
    'cs': ('vytvořit aplikaci', 'Na této stránce', 'Získat pro Xbox 360', 'Získat pro Windows', 'Všechny platformy',
           'Vše', 'Všechny zdroje', 'Nejdřív s obrázkem', 'Podle názvu', 'Podle velikosti',
           'Homebrew přímo od vývojářů. Nainstalujete ho ze sekce obchodu v Silverdash360, na konzoli nebo PC.',
           'Zobrazit další', 'Nic nenalezeno. Zkuste jinou platformu nebo vymažte hledání.', 'Zavřít',
           'Přidat vlastní aplikaci', 'Platforma', 'Kategorie', 'Seřadit', 'Velikost'),
    'uk': ('створити застосунок', 'На цій сторінці', 'Завантажити для Xbox 360', 'Завантажити для Windows',
           'Будь-яка платформа', 'Усе', 'Усі джерела', 'Спершу із зображенням', 'За назвою', 'За розміром',
           'Homebrew від самих розробників. Установлюйте його з розділу крамниці в Silverdash360, на консолі або ПК.',
           'Показати більше', 'Нічого не знайдено. Виберіть іншу платформу або очистьте пошук.', 'Закрити',
           'Додати свій застосунок', 'Платформа', 'Категорія', 'Сортування', 'Розмір'),
}

# The site's words the dashboard has too: its string's key.
STRINGS = {
    'home': 'Hub.Section.Home', 'store': 'Hub.Section.Store', 'search': 'Settings.Search',
    'language': 'Settings.Language', 'apps': 'Store.Apps', 'games': 'Store.Games', 'plugins': 'Store.Plugins',
    'shells': 'Store.Shells', 'one': 'Store.Count.One', 'other': 'Store.Count.Other', 'few': 'Store.Count.Few',
    'many': 'Store.Count.Many', 'by': 'Store.Info.Author', 'from': 'Store.Info.From', 'needs': 'Store.Info.Needs',
    'attested': 'Store.Info.Attested', 'version': 'Store.Info.Version',
    'legend_a': 'Hub.Section.Legend', 'legend_sections': 'Hub.Legend.Sections',
}

# Where the website says it another way than the dashboard.
OVERRIDES = {
    'en': {'shells': 'Dashboard styles', 'docs': 'Docs'},
    'es': {'docs': 'Documentación'},
    'pt': {'docs': 'Documentação'},
    'ru': {'home': 'главная'},
}

# The resx's name for a language, where the docs' differs.
RESX = {'zh_TW': 'zh-hant', 'zh_CN': 'zh-hans', 'en': None}


def strings(locale):
    name = RESX.get(locale, locale)
    path = os.path.join(ROOT, 'src', 'Silverdash360', 'Strings', 'Strings.%sresx' % (name + '.' if name else ''))
    with open(path, encoding='utf-8-sig') as f:
        text = f.read()
    unescape = lambda t: t.replace('&lt;', '<').replace('&gt;', '>').replace('&quot;', '"').replace('&amp;', '&')
    return {k: unescape(v) for k, v in re.findall(r'<data name="([^"]+)"[^>]*>\s*<value>(.*?)</value>', text, re.S)}


def words(locale):
    with open(os.path.join(ROOT, 'tools', 'docs_theme_words.json'), encoding='utf-8') as f:
        result = {}
        theme = json.load(f).get(locale, {})
    for code in ('en', locale):
        own = strings(code)
        result.update({k: own[s] for k, s in STRINGS.items() if s in own})
        result.update(zip(KEYS, WORDS.get(code, ())))
        result.update(OVERRIDES.get(code, {}))
    if 'Docs' in theme:
        result['docs'] = theme['Docs']
    # The legends without the buttons' names, which the site draws itself.
    result['legend_a'] = re.sub(r'\bA\b', '', result['legend_a']).strip()
    result['legend_sections'] = re.sub(r'\{0\}|\b[LR]B\b', '', result['legend_sections']).strip()
    return result


def main():
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    web = os.path.join(sys.argv[1], 'store', 'web')
    os.makedirs(web, exist_ok=True)
    for name in ('site.css', 'site.js'):
        shutil.copyfile(os.path.join(ROOT, 'theme', 'assets', name), os.path.join(web, name))
    shutil.copyfile(os.path.join(ROOT, 'docs', 'assets', 'favicon.png'), os.path.join(web, 'favicon.png'))
    everything = {code: words(code) for code in WORDS}
    with open(os.path.join(web, 'words.json'), 'w', encoding='utf-8', newline='\n') as f:
        json.dump(everything, f, ensure_ascii=False, indent=1)
        f.write('\n')
    print('Copied to %s: site.css, site.js, favicon.png, words.json (%d languages)' % (web, len(everything)))


if __name__ == '__main__':
    main()
