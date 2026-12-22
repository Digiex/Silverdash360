# Kääntäminen { #translating }

Silverdash360 voidaan näyttää millä tahansa kielellä, jolle on käännös. Se säilyttää tekstinsä samoin kuin konsolin omat sovellukset (esimerkiksi Viaplayn): englanti on sisäänrakennettu tiedostoon `Silverdash360.dll`, ja jokainen käännös on `Strings.<language>.resources`-tiedosto `default.xex`:n vieressä. Merkkijono, jota käännöksessä ei vielä ole, näytetään englanniksi.

Sillä on käännökset jokaiselle kielelle, joka Xbox 360:n omassa dashboardissa on, ja seitsemälle muulle:

| | |
|---|---|
| Dashboardin kielet | kiina (yksinkertaistettu ja perinteinen), hollanti, ranska, saksa, italia, japani, korea, norja, puola, portugali (Brasilia ja Portugali), venäjä, espanja (Latinalainen Amerikka ja Espanja), ruotsi, turkki |
| Muut | tšekki, tanska, suomi, kreikka, unkari, slovakki, ukraina |

Ne on tehty konekäännöksellä, joten ne kaipaavat äidinkielisen puhujan silmää: korjaukset ovat erittäin tervetulleita (katso [Käännöksen tekeminen](#making-a-translation)).

## Mikä kieli näytetään { #which-language-is-shown }

**Kieli** asetuksissa ja tervetulonäytössä valitsee sen. **Sama kuin konsolissa**, oletus, valitsee sen samoin kuin konsolin omat sovellukset:

1. Konsolin alueen kieli Ruotsissa ja Norjassa sekä maissa, joiden kielellä konsolissa ei ole valikoita: ruotsi, norja, tanska, suomi, kreikka, unkari, slovakki tai tšekki, kun konsolin alueeksi on asetettu Ruotsi, Norja, Tanska, Suomi, Kreikka, Unkari, Slovakia tai Tšekki, olipa sen kieli mikä tahansa. Konsolissa ei ole Ukrainaa, joten ukraina valitaan asetusten Kieli-kohdassa.
2. Konsolin kieli maineen, kuten `pt-br` Brasilian portugalille, sitten pelkkä kieli (`pt`).
3. Englanti, kun millekään niistä ei ole käännöstä.

Toisen kielen valitseminen käynnistää Silverdash360:n uudelleen sillä kielellä. Valittu kieli säilytetään muiden asetusten kanssa; käännös, jota ei enää ole, palaa konsolin kieleen.

## Käännöksen tekeminen { #making-a-translation }

Merkkijonot ovat kansiossa [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` on englanti. Käännös on sen kopio, joka on nimetty kielensä mukaan:

1. Kopioi `Strings.resx` nimelle `Strings.<code>.resx`, kuten `Strings.fi.resx`. Koodi on kielen koodi pienin kirjaimin: `fi`, `de`, `pt-br`. Silverdash360 etsii näitä:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Muu kieli on lisättävä `Known`-luetteloon tiedostossa `src/Silverdash360/Core/Languages.cs`.

2. Käännä jokainen `<value>` ja jätä `name`-arvot ennalleen. Kunkin merkkijonon `<comment>` kertoo, missä se näkyy, kun se ei ole itsestään selvää. Pois jättämäsi merkkijonot näytetään englanniksi, joten käännöksen voi tehdä osa kerrallaan.
3. `Language.Name` on kielen oma nimi itselleen, sellaisena kuin kieliluettelo sen näyttää: `suomi`, `Deutsch` (isolla alkukirjaimella vain, jos kieli kirjoittaa sen niin).

### Alueelliset muunnelmat { #regional-variants }

Kun kieli eroaa maiden välillä, yksi tiedosto on kieli kokonaisuudessaan ja toinen, maan mukaan nimetty, sisältää vain sen, minkä maa sanoo toisin. Maan tiedoston jokainen merkkijono menee kielen merkkijonon edelle, ja kielen merkkijono englannin edelle:

| Tiedosto | |
|---|---|
| `Strings.es.resx` | Espanja, kuten Latinalainen Amerikka sen kirjoittaa |
| `Strings.es-es.resx` | Mitä Espanja sanoo toisin: `vídeo` sanan `video` sijaan |
| `Strings.pt.resx` | Portugali, kuten Brasilia sen kirjoittaa |
| `Strings.pt-pt.resx` | Mitä Portugali sanoo toisin: `ecrã` sanan `tela` sijaan, `ficheiro` sanan `arquivo` sijaan |

Maahan asetettu konsoli valitsee sen tiedoston, joten espanjankielinen konsoli Espanjassa näyttää `es-es`:n `es`:n sijaan, ja Meksikossa tai Argentiinassa oleva `es`:n. Kunkin tiedoston `Language.Name` nimeää sen muunnelman, kuten kieliluettelo ne näyttää: `español (España)`, `español (Latinoamérica)`. Laita maan tiedostoon vain eroavat merkkijonot ja sen `Language.Name`; `tools/strings.py check` kertoo, montako omaa merkkijonoa siinä on.

Mitä pidetään ennallaan:

- `{0}`, `{1}` ja niin edelleen, lisättävät arvot: nimi, koko, määrä. Niitä voi siirtää lauseen sisällä.
- Sivun alareunan painikeselitteissä (`A select   B back`) painikkeiden nimet: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` ja `BACK`, sekä `LEFT`, `RIGHT`, `UP` ja `DOWN`, jotka piirretään nuolina. Näppäimen tai kaukosäätimen painikkeen jälkeen ne näytetään sen laitteen omina. Jokainen kohta alkaa painikkeillaan, ja kolme välilyöntiä erottaa kohdat: `A valitse   B takaisin`. Lause, jossa mainitaan painike (`Press A to ...`), säilyttää nimen kerran, omana sananaan, samasta syystä.
- `Controls.Keyboard.Letters` on hakunäppäimistön näppäimet järjestyksessä, kymmenen riviä kohden: kielesi kirjaimet ja sitten numerot, kuten `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` suomelle tai ruotsille. Haku ohittaa tarkkeet, joten tavalliset kirjaimet löytävät myös tarkkeelliset nimet, ja Y hakusivulla avaa konsolin oman näppäimistön kaikkea muuta varten.
- `Format.Date` ja `Format.DateTime` ovat tapa, jolla päivämäärä kirjoitetaan, .NETin mukautetussa muodossa: `dd.MM.yyyy` ja `dd.MM.yyyy HH:mm` suomelle. Jätä osien kirjaimet (`dd`, `MM`, `yyyy`, `HH`, `mm`) ja muuta järjestystä ja niiden välissä olevaa.

Määrää ilmaisevalla merkkijonolla on avain jokaiselle muodolle, jonka määrä saa: englannissa `.One` ja `.Other` (`{0} title`, `{0} titles`). Kielellä voi olla muitakin:

| Kieli | Muodot |
|---|---|
| Useimmat, kuten saksa, suomi, ruotsi, espanja, Euroopan portugali | `.One` (1), `.Other` |
| Ranska, Brasilian portugali | `.One` (0 ja 1), `.Other` |
| Japani, korea, kiina, turkki | vain `.Other` |
| Puola | `.One` (1), `.Few` (2–4, 22–24...), `.Many` (loput) |
| Venäjä, ukraina | `.One` (1, 21, 31...), `.Few` (2–4, 22–24...), `.Many` (loput) |
| Tšekki, slovakki | `.One` (1), `.Few` (2–4), `.Other` |

Lisää muodot, joita kielesi tarvitsee, kuten `Shelf.Titles.Few`; muoto, jota sillä ei ole, käyttää `.Other`-muotoa.

## Kokeileminen { #trying-it }

Ilman koontia `tools/strings.py` tekee tiedoston, jota Silverdash360 lukee:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Kopioi sen kirjoittama `Strings.fi.resources` Silverdash360:n kansioon konsolilla `default.xex`:n viereen (esimerkiksi FTP:n kautta), käynnistä Silverdash360 uudelleen ja valitse kieli kohdasta Asetukset > **Kieli**.

Koonti laittaa jokaisen käännöksen pakettiin itsestään, ja julkaisuissa ne ovat mukana, joten päivitys tuo nekin.

Tarkista käännös ennen kuin lähetät sen:

```
python tools/strings.py check
```

Se kertoo, kun käännöksessä on avain, jota englannissa ei ole, tai merkkijono, jossa on eri `{0}`-paikat kuin englannissa, ja montako merkkijonoa on vielä englanniksi. Kehittäjille se tarkistaa myös, että jokainen koodin käyttämä avain on tiedostossa `Strings.resx` ja että jokaista siellä olevaa käytetään.

Lähetä käännös pull requestina (katso [Osallistuminen](contributing.md)) tai liitä se issueen.

## Testaus, että kaikki on käännetty { #testing-that-everything-is-translated }

`tools/strings.py pseudo` kirjoittaa testikielen `qps`: jokainen merkkijono englanniksi, hakasulkeissa, tarkkeineen. Teksti, joka näkyy sivulla ilman niitä, on jäänyt siirtämättä merkkijonoihin. Koonnin jälkeen:

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

kirjoittaa sen pakettiin, joten `tools\deploy.py` vie sen mukanaan; valitse **Pseudo [qps]** kohdasta Asetukset > **Kieli**. Virheenkorjauspalvelimen `lang.state` kertoo, mikä kieli näytetään ja montako merkkijonoa siinä on, ja `lang.pick <code>` valitsee kielen seuraavaa käynnistystä varten.

## Käännöksen tarkistaminen { #reviewing-a-translation }

Käy sivut läpi kyseisellä kielellä konsolilla tai xeniassa ja etsi tekstiä, joka ei mahdu: leveämpää kuin sille varattu tila, joten se katkeaa reunasta. Vähiten tilaa on asetuksissa, painikeselitteissä ja painikkeissa. Lyhennä sellainen merkkijono. `tools/screenshot.py` tallentaa näytön sisällön PNG-kuvana dashboardista, jonka virheenkorjauspalvelin on päällä:

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Kiina, japani ja korea { #chinese-japanese-and-korean }

Silverdash360 tuo omat fonttinsa, kaikki SIL Open Font License -lisenssillä, kansiossa `src/Silverdash360/Assets/Fonts/Avalonia`: Noto Sans latinalaisille, kreikkalaisille ja kyrillisille kirjaimille ja Noto Sans SC, TC, JP ja KR yksinkertaistetulle ja perinteiselle kiinalle, japanille ja korealle. Ne on karsittu merkkijonojensa käyttämiin merkkeihin ja kunkin kielen yleisimpiin merkkeihin pelien nimiä varten. Kun merkkijonoihin tulee uusia merkkejä, tee fontit uudelleen [Google Fontsin](https://github.com/google/fonts) fonteista, jotka `tools/avalonia_fonts.py` luettelee, omassa kansiossaan:

```
python tools/avalonia_fonts.py <folder>
```

`tools/strings.py check` kertoo, kun merkkijonossa on merkki, jota fonteissa ei ole.

## Ohjeiden kääntäminen { #translating-the-docs }

Nämä sivut voivat olla myös muilla kielillä: sivun käännös on sen vieressä, kielensä mukaan nimettynä, kuten `docs/install.es.md` on `docs/install.md` espanjaksi, julkaistuna osoitteessa `/es/install/`. Kaikki sivut paitsi Kauppa ja PC:llä ovat jokaisella kielellä, jolla sovellus on, espanja ja portugali kumpikin yhtenä (kiina on täällä `zh_TW` ja `zh_CN`: sivuston teema hyväksyy kielen nimessä vain kirjaimia ja `_`-merkin). Pidä käännetyn sivun linkit samoina kuin englanninkielisen sivun (`install.md`, `images/home.webp`): ne vievät saman kielen sivulle, kun sellainen on, ja englanninkieliselle sivulle, kun ei ole. Nimeä näytöllä näkyvät asiat niin kuin sovelluksen käännös ne nimeää. Kieli, jota sivustolla ei vielä ole, lisätään `i18n`-lisäosan `languages`-kohtaan tiedostossa `mkdocs.yml` navigaation nimineen, ja teeman sanat (Search docs, Previous, Next...) tiedostoon `tools/docs_theme_words.json` kielelle, jolle teemalla ei ole niitä kaikkia.

Käännetyn sivun kuvakaappaukset ovat sen kielellä: `images/home.es.webp` kuvan `images/home.webp` sijaan. `tools/docs_screenshots.py` ottaa ne käynnissä olevasta dashboardista, jonka virheenkorjauspalvelin on päällä, [testikirjasto](development.md#the-test-library) hyllyillä:

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
