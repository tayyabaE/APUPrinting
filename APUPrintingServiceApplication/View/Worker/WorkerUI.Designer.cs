namespace APUPrintingServiceApplication.View
{
    partial class WorkerUI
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
            this.logOutButton = new System.Windows.Forms.Button();
            this.requestGridView = new System.Windows.Forms.DataGridView();
            this.markCompleteButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.requestGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // logOutButton
            // 
            this.logOutButton.Location = new System.Drawing.Point(55, 382);
            this.logOutButton.Name = "logOutButton";
            this.logOutButton.Size = new System.Drawing.Size(126, 39);
            this.logOutButton.TabIndex = 11;
            this.logOutButton.Text = "Log Out";
            this.logOutButton.UseVisualStyleBackColor = true;
            this.logOutButton.Click += new System.EventHandler(this.logOutButton_Click);
            // 
            // requestGridView
            // 
            this.requestGridView.AllowUserToDeleteRows = false;
            this.requestGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.requestGridView.Location = new System.Drawing.Point(55, 70);
            this.requestGridView.Name = "requestGridView";
            this.requestGridView.ReadOnly = true;
            this.requestGridView.RowHeadersWidth = 51;
            this.requestGridView.RowTemplate.Height = 24;
            this.requestGridView.Size = new System.Drawing.Size(691, 280);
            this.requestGridView.TabIndex = 10;
            // 
            // markCompleteButton
            // 
            this.markCompleteButton.Location = new System.Drawing.Point(567, 382);
            this.markCompleteButton.Name = "markCompleteButton";
            this.markCompleteButton.Size = new System.Drawing.Size(179, 39);
            this.markCompleteButton.TabIndex = 9;
            this.markCompleteButton.Text = "Mark as Completed";
            this.markCompleteButton.UseVisualStyleBackColor = true;
            this.markCompleteButton.Click += new System.EventHandler(this.markCompleteButton_Click);
            // 
            // WorkerUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.logOutButton);
            this.Controls.Add(this.requestGridView);
            this.Controls.Add(this.markCompleteButton);
            this.Name = "WorkerUI";
            this.Text = "WorkerUI";
            ((System.ComponentModel.ISupportInitialize)(this.requestGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button logOutButton;
        private System.Windows.Forms.DataGridView requestGridView;
        private System.Windows.Forms.Button markCompleteButton;
    }
}