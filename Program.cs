namespace YMH219.FlappyBird;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length == 2 && args[0] == "--capture-readme")
        {
            string directory = Path.GetFullPath(args[1]);
            Directory.CreateDirectory(directory);
            using var ready = new MainForm();
            ScreenshotSupport.Save(ready, Path.Combine(directory, "01-baslangic.png"));
            using var playing = new MainForm();
            playing.PrepareGameScreenshot();
            ScreenshotSupport.Save(playing, Path.Combine(directory, "02-oyun.png"));
            return;
        }
        Application.Run(new MainForm());
    }
}
