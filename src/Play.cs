using System;
using System.Drawing;
using System.Windows.Forms;
using FaceRecognition;

namespace MYFACE
{
    public partial class Play : Form
    {
        private readonly RoundState round = new RoundState();
        private readonly Random random = new Random();
        private FaceRec_Location tracker;
        private bool cameraReady;
        private bool resultShown;
        private int emptyFrames;
        private readonly PictureBox basket = new PictureBox();
        private readonly PictureBox catchArea = new PictureBox();
        private readonly PictureBox[] fruits = { new PictureBox(), new PictureBox(), new PictureBox(), new PictureBox(), new PictureBox() };
        public Play()
        {
            InitializeComponent();
            Text = "Face-controlled Fruit Catcher";
        }
        private void Play_Load(object sender, EventArgs e)
        {
            try
            {
                tracker = new FaceRec_Location();
                tracker.openCamera(pictureBox1, false);
                cameraReady = true;
            }
            catch (Exception)
            {
                CameraUnavailable();
            }
        }
        private void CameraUnavailable()
        {
            timer_play.Enabled = false;
            cameraReady = false;
            button_start.Enabled = false;
            button_start.Visible = true;
            MessageBox.Show(this, "Camera unavailable. Connect a webcam, allow camera access and restart the game.", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Spawn(PictureBox fruit)
        {
            fruit.Size = new Size(50, 50);
            fruit.SizeMode = PictureBoxSizeMode.Zoom;
            fruit.Location = new Point(random.Next(0, 320), -random.Next(100, 500));
            Image[] images = { Properties.Resources.apple, Properties.Resources.banana, Properties.Resources.cherry,
                Properties.Resources.grapes, Properties.Resources.orrange, Properties.Resources.strawberry, Properties.Resources.water_melon };
            fruit.Image = images[random.Next(images.Length)];
            if (fruit.Parent != pictureBox1) pictureBox1.Controls.Add(fruit);
            fruit.BringToFront();
        }
        private void LoadBasket()
        {
            basket.Size = new Size(120, 60);
            basket.SizeMode = PictureBoxSizeMode.Zoom;
            basket.Image = Properties.Resources.basket;
            catchArea.Size = new Size(120, 5);
            catchArea.BackColor = Color.Silver;
            if (basket.Parent != pictureBox1) pictureBox1.Controls.Add(basket);
            if (catchArea.Parent != pictureBox1) pictureBox1.Controls.Add(catchArea);
            basket.BringToFront();
            catchArea.BringToFront();
        }
        private void DisplayRound()
        {
            label1.Text = "Score : " + round.Score;
            pictureBox_heart1.Visible = round.Lives >= 1;
            pictureBox_heart2.Visible = round.Lives >= 2;
            pictureBox_heart3.Visible = round.Lives >= 3;
            pictureBox_heart4.Visible = round.Lives >= 4;
        }
        private void button_start_Click(object sender, EventArgs e)
        {
            if (!cameraReady) return;
            round.Start();
            resultShown = false;
            emptyFrames = 0;
            foreach (PictureBox fruit in fruits) Spawn(fruit);
            LoadBasket();
            DisplayRound();
            button_start.Visible = false;
            timer_play.Enabled = true;
        }
        private void timer_play_Tick(object sender, EventArgs e)
        {
            if (!round.IsRunning || !cameraReady) return;
            if (pictureBox1.Image == null && pictureBox1.BackgroundImage == null)
            {
                if (++emptyFrames >= 50) CameraUnavailable();
                return;
            }
            emptyFrames = 0;
            try
            {
                int x = Math.Max(0, Math.Min(pictureBox1.Width - basket.Width, tracker.getFaceLocation_X));
                int y = Math.Max(0, Math.Min(pictureBox1.Height - basket.Height, tracker.getFaceLocation_Y - 60));
                basket.Location = catchArea.Location = new Point(x, y);
                foreach (PictureBox fruit in fruits)
                {
                    if (!round.IsRunning) break;
                    fruit.Top += 3;
                    if (fruit.Top >= 500)
                    {
                        round.Miss();
                        if (round.IsRunning) Spawn(fruit);
                    }
                    else if (catchArea.Bounds.IntersectsWith(fruit.Bounds))
                    {
                        round.Catch();
                        if (round.IsRunning) Spawn(fruit);
                    }
                }
                DisplayRound();
                if (!round.IsRunning && !resultShown)
                {
                    resultShown = true;
                    timer_play.Enabled = false;
                    button_start.Visible = true;
                    MessageBox.Show(this, round.Result == "win" ? "You Win!" : "Game Over", "Game Result");
                }
            }
            catch (Exception)
            {
                CameraUnavailable();
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer_play.Stop();
            var disposable = (object)tracker as IDisposable;
            if (disposable != null) disposable.Dispose();
            base.OnFormClosed(e);
        }
    }
}
