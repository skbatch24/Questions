namespace Questions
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
            this.label1 = new System.Windows.Forms.Label();
            this.rbtChennai = new System.Windows.Forms.RadioButton();
            this.rbtHyderabad = new System.Windows.Forms.RadioButton();
            this.rbtDelhi = new System.Windows.Forms.RadioButton();
            this.rbtBanglore = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.lblMesg = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(244, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "What is the captial of India";
            // 
            // rbtChennai
            // 
            this.rbtChennai.AutoSize = true;
            this.rbtChennai.Location = new System.Drawing.Point(247, 111);
            this.rbtChennai.Name = "rbtChennai";
            this.rbtChennai.Size = new System.Drawing.Size(77, 20);
            this.rbtChennai.TabIndex = 1;
            this.rbtChennai.TabStop = true;
            this.rbtChennai.Text = "Chennai";
            this.rbtChennai.UseVisualStyleBackColor = true;
            // 
            // rbtHyderabad
            // 
            this.rbtHyderabad.AutoSize = true;
            this.rbtHyderabad.Location = new System.Drawing.Point(247, 162);
            this.rbtHyderabad.Name = "rbtHyderabad";
            this.rbtHyderabad.Size = new System.Drawing.Size(97, 20);
            this.rbtHyderabad.TabIndex = 2;
            this.rbtHyderabad.TabStop = true;
            this.rbtHyderabad.Text = "Hyderabad";
            this.rbtHyderabad.UseVisualStyleBackColor = true;
            // 
            // rbtDelhi
            // 
            this.rbtDelhi.AutoSize = true;
            this.rbtDelhi.Location = new System.Drawing.Point(247, 216);
            this.rbtDelhi.Name = "rbtDelhi";
            this.rbtDelhi.Size = new System.Drawing.Size(59, 20);
            this.rbtDelhi.TabIndex = 3;
            this.rbtDelhi.TabStop = true;
            this.rbtDelhi.Text = "Delhi";
            this.rbtDelhi.UseVisualStyleBackColor = true;
            // 
            // rbtBanglore
            // 
            this.rbtBanglore.AutoSize = true;
            this.rbtBanglore.Location = new System.Drawing.Point(246, 267);
            this.rbtBanglore.Name = "rbtBanglore";
            this.rbtBanglore.Size = new System.Drawing.Size(83, 20);
            this.rbtBanglore.TabIndex = 4;
            this.rbtBanglore.TabStop = true;
            this.rbtBanglore.Text = "Banglore";
            this.rbtBanglore.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(254, 310);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 55);
            this.button1.TabIndex = 5;
            this.button1.Text = "Submit";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblMesg
            // 
            this.lblMesg.AutoSize = true;
            this.lblMesg.Location = new System.Drawing.Point(254, 394);
            this.lblMesg.Name = "lblMesg";
            this.lblMesg.Size = new System.Drawing.Size(0, 16);
            this.lblMesg.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblMesg);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.rbtBanglore);
            this.Controls.Add(this.rbtDelhi);
            this.Controls.Add(this.rbtHyderabad);
            this.Controls.Add(this.rbtChennai);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbtChennai;
        private System.Windows.Forms.RadioButton rbtHyderabad;
        private System.Windows.Forms.RadioButton rbtDelhi;
        private System.Windows.Forms.RadioButton rbtBanglore;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblMesg;
    }
}

