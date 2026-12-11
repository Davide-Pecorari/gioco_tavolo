namespace gioco_tavolo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_dado = new Button();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pct_pedina = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct_pedina).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // btn_dado
            // 
            btn_dado.Location = new Point(107, 231);
            btn_dado.Name = "btn_dado";
            btn_dado.Size = new Size(97, 23);
            btn_dado.TabIndex = 1;
            btn_dado.Text = "LANCIA DADO";
            btn_dado.UseVisualStyleBackColor = true;
            btn_dado.Click += btn_dado_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(133, 213);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(93, 59);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(131, 119);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pct_pedina
            // 
            pct_pedina.Image = (Image)resources.GetObject("pct_pedina.Image");
            pct_pedina.Location = new Point(280, 397);
            pct_pedina.Name = "pct_pedina";
            pct_pedina.Size = new Size(62, 41);
            pct_pedina.SizeMode = PictureBoxSizeMode.StretchImage;
            pct_pedina.TabIndex = 4;
            pct_pedina.TabStop = false;
            pct_pedina.Click += pictureBox1_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(280, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(508, 426);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pct_pedina);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(label1);
            Controls.Add(btn_dado);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct_pedina).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_dado;
        private Label label1;
        private PictureBox pictureBox2;
        private PictureBox pct_pedina;
        private PictureBox pictureBox3;
    }
}
