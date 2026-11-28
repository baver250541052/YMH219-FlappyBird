namespace YMH219.FlappyBird;

internal enum GameState
{
    Ready,
    Running,
    GameOver
}

internal sealed class Bird
{
    public float X { get; set; }
    public float Y { get; set; }
    public float VelocityY { get; set; }
    public const int Size = 36;

    public RectangleF Bounds => new(X, Y, Size, Size);

    public void Reset(float x, float y)
    {
        X = x;
        Y = y;
        VelocityY = 0;
    }
}

internal sealed class PipePair(float x, int gapTop)
{
    public float X { get; set; } = x;
    public int GapTop { get; set; } = gapTop;
    public bool Scored { get; set; }
}

internal sealed class GameEngine
{
    public const int Width = 960;
    public const int Height = 560;
    public const int GroundHeight = 68;
    public const int PipeWidth = 74;
    public const int GapHeight = 176;

    private const float Gravity = 0.43f;
    private const float FlapPower = -8.4f;
    private const float PipeSpeed = 3.4f;
    private readonly Random _random = new();
    private readonly List<PipePair> _pipes = [];

    public Bird Bird { get; } = new();
    public IReadOnlyList<PipePair> Pipes => _pipes;
    public GameState State { get; private set; } = GameState.Ready;
    public int Score { get; private set; }
    public int BestScore { get; private set; }

    public GameEngine()
    {
        Bird.Reset(220, Height / 2f);
        BestScore = LoadBestScore();
        ResetPipes();
    }

    public void Start()
    {
        Score = 0;
        Bird.Reset(220, Height / 2f);
        ResetPipes();
        State = GameState.Running;
        Flap();
    }

    public void Flap()
    {
        if (State == GameState.Ready)
            Start();
        if (State == GameState.Running)
            Bird.VelocityY = FlapPower;
    }

    public void Update()
    {
        if (State != GameState.Running)
            return;

        Bird.VelocityY = Math.Min(Bird.VelocityY + Gravity, 9.5f);
        Bird.Y += Bird.VelocityY;

        foreach (PipePair pipe in _pipes)
        {
            pipe.X -= PipeSpeed;
            if (!pipe.Scored && pipe.X + PipeWidth < Bird.X)
            {
                pipe.Scored = true;
                Score++;
                if (Score > BestScore)
                {
                    BestScore = Score;
                    SaveBestScore(BestScore);
                }
            }
        }

        PipePair? offscreen = _pipes.FirstOrDefault(pipe => pipe.X < -PipeWidth);
        if (offscreen is not null)
        {
            offscreen.X = _pipes.Max(pipe => pipe.X) + 310;
            offscreen.GapTop = NextGapTop();
            offscreen.Scored = false;
        }

        RectangleF bird = Bird.Bounds;
        if (bird.Top < 0 || bird.Bottom >= Height - GroundHeight)
        {
            EndGame();
            return;
        }

        foreach (PipePair pipe in _pipes)
        {
            RectangleF upper = new(pipe.X, 0, PipeWidth, pipe.GapTop);
            RectangleF lower = new(pipe.X, pipe.GapTop + GapHeight, PipeWidth,
                Height - GroundHeight - (pipe.GapTop + GapHeight));
            if (bird.IntersectsWith(upper) || bird.IntersectsWith(lower))
            {
                EndGame();
                return;
            }
        }
    }

    private void EndGame() => State = GameState.GameOver;

    private void ResetPipes()
    {
        _pipes.Clear();
        _pipes.Add(new PipePair(600, NextGapTop()));
        _pipes.Add(new PipePair(930, NextGapTop()));
    }

    private int NextGapTop() => _random.Next(70, Height - GroundHeight - GapHeight - 70);

    private static string BestScorePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-FlappyBird", "best-score.txt");

    private static int LoadBestScore()
    {
        try
        {
            return int.TryParse(File.ReadAllText(BestScorePath), out int score) ? score : 0;
        }
        catch (IOException)
        {
            return 0;
        }
        catch (UnauthorizedAccessException)
        {
            return 0;
        }
    }

    private static void SaveBestScore(int score)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BestScorePath)!);
            File.WriteAllText(BestScorePath, score.ToString());
        }
        catch (IOException)
        {
            // The current game remains playable if the optional record cannot be saved.
        }
        catch (UnauthorizedAccessException)
        {
            // The current game remains playable if the optional record cannot be saved.
        }
    }
}
