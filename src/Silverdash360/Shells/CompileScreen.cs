// The text on the screen while the console compiles plugins (PluginImages): the host that draws it then has a small font
// of its own with only English letters, so the text is drawn here, in the language shown, and handed over as a picture.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Adk360;
using Silverdash360.Core;
using SkiaSharp;

namespace Silverdash360.Shells
{
    internal static class CompileScreen
    {
        private const int Width = 1000;
        private const int Padding = 8;
        private const float FontSize = 24;

        /// <summary>The text as a picture for NativeImages.CompileScreen, in lines that fit; null when it can't be drawn.</summary>
        public static byte[] Draw(string text)
        {
            List<SKTypeface> faces = new List<SKTypeface>();
            try
            {
                foreach (string file in new[] { "NotoSans-Regular.ttf", CjkFile(Strings.Language) })
                {
                    string path = Path.GetFullPath(Path.Combine("Fonts", file));
                    SKTypeface face = File.Exists(path) ? SKTypeface.FromFile(path) : null;
                    if (face != null)
                    {
                        faces.Add(face);
                    }
                }
                if (faces.Count == 0)
                {
                    return null;
                }
                using (SKPaint paint = new SKPaint { Color = SKColors.White, IsAntialias = true })
                {
                    List<SKFont> fonts = faces.Select(f => new SKFont(f, FontSize)).ToList();
                    List<string> lines = Wrap(text, fonts);
                    float step = FontSize * 1.4f;
                    int height = (int)Math.Ceiling(lines.Count * step) + 2 * Padding;
                    using (SKBitmap bitmap = new SKBitmap(Width, height, SKColorType.Bgra8888, SKAlphaType.Premul))
                    using (SKCanvas canvas = new SKCanvas(bitmap))
                    {
                        canvas.Clear(SKColors.Black);
                        for (int i = 0; i < lines.Count; i++)
                        {
                            float x = (Width - Measure(lines[i], fonts)) / 2;
                            foreach (KeyValuePair<SKFont, string> run in Runs(lines[i], fonts))
                            {
                                canvas.DrawText(run.Value, x, Padding + i * step + FontSize * 1.1f, run.Key, paint);
                                x += run.Key.MeasureText(run.Value);
                            }
                        }
                        canvas.Flush();
                        return NativeImages.PackCompileScreen(MemoryMarshal.Cast<SKColor, uint>(bitmap.Pixels), Width, height);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Compile screen: no picture of its text: {0}", e.Message);
                return null;
            }
            finally
            {
                faces.ForEach(f => f.Dispose());
            }
        }

        private static string CjkFile(string language)
        {
            switch (language)
            {
                case "ja": return "NotoSansJP-Avalonia.ttf";
                case "ko": return "NotoSansKR-Avalonia.ttf";
                case "zh-hant": return "NotoSansTC-Avalonia.ttf";
                // The characters of a plugin's name in any other language: the Simplified Chinese font has the most.
                default: return "NotoSansSC-Avalonia.ttf";
            }
        }

        // The text cut where the font that has its characters changes.
        private static IEnumerable<KeyValuePair<SKFont, string>> Runs(string text, List<SKFont> fonts)
        {
            int start = 0;
            SKFont current = null;
            for (int i = 0; i < text.Length; i++)
            {
                SKFont font = fonts.FirstOrDefault(f => f.ContainsGlyph(text[i])) ?? fonts[0];
                if (font != current && current != null)
                {
                    yield return new KeyValuePair<SKFont, string>(current, text.Substring(start, i - start));
                    start = i;
                }
                current = font;
            }
            if (current != null)
            {
                yield return new KeyValuePair<SKFont, string>(current, text.Substring(start));
            }
        }

        private static float Measure(string text, List<SKFont> fonts)
        {
            return Runs(text, fonts).Sum(r => r.Key.MeasureText(r.Value));
        }

        // Lines that fit: broken at spaces, or between Chinese and Japanese characters, which have none.
        private static List<string> Wrap(string text, List<SKFont> fonts)
        {
            List<string> lines = new List<string>();
            string rest = text.Trim();
            while (rest.Length > 0)
            {
                int end = rest.Length;
                while (end > 1 && Measure(rest.Substring(0, end), fonts) > Width - 2 * Padding)
                {
                    int space = rest.LastIndexOf(' ', end - 1, end);
                    bool wide = rest[end - 1] >= 0x3000;
                    end = !wide && space > 0 ? space : end - 1;
                }
                lines.Add(rest.Substring(0, end).Trim());
                rest = rest.Substring(end).Trim();
            }
            return lines;
        }
    }
}
