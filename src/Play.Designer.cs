
namespace MYFACE
{
    partial class Play
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer_play = new System.Windows.Forms.Timer(this.components);
            this.button_start = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox_heart1 = new System.Windows.Forms.PictureBox();
            this.pictureBox_heart2 = new System.Windows.Forms.PictureBox();
            this.pictureBox_heart3 = new System.Windows.Forms.PictureBox();
            this.pictureBox_heart4 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart4)).BeginInit();
            this.SuspendLayout();
            // 
            // timer_play
            // 
            this.timer_play.Interval = 40;
            this.timer_play.Tick += new System.EventHandler(this.timer_play_Tick);
            // 
            // button_start
            // 
            this.button_start.BackColor = System.Drawing.Color.Aqua;
            this.button_start.Location = new System.Drawing.Point(419, 236);
            this.button_start.Name = "button_start";
            this.button_start.Size = new System.Drawing.Size(173, 103);
            this.button_start.TabIndex = 1;
            this.button_start.Text = "PLAY";
            this.button_start.UseVisualStyleBackColor = false;
            this.button_start.Click += new System.EventHandler(this.button_start_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(973, 721);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1076, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Score : ";
            // 
            // pictureBox_heart1
            // 
            this.pictureBox_heart1.Image = global::MYFACE.Properties.Resources.heart;
            this.pictureBox_heart1.Location = new System.Drawing.Point(1138, 140);
            this.pictureBox_heart1.Name = "pictureBox_heart1";
            this.pictureBox_heart1.Size = new System.Drawing.Size(41, 33);
            this.pictureBox_heart1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_heart1.TabIndex = 3;
            this.pictureBox_heart1.TabStop = false;
            // 
            // pictureBox_heart2
            // 
            this.pictureBox_heart2.Image = global::MYFACE.Properties.Resources.heart;
            this.pictureBox_heart2.Location = new System.Drawing.Point(1081, 140);
            this.pictureBox_heart2.Name = "pictureBox_heart2";
            this.pictureBox_heart2.Size = new System.Drawing.Size(41, 33);
            this.pictureBox_heart2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_heart2.TabIndex = 4;
            this.pictureBox_heart2.TabStop = false;
            // 
            // pictureBox_heart3
            // 
            this.pictureBox_heart3.Image = global::MYFACE.Properties.Resources.heart;
            this.pictureBox_heart3.Location = new System.Drawing.Point(1256, 140);
            this.pictureBox_heart3.Name = "pictureBox_heart3";
            this.pictureBox_heart3.Size = new System.Drawing.Size(41, 33);
            this.pictureBox_heart3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_heart3.TabIndex = 5;
            this.pictureBox_heart3.TabStop = false;
            // 
            // pictureBox_heart4
            // 
            this.pictureBox_heart4.Image = global::MYFACE.Properties.Resources.heart;
            this.pictureBox_heart4.Location = new System.Drawing.Point(1198, 140);
            this.pictureBox_heart4.Name = "pictureBox_heart4";
            this.pictureBox_heart4.Size = new System.Drawing.Size(41, 33);
            this.pictureBox_heart4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_heart4.TabIndex = 6;
            this.pictureBox_heart4.TabStop = false;
            // 
            // Play
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1388, 721);
            this.Controls.Add(this.pictureBox_heart4);
            this.Controls.Add(this.pictureBox_heart3);
            this.Controls.Add(this.pictureBox_heart2);
            this.Controls.Add(this.pictureBox_heart1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_start);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Play";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Play";
            this.Load += new System.EventHandler(this.Play_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_heart4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer_play;
        private System.Windows.Forms.Button button_start;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox_heart1;
        private System.Windows.Forms.PictureBox pictureBox_heart2;
        private System.Windows.Forms.PictureBox pictureBox_heart3;
        private System.Windows.Forms.PictureBox pictureBox_heart4;
    }
}