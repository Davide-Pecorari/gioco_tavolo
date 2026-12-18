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
            pct_gioco = new PictureBox();
            pct_pedina1 = new PictureBox();
            lbl_turno = new Label();
            lbl_turno1 = new Label();
            lbl_turno2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct_pedina).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct_gioco).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct_pedina1).BeginInit();
            SuspendLayout();
            // 
            // btn_dado
            // 
            btn_dado.Location = new Point(12, 403);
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
            label1.Location = new Point(55, 213);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(12, 278);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(131, 119);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pct_pedina
            // 
            pct_pedina.Image = (Image)resources.GetObject("pct_pedina.Image");
            pct_pedina.Location = new Point(180, 403);
            pct_pedina.Name = "pct_pedina";
            pct_pedina.Size = new Size(52, 15);
            pct_pedina.SizeMode = PictureBoxSizeMode.StretchImage;
            pct_pedina.TabIndex = 4;
            pct_pedina.TabStop = false;
            // 
            // pct_gioco
            // 
            pct_gioco.Image = (Image)resources.GetObject("pct_gioco.Image");
            pct_gioco.Location = new Point(180, 2);
            pct_gioco.Name = "pct_gioco";
            pct_gioco.Size = new Size(617, 445);
            pct_gioco.SizeMode = PictureBoxSizeMode.StretchImage;
            pct_gioco.TabIndex = 5;
            pct_gioco.TabStop = false;
            // 
            // pct_pedina1
            // 
            pct_pedina1.Image = (Image)resources.GetObject("pct_pedina1.Image");
            pct_pedina1.Location = new Point(180, 424);
            pct_pedina1.Name = "pct_pedina1";
            pct_pedina1.Size = new Size(52, 15);
            pct_pedina1.SizeMode = PictureBoxSizeMode.StretchImage;
            pct_pedina1.TabIndex = 6;
            pct_pedina1.TabStop = false;
            pct_pedina1.Click += pictureBox1_Click;
            // 
            // lbl_turno
            // 
            lbl_turno.AutoSize = true;
            lbl_turno.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_turno.Location = new Point(21, 26);
            lbl_turno.Name = "lbl_turno";
            lbl_turno.Size = new Size(70, 21);
            lbl_turno.TabIndex = 7;
            lbl_turno.Text = "TURNO:";
            // 
            // lbl_turno1
            // 
            lbl_turno1.AutoSize = true;
            lbl_turno1.Location = new Point(21, 78);
            lbl_turno1.Name = "lbl_turno1";
            lbl_turno1.Size = new Size(51, 15);
            lbl_turno1.TabIndex = 8;
            lbl_turno1.Text = "Player 1:";
            // 
            // lbl_turno2
            // 
            lbl_turno2.AutoSize = true;
            lbl_turno2.Location = new Point(21, 128);
            lbl_turno2.Name = "lbl_turno2";
            lbl_turno2.Size = new Size(51, 15);
            lbl_turno2.TabIndex = 9;
            lbl_turno2.Text = "Player 2:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_turno2);
            Controls.Add(lbl_turno1);
            Controls.Add(lbl_turno);
            Controls.Add(pct_pedina1);
            Controls.Add(pct_pedina);
            Controls.Add(pct_gioco);
            Controls.Add(pictureBox2);
            Controls.Add(label1);
            Controls.Add(btn_dado);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct_pedina).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct_gioco).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct_pedina1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_dado;
        private Label label1;
        private PictureBox pictureBox2;
        private PictureBox pct_pedina;
        private PictureBox pct_gioco;
        private PictureBox pct_pedina1;
        private Label lbl_turno;
        private Label lbl_turno1;
        private Label lbl_turno2;
    }
}
