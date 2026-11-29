# Como contribuir { #contributing }

Contribuições são bem-vindas: correções, recursos, documentação, testes no seu console e bons relatos de bugs. Os pull requests vão para o [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Formas de ajudar { #ways-to-help }

- **Relate problemas e ideias** no [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): veja [Problemas e ideias](issues.md).
- **Teste no seu console**, principalmente com uma coleção grande, unidades USB, servidores de mídia ou temas que outras pessoas talvez não tenham, e diga o que funciona e o que não funciona.
- **Traduza-o** para o seu idioma: veja [Tradução](translating.md).
- **Melhore a documentação**: cada página aqui tem um link de edição para o arquivo dela na pasta `docs`.
- **Corrija algo ou adicione um recurso** com um pull request.

## Antes de começar { #before-you-start }

Para uma correção pequena, um pull request sozinho já basta. Para um recurso novo ou uma mudança maior, abra primeiro uma [issue](https://github.com/Digiex/Silverdash360/issues), ou comente em uma que já exista, para que possamos combinar como deve funcionar antes de você gastar tempo com isso. Issues com as etiquetas [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) e [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) são um bom ponto de partida.

## Fazer uma mudança { #making-a-change }

1. Faça um fork do repositório e crie um branch a partir do `master`.
2. Prepare a compilação: execute `.\tools\Configure.ps1`, que encontra ou clona o SDK do [Silverlight360](https://github.com/Digiex/Silverlight360) e o configura, e crie um runtime você mesmo (veja [Desenvolvimento](development.md#building) e [O runtime](development.md#the-runtime)).
3. Faça a mudança, no estilo do código ao redor.
4. Teste em um console que execute homebrew, ou no [xenia-edge](development.md#running-in-xenia-edge): uma compilação Debug, `tools\deploy.py` para colocá-la no console, e os testes em `tests` (veja [Servidor de depuração e testes](development.md#debug-server-and-tests)).
5. Atualize a documentação em `docs` quando você mudar o que os usuários veem ou fazem.
6. Abra um pull request para o `master`.

## Pull requests { #pull-requests }

- Mantenha cada um com uma única mudança, para ser fácil de revisar; uma correção e um recurso sem relação são dois pull requests.
- Diga o que ele muda e por quê, qual issue ele corrige (`Fixes #12`) e como você o testou: em qual console ou no xenia, e quais conjuntos de testes passaram.
- Capturas de tela ajudam em qualquer coisa que aparece na tela: `tools\screenshot.py` as tira de uma compilação Debug em execução (veja o [README dos testes](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- As mensagens de commit dizem o que a mudança faz, em uma primeira linha curta, como "Keep a theme pick for each profile".
- Ele precisa compilar com `tools\Build.ps1 -Release` sem avisos novos.

## O que não pode entrar { #what-cant-go-in }

- **O runtime e os arquivos do aplicativo doador**: `default.xex`, `xcoreclr.dll`, os assemblies do framework e qualquer outra coisa do aplicativo do Plex ou da Microsoft. Eles não são da Digiex para distribuir, então nunca vão no repositório nem em uma versão no GitHub.
- **Código ou arquivos do SDK do Xbox 360** ou de projetos de outras pessoas cujas licenças não permitam.
- **Qualquer coisa tirada do firmware de um console**, como os arquivos do painel dele: o Silverdash360 os lê no console em vez disso.

## Licença { #license }

O Silverdash360 é licenciado sob a [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) com uma condição adicional. Ao abrir um pull request, você concorda que a sua contribuição seja licenciada sob os mesmos termos.

## Perguntas { #questions }

Pergunte no [tópico do Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), ou na issue em que você está trabalhando.
