
namespace Tetris
{
    partial class form_game
    {
        /// <summary>
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný Návrhářem Windows Form

        /// <summary>
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pb_viewport = new System.Windows.Forms.PictureBox();
            this.timer_main = new System.Windows.Forms.Timer(this.components);
            this.score = new System.Windows.Forms.GroupBox();
            this.lbl_Score = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbl_Lines = new System.Windows.Forms.Label();
            this.timer_automatic = new System.Windows.Forms.Timer(this.components);
            this.pb_hold = new System.Windows.Forms.PictureBox();
            this.gb_Active = new System.Windows.Forms.GroupBox();
            this.pb_next = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.timer_automaticFast = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pb_viewport)).BeginInit();
            this.score.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_hold)).BeginInit();
            this.gb_Active.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_next)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // pb_viewport
            // 
            this.pb_viewport.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.pb_viewport.Location = new System.Drawing.Point(12, 12);
            this.pb_viewport.Name = "pb_viewport";
            this.pb_viewport.Size = new System.Drawing.Size(200, 400);
            this.pb_viewport.TabIndex = 0;
            this.pb_viewport.TabStop = false;
            this.pb_viewport.Paint += new System.Windows.Forms.PaintEventHandler(this.pb_viewport_Paint);
            // 
            // timer_main
            // 
            this.timer_main.Enabled = true;
            this.timer_main.Interval = 1;
            this.timer_main.Tick += new System.EventHandler(this.timer_main_Tick);
            // 
            // score
            // 
            this.score.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.score.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.score.Controls.Add(this.lbl_Score);
            this.score.Font = new System.Drawing.Font("Franklin Gothic Book", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.score.Location = new System.Drawing.Point(268, 128);
            this.score.Name = "score";
            this.score.Size = new System.Drawing.Size(118, 76);
            this.score.TabIndex = 1;
            this.score.TabStop = false;
            this.score.Text = "Score";
            // 
            // lbl_Score
            // 
            this.lbl_Score.AutoSize = true;
            this.lbl_Score.Location = new System.Drawing.Point(6, 34);
            this.lbl_Score.Name = "lbl_Score";
            this.lbl_Score.Size = new System.Drawing.Size(111, 34);
            this.lbl_Score.TabIndex = 0;
            this.lbl_Score.Text = "000000";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Franklin Gothic Book", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(268, 292);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(118, 76);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Level";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 34);
            this.label2.TabIndex = 0;
            this.label2.Text = "00";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox2.Controls.Add(this.lbl_Lines);
            this.groupBox2.Font = new System.Drawing.Font("Franklin Gothic Book", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(267, 210);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(118, 76);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Lines";
            // 
            // lbl_Lines
            // 
            this.lbl_Lines.AutoSize = true;
            this.lbl_Lines.Location = new System.Drawing.Point(6, 34);
            this.lbl_Lines.Name = "lbl_Lines";
            this.lbl_Lines.Size = new System.Drawing.Size(63, 34);
            this.lbl_Lines.TabIndex = 0;
            this.lbl_Lines.Text = "000";
            // 
            // timer_automatic
            // 
            this.timer_automatic.Enabled = true;
            this.timer_automatic.Interval = 300;
            this.timer_automatic.Tick += new System.EventHandler(this.timer_automatic_Tick);
            // 
            // pb_hold
            // 
            this.pb_hold.Location = new System.Drawing.Point(0, 30);
            this.pb_hold.Name = "pb_hold";
            this.pb_hold.Size = new System.Drawing.Size(80, 80);
            this.pb_hold.TabIndex = 4;
            this.pb_hold.TabStop = false;
            // 
            // gb_Active
            // 
            this.gb_Active.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gb_Active.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.gb_Active.Controls.Add(this.pb_next);
            this.gb_Active.Font = new System.Drawing.Font("Franklin Gothic Book", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.gb_Active.Location = new System.Drawing.Point(268, 12);
            this.gb_Active.Name = "gb_Active";
            this.gb_Active.Size = new System.Drawing.Size(80, 110);
            this.gb_Active.TabIndex = 2;
            this.gb_Active.TabStop = false;
            this.gb_Active.Text = "Next";
            // 
            // pb_next
            // 
            this.pb_next.Location = new System.Drawing.Point(0, 30);
            this.pb_next.Name = "pb_next";
            this.pb_next.Size = new System.Drawing.Size(80, 80);
            this.pb_next.TabIndex = 9;
            this.pb_next.TabStop = false;
            this.pb_next.Paint += new System.Windows.Forms.PaintEventHandler(this.pb_next_Paint);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox3.Controls.Add(this.pb_hold);
            this.groupBox3.Font = new System.Drawing.Font("Franklin Gothic Book", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.groupBox3.Location = new System.Drawing.Point(354, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(80, 110);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Hold";
            // 
            // timer_automaticFast
            // 
            this.timer_automaticFast.Enabled = true;
            this.timer_automaticFast.Tick += new System.EventHandler(this.timer_automaticFast_Tick);
            // 
            // form_game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(484, 461);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.gb_Active);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.score);
            this.Controls.Add(this.pb_viewport);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(500, 500);
            this.Name = "form_game";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tetris";
            this.Load += new System.EventHandler(this.form_game_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.form_game_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.form_game_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.pb_viewport)).EndInit();
            this.score.ResumeLayout(false);
            this.score.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_hold)).EndInit();
            this.gb_Active.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb_next)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pb_viewport;
        private System.Windows.Forms.Timer timer_main;
        private System.Windows.Forms.GroupBox score;
        private System.Windows.Forms.Label lbl_Score;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lbl_Lines;
        private System.Windows.Forms.Timer timer_automatic;
        private System.Windows.Forms.PictureBox pb_hold;
        private System.Windows.Forms.GroupBox gb_Active;
        private System.Windows.Forms.PictureBox pb_next;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Timer timer_automaticFast;
    }
}

