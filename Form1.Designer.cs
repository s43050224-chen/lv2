namespace WordQuiz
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
            lblQuestion = new Label();
            txtAnswer = new TextBox();
            btnNext = new Button();
            btnCheck = new Button();
            lblResult = new Label();
            lblScore = new Label();
            btnReset = new Button();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Microsoft JhengHei UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblQuestion.Location = new Point(145, 114);
            lblQuestion.Margin = new Padding(5, 0, 5, 0);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(69, 35);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "出題";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(136, 190);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(100, 38);
            txtAnswer.TabIndex = 1;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(145, 234);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(78, 40);
            btnNext.TabIndex = 2;
            btnNext.Text = "出題";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(145, 275);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(78, 40);
            btnCheck.TabIndex = 3;
            btnCheck.Text = "確認";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(319, 119);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(133, 30);
            lblResult.TabIndex = 4;
            lblResult.Text = "顯示對或錯";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(319, 193);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(129, 30);
            lblScore.TabIndex = 5;
            lblScore.Text = "答對：0 題";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(319, 266);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(128, 49);
            btnReset.TabIndex = 6;
            btnReset.Text = "重新開始";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(665, 455);
            Controls.Add(btnReset);
            Controls.Add(lblScore);
            Controls.Add(lblResult);
            Controls.Add(btnCheck);
            Controls.Add(btnNext);
            Controls.Add(txtAnswer);
            Controls.Add(lblQuestion);
            Font = new Font("Microsoft JhengHei UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "43050224陳漢森";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblQuestion;
        private TextBox txtAnswer;
        private Button btnNext;
        private Button btnCheck;
        private Label lblResult;
        private Label lblScore;
        private Button btnReset;
    }
}
