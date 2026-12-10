// What the pages share besides their layout (each page's .axaml has its own, as Silverlight's pages' XAML had): the
// pictures from Assets\ they show.
using Silverdash360.Core;

namespace Silverdash360.Pages
{
    public static class PageChrome
    {
        private static readonly System.Collections.Generic.Dictionary<string, Avalonia.Media.Imaging.Bitmap> assets =
            new System.Collections.Generic.Dictionary<string, Avalonia.Media.Imaging.Bitmap>();

        /// <summary>A picture from Assets\ beside default.xex (the Silverlight build's /Silverdash360;component/Assets/).</summary>
        public static Avalonia.Media.Imaging.Bitmap Asset(string name)
        {
            // Kept: a bitmap can be shown by any number of images, and the hub's logo was read and decoded again
            // each time the hub was made.
            Avalonia.Media.Imaging.Bitmap bitmap;
            if (assets.TryGetValue(name, out bitmap))
            {
                return bitmap;
            }
            try
            {
                bitmap = new Avalonia.Media.Imaging.Bitmap(System.IO.Path.Combine(System.AppContext.BaseDirectory, "Assets", name));
                assets[name] = bitmap;
                return bitmap;
            }
            catch (System.Exception e)
            {
                Log.Write("Asset {0} didn't load: {1}", name, e.Message);
                return null;
            }
        }
    }
}
