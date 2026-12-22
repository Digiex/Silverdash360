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

Silverlight-alustan mukana tulevat ohjausobjektit, kuten videosoittimen palkki, seuraavat samaa kieltä runtimen tiedostoista `Microsoft.Xbox.Strings.<culture>.resources`. Runtimessa ne ovat 18 kielellä: tanska, hollanti, englanti, suomi, ranska (Ranska ja Kanada), saksa, italia, japani, korea, norja, puola, portugali (Brasilia), venäjä, espanja (Espanja ja Meksiko), ruotsi ja kiina (Hongkong). Muista kielistä katso [Alustan merkkijonot](#the-platforms-strings).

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

Koonti laittaa jokaisen käännöksen pakettiin itsestään (`.\tools\Build.ps1`), ja julkaisuissa ne ovat mukana, joten päivitys tuo nekin.

Tarkista käännös ennen kuin lähetät sen:

```
python tools/strings.py check
```

Se kertoo, kun käännöksessä on avain, jota englannissa ei ole, tai merkkijono, jossa on eri `{0}`-paikat kuin englannissa, ja montako merkkijonoa on vielä englanniksi. Kehittäjille se tarkistaa myös, että jokainen koodin käyttämä avain on tiedostossa `Strings.resx` ja että jokaista siellä olevaa käytetään.

Lähetä käännös pull requestina (katso [Osallistuminen](contributing.md)) tai liitä se issueen.

## Alustan merkkijonot { #the-platforms-strings }

Alustan ohjausobjekteilla on omat merkkijononsa, runtimen `Microsoft.Xbox.Strings.<culture>.resources`. Ne ovat Microsoftin, luovuttajasovelluksesta, joten ne eivät ole repositoriossa, mutta niiden käännökset voivat olla: laita ne kansioon `src/Silverdash360/Strings/Microsoft.Xbox` nimellä `Microsoft.Xbox.Strings.<culture>.resx`, kielen ja maan kanssa, kuten `cs-cz` tai `pt-pt`. Koonti laittaa ne pakettiin runtimen tiedostojen viereen, ja käännös kulttuurille, joka runtimessa on, menee runtimen oman edelle.

Aloittaaksesi käännöksen runtimen englannista, kun runtime-profiilisi on koottu:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Se kirjoittaa tiedoston `Microsoft.Xbox.Strings.en-us.resx` kansioon `src/Silverdash360/Strings/Microsoft.Xbox/base`, jonka git ohittaa. Kopioi se pois kansiosta `base`, nimeä se kulttuurin mukaan ja käännä se. Jätä `Runes`-päätteiset avaimet, eli kirjaimet, joita alustan oma näppäimistö tarjoaa, kirjaimiksi: lisää niihin kielesi kirjaimet (`abcdefghijklmnopqrstuvwxyzåäö`).

Ohjausobjektit valitsevat näytettävän kielen kulttuurin ensin konsolin maan kanssa (`pt-br` brasilialaisessa konsolissa), sitten kielen tavallisen kulttuurin (`fi-fi`) ja sitten `en-us`:n.

Alustan virheenkorjausmerkkijonot, eli sen ohjausobjektien heittämien poikkeusten viestit, pysyvät englanniksi. Runtime lukee ne vain tiedostosta `Microsoft.Xbox.DebugStrings.resources` eikä anna sovelluksen valita niille toista kieltä. Ne näkyvät vain lokeissa. `tools/strings.py sdk` kirjoittaa nekin kansioon `base` nimellä `Microsoft.Xbox.DebugStrings.resx` luettavaksi.

## Testaus, että kaikki on käännetty { #testing-that-everything-is-translated }

`tools/strings.py pseudo` kirjoittaa testikielen `qps`: jokainen merkkijono englanniksi, hakasulkeissa, tarkkeineen. Teksti, joka näkyy sivulla ilman niitä, on jäänyt siirtämättä merkkijonoihin. Debug-koonnin jälkeen:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

kirjoittaa sen pakettiin, alustan ohjausobjektit mukaan lukien, joten `.\tools\Run.ps1 -Install` ja `tools\deploy.py` vievät sen mukanaan; valitse **Pseudo [qps]** kohdasta Asetukset > **Kieli**. Virheenkorjauspalvelimen `lang.state` kertoo, mikä kieli näytetään ja montako merkkijonoa siinä on, ja `lang.pick <code>` valitsee kielen seuraavaa käynnistystä varten.

## Käännöksen tarkistaminen { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` ottaa käännöksen näkymät xeniassa testikirjasto hyllyillä ja tarkistaa jokaisesta tekstin, joka ei mahdu: leveämmän kuin sille varattu tila, joten se katkeaa reunasta. Debug-koonnin jälkeen:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Se asettaa näkymät rinnakkain, englanti ensin, tiedostoon `index.html` kansiossaan (`%TEMP%\silverdash-screenshots\review`), ja jokainen teksti, joka ei mahdu, on lueteltu näkymänsä alla merkkijonon avaimen kanssa, kuten `Settings.FileBrowser.Detail`, ja kaikki ne ylhäällä. Lyhennä sellainen merkkijono. Virheenkorjauspalvelimen `ui.clipped` tekee saman tarkistuksen mille tahansa näytöllä olevalle, myös konsolilla, niille näkymille, joita xenia ei voi näyttää, kuten Järjestelmäasetukset.

## Kiina, japani ja korea { #chinese-japanese-and-korean }

Konsolin Silverlight-runtimessa on fontit japanille ja korealle (Xbox JK) ja perinteiselle kiinalle (Xbox TC), mutta ei yksinkertaistetulle kiinalle. Silverdash360 näyttää yksinkertaistetun kiinan Noto Sans SC -fontilla (SIL Open Font License), joka on karsittu sen merkkijonojen käyttämiin merkkeihin, kansiossa `src/Silverdash360/Assets/Fonts`. Kun yksinkertaistetun kiinan merkkijonot muuttuvat, tee se uudelleen Noto Sans SC:stä (`ofl/notosanssc` [Google Fontsissa](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` kertoo, kun merkkijonossa on merkki, jota fontissa ei ole.

## Ohjeiden kääntäminen { #translating-the-docs }

Nämä sivut voivat olla myös muilla kielillä: sivun käännös on sen vieressä, kielensä mukaan nimettynä, kuten `docs/install.es.md` on `docs/install.md` espanjaksi, julkaistuna osoitteessa `/es/install/`. Etusivu, Asentaminen ja Päivittäminen ovat jokaisella kielellä, jolla sovellus on, espanja ja portugali kumpikin yhtenä (kiina on täällä `zh_TW` ja `zh_CN`: sivuston teema hyväksyy kielen nimessä vain kirjaimia ja `_`-merkin). Pidä käännetyn sivun linkit samoina kuin englanninkielisen sivun (`install.md`, `images/home.webp`): ne vievät saman kielen sivulle, kun sellainen on, ja englanninkieliselle sivulle, kun ei ole. Nimeä näytöllä näkyvät asiat niin kuin sovelluksen käännös ne nimeää. Kieli, jota sivustolla ei vielä ole, lisätään `i18n`-lisäosan `languages`-kohtaan tiedostossa `mkdocs.yml` navigaation nimineen, ja teeman sanat (Search docs, Previous, Next...) tiedostoon `tools/docs_theme_words.json` kielelle, jolle teemalla ei ole niitä kaikkia.

Käännetyn sivun kuvakaappaukset ovat sen kielellä: `images/home.es.webp` kuvan `images/home.webp` sijaan. `tools/Screenshots.ps1` ottaa ne xeniassa testikirjasto hyllyillä Debug-koonnin jälkeen:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
