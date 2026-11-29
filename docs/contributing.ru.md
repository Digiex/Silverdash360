# Участие в разработке { #contributing }

Вклад приветствуется: исправления, функции, документация, тестирование на вашей консоли и хорошие сообщения об ошибках. Pull requests отправляются на [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Чем помочь { #ways-to-help }

- **Сообщайте о проблемах и идеях** в [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): см. [Проблемы и идеи](issues.md).
- **Тестируйте на своей консоли**, особенно с большой коллекцией, USB-накопителями, медиасерверами или темами, которых у других может не быть, и рассказывайте, что работает, а что нет.
- **Переведите её** на свой язык: см. [Перевод](translating.md).
- **Улучшайте документацию**: на каждой странице здесь есть ссылка для правки её файла в папке `docs`.
- **Исправьте что-нибудь или добавьте функцию** с помощью pull request.

## Прежде чем начать { #before-you-start }

Для небольшого исправления достаточно одного pull request. Для новой функции или крупного изменения сначала создайте [issue](https://github.com/Digiex/Silverdash360/issues) или прокомментируйте существующий, чтобы мы договорились, как это должно работать, прежде чем вы потратите на это время. Issues с метками [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) и [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) — хорошее место для начала.

## Как внести изменение { #making-a-change }

1. Сделайте форк репозитория и создайте ветку от `master`.
2. Настройте сборку: выполните `.\tools\Configure.ps1`, который находит или клонирует SDK [Silverlight360](https://github.com/Digiex/Silverlight360) и настраивает его, и создайте среду выполнения самостоятельно (см. [Разработка](development.md#building) и [Среда выполнения](development.md#the-runtime)).
3. Внесите изменение в стиле окружающего кода.
4. Проверьте его на консоли с поддержкой homebrew или в [xenia-edge](development.md#running-in-xenia-edge): сборка Debug, `tools\deploy.py`, чтобы поместить её на консоль, и тесты из `tests` (см. [Сервер отладки и тесты](development.md#debug-server-and-tests)).
5. Обновите документацию в `docs`, если меняете то, что пользователи видят или делают.
6. Откройте pull request в `master`.

## Pull requests { #pull-requests }

- Ограничивайте каждый одним изменением, чтобы его было легко проверить; исправление и не связанная с ним функция — это два pull request.
- Укажите, что он меняет и зачем, какой issue исправляет (`Fixes #12`) и как вы его тестировали: на какой консоли или в xenia и какие наборы тестов прошли.
- Для всего, что на экране, помогают снимки экрана: `tools\screenshot.py` снимает их с работающей сборки Debug (см. [README тестов](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Сообщения коммитов говорят, что делает изменение, короткой первой строкой, например "Keep a theme pick for each profile".
- Он должен собираться с `tools\Build.ps1 -Release` без новых предупреждений.

## Что нельзя добавлять { #what-cant-go-in }

- **Среду выполнения и файлы приложения-донора**: `default.xex`, `xcoreclr.dll`, сборки платформы и всё остальное из приложения Plex или от Microsoft. Digiex не вправе их распространять, поэтому они никогда не попадают в репозиторий или выпуск на GitHub.
- **Код или файлы из Xbox 360 SDK** или из чужих проектов, лицензии которых этого не разрешают.
- **Всё, что взято из прошивки консоли**, например файлы её оболочки: Silverdash360 вместо этого читает их на консоли.

## Лицензия { #license }

Silverdash360 распространяется по [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) с дополнительным условием. Открывая pull request, вы соглашаетесь, что ваш вклад лицензируется на тех же условиях.

## Вопросы { #questions }

Спрашивайте в [теме Silverdash360 на Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) или в issue, над которым вы работаете.
