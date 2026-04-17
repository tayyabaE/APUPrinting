namespace APUPrintingServiceApplication.View
{
    partial class ReportUI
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
            this.menuButton = new System.Windows.Forms.Button();
            this.requestsButton = new System.Windows.Forms.Button();
            this.incomeButton = new System.Windows.Forms.Button();
            this.reportGridview = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.reportGridview)).BeginInit();
            this.SuspendLayout();
            // 
            // menuButton
            // 
            this.menuButton.Location = new System.Drawing.Point(600, 364);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(151, 46);
            this.menuButton.TabIndex = 16;
            this.menuButton.Text = "Main Menu";
            this.menuButton.UseVisualStyleBackColor = true;
            this.menuButton.Click += new System.EventHandler(this.menuButton_Click);
            // 
            // requestsButton
            // 
            this.requestsButton.Location = new System.Drawing.Point(262, 364);
            this.requestsButton.Name = "requestsButton";
            this.requestsButton.Size = new System.Drawing.Size(183, 46);
            this.requestsButton.TabIndex = 15;
            this.requestsButton.Text = "Generate Requests";
            this.requestsButton.UseVisualStyleBackColor = true;
            this.requestsButton.Click += new System.EventHandler(this.requestsButton_Click);
            // 
            // incomeButton
            // 
            this.incomeButton.Location = new System.Drawing.Point(53, 364);
            this.incomeButton.Name = "incomeButton";
            this.incomeButton.Size = new System.Drawing.Size(183, 46);
            this.incomeButton.TabIndex = 14;
            this.incomeButton.Text = "Generate Total Income";
            this.incomeButton.UseVisualStyleBackColor = true;
            this.incomeButton.Click += new System.EventHandler(this.incomeButton_Click);
            // 
            // reportGridview
            // 
            this.reportGridview.AllowUserToDeleteRows = false;
            this.reportGridview.AllowUserToOrderColumns = true;
            this.reportGridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.reportGridview.Location = new System.Drawing.Point(53, 96);
            this.reportGridview.Name = "reportGridview";
            this.reportGridview.ReadOnly = true;
            this.reportGridview.RowHeadersWidth = 51;
            this.reportGridview.RowTemplate.Height = 24;
            this.reportGridview.Size = new System.Drawing.Size(698, 246);
            this.reportGridview.TabIndex = 13;
            // 
            // ReportUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuButton);
            this.Controls.Add(this.requestsButton);
            this.Controls.Add(this.incomeButton);
            this.Controls.Add(this.reportGridview);
            this.Name = "ReportUI";
            this.Text = "ReportUI";
            ((System.ComponentModel.ISupportInitialize)(this.reportGridview)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button menuButton;
        private System.Windows.Forms.Button requestsButton;
        private System.Windows.Forms.Button incomeButton;
        private System.Windows.Forms.DataGridView reportGridview;
    }
}