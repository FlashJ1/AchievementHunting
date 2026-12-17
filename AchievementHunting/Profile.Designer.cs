namespace AchievementHunting
{
    partial class Profile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Profile));
            bigProfileImage = new PictureBox();
            lbNickname = new Label();
            lbCountGames = new Label();
            LBGImage = new PictureBox();
            lbLastBeatenGame = new Label();
            lbMaxAchieveBeatenGame = new Label();
            MABGImage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)bigProfileImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LBGImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MABGImage).BeginInit();
            SuspendLayout();
            // 
            // bigProfileImage
            // 
            bigProfileImage.Location = new Point(12, 12);
            bigProfileImage.Name = "bigProfileImage";
            bigProfileImage.Size = new Size(128, 128);
            bigProfileImage.SizeMode = PictureBoxSizeMode.StretchImage;
            bigProfileImage.TabIndex = 0;
            bigProfileImage.TabStop = false;
            // 
            // lbNickname
            // 
            lbNickname.AutoSize = true;
            lbNickname.Font = new Font("Segoe UI Semibold", 36F, FontStyle.Bold);
            lbNickname.Location = new Point(146, 12);
            lbNickname.Name = "lbNickname";
            lbNickname.Size = new Size(239, 65);
            lbNickname.TabIndex = 1;
            lbNickname.Text = "nickname";
            // 
            // lbCountGames
            // 
            lbCountGames.AutoSize = true;
            lbCountGames.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lbCountGames.Location = new Point(146, 77);
            lbCountGames.Name = "lbCountGames";
            lbCountGames.Size = new Size(136, 30);
            lbCountGames.TabIndex = 2;
            lbCountGames.Text = "countGames";
            // 
            // LBGImage
            // 
            LBGImage.Location = new Point(10, 223);
            LBGImage.Name = "LBGImage";
            LBGImage.Size = new Size(460, 215);
            LBGImage.SizeMode = PictureBoxSizeMode.StretchImage;
            LBGImage.TabIndex = 4;
            LBGImage.TabStop = false;
            // 
            // lbLastBeatenGame
            // 
            lbLastBeatenGame.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbLastBeatenGame.Location = new Point(12, 143);
            lbLastBeatenGame.Name = "lbLastBeatenGame";
            lbLastBeatenGame.Size = new Size(460, 77);
            lbLastBeatenGame.TabIndex = 5;
            lbLastBeatenGame.Text = "Last Beaten Game";
            // 
            // lbMaxAchieveBeatenGame
            // 
            lbMaxAchieveBeatenGame.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbMaxAchieveBeatenGame.Location = new Point(478, 143);
            lbMaxAchieveBeatenGame.Name = "lbMaxAchieveBeatenGame";
            lbMaxAchieveBeatenGame.Size = new Size(460, 77);
            lbMaxAchieveBeatenGame.TabIndex = 6;
            lbMaxAchieveBeatenGame.Text = "Max Achievement Beaten Game";
            // 
            // MABGImage
            // 
            MABGImage.Location = new Point(478, 223);
            MABGImage.Name = "MABGImage";
            MABGImage.Size = new Size(460, 215);
            MABGImage.SizeMode = PictureBoxSizeMode.StretchImage;
            MABGImage.TabIndex = 7;
            MABGImage.TabStop = false;
            // 
            // Profile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(948, 451);
            Controls.Add(MABGImage);
            Controls.Add(lbMaxAchieveBeatenGame);
            Controls.Add(lbLastBeatenGame);
            Controls.Add(LBGImage);
            Controls.Add(lbCountGames);
            Controls.Add(lbNickname);
            Controls.Add(bigProfileImage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Profile";
            Text = "Profile";
            Load += Profile_Load;
            ((System.ComponentModel.ISupportInitialize)bigProfileImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)LBGImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)MABGImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox bigProfileImage;
        private Label lbNickname;
        private Label lbCountGames;
        private PictureBox LBGImage;
        private Label lbLastBeatenGame;
        private Label lbMaxAchieveBeatenGame;
        private PictureBox MABGImage;
    }
}