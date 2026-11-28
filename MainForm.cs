namespace YMH219.FlappyBird;

internal sealed class MainForm : Form
{
    private readonly GameEngine _game = new();
    private readonly GameCanvas _canvas;
    private readonly Label _scoreLabel;
    private readonly Label _bestLabel;
    private readonly System.Windows.Forms.Timer _timer;

    public MainForm()
    {
        Text = "Flappy Bird | YMH 219";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1010, 720);
        MinimumSize = new Size(820, 620);
        BackColor = Color.FromArgb(18, 25, 43);
        Font = new Font("Segoe UI", 10F);
        KeyPreview = true;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 3,
            BackColor = BackColor
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        Controls.Add(root);

        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, BackColor = BackColor };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.5f));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.5f));
        root.Controls.Add(header, 0, 0);

        var titleStack = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        titleStack.Controls.Add(new Label { Text = "FLAPPY BIRD", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 18F, FontStyle.Bold) });
        titleStack.Controls.Add(new Label { Text = "YMH 219 · Oyun döngüsü ve çarpışma", AutoSize = true, ForeColor = Color.FromArgb(149, 165, 190), Font = new Font("Segoe UI", 9F) });
        header.Controls.Add(titleStack, 0, 0);
        _scoreLabel = MetricCard("SKOR", "0", out Panel scoreCard);
        _bestLabel = MetricCard("EN İYİ", _game.BestScore.ToString(), out Panel bestCard);
        header.Controls.Add(scoreCard, 1, 0);
        header.Controls.Add(bestCard, 2, 0);

        _canvas = new GameCanvas(_game) { Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 4) };
        root.Controls.Add(_canvas, 0, 1);

        var footer = new Panel { Dock = DockStyle.Fill };
        var help = new Label { Text = "SPACE / ↑  KANAT ÇIRP  ·  ENGELE DEĞMEDEN İLERLE", AutoSize = true, ForeColor = Color.FromArgb(149, 165, 190), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(2, 12) };
        footer.Controls.Add(help);
        var restart = new Button { Text = "YENİ OYUN", Width = 135, Height = 34, Anchor = AnchorStyles.Right | AnchorStyles.Top, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(108, 92, 231), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(820, 3), Cursor = Cursors.Hand };
        restart.FlatAppearance.BorderSize = 0;
        restart.Click += (_, _) => StartGame();
        footer.Controls.Add(restart);
        footer.Resize += (_, _) => restart.Left = footer.ClientSize.Width - restart.Width;
        root.Controls.Add(footer, 0, 2);

        _timer = new System.Windows.Forms.Timer { Interval = 16 };
        _timer.Tick += (_, _) =>
        {
            _game.Update();
            _scoreLabel.Text = _game.Score.ToString();
            _bestLabel.Text = _game.BestScore.ToString();
            _canvas.Invalidate();
        };
        _timer.Start();
        KeyDown += OnKeyDown;
        _canvas.MouseDown += (_, _) => { Focus(); _game.Flap(); };
        Shown += (_, _) => Focus();
    }

    private static Label MetricCard(string caption, string value, out Panel card)
    {
        card = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 39, 61), Margin = new Padding(5, 4, 5, 4) };
        var title = new Label { Text = caption, AutoSize = true, ForeColor = Color.FromArgb(149, 165, 190), Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(12, 7) };
        var score = new Label { Text = value, AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 16F, FontStyle.Bold), Location = new Point(12, 24) };
        card.Controls.Add(title);
        card.Controls.Add(score);
        return score;
    }

    private void StartGame()
    {
        _game.Start();
        _scoreLabel.Text = "0";
        _canvas.Focus();
        _canvas.Invalidate();
    }

    internal void PrepareGameScreenshot()
    {
        _game.Start();
        _canvas.Invalidate();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up)
        {
            _game.Flap();
            _canvas.Invalidate();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Enter && _game.State == GameState.GameOver)
        {
            StartGame();
        }
    }
}

internal sealed class GameCanvas : Control
{
    private readonly GameEngine game;

    public GameCanvas(GameEngine game)
    {
        this.game = game;
        DoubleBuffered = true;
        BackColor = Color.FromArgb(128, 202, 245);
        TabStop = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle bounds = ClientRectangle;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        using var sky = new System.Drawing.Drawing2D.LinearGradientBrush(bounds, Color.FromArgb(115, 196, 237), Color.FromArgb(225, 244, 250), 90f);
        g.FillRectangle(sky, bounds);
        DrawCloud(g, 112, 108, 1f);
        DrawCloud(g, 720, 78, .8f);

        float sx = bounds.Width / (float)GameEngine.Width;
        float sy = bounds.Height / (float)GameEngine.Height;
        var state = g.Save();
        g.ScaleTransform(sx, sy);
        foreach (PipePair pipe in game.Pipes)
        {
            DrawPipe(g, pipe.X, 0, GameEngine.PipeWidth, pipe.GapTop, true);
            DrawPipe(g, pipe.X, pipe.GapTop + GameEngine.GapHeight, GameEngine.PipeWidth,
                GameEngine.Height - GameEngine.GroundHeight - pipe.GapTop - GameEngine.GapHeight, false);
        }
        DrawGround(g);
        DrawBird(g, game.Bird);
        DrawGameState(g);
        g.Restore(state);
    }

