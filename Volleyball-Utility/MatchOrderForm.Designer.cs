namespace Volleyball_Utility
{
    partial class MatchOrderForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.generateMatchOrderButton = new System.Windows.Forms.Button();
            this.numberOfCourtsTextBox = new System.Windows.Forms.TextBox();
            this.matchOrderPanel = new System.Windows.Forms.Panel();
            this.backButton = new System.Windows.Forms.Button();
            this.matchOrderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(204, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(388, 73);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Match Order";
            // 
            // generateMatchOrderButton
            // 
            this.generateMatchOrderButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generateMatchOrderButton.Location = new System.Drawing.Point(271, 231);
            this.generateMatchOrderButton.Name = "generateMatchOrderButton";
            this.generateMatchOrderButton.Size = new System.Drawing.Size(243, 46);
            this.generateMatchOrderButton.TabIndex = 1;
            this.generateMatchOrderButton.Text = "Generate";
            this.generateMatchOrderButton.UseVisualStyleBackColor = true;
            this.generateMatchOrderButton.Click += new System.EventHandler(this.generateMatchOrderButton_Click);
            // 
            // numberOfCourtsTextBox
            // 
            this.numberOfCourtsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numberOfCourtsTextBox.Location = new System.Drawing.Point(217, 169);
            this.numberOfCourtsTextBox.Name = "numberOfCourtsTextBox";
            this.numberOfCourtsTextBox.Size = new System.Drawing.Size(351, 47);
            this.numberOfCourtsTextBox.TabIndex = 2;
            this.numberOfCourtsTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // matchOrderPanel
            // 
            this.matchOrderPanel.Controls.Add(this.backButton);
            this.matchOrderPanel.Location = new System.Drawing.Point(12, 96);
            this.matchOrderPanel.Name = "matchOrderPanel";
            this.matchOrderPanel.Size = new System.Drawing.Size(776, 338);
            this.matchOrderPanel.TabIndex = 3;
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(5, 293);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(95, 44);
            this.backButton.TabIndex = 0;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // MatchOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.matchOrderPanel);
            this.Controls.Add(this.numberOfCourtsTextBox);
            this.Controls.Add(this.generateMatchOrderButton);
            this.Controls.Add(this.titleLabel);
            this.Name = "MatchOrderForm";
            this.Text = "MatchOrderForm";
            this.Load += new System.EventHandler(this.MatchOrderForm_Load);
            this.Resize += new System.EventHandler(this.MatchOrderForm_Resize);
            this.matchOrderPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button generateMatchOrderButton;
        private System.Windows.Forms.TextBox numberOfCourtsTextBox;
        private System.Windows.Forms.Panel matchOrderPanel;
        private System.Windows.Forms.Button backButton;
    }
}