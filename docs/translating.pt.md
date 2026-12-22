# Tradução { #translating }

O Silverdash360 pode ser mostrado em qualquer idioma para o qual haja uma tradução. Ele guarda os textos como os próprios aplicativos do console fazem (o do Viaplay, por exemplo): o inglês vem embutido no `Silverdash360.dll`, e cada tradução é um arquivo `Strings.<language>.resources` ao lado do `default.xex`. Um texto que uma tradução ainda não tem aparece em inglês.

Ele tem traduções para todos os idiomas que o próprio painel do Xbox 360 tem, e mais sete:

| | |
|---|---|
| Os do painel | Alemão, chinês (simplificado e tradicional), coreano, espanhol (América Latina e Espanha), francês, holandês, italiano, japonês, norueguês, polonês, português (Brasil e Portugal), russo, sueco, turco |
| Mais | Dinamarquês, eslovaco, finlandês, grego, húngaro, tcheco, ucraniano |

Elas foram feitas com tradução automática, então precisam do olhar de um falante nativo: correções são muito bem-vindas (veja [Fazer uma tradução](#making-a-translation)).

## Qual idioma é mostrado { #which-language-is-shown }

**Idioma** nas configurações, e na tela de boas-vindas, o escolhe. **Igual ao console**, o padrão, o escolhe como os próprios aplicativos do console fazem:

1. O idioma da localidade do console, para a Suécia e a Noruega, e para os países em cujo idioma o console não tem menus: sueco, norueguês, dinamarquês, finlandês, grego, húngaro, eslovaco ou tcheco quando o console está configurado para Suécia, Noruega, Dinamarca, Finlândia, Grécia, Hungria, Eslováquia ou República Tcheca, seja qual for o idioma dele. O console não tem a Ucrânia, então o ucraniano é escolhido em Idioma, nas configurações.
2. O idioma do console com o país dele, como `pt-br` para o português do Brasil, e depois o idioma sozinho (`pt`).
3. O inglês, quando não há tradução para nenhum deles.

Escolher outro idioma reinicia o Silverdash360 nele. O idioma escolhido fica guardado com as outras configurações; uma tradução que não existe mais volta para o do console.

Os controles que vêm com a plataforma Silverlight, como a barra do player de vídeo, seguem o mesmo idioma, a partir do `Microsoft.Xbox.Strings.<culture>.resources` do runtime. O runtime os tem em 18 idiomas: dinamarquês, holandês, inglês, finlandês, francês (França e Canadá), alemão, italiano, japonês, coreano, norueguês, polonês, português (Brasil), russo, espanhol (Espanha e México), sueco e chinês (Hong Kong). Veja [Os textos da plataforma](#the-platforms-strings) para os outros.

## Fazer uma tradução { #making-a-translation }

Os textos estão em [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` é o inglês. Uma tradução é uma cópia dele com o nome do seu idioma:

1. Copie `Strings.resx` para `Strings.<code>.resx`, como `Strings.fi.resx`. O código é o do idioma, em minúsculas: `fi`, `de`, `pt-br`. O Silverdash360 procura estes:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Outro precisa ser adicionado ao `Known` em `src/Silverdash360/Core/Languages.cs`.

2. Traduza cada `<value>`, e deixe os `name` como estão. O `<comment>` de cada texto diz onde ele aparece, quando isso não é óbvio. Os textos que você deixar de fora aparecem em inglês, então uma tradução pode ser feita aos poucos.
3. `Language.Name` é o nome do idioma nele mesmo, como a lista de idiomas o mostra: `suomi`, `Deutsch` (com letra maiúscula só onde o idioma a usa).

### Variantes regionais { #regional-variants }

Quando um idioma muda de um país para outro, um arquivo é o idioma completo e outro, com o nome do país, tem só o que esse país diz de outro jeito. Cada texto do arquivo do país vem antes do do idioma, e o do idioma antes do inglês:

| Arquivo | |
|---|---|
| `Strings.es.resx` | O espanhol, como a América Latina o escreve |
| `Strings.es-es.resx` | O que a Espanha diz de outro jeito: `vídeo` por `video` |
| `Strings.pt.resx` | O português, como o Brasil o escreve |
| `Strings.pt-pt.resx` | O que Portugal diz de outro jeito: `ecrã` por `tela`, `ficheiro` por `arquivo` |

Um console configurado para um país escolhe o arquivo dele, então um console em espanhol na Espanha mostra `es-es` por cima de `es`, e um no México ou na Argentina `es`. O `Language.Name` de cada arquivo dá o nome da sua variante, como a lista de idiomas as mostra: `español (España)`, `español (Latinoamérica)`. Coloque no arquivo de um país só os textos que mudam, e o `Language.Name` dele; `tools/strings.py check` diz quantos textos próprios ele tem.

O que deve ficar como está:

- `{0}`, `{1}` e assim por diante, os valores que são inseridos: um nome, um tamanho, uma contagem. Eles podem mudar de lugar na frase.
- Nas legendas de botões na parte de baixo de uma página (`A select   B back`), os nomes dos botões: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` e `BACK`, e `LEFT`, `RIGHT`, `UP` e `DOWN`, que são desenhados como setas. Depois de uma tecla ou de um botão de um controle remoto, eles aparecem como os desse aparelho. Cada item começa com os seus botões, e três espaços separam os itens: `A valitse   B takaisin`. Uma frase que cita um botão (`Press A to ...`) mantém o nome uma vez, como uma palavra à parte, pelo mesmo motivo.
- `Controls.Keyboard.Letters` são as teclas do teclado de pesquisa, em ordem, dez por fileira: as letras do seu idioma e depois os dígitos, como `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` para o finlandês ou o sueco. A pesquisa ignora os acentos, então letras simples também encontram nomes com acento, e o Y na página de pesquisa abre o teclado do próprio console para todo o resto.
- `Format.Date` e `Format.DateTime` são como uma data é escrita, no formato personalizado do .NET: `dd.MM.yyyy` e `dd.MM.yyyy HH:mm` para o finlandês. Deixe as letras das partes (`dd`, `MM`, `yyyy`, `HH`, `mm`) e mude a ordem e o que há entre elas.

Um texto para uma contagem tem uma chave para cada forma que a contagem assume: `.One` e `.Other` em inglês (`{0} title`, `{0} titles`). Um idioma pode ter outras:

| Idioma | Formas |
|---|---|
| A maioria, como alemão, finlandês, sueco, espanhol, português europeu | `.One` (1), `.Other` |
| Francês, português do Brasil | `.One` (0 e 1), `.Other` |
| Japonês, coreano, chinês, turco | Só `.Other` |
| Polonês | `.One` (1), `.Few` (2 a 4, 22 a 24...), `.Many` (o resto) |
| Russo, ucraniano | `.One` (1, 21, 31...), `.Few` (2 a 4, 22 a 24...), `.Many` (o resto) |
| Tcheco, eslovaco | `.One` (1), `.Few` (2 a 4), `.Other` |

Adicione as formas de que o seu idioma precisa, como `Shelf.Titles.Few`; uma que ele não tem usa `.Other`.

## Testar { #trying-it }

Sem compilar, `tools/strings.py` cria o arquivo que o Silverdash360 lê:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Copie o `Strings.fi.resources` que ele grava para a pasta do Silverdash360 no console, ao lado do `default.xex` (por FTP, por exemplo), reinicie o Silverdash360 e escolha o idioma em Configurações > **Idioma**.

Uma compilação coloca todas as traduções no pacote sozinha (`.\tools\Build.ps1`), e as versões as têm, então uma atualização as traz também.

Verifique uma tradução antes de enviá-la:

```
python tools/strings.py check
```

Ele diz quando uma tradução tem uma chave que o inglês não tem, ou um texto com `{0}` diferentes dos do inglês, e quantos textos ainda estão em inglês. Para os desenvolvedores, ele também verifica se cada chave que o código usa está em `Strings.resx`, e se cada uma que está lá é usada.

Envie uma tradução como pull request (veja [Como contribuir](contributing.md)), ou anexe-a a uma issue.

## Os textos da plataforma { #the-platforms-strings }

Os controles da plataforma têm os seus próprios textos, o `Microsoft.Xbox.Strings.<culture>.resources` do runtime. Eles são da Microsoft, do aplicativo doador, então não estão no repositório, mas as traduções deles podem estar: coloque-as em `src/Silverdash360/Strings/Microsoft.Xbox` como `Microsoft.Xbox.Strings.<culture>.resx`, com um idioma e um país, como `cs-cz` ou `pt-pt`. A compilação as coloca no pacote ao lado das do runtime, e uma para uma cultura que o runtime tem vem antes da do runtime.

Para começar uma a partir do inglês do runtime, com o seu perfil de runtime criado:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Ele grava `Microsoft.Xbox.Strings.en-us.resx` em `src/Silverdash360/Strings/Microsoft.Xbox/base`, que o git ignora. Copie-o para fora de `base`, renomeie-o para a cultura e traduza-o. Deixe as chaves que terminam em `Runes`, as letras que o controle de teclado da própria plataforma oferece, como letras: acrescente as do seu idioma a elas (`abcdefghijklmnopqrstuvwxyzåäö`).

Os controles escolhem primeiro a cultura do idioma mostrado com o país do console (`pt-br` em um console brasileiro), depois a usual do idioma (`fi-fi`), e depois `en-us`.

Os textos de depuração da plataforma, as mensagens das exceções que os controles dela lançam, ficam em inglês. O runtime os lê só de `Microsoft.Xbox.DebugStrings.resources`, e não deixa um aplicativo escolher outro idioma para eles. Eles só aparecem nos logs. `tools/strings.py sdk` também os grava em `base`, como `Microsoft.Xbox.DebugStrings.resx`, para leitura.

## Testar se tudo está traduzido { #testing-that-everything-is-translated }

`tools/strings.py pseudo` grava um idioma de teste, `qps`: todos os textos em inglês, entre colchetes, com acentos. Um texto que aparece sem eles em uma página não foi passado para os textos. Depois de uma compilação Debug:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

o grava no pacote, com os controles da plataforma também, então `.\tools\Run.ps1 -Install` e `tools\deploy.py` o levam junto; escolha **Pseudo [qps]** em Configurações > **Idioma**. O `lang.state` do servidor de depuração diz qual idioma é mostrado e quantos textos ele tem, e `lang.pick <code>` escolhe um para o próximo início.

## Revisar uma tradução { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` tira as telas de uma tradução no xenia, com a biblioteca de teste nas estantes, e verifica em cada uma o texto que não cabe: mais largo que o espaço que tem, então é cortado na borda. Depois de uma compilação Debug:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Ele coloca as telas lado a lado, o inglês primeiro, em `index.html` na pasta dele (`%TEMP%\silverdash-screenshots\review`), com cada texto que não cabe listado abaixo da sua tela com a chave do texto, como `Settings.FileBrowser.Detail`, e todos eles no topo. Encurte esse texto. O `ui.clipped` do servidor de depuração faz a mesma verificação no que estiver na tela, também em um console, para as telas que o xenia não consegue mostrar, como Configurações do sistema.

## Chinês, japonês e coreano { #chinese-japanese-and-korean }

O runtime Silverlight do console tem fontes para japonês e coreano (Xbox JK) e chinês tradicional (Xbox TC), mas não para chinês simplificado. O Silverdash360 mostra o chinês simplificado em Noto Sans SC (SIL Open Font License), reduzida aos caracteres que os textos dele usam, em `src/Silverdash360/Assets/Fonts`. Depois que os textos em chinês simplificado mudarem, crie-a de novo a partir da Noto Sans SC (`ofl/notosanssc` no [Google Fonts](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` diz quando um texto tem um caractere que a fonte não tem.

## Traduzir a documentação { #translating-the-docs }

Estas páginas também podem estar em outros idiomas: a tradução de uma página fica ao lado dela, com o nome do seu idioma, como `docs/install.es.md` é `docs/install.md` em espanhol, publicada em `/es/install/`. Início, Instalação e Atualização estão em todos os idiomas em que o aplicativo está, com o espanhol e o português como um cada (o chinês é `zh_TW` e `zh_CN` aqui: o tema do site só aceita letras e `_` no nome de um idioma). Mantenha os links de uma página traduzida como os da página em inglês (`install.md`, `images/home.webp`): eles vão para a página no mesmo idioma onde houver uma, e para a página em inglês onde não houver. Dê ao que aparece na tela o nome que a tradução do aplicativo dá. Um idioma que o site ainda não tem é adicionado aos `languages` do plugin `i18n` em `mkdocs.yml`, com os nomes da navegação dele, e as palavras do tema (Search docs, Previous, Next...) a `tools/docs_theme_words.json` para um idioma em que o tema não tem todas elas.

As capturas de tela de uma página traduzida estão no idioma dela: `images/home.es.webp` no lugar de `images/home.webp`. `tools/Screenshots.ps1` as tira no xenia, com a biblioteca de teste nas estantes, depois de uma compilação Debug:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
