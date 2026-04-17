namespace APUPrintingServiceApplication.View
{
    partial class CustomerUI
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
            this.logOutButton = new System.Windows.Forms.Button();
            this.viewRequestsButton = new System.Windows.Forms.Button();
            this.addRequestButton = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft New Tai Lue", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(146, 58);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(318, 35);
            this.label1.TabIndex = 7;
            this.label1.Text = "Welcome To APU PSMS";
            // 
            // logOutButton
            // 
            this.logOutButton.Location = new System.Drawing.Point(237, 318);
            this.logOutButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.logOutButton.Name = "logOutButton";
            this.logOutButton.Size = new System.Drawing.Size(102, 35);
            this.logOutButton.TabIndex = 6;
            this.logOutButton.Text = "Log Out";
            this.logOutButton.UseVisualStyleBackColor = true;
            this.logOutButton.Click += new System.EventHandler(this.logOutButton_Click);
            // 
            // viewRequestsButton
            // 
            this.viewRequestsButton.Location = new System.Drawing.Point(237, 219);
            this.viewRequestsButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.viewRequestsButton.Name = "viewRequestsButton";
            this.viewRequestsButton.Size = new System.Drawing.Size(102, 35);
            this.viewRequestsButton.TabIndex = 5;
            this.viewRequestsButton.Text = "View Requests";
            this.viewRequestsButton.UseVisualStyleBackColor = true;
            this.viewRequestsButton.Click += new System.EventHandler(this.viewRequestsButton_Click);
            // 
            // addRequestButton
            // 
            this.addRequestButton.Location = new System.Drawing.Point(237, 162);
            this.addRequestButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.addRequestButton.Name = "addRequestButton";
            this.addRequestButton.Size = new System.Drawing.Size(102, 40);
            this.addRequestButton.TabIndex = 4;
            this.addRequestButton.Text = "Add New Request";
            this.addRequestButton.UseVisualStyleBackColor = true;
            this.addRequestButton.Click += new System.EventHandler(this.addRequestButton_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(237, 108);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 40);
            this.button1.TabIndex = 8;
            this.button1.Text = "View Services";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.viewServicesButton_click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(237, 270);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 35);
            this.button2.TabIndex = 9;
            this.button2.Text = "View Payments";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnViewPayments_clic);
            // 
            // CustomerUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 399);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.logOutButton);
            this.Controls.Add(this.viewRequestsButton);
            this.Controls.Add(this.addRequestButton);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "CustomerUI";
            this.Text = "CustomerUI";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button logOutButton;
        private System.Windows.Forms.Button viewRequestsButton;
        private System.Windows.Forms.Button addRequestButton;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}