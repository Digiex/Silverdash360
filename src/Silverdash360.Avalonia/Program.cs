// Silverdash360 on Avalonia: for now, the check that Silverdash's native layer answers under .NET on the console
// (NativeCheck.cs), before its pages come over.
using System;
using Adk360.Platform;
using Avalonia;
using Avalonia.Themes.Simple;

namespace Silverdash360;

public class App : Application
{
    public override void Initialize() => Styles.Add(new SimpleTheme());
}

public static class Program
{
    public static int Main(string[] args) => XboxApp.Run<App>(NativeCheck.View);
}
