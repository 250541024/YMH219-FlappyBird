using System;
using System.Drawing;
using System.Windows.Forms;
using FlappyBird.Core;

namespace FlappyBird
{
    /// <summary>
    /// Ana pencere: solda oyun alanı (GameCanvas), sağda oyun bilgileri ve düğmeler.
    /// Oyun döngüsü gameTimer'ın Tick olayıdır; klavye girişi KeyDown/KeyUp/PreviewKeyDown
    /// olaylarıyla alınır. Skor, hız ve durum GameSession nesnesinde tutulur; form bu nesnenin
    /// olaylarına abone olarak ekrandaki bilgileri günceller.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color ReadyColor = Color.FromArgb(100, 116, 139);
        private static readonly Color PlayingColor = Color.FromArgb(22, 163, 74);
        private static readonly Color PausedColor = Color.FromArgb(217, 119, 6);
        private static readonly Color GameOverColor = Color.FromArgb(220, 38, 38);

        private readonly FlappyGame game;
        private readonly GameSession session = new GameSession();
        private int frame;

        // Tuş basılı tutulduğunda Windows KeyDown'ı tekrar tekrar gönderir.
        // Kuşun her basışta yalnızca bir kez zıplaması için tuşun bırakılması (KeyUp) beklenir.
        private bool flapKeyHeld;

        public MainForm()
        {
            InitializeComponent();

            game = new FlappyGame(canvas);
            lblCanvasScore.BringToFront(); // Yazılar ve Game Over paneli oyun nesnelerinin önünde kalsın
            lblMessage.BringToFront();
            pnlGameOver.BringToFront();

            session.ScoreChanged += Session_ScoreChanged;
            session.StateChanged += Session_StateChanged;

            KeyPreview = true; // Klavye olayları önce forma gelsin (hangi kontrol odakta olursa olsun)
            KeyDown += MainForm_KeyDown;
            KeyUp += MainForm_KeyUp;
            canvas.PreviewKeyDown += Canvas_PreviewKeyDown;

            btnNewGame.Click += BtnNewGame_Click;
            btnRestart.Click += BtnRestart_Click;
            btnGameOverRestart.Click += BtnRestart_Click;
            btnPause.Click += BtnPause_Click;

            gameTimer.Interval = GameSettings.TimerInterval;
            gameTimer.Tick += GameTimer_Tick;

            StartNewGame();
            gameTimer.Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            canvas.Focus();
        }

        // ---------------------------------------------------------------
        //  Oyun döngüsü
        // ---------------------------------------------------------------

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            switch (session.State)
            {
                case GameState.Ready:
                    frame++;
                    game.UpdateScenery();
                    game.Bird.Hover(frame);
                    break;

                case GameState.Playing:
                    game.UpdateScenery();
                    game.Bird.Update();
                    game.UpdateObstacles();

                    for (int i = game.CountPassedObstacles(); i > 0; i--)
                        session.AddPoint();

                    if (game.CheckCollision())
                    {
                        if (game.Bird.IsOnGround) game.Bird.LandOnGround();
                        session.EndGame();
                    }
                    break;

                // Paused ve GameOver: hiçbir şey hareket etmez
            }
        }

        /// <summary>Yeni oyun: dünya ve skor sıfırlanır, oyun ilk tuşu bekler.</summary>
        private void StartNewGame()
        {
            game.Speed = session.Speed;
            game.ResetWorld();
            session.Reset();
            canvas.Focus();
        }

        // ---------------------------------------------------------------
        //  GameSession olayları → ekran
        // ---------------------------------------------------------------

        private void Session_ScoreChanged(object sender, EventArgs e)
        {
            lblCanvasScore.Text = session.Score.ToString();
            lblScore.Text = "Skor: " + session.Score;
            lblHighScore.Text = "En yüksek skor: " + session.HighScore;
            lblSpeed.Text = "Hız: " + session.Speed.ToString("0.0") + " px/kare";
        }

        private void Session_StateChanged(object sender, EventArgs e)
        {
            switch (session.State)
            {
                case GameState.Ready:
                    SetStateLabel("HAZIR", ReadyColor);
                    ShowMessage("Başlamak için SPACE veya ↑ tuşuna basın");
                    pnlGameOver.Visible = false;
                    break;
                case GameState.Playing:
                    SetStateLabel("OYUNDA", PlayingColor);
                    lblMessage.Visible = false;
                    break;
                case GameState.Paused:
                    SetStateLabel("DURAKLATILDI", PausedColor);
                    ShowMessage("Duraklatıldı\nDevam etmek için P tuşuna basın");
                    break;
                case GameState.GameOver:
                    SetStateLabel("OYUN BİTTİ", GameOverColor);
                    ShowGameOver();
                    break;
            }

            bool canPause = session.State == GameState.Playing || session.State == GameState.Paused;
            btnPause.Enabled = canPause;
            btnPause.BackColor = canPause ? PausedColor : Color.FromArgb(71, 85, 105);
            btnPause.Text = session.State == GameState.Paused ? "Devam Et (P)" : "Duraklat (P)";
        }

        private void ShowGameOver()
        {
            lblGameOverScore.Text = "Skor: " + session.Score;
            lblGameOverBest.Text = session.IsNewRecord
                ? "YENİ REKOR!\nEn yüksek skor: " + session.HighScore
                : "En yüksek skor: " + session.HighScore;
            lblGameOverBest.ForeColor = session.IsNewRecord ? Color.FromArgb(22, 163, 74) : Color.FromArgb(71, 85, 105);
            pnlGameOver.Visible = true;
            pnlGameOver.BringToFront();
        }

        private void SetStateLabel(string text, Color color)
        {
            lblState.Text = text;
            lblState.BackColor = color;
        }

        private void ShowMessage(string text)
        {
            lblMessage.Text = text;
            lblMessage.Visible = true;
            lblMessage.BringToFront();
        }

        // ---------------------------------------------------------------
        //  Düğmeler
        // ---------------------------------------------------------------

        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            session.TogglePause();
            canvas.Focus(); // Odak düğmede kalırsa SPACE düğmeye basar
        }

        // ---------------------------------------------------------------
        //  Klavye
        // ---------------------------------------------------------------

        /// <summary>
        /// Ok tuşları normalde odak değiştirmek için kullanılır ve KeyDown olayına ulaşmaz.
        /// PreviewKeyDown'da "giriş tuşu" olarak işaretlenince KeyDown'a gelirler.
        /// </summary>
        private void Canvas_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Space)
                e.IsInputKey = true;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Space:
                case Keys.Up:
                    if (!flapKeyHeld)
                    {
                        flapKeyHeld = true;
                        Flap();
                    }
                    break;
                case Keys.P:
                    session.TogglePause();
                    break;
                case Keys.R:
                case Keys.N:
                    StartNewGame();
                    break;
                default:
                    return;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
                flapKeyHeld = false;
        }

        private void Flap()
        {
            if (session.State == GameState.Ready)
                session.Begin();
            if (session.State == GameState.Playing)
                game.Bird.Flap();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            gameTimer.Stop();
            game.Dispose();
            base.OnFormClosed(e);
        }
    }
}
