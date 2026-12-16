# Third-party software

A release of Silverdash360 holds software and fonts that aren't its own, each under its own license. Silverdash360
itself is under [LICENSE.md](LICENSE.md). The texts named here are in the release's `licenses` folder unless another
place is given.

| Software | Where it is | License | Text |
|---|---|---|---|
| [.NET 10 runtime and libraries](https://github.com/dotnet/runtime), as built by [dotnet-runtime-xenon](https://github.com/Digiex/dotnet-runtime-xenon) | `default.xex`, `System.*.dll`, `Microsoft.*.dll` | MIT | `dotnet-runtime.txt`, `dotnet-runtime-third-party.txt` |
| [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) | `Adk360.*.dll`, `adkmedia.dll`, `default.xex` | its own | `LICENSE.md` in its repository |
| [Avalonia](https://github.com/AvaloniaUI/Avalonia) | `Avalonia*.dll`, `MicroCom.Runtime.dll` | MIT | `avalonia.txt` |
| [SkiaSharp and HarfBuzzSharp](https://github.com/mono/SkiaSharp) | `SkiaSharp.dll`, `HarfBuzzSharp.dll` | MIT | `skiasharp.txt` |
| [SharpCompress](https://github.com/adamhathcock/sharpcompress) | `SharpCompress.dll` | MIT | `sharpcompress.txt` |
| [Skia](https://skia.org) | `default.xex` | BSD 3-Clause | `skia.txt` |
| [FreeType](https://freetype.org), [HarfBuzz](https://github.com/harfbuzz/harfbuzz), [libpng](http://www.libpng.org), [zlib](https://zlib.net), [libjpeg-turbo](https://libjpeg-turbo.org), [libwebp](https://chromium.googlesource.com/webm/libwebp) and [Wuffs](https://github.com/google/wuffs), in Skia | `default.xex` | FreeType License; MIT; libpng License; zlib License; BSD and IJG; BSD; Apache 2.0 or MIT | `freetype.txt`, `freetype-ftl.txt`, `harfbuzz.txt`, `libpng.txt`, `zlib.txt`, `libjpeg-turbo.md`, `libwebp.txt`, `wuffs.txt` |
| [xsdk](https://github.com/xenosworks/xsdk) | `default.xex` | MIT | `xsdk.txt` |
| [vulkan4xenon](https://github.com/xenosworks/vulkan4xenon) | `default.xex` | MIT | `vulkan4xenon.txt` |
| [OpenSSL](https://www.openssl.org) | `default.xex` | Apache License 2.0 | `openssl.txt` |
| [zlib-ng](https://github.com/zlib-ng/zlib-ng) and [Brotli](https://github.com/google/brotli) | `default.xex` | zlib License; MIT | `zlib-ng.md`, `brotli.txt` |
| [newlib](https://sourceware.org/newlib/) | `default.xex` | BSD-style licenses | `newlib.txt` |
| [GCC](https://gcc.gnu.org)'s runtime libraries | `default.xex` | GPL 3 with the GCC Runtime Library Exception | `gcc-gpl3.txt`, `gcc-runtime-library-exception.txt` |
| [FFmpeg](https://ffmpeg.org), as built by [FFmpeg-xenon](https://github.com/Digiex/FFmpeg-xenon) | `adkmedia.dll`, which can be replaced with another build of it | LGPL 2.1 or later | `COPYING.LGPLv2.1` and `FFMPEG-NOTICE.txt`, beside `default.xex` |
| [Noto Sans](https://github.com/notofonts/latin-greek-cyrillic) | `Fonts\NotoSans-*.ttf` | SIL Open Font License 1.1 | `NotoSans-OFL.txt` |
| [Noto Sans CJK](https://github.com/notofonts/noto-cjk) (SC, TC, JP and KR), cut to the characters used | `Fonts\NotoSansSC-*.ttf`, `NotoSansTC-*.ttf`, `NotoSansJP-*.ttf`, `NotoSansKR-*.ttf`, `NotoSansSymbols-*.ttf` | SIL Open Font License 1.1 | `NotoSansSC-OFL.txt` (also JP, KR and the symbols, which are JP's), `NotoSansTC-OFL.txt` |
| [Mozilla's root certificates](https://curl.se/docs/caextract.html) | `ssl\cert.pem` | MPL 2.0 | <https://www.mozilla.org/MPL/2.0/> |
| Two files of the [Silverlight360](https://github.com/Digiex/Silverlight360) SDK | `Silverdash360.dll` | its own | `LICENSE.md` in its repository |
