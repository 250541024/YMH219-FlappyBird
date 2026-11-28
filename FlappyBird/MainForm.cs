using System;
using System.Windows.Forms;
using FlappyBird.Core;
using FlappyBird.Entities;

namespace FlappyBird
{
    /// <summary>
    /// Ana pencere: solda oyun alanı (GameCanvas), sağda oyun bilgileri ve düğmeler.
    /// Oyun döngüsü gameTimer'ın Tick olayıdır; klavye girişi KeyDown/KeyUp/PreviewKeyDown
    /// olaylarıyla alınır.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly FlappyGame game;
        private bool started;
        private int frame;

        // Tuş basılı tutulduğunda Windows KeyDown'ı tekrar tekrar gönderir.
        // Kuşun her basışta yalnızca bir kez zıplaması için tuşun bırakılması (KeyUp) beklenir.
        private bool flapKeyHeld;

        public MainForm()
        {
            InitializeComponent();

            game = new FlappyGame(canvas);
            lblCanvasScore.BringToFront(); // Yazılar oyun nesnelerinin önünde kalsın
            lblMessage.BringToFront();

            KeyPreview = true; // Klavye olayları önce forma gelsin (hangi kontrol odakta olursa olsun)
            KeyDown += MainForm_KeyDown;
            KeyUp += MainForm_KeyUp;
            canvas.PreviewKeyDown += Canvas_PreviewKeyDown;
            gameTimer.Interval = GameSettings.TimerInterval;
            gameTimer.Tick += GameTimer_Tick;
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
            frame++;
            game.UpdateScenery();
            if (!started)
            {
                game.Bird.Hover(frame);
                return;
            }

            game.Bird.Update();
            game.UpdateObstacles();

            // Zemine inen kuş başa döner (çarpışma ve Game Over sonraki aşamada)
            if (game.Bird.IsOnGround)
            {
                started = false;
                game.ResetWorld();
            }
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
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                if (!flapKeyHeld)
                {
                    flapKeyHeld = true;
                    started = true;
                    game.Bird.Flap();
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
                flapKeyHeld = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            gameTimer.Stop();
            game.Dispose();
            base.OnFormClosed(e);
        }
    }
}
