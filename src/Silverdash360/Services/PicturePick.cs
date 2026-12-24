using System;

namespace Silverdash360.Services
{
    /// <summary>
    /// A picture being picked in the file browser for something other than a theme's wallpaper, such as a title's box
    /// front: who asked says what to tell the user and takes the picture's bytes. The files page opened with
    /// pick=picture gives it the picture and goes back, through every folder opened on the way.
    /// </summary>
    public static class PicturePick
    {
        private static Action<byte[]> take;

        /// <summary>What the files page says while picking.</summary>
        public static string Prompt { get; private set; }

        /// <summary>A picture was taken: the folders opened on the way go back.</summary>
        public static bool Picked { get; private set; }

        public static void Start(string prompt, Action<byte[]> taken)
        {
            Prompt = prompt;
            take = taken;
            Picked = false;
        }

        /// <summary>The picture picked, on the UI thread.</summary>
        public static void Take(byte[] picture)
        {
            Action<byte[]> taken = take;
            take = null;
            Picked = true;
            if (taken != null)
            {
                taken(picture);
            }
        }

        /// <summary>Who asked is shown again: nothing more to go back for.</summary>
        public static void Done()
        {
            Picked = false;
        }
    }
}
