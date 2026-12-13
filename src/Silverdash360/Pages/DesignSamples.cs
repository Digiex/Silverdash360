// What the pages show in the XAML previewer (each page's constructor without parameters, Obsolete as an error so
// only the previewer makes a page with it): sample rows, titles and pictures in place of the console's. Nothing here
// runs on the console.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Adk360.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;

namespace Silverdash360.Pages
{
    internal static class DesignSamples
    {
        /// <summary>A gamertag for the profile's places.</summary>
        public const string Gamertag = "Silver Fox";

        /// <summary>
        /// Shows rows on a grid: each "title|subtitle|detail", the last two optional; a row with an icon gets art
        /// made from its title (ArtSeed).
        /// </summary>
        public static void Rows(TileGrid grid, double iconSize, params string[] rows)
        {
            grid.TileTemplate = new RowTemplate(o => (RowData)o) { IconSize = iconSize };
            grid.Items = rows.Select(Row).Cast<object>().ToList();
            grid.SelectedIndex = 0;
        }

        public static RowData Row(string row)
        {
            string[] parts = row.Split('|');
            return new RowData
            {
                Title = parts[0],
                Subtitle = parts.Length > 1 && parts[1].Length > 0 ? parts[1] : null,
                Detail = parts.Length > 2 && parts[2].Length > 0 ? parts[2] : null,
                ArtSeed = Seed(parts[0]),
            };
        }

        /// <summary>Titles with these names, games unless "app:" leads the name.</summary>
        public static List<TitleEntry> Titles(params string[] names)
        {
            List<TitleEntry> titles = new List<TitleEntry>();
            foreach (string name in names)
            {
                bool app = name.StartsWith("app:", StringComparison.Ordinal);
                string shown = app ? name.Substring(4) : name;
                titles.Add(new TitleEntry(0x5A000000u | (Seed(shown) & 0xFFFFFF))
                {
                    Name = shown,
                    Kind = app ? TitleKind.App : TitleKind.Game,
                });
            }
            return titles;
        }

        /// <summary>Titles' covers, as the cover view shows them before their box art comes.</summary>
        public static void Covers(TileGrid grid, IEnumerable<TitleEntry> titles)
        {
            grid.TileTemplate = new CoverSample();
            grid.Items = titles.Cast<object>().ToList();
            grid.SelectedIndex = 0;
        }

        /// <summary>Headers along a panel, the first selected, as the pages' filters and tabs show them.</summary>
        public static void Headers(Panel panel, params string[] headers)
        {
            panel.Children.Clear();
            for (int i = 0; i < headers.Length; i++)
            {
                TextBlock header = Theme.TextBlock(headers[i], 24, i == 0 ? Theme.Text : Theme.SubText);
                header.Margin = new Thickness(0, 0, 28, 0);
                header.FontWeight = i == 0 ? FontWeight.Bold : FontWeight.Normal;
                panel.Children.Add(header);
            }
        }

        /// <summary>A picture of the package's Assets, read beside the assembly (the previewer runs from elsewhere).</summary>
        public static Bitmap Picture(string name)
        {
            try
            {
                return new Bitmap(Path.Combine(Path.GetDirectoryName(typeof(DesignSamples).Assembly.Location), "Assets", name));
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static uint Seed(string text)
        {
            uint hash = 2166136261;
            foreach (char c in text)
            {
                hash = (hash ^ c) * 16777619;
            }
            return hash;
        }

        // A title's cover (Covers) with its name over the bottom, as CoverTileTemplate shows one until its art comes.
        private sealed class CoverSample : TileTemplateBase
        {
            public override Control Create(object item)
            {
                TitleEntry title = (TitleEntry)item;
                Grid tile = NewTile(Theme.Panel);
                tile.Children.Add(Silverdash360.Controls.Covers.For(title, 1).Root);
                Grid caption = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
                caption.Children.Add(Gradients.VerticalFill(Color.FromArgb(0x00, 0, 0, 0), Color.FromArgb(0xE0, 0, 0, 0), 0.55));
                StackPanel text = new StackPanel { Margin = new Thickness(10, 22, 10, 8) };
                text.Children.Add(Theme.TextBlock(title.Name, 17, Theme.Text));
                text.Children.Add(Theme.TextBlock(title.Kind == TitleKind.App ? "App" : "Game", 13, Theme.SubText));
                caption.Children.Add(text);
                tile.Children.Add(caption);
                return Finish(tile);
            }
        }
    }
}