    private static void DrawCloud(Graphics g, float x, float y, float scale)
    {
        using var brush = new SolidBrush(Color.FromArgb(185, 255, 255, 255));
        g.FillEllipse(brush, x, y + 16 * scale, 65 * scale, 28 * scale);
        g.FillEllipse(brush, x + 20 * scale, y, 42 * scale, 44 * scale);
        g.FillEllipse(brush, x + 44 * scale, y + 12 * scale, 45 * scale, 30 * scale);
    }

    private static void DrawPipe(Graphics g, float x, float y, float width, float height, bool top)
    {
        if (height <= 0) return;
        using var fill = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(x, y, width, height), Color.FromArgb(62, 174, 94), Color.FromArgb(27, 116, 66), 0f);
        g.FillRectangle(fill, x + 8, y, width - 16, height);
        g.DrawRectangle(Pens.DarkGreen, x + 8, y, width - 16, height);
        float capY = top ? height - 22 : y;
        g.FillRectangle(Brushes.ForestGreen, x, capY, width, 22);
        g.DrawRectangle(Pens.DarkGreen, x, capY, width, 22);
        using var highlight = new Pen(Color.FromArgb(135, 225, 150), 3);
        g.DrawLine(highlight, x + 18, y + (top ? 4 : 25), x + 18, y + height - (top ? 28 : 3));
    }

    private static void DrawGround(Graphics g)
    {
        int top = GameEngine.Height - GameEngine.GroundHeight;
        using var grass = new SolidBrush(Color.FromArgb(90, 187, 91));
        using var dirt = new SolidBrush(Color.FromArgb(215, 187, 123));
        g.FillRectangle(grass, 0, top, GameEngine.Width, 14);
        g.FillRectangle(dirt, 0, top + 14, GameEngine.Width, GameEngine.GroundHeight - 14);
        using var line = new Pen(Color.FromArgb(155, 127, 79), 2);
        for (int x = -10; x < GameEngine.Width; x += 38)
            g.DrawLine(line, x, top + 30, x + 18, top + 30);
    }

    private static void DrawBird(Graphics g, Bird bird)
    {
        RectangleF body = bird.Bounds;
        g.FillEllipse(Brushes.Gold, body);
        g.DrawEllipse(new Pen(Color.FromArgb(180, 114, 28), 2), body);
        g.FillEllipse(Brushes.Orange, body.X + 3, body.Y + 15, 20, 13);
        g.FillEllipse(Brushes.White, body.X + 20, body.Y + 7, 11, 11);
        g.FillEllipse(Brushes.Black, body.X + 26, body.Y + 11, 4, 4);
        PointF[] beak = [new(body.Right - 2, body.Y + 19), new(body.Right + 12, body.Y + 23), new(body.Right - 2, body.Y + 28)];
        g.FillPolygon(Brushes.OrangeRed, beak);
    }

    private void DrawGameState(Graphics g)
    {
        if (game.State == GameState.Running)
        {
            using var scoreFont = new Font("Segoe UI", 33, FontStyle.Bold);
            using var shadow = new SolidBrush(Color.FromArgb(110, 19, 43, 68));
            using var white = new SolidBrush(Color.White);
            string score = game.Score.ToString();
            SizeF size = g.MeasureString(score, scoreFont);
            g.DrawString(score, scoreFont, shadow, GameEngine.Width / 2 - size.Width / 2 + 2, 35 + 3);
            g.DrawString(score, scoreFont, white, GameEngine.Width / 2 - size.Width / 2, 35);
            return;
        }

        using var overlay = new SolidBrush(Color.FromArgb(160, 17, 31, 51));
        g.FillRoundedRectangle(overlay, new Rectangle(275, 185, 410, 170), 22);
        using var heading = new Font("Segoe UI", 25, FontStyle.Bold);
        using var copy = new Font("Segoe UI", 13, FontStyle.Bold);
        using var whiteBrush = new SolidBrush(Color.White);
        using var muted = new SolidBrush(Color.FromArgb(220, 231, 245));
        string title = game.State == GameState.Ready ? "HAZIR MISIN?" : "OYUN BİTTİ";
        SizeF titleSize = g.MeasureString(title, heading);
        g.DrawString(title, heading, whiteBrush, GameEngine.Width / 2 - titleSize.Width / 2, 213);
        string subtitle = game.State == GameState.Ready ? "SPACE veya ↑ ile başla" : $"Skor {game.Score}  ·  Yeniden başlamak için Enter";
        SizeF subSize = g.MeasureString(subtitle, copy);
        g.DrawString(subtitle, copy, muted, GameEngine.Width / 2 - subSize.Width / 2, 272);
    }
}

internal static class GraphicsExtensions
{
    public static void FillRoundedRectangle(this Graphics graphics, Brush brush, Rectangle bounds, int radius)
    {
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        int d = radius * 2;
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        graphics.FillPath(brush, path);
    }
}
