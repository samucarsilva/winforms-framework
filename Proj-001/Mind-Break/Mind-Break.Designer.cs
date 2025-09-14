namespace Mind_Break
{
    partial class MindBreak
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.lblBelowButton = new System.Windows.Forms.Label();
            this.btnAttempts = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.txtNumberEntered = new System.Windows.Forms.TextBox();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.Color.LightSteelBlue;
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(800, 80);
            this.pnlTitle.TabIndex = 7;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTitle.Location = new System.Drawing.Point(341, 27);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(118, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Mind-Break";
            // 
            // lblAttempts
            // 
            this.lblAttempts.AutoSize = true;
            this.lblAttempts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttempts.Location = new System.Drawing.Point(421, 391);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Size = new System.Drawing.Size(25, 19);
            this.lblAttempts.TabIndex = 13;
            this.lblAttempts.Text = "10";
            // 
            // lblBelowButton
            // 
            this.lblBelowButton.AutoSize = true;
            this.lblBelowButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBelowButton.Location = new System.Drawing.Point(355, 391);
            this.lblBelowButton.Name = "lblBelowButton";
            this.lblBelowButton.Size = new System.Drawing.Size(69, 19);
            this.lblBelowButton.TabIndex = 12;
            this.lblBelowButton.Text = "Attempts:";
            // 
            // btnAttempts
            // 
            this.btnAttempts.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAttempts.Location = new System.Drawing.Point(338, 302);
            this.btnAttempts.Name = "btnAttempts";
            this.btnAttempts.Size = new System.Drawing.Size(124, 31);
            this.btnAttempts.TabIndex = 11;
            this.btnAttempts.Text = "Submit";
            this.btnAttempts.UseVisualStyleBackColor = true;
            this.btnAttempts.Click += new System.EventHandler(this.btnAttempts_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(246, 413);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(309, 20);
            this.txtResult.TabIndex = 10;
            // 
            // txtNumberEntered
            // 
            this.txtNumberEntered.Location = new System.Drawing.Point(298, 227);
            this.txtNumberEntered.Name = "txtNumberEntered";
            this.txtNumberEntered.Size = new System.Drawing.Size(204, 20);
            this.txtNumberEntered.TabIndex = 9;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblSubtitle.Location = new System.Drawing.Point(275, 172);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(250, 21);
            this.lblSubtitle.TabIndex = 8;
            this.lblSubtitle.Text = "Enter a Number Between 1 to 100";
            // 
            // MindBreak
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlTitle);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.lblBelowButton);
            this.Controls.Add(this.btnAttempts);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.txtNumberEntered);
            this.Controls.Add(this.lblSubtitle);
            this.Name = "MindBreak";
            this.Text = "Mind-Break";
            this.Load += new System.EventHandler(this.MindBreak_Load);
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.Label lblBelowButton;
        private System.Windows.Forms.Button btnAttempts;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.TextBox txtNumberEntered;
        private System.Windows.Forms.Label lblSubtitle;
    }
}

