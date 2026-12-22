# Aktualizace { #updating }

Silverdash360 hledá novou verzi na GitHubu několik sekund po spuštění, jakmile chvíli nebudete používat ovladač. Potřebuje, aby konzole byla připojená k internetu; Xbox LIVE nepotřebuje.

Když je k dispozici nová verze, ukáže, co je v ní nového, a zeptá se:

| Volba | |
|---|---|
| **Aktualizovat nyní** | Stáhne novou verzi, nainstaluje ji a spustí. |
| **Později** (nebo B) | Zeptá se znovu při příštím spuštění Silverdash360. |
| **Přeskočit tuto verzi** | Na tuto verzi se už nezeptá. Novější verze se nabídne jako obvykle. |

**Vyhledat aktualizace** v nastavení hledá kdykoli a nabídne i verzi, kterou jste přeskočili.

## Jak se aktualizace instaluje { #how-an-update-installs }

Silverdash360 stáhne z vydání `Silverdash360-Xbox360-<version>.zip`, a než se cokoli změní, zkontroluje ho podle vydání na GitHubu: jeho velikost a SHA-256 se musí shodovat. Pak každý nový soubor uloží vedle toho, který nahrazuje, prohodí je a znovu se spustí. Zip je celý Silverdash360 včetně runtimu, na kterém běží, a zkompilovaného kódu, takže se všechny části nahradí společně. Pokud některý krok selže, vrátí se původní soubory a vše pokračuje jako předtím. Vaše nastavení a knihovna ve složce `Data` zůstanou, jak jsou.

Soubory, které nahradí, a knihovny, které nová verze už nepoužívá, se přesunou do složky `bak` vedle `default.xex`. Verze, kterou jste měli, v ní zůstane do příští aktualizace, takže se [k ní můžete vrátit](troubleshooting.md#going-back-to-the-version-before). Složku můžete smazat.

## Z verze 0.5.0 nebo starší { #from-050-or-older }

Verze do 0.5.0 běží na platformě Silverlight. Jejich aktualizátor neumí novou verzi nainstalovat přímo, takže to probíhá ve dvou krocích, oba proběhnou samy:

1. Stará verze nabídne aktualizaci jako obvykle. **Aktualizovat nyní** nainstaluje z vydání `AutoUpdate.zip`, poslední verzi pro Silverlight (0.5.2), jejímž jediným úkolem je přejít dál, a spustí ji.
2. Několik sekund po zobrazení hubu stáhne verze 0.5.2 `Silverdash360-Xbox360-<version>.zip`, bez ptaní ho nainstaluje a spustí novou verzi. Trvá to minutu nebo dvě, z jednotky USB déle.

Pokud už máte verzi 0.5.1, novou verzi stáhnout neumí: [aktualizujte místo toho ručně](#updating-by-hand). Nastavení zůstanou.

Dokud se nová verze nespustí, nechte konzoli být. Pokud se něco pokazí, například vypadne síť, verze 0.5.2 to oznámí a běží dál. Při příštím spuštění ukáže obrazovku aktualizace a **Aktualizovat nyní** na ní to zkusí znovu. Pokud se Silverdash360 během přechodu zavře, místo aby se znovu spustil, spusťte ho sami: pokračuje tam, kde skončil.

Pokud obrazovka zůstane déle než dvě minuty černá nebo zamrzlá, když jedna verze spouští další, konzoli vypněte a znovu zapněte; přechod bude pokračovat sám. Stávalo se to na konzolích, které spouštějí Silverdash360 přes DashLaunch a načítají stealth plugin (Proto).

Vaše nastavení, knihovna a motivy zůstanou zachované. Stará verze včetně svého runtimu je ve složce `bak`. Uvítací obrazovka se ukáže ještě jednou, s nastaveními, která jsou nová.

## Ruční aktualizace { #updating-by-hand }

Pokud konzole není připojená k internetu, aktualizujte pomocí PC a soubory zkopírujte:

1. Stáhněte `Silverdash360-Xbox360-<version>.zip` z [nejnovějšího vydání](https://github.com/Digiex/Silverdash360/releases/latest) na GitHubu.
2. Rozbalte ho a zkopírujte jeho soubory do složky `Silverdash360` v konzoli a nahraďte soubory, které tam jsou.

Vaše nastavení a knihovna v její složce `Data` zůstanou, jak jsou. Funguje to z kterékoli starší verze, i z verzí pro Silverlight.

Skripty `install_updates.cmd` a `install_updates.command` starého základního balíčku také stále fungují: vezmou si z vydání `Silverdash360-<version>.zip`, který obsahuje tytéž soubory.

## Jakou verzi máte { #which-version-you-have }

Ukazuje ji **Verze** v nastavení, například `1.0.0, sestavení 120 (commit 7e1b3a3)`.
