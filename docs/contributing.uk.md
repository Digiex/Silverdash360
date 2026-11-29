# Участь у розробці { #contributing }

Внесок вітається: виправлення, функції, документація, тестування на вашій консолі й добрі повідомлення про помилки. Pull requests надсилайте на [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Як допомогти { #ways-to-help }

- **Повідомляйте про проблеми та ідеї** в [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): див. [Проблеми та ідеї](issues.md).
- **Тестуйте на своїй консолі**, особливо з великою колекцією, USB-накопичувачами, медіасерверами чи темами, яких інші можуть не мати, і розповідайте, що працює, а що ні.
- **Перекладіть її** своєю мовою: див. [Переклад](translating.md).
- **Покращуйте документацію**: кожна сторінка тут має посилання для редагування її файлу в папці `docs`.
- **Виправте щось або додайте функцію** через pull request.

## Перш ніж почати { #before-you-start }

Для невеликого виправлення досить самого pull request. Для нової функції чи більшої зміни спершу створіть [звернення](https://github.com/Digiex/Silverdash360/issues) або прокоментуйте наявне, щоб ми домовилися, як це має працювати, перш ніж ви витратите на це час. Звернення з мітками [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) і [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) — добре місце, щоб почати.

## Як внести зміну { #making-a-change }

1. Зробіть форк репозиторію й створіть гілку від `master`.
2. Налаштуйте збірку: запустіть `.\tools\Configure.ps1`, який знаходить або клонує SDK [Silverlight360](https://github.com/Digiex/Silverlight360) і налаштовує його, і самостійно створіть середовище виконання (див. [Розробка](development.md#building) і [Середовище виконання](development.md#the-runtime)).
3. Внесіть зміну в стилі навколишнього коду.
4. Випробуйте її на консолі, що запускає homebrew, або в [xenia-edge](development.md#running-in-xenia-edge): збірка Debug, `tools\deploy.py`, щоб викласти її на консоль, і тести в `tests` (див. [Сервер налагодження й тести](development.md#debug-server-and-tests)).
5. Оновіть документацію в `docs`, коли змінюєте те, що користувачі бачать чи роблять.
6. Створіть pull request до `master`.

## Pull requests { #pull-requests }

- Обмежуйте кожен однією зміною, щоб його було легко переглянути; виправлення й непов’язана функція — це два pull requests.
- Напишіть, що він змінює і навіщо, яке звернення він виправляє (`Fixes #12`) і як ви його тестували: на якій консолі чи в xenia і які набори тестів пройшли.
- Для всього, що на екрані, допомагають знімки екрана: `tools\screenshot.py` робить їх із запущеної збірки Debug (див. [README тестів](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Повідомлення комітів кажуть, що робить зміна, у короткому першому рядку, як-от "Keep a theme pick for each profile".
- Він має збиратися командою `tools\Build.ps1 -Release` без нових попереджень.

## Що не можна додавати { #what-cant-go-in }

- **Середовище виконання й файли застосунку-донора**: `default.xex`, `xcoreclr.dll`, збірки фреймворку та все інше із застосунку Plex чи від Microsoft. Digiex не має права їх поширювати, тож вони ніколи не потрапляють до репозиторію чи випуску на GitHub.
- **Код або файли з Xbox 360 SDK** чи з чужих проєктів, ліцензії яких цього не дозволяють.
- **Будь-що, взяте з мікропрограми консолі**, як-от файли її оболонки: Silverdash360 натомість читає їх на консолі.

## Ліцензія { #license }

Silverdash360 поширюється за ліцензією [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) з додатковою умовою. Створюючи pull request, ви погоджуєтеся, що ваш внесок поширюється на тих самих умовах.

## Запитання { #questions }

Запитуйте в [темі Silverdash360 на Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) або у зверненні, над яким працюєте.
