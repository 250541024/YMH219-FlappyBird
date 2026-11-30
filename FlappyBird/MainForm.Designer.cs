namespace FlappyBird
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            canvas = new FlappyBird.Controls.GameCanvas();
            lblCanvasScore = new System.Windows.Forms.Label();
            lblMessage = new System.Windows.Forms.Label();
            pnlGameOver = new System.Windows.Forms.Panel();
            lblGameOverTitle = new System.Windows.Forms.Label();
            lblGameOverScore = new System.Windows.Forms.Label();
            lblGameOverBest = new System.Windows.Forms.Label();
            btnGameOverRestart = new System.Windows.Forms.Button();
            pnlSide = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblInfoTitle = new System.Windows.Forms.Label();
            lblScore = new System.Windows.Forms.Label();
            lblHighScore = new System.Windows.Forms.Label();
            lblLevel = new System.Windows.Forms.Label();
            lblSpeed = new System.Windows.Forms.Label();
            lblState = new System.Windows.Forms.Label();
            lblDifficulty = new System.Windows.Forms.Label();
            cmbDifficulty = new System.Windows.Forms.ComboBox();
            btnNewGame = new System.Windows.Forms.Button();
            btnPause = new System.Windows.Forms.Button();
            btnRestart = new System.Windows.Forms.Button();
            lblHelp = new System.Windows.Forms.Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            canvas.SuspendLayout();
            pnlSide.SuspendLayout();
            SuspendLayout();
            //
            // canvas
            //
            canvas.Controls.Add(pnlGameOver);
            canvas.Controls.Add(lblMessage);
            canvas.Controls.Add(lblCanvasScore);
            canvas.Location = new System.Drawing.Point(0, 0);
            canvas.Name = "canvas";
            canvas.Size = new System.Drawing.Size(480, 600);
            canvas.TabIndex = 0;
            //
            // lblCanvasScore
            //
            lblCanvasScore.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblCanvasScore.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            lblCanvasScore.ForeColor = System.Drawing.Color.White;
            lblCanvasScore.Location = new System.Drawing.Point(185, 14);
            lblCanvasScore.Name = "lblCanvasScore";
            lblCanvasScore.Size = new System.Drawing.Size(110, 60);
            lblCanvasScore.Text = "0";
            lblCanvasScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblMessage
            //
            lblMessage.BackColor = System.Drawing.Color.FromArgb(220, 255, 255, 255);
            lblMessage.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblMessage.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblMessage.Location = new System.Drawing.Point(60, 330);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new System.Drawing.Size(360, 70);
            lblMessage.Text = "Başlamak için SPACE veya ↑ tuşuna basın";
            lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlGameOver
            //
            pnlGameOver.BackColor = System.Drawing.Color.White;
            pnlGameOver.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlGameOver.Controls.Add(btnGameOverRestart);
            pnlGameOver.Controls.Add(lblGameOverBest);
            pnlGameOver.Controls.Add(lblGameOverScore);
            pnlGameOver.Controls.Add(lblGameOverTitle);
            pnlGameOver.Location = new System.Drawing.Point(80, 160);
            pnlGameOver.Name = "pnlGameOver";
            pnlGameOver.Size = new System.Drawing.Size(320, 230);
            pnlGameOver.Visible = false;
            //
            // lblGameOverTitle
            //
            lblGameOverTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblGameOverTitle.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            lblGameOverTitle.Location = new System.Drawing.Point(0, 14);
            lblGameOverTitle.Name = "lblGameOverTitle";
            lblGameOverTitle.Size = new System.Drawing.Size(318, 50);
            lblGameOverTitle.Text = "GAME OVER";
            lblGameOverTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblGameOverScore
            //
            lblGameOverScore.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblGameOverScore.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblGameOverScore.Location = new System.Drawing.Point(0, 70);
            lblGameOverScore.Name = "lblGameOverScore";
            lblGameOverScore.Size = new System.Drawing.Size(318, 32);
            lblGameOverScore.Text = "Skor: 0";
            lblGameOverScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblGameOverBest
            //
            lblGameOverBest.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblGameOverBest.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblGameOverBest.Location = new System.Drawing.Point(0, 104);
            lblGameOverBest.Name = "lblGameOverBest";
            lblGameOverBest.Size = new System.Drawing.Size(318, 50);
            lblGameOverBest.Text = "En yüksek skor: 0";
            lblGameOverBest.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnGameOverRestart
            //
            btnGameOverRestart.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnGameOverRestart.FlatAppearance.BorderSize = 0;
            btnGameOverRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGameOverRestart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnGameOverRestart.ForeColor = System.Drawing.Color.White;
            btnGameOverRestart.Location = new System.Drawing.Point(60, 166);
            btnGameOverRestart.Name = "btnGameOverRestart";
            btnGameOverRestart.Size = new System.Drawing.Size(200, 40);
            btnGameOverRestart.TabStop = false;
            btnGameOverRestart.Text = "Yeniden Başlat (R)";
            btnGameOverRestart.UseVisualStyleBackColor = false;
            //
            // pnlSide
            //
            pnlSide.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlSide.Controls.Add(lblHelp);
            pnlSide.Controls.Add(btnRestart);
            pnlSide.Controls.Add(btnPause);
            pnlSide.Controls.Add(btnNewGame);
            pnlSide.Controls.Add(cmbDifficulty);
            pnlSide.Controls.Add(lblDifficulty);
            pnlSide.Controls.Add(lblState);
            pnlSide.Controls.Add(lblSpeed);
            pnlSide.Controls.Add(lblLevel);
            pnlSide.Controls.Add(lblHighScore);
            pnlSide.Controls.Add(lblScore);
            pnlSide.Controls.Add(lblInfoTitle);
            pnlSide.Controls.Add(lblSubtitle);
            pnlSide.Controls.Add(lblTitle);
            pnlSide.Location = new System.Drawing.Point(480, 0);
            pnlSide.Name = "pnlSide";
            pnlSide.Size = new System.Drawing.Size(280, 600);
            pnlSide.TabIndex = 1;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(18, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Flappy Bird";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new System.Drawing.Point(22, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "YMH 219 · NTP Uygulama Ödevi";
            //
            // lblInfoTitle
            //
            lblInfoTitle.AutoSize = true;
            lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
            lblInfoTitle.Location = new System.Drawing.Point(20, 100);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Text = "OYUN BİLGİSİ";
            //
            // lblScore
            //
            lblScore.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblScore.ForeColor = System.Drawing.Color.White;
            lblScore.Location = new System.Drawing.Point(20, 128);
            lblScore.Name = "lblScore";
            lblScore.Size = new System.Drawing.Size(240, 26);
            lblScore.Text = "Skor: 0";
            //
            // lblHighScore
            //
            lblHighScore.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblHighScore.ForeColor = System.Drawing.Color.White;
            lblHighScore.Location = new System.Drawing.Point(20, 156);
            lblHighScore.Name = "lblHighScore";
            lblHighScore.Size = new System.Drawing.Size(240, 26);
            lblHighScore.Text = "En yüksek skor: 0";
            //
            // lblLevel
            //
            lblLevel.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblLevel.ForeColor = System.Drawing.Color.White;
            lblLevel.Location = new System.Drawing.Point(20, 184);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new System.Drawing.Size(240, 26);
            lblLevel.Text = "Seviye: 1";
            //
            // lblSpeed
            //
            lblSpeed.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblSpeed.ForeColor = System.Drawing.Color.White;
            lblSpeed.Location = new System.Drawing.Point(20, 212);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new System.Drawing.Size(240, 26);
            lblSpeed.Text = "Hız: -";
            //
            // lblState
            //
            lblState.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblState.ForeColor = System.Drawing.Color.White;
            lblState.Location = new System.Drawing.Point(20, 248);
            lblState.Name = "lblState";
            lblState.Size = new System.Drawing.Size(240, 34);
            lblState.Text = "HAZIR";
            lblState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDifficulty
            //
            lblDifficulty.AutoSize = true;
            lblDifficulty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblDifficulty.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
            lblDifficulty.Location = new System.Drawing.Point(20, 300);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Text = "ZORLUK";
            //
            // cmbDifficulty
            //
            cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbDifficulty.Font = new System.Drawing.Font("Segoe UI", 11F);
            cmbDifficulty.Location = new System.Drawing.Point(20, 326);
            cmbDifficulty.Name = "cmbDifficulty";
            cmbDifficulty.Size = new System.Drawing.Size(240, 28);
            cmbDifficulty.TabStop = false;
            //
            // btnNewGame
            //
            btnNewGame.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            btnNewGame.FlatAppearance.BorderSize = 0;
            btnNewGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNewGame.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnNewGame.ForeColor = System.Drawing.Color.White;
            btnNewGame.Location = new System.Drawing.Point(20, 372);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new System.Drawing.Size(240, 40);
            btnNewGame.TabStop = false;
            btnNewGame.Text = "Yeni Oyun (N)";
            btnNewGame.UseVisualStyleBackColor = false;
            //
            // btnPause
            //
            btnPause.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPause.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnPause.ForeColor = System.Drawing.Color.White;
            btnPause.Location = new System.Drawing.Point(20, 420);
            btnPause.Name = "btnPause";
            btnPause.Size = new System.Drawing.Size(240, 40);
            btnPause.TabStop = false;
            btnPause.Text = "Duraklat (P)";
            btnPause.UseVisualStyleBackColor = false;
            //
            // btnRestart
            //
            btnRestart.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnRestart.FlatAppearance.BorderSize = 0;
            btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRestart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnRestart.ForeColor = System.Drawing.Color.White;
            btnRestart.Location = new System.Drawing.Point(20, 468);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new System.Drawing.Size(240, 40);
            btnRestart.TabStop = false;
            btnRestart.Text = "Yeniden Başlat (R)";
            btnRestart.UseVisualStyleBackColor = false;
            //
            // lblHelp
            //
            lblHelp.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblHelp.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblHelp.Location = new System.Drawing.Point(20, 520);
            lblHelp.Name = "lblHelp";
            lblHelp.Size = new System.Drawing.Size(240, 70);
            lblHelp.Text = "SPACE / ↑ : zıpla\r\nP / Esc : duraklat / devam et\r\nN : yeni oyun   R : yeniden başlat";
            //
            // gameTimer
            //
            gameTimer.Interval = 20;
            //
            // MainForm
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(760, 600);
            Controls.Add(pnlSide);
            Controls.Add(canvas);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Flappy Bird - YMH219";
            canvas.ResumeLayout(false);
            pnlSide.ResumeLayout(false);
            pnlSide.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlappyBird.Controls.GameCanvas canvas;
        private System.Windows.Forms.Label lblCanvasScore;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Panel pnlGameOver;
        private System.Windows.Forms.Label lblGameOverTitle;
        private System.Windows.Forms.Label lblGameOverScore;
        private System.Windows.Forms.Label lblGameOverBest;
        private System.Windows.Forms.Button btnGameOverRestart;
        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblHighScore;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.Timer gameTimer;
    }
}
