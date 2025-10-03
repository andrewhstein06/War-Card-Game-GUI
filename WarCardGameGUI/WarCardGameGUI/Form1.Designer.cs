namespace WarCardGameGUI
{
    partial class Form1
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
            this.btnDealCards = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.lblPlayer1Name = new System.Windows.Forms.Label();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.ComputerName = new System.Windows.Forms.Label();
            this.lblCompuerScore = new System.Windows.Forms.Label();
            this.lblPlayerScore = new System.Windows.Forms.Label();
            this.lblPlayerOutput = new System.Windows.Forms.Label();
            this.lblComputerOutput = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDealCards
            // 
            this.btnDealCards.BackColor = System.Drawing.Color.Pink;
            this.btnDealCards.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDealCards.Location = new System.Drawing.Point(137, 14);
            this.btnDealCards.Name = "btnDealCards";
            this.btnDealCards.Size = new System.Drawing.Size(128, 55);
            this.btnDealCards.TabIndex = 0;
            this.btnDealCards.Text = "Deal Cards";
            this.btnDealCards.UseVisualStyleBackColor = false;
            this.btnDealCards.Click += new System.EventHandler(this.btnDealCards_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.BackColor = System.Drawing.Color.Pink;
            this.btnPlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.Location = new System.Drawing.Point(137, 14);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(128, 55);
            this.btnPlay.TabIndex = 1;
            this.btnPlay.Text = "Play";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Visible = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // lblPlayer1Name
            // 
            this.lblPlayer1Name.AutoSize = true;
            this.lblPlayer1Name.BackColor = System.Drawing.Color.LightCoral;
            this.lblPlayer1Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer1Name.Location = new System.Drawing.Point(12, 14);
            this.lblPlayer1Name.Name = "lblPlayer1Name";
            this.lblPlayer1Name.Size = new System.Drawing.Size(102, 25);
            this.lblPlayer1Name.TabIndex = 2;
            this.lblPlayer1Name.Text = "PLAYER";
            // 
            // ComputerName
            // 
            this.ComputerName.AutoSize = true;
            this.ComputerName.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.ComputerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComputerName.Location = new System.Drawing.Point(283, 14);
            this.ComputerName.Name = "ComputerName";
            this.ComputerName.Size = new System.Drawing.Size(140, 25);
            this.ComputerName.TabIndex = 6;
            this.ComputerName.Text = "COMPUTER";
            // 
            // lblCompuerScore
            // 
            this.lblCompuerScore.AutoSize = true;
            this.lblCompuerScore.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.lblCompuerScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompuerScore.Location = new System.Drawing.Point(283, 46);
            this.lblCompuerScore.Name = "lblCompuerScore";
            this.lblCompuerScore.Size = new System.Drawing.Size(25, 25);
            this.lblCompuerScore.TabIndex = 7;
            this.lblCompuerScore.Text = "0";
            // 
            // lblPlayerScore
            // 
            this.lblPlayerScore.AutoSize = true;
            this.lblPlayerScore.BackColor = System.Drawing.Color.LightCoral;
            this.lblPlayerScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayerScore.Location = new System.Drawing.Point(12, 49);
            this.lblPlayerScore.Name = "lblPlayerScore";
            this.lblPlayerScore.Size = new System.Drawing.Size(25, 25);
            this.lblPlayerScore.TabIndex = 8;
            this.lblPlayerScore.Text = "0";
            // 
            // lblPlayerOutput
            // 
            this.lblPlayerOutput.AutoSize = true;
            this.lblPlayerOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayerOutput.Location = new System.Drawing.Point(13, 113);
            this.lblPlayerOutput.Name = "lblPlayerOutput";
            this.lblPlayerOutput.Size = new System.Drawing.Size(121, 24);
            this.lblPlayerOutput.TabIndex = 9;
            this.lblPlayerOutput.Text = "Players Card:";
            // 
            // lblComputerOutput
            // 
            this.lblComputerOutput.AutoSize = true;
            this.lblComputerOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComputerOutput.Location = new System.Drawing.Point(13, 202);
            this.lblComputerOutput.Name = "lblComputerOutput";
            this.lblComputerOutput.Size = new System.Drawing.Size(152, 24);
            this.lblComputerOutput.TabIndex = 10;
            this.lblComputerOutput.Text = "Computers Card:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(432, 286);
            this.Controls.Add(this.lblComputerOutput);
            this.Controls.Add(this.lblPlayerOutput);
            this.Controls.Add(this.lblPlayerScore);
            this.Controls.Add(this.lblCompuerScore);
            this.Controls.Add(this.ComputerName);
            this.Controls.Add(this.lblPlayer1Name);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnDealCards);
            this.Name = "Form1";
            this.Text = "WarCardGameGUI";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDealCards;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Label lblPlayer1Name;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.Label ComputerName;
        private System.Windows.Forms.Label lblCompuerScore;
        private System.Windows.Forms.Label lblPlayerScore;
        private System.Windows.Forms.Label lblPlayerOutput;
        private System.Windows.Forms.Label lblComputerOutput;
    }
}

