namespace Math
{
    partial class frmGame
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
            this.pnlGame = new System.Windows.Forms.Panel();
            this.lbCountConvergentAnswers = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.lbCountRigthAnswers = new System.Windows.Forms.Label();
            this.lbCountWrongAnswers = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbQuestionNumber = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.lbQuestion = new System.Windows.Forms.Label();
            this.lbHint = new System.Windows.Forms.Label();
            this.pnlGameResult = new System.Windows.Forms.Panel();
            this.btnRestart = new System.Windows.Forms.Button();
            this.lbNumberOfRigthAnswers = new System.Windows.Forms.Label();
            this.lbFace = new System.Windows.Forms.Label();
            this.lbResult = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.gbSimpleHint = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.pnlGame.SuspendLayout();
            this.pnlGameResult.SuspendLayout();
            this.gbSimpleHint.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGame
            // 
            this.pnlGame.BackColor = System.Drawing.Color.White;
            this.pnlGame.Controls.Add(this.lbCountConvergentAnswers);
            this.pnlGame.Controls.Add(this.label7);
            this.pnlGame.Controls.Add(this.btnNext);
            this.pnlGame.Controls.Add(this.btnCheck);
            this.pnlGame.Controls.Add(this.lbCountRigthAnswers);
            this.pnlGame.Controls.Add(this.lbCountWrongAnswers);
            this.pnlGame.Controls.Add(this.label3);
            this.pnlGame.Controls.Add(this.label2);
            this.pnlGame.Controls.Add(this.lbQuestionNumber);
            this.pnlGame.Controls.Add(this.label1);
            this.pnlGame.Controls.Add(this.txtAnswer);
            this.pnlGame.Controls.Add(this.lbQuestion);
            this.pnlGame.Location = new System.Drawing.Point(251, 83);
            this.pnlGame.Name = "pnlGame";
            this.pnlGame.Size = new System.Drawing.Size(313, 269);
            this.pnlGame.TabIndex = 0;
            // 
            // lbCountConvergentAnswers
            // 
            this.lbCountConvergentAnswers.AutoSize = true;
            this.lbCountConvergentAnswers.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCountConvergentAnswers.ForeColor = System.Drawing.Color.SlateGray;
            this.lbCountConvergentAnswers.Location = new System.Drawing.Point(273, 135);
            this.lbCountConvergentAnswers.Name = "lbCountConvergentAnswers";
            this.lbCountConvergentAnswers.Size = new System.Drawing.Size(25, 25);
            this.lbCountConvergentAnswers.TabIndex = 11;
            this.lbCountConvergentAnswers.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkCyan;
            this.label7.Location = new System.Drawing.Point(267, 102);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 25);
            this.label7.TabIndex = 10;
            this.label7.Text = "⏺";
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Turquoise;
            this.btnNext.Enabled = false;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.Black;
            this.btnNext.Location = new System.Drawing.Point(192, 193);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(114, 38);
            this.btnNext.TabIndex = 9;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.BackColor = System.Drawing.Color.SpringGreen;
            this.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheck.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheck.ForeColor = System.Drawing.Color.Black;
            this.btnCheck.Location = new System.Drawing.Point(7, 193);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(114, 38);
            this.btnCheck.TabIndex = 8;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // lbCountRigthAnswers
            // 
            this.lbCountRigthAnswers.AutoSize = true;
            this.lbCountRigthAnswers.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCountRigthAnswers.ForeColor = System.Drawing.Color.SlateGray;
            this.lbCountRigthAnswers.Location = new System.Drawing.Point(222, 135);
            this.lbCountRigthAnswers.Name = "lbCountRigthAnswers";
            this.lbCountRigthAnswers.Size = new System.Drawing.Size(25, 25);
            this.lbCountRigthAnswers.TabIndex = 7;
            this.lbCountRigthAnswers.Text = "0";
            // 
            // lbCountWrongAnswers
            // 
            this.lbCountWrongAnswers.AutoSize = true;
            this.lbCountWrongAnswers.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCountWrongAnswers.ForeColor = System.Drawing.Color.SlateGray;
            this.lbCountWrongAnswers.Location = new System.Drawing.Point(173, 135);
            this.lbCountWrongAnswers.Name = "lbCountWrongAnswers";
            this.lbCountWrongAnswers.Size = new System.Drawing.Size(25, 25);
            this.lbCountWrongAnswers.TabIndex = 6;
            this.lbCountWrongAnswers.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.MediumSeaGreen;
            this.label3.Location = new System.Drawing.Point(218, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "✅";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.label2.Location = new System.Drawing.Point(169, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "❎";
            // 
            // lbQuestionNumber
            // 
            this.lbQuestionNumber.AutoSize = true;
            this.lbQuestionNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuestionNumber.ForeColor = System.Drawing.Color.Crimson;
            this.lbQuestionNumber.Location = new System.Drawing.Point(125, 16);
            this.lbQuestionNumber.Name = "lbQuestionNumber";
            this.lbQuestionNumber.Size = new System.Drawing.Size(58, 25);
            this.lbQuestionNumber.TabIndex = 3;
            this.lbQuestionNumber.Text = "1/10";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(3, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Enter Your Answer";
            // 
            // txtAnswer
            // 
            this.txtAnswer.Location = new System.Drawing.Point(7, 135);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Size = new System.Drawing.Size(156, 20);
            this.txtAnswer.TabIndex = 1;
            // 
            // lbQuestion
            // 
            this.lbQuestion.AutoSize = true;
            this.lbQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuestion.Location = new System.Drawing.Point(93, 56);
            this.lbQuestion.Name = "lbQuestion";
            this.lbQuestion.Size = new System.Drawing.Size(129, 37);
            this.lbQuestion.TabIndex = 0;
            this.lbQuestion.Text = "10 + 10";
            // 
            // lbHint
            // 
            this.lbHint.AutoSize = true;
            this.lbHint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHint.ForeColor = System.Drawing.Color.Gold;
            this.lbHint.Location = new System.Drawing.Point(737, 9);
            this.lbHint.Name = "lbHint";
            this.lbHint.Size = new System.Drawing.Size(51, 42);
            this.lbHint.TabIndex = 12;
            this.lbHint.Text = "💡";
            this.lbHint.Click += new System.EventHandler(this.lbHint_Click);
            // 
            // pnlGameResult
            // 
            this.pnlGameResult.BackColor = System.Drawing.Color.White;
            this.pnlGameResult.Controls.Add(this.btnRestart);
            this.pnlGameResult.Controls.Add(this.lbNumberOfRigthAnswers);
            this.pnlGameResult.Controls.Add(this.lbFace);
            this.pnlGameResult.Controls.Add(this.lbResult);
            this.pnlGameResult.Controls.Add(this.label8);
            this.pnlGameResult.Location = new System.Drawing.Point(251, 83);
            this.pnlGameResult.Name = "pnlGameResult";
            this.pnlGameResult.Size = new System.Drawing.Size(316, 269);
            this.pnlGameResult.TabIndex = 12;
            this.pnlGameResult.Visible = false;
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.SlateBlue;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestart.ForeColor = System.Drawing.Color.Black;
            this.btnRestart.Location = new System.Drawing.Point(84, 206);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(141, 38);
            this.btnRestart.TabIndex = 13;
            this.btnRestart.Text = "Restart";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // lbNumberOfRigthAnswers
            // 
            this.lbNumberOfRigthAnswers.AutoSize = true;
            this.lbNumberOfRigthAnswers.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumberOfRigthAnswers.ForeColor = System.Drawing.Color.Crimson;
            this.lbNumberOfRigthAnswers.Location = new System.Drawing.Point(130, 169);
            this.lbNumberOfRigthAnswers.Name = "lbNumberOfRigthAnswers";
            this.lbNumberOfRigthAnswers.Size = new System.Drawing.Size(45, 25);
            this.lbNumberOfRigthAnswers.TabIndex = 12;
            this.lbNumberOfRigthAnswers.Text = "4/5";
            // 
            // lbFace
            // 
            this.lbFace.AutoSize = true;
            this.lbFace.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFace.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbFace.Location = new System.Drawing.Point(115, 105);
            this.lbFace.Name = "lbFace";
            this.lbFace.Size = new System.Drawing.Size(79, 55);
            this.lbFace.TabIndex = 3;
            this.lbFace.Text = "🤓";
            // 
            // lbResult
            // 
            this.lbResult.AutoSize = true;
            this.lbResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResult.ForeColor = System.Drawing.Color.Brown;
            this.lbResult.Location = new System.Drawing.Point(110, 71);
            this.lbResult.Name = "lbResult";
            this.lbResult.Size = new System.Drawing.Size(91, 31);
            this.lbResult.TabIndex = 2;
            this.lbResult.Text = "Smart";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(50, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(213, 37);
            this.label8.TabIndex = 1;
            this.label8.Text = "Game Result";
            // 
            // gbSimpleHint
            // 
            this.gbSimpleHint.Controls.Add(this.button3);
            this.gbSimpleHint.Controls.Add(this.button2);
            this.gbSimpleHint.Controls.Add(this.button1);
            this.gbSimpleHint.Controls.Add(this.label4);
            this.gbSimpleHint.Location = new System.Drawing.Point(614, 54);
            this.gbSimpleHint.Name = "gbSimpleHint";
            this.gbSimpleHint.Size = new System.Drawing.Size(174, 100);
            this.gbSimpleHint.TabIndex = 13;
            this.gbSimpleHint.TabStop = false;
            this.gbSimpleHint.Text = "Simple Hint";
            this.gbSimpleHint.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label4.Location = new System.Drawing.Point(6, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(161, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "chose the rigth answer";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Orchid;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(9, 45);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(48, 43);
            this.button1.TabIndex = 15;
            this.button1.Text = "10";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Orchid;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(64, 45);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(48, 43);
            this.button2.TabIndex = 16;
            this.button2.Text = "20";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Orchid;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(119, 45);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(48, 43);
            this.button3.TabIndex = 17;
            this.button3.Text = "30";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // frmGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Crimson;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbSimpleHint);
            this.Controls.Add(this.pnlGameResult);
            this.Controls.Add(this.lbHint);
            this.Controls.Add(this.pnlGame);
            this.Name = "frmGame";
            this.Text = "frmGame";
            this.Load += new System.EventHandler(this.frmGame_Load);
            this.pnlGame.ResumeLayout(false);
            this.pnlGame.PerformLayout();
            this.pnlGameResult.ResumeLayout(false);
            this.pnlGameResult.PerformLayout();
            this.gbSimpleHint.ResumeLayout(false);
            this.gbSimpleHint.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlGame;
        private System.Windows.Forms.Label lbQuestionNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.Label lbQuestion;
        private System.Windows.Forms.Label lbCountRigthAnswers;
        private System.Windows.Forms.Label lbCountWrongAnswers;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lbCountConvergentAnswers;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lbHint;
        private System.Windows.Forms.Panel pnlGameResult;
        private System.Windows.Forms.Label lbFace;
        private System.Windows.Forms.Label lbResult;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Label lbNumberOfRigthAnswers;
        private System.Windows.Forms.GroupBox gbSimpleHint;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
    }
}