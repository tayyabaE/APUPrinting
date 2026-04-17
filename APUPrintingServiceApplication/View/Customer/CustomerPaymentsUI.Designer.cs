namespace APUPrintingServiceApplication.View.Customer
{
    partial class CustomerPaymentsUI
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
            this.paymentGrid = new System.Windows.Forms.DataGridView();
            this.addRequestButton = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.paymentGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // paymentGrid
            // 
            this.paymentGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.paymentGrid.Location = new System.Drawing.Point(12, 103);
            this.paymentGrid.Name = "paymentGrid";
            this.paymentGrid.Size = new System.Drawing.Size(744, 161);
            this.paymentGrid.TabIndex = 0;
            // 
            // addRequestButton
            // 
            this.addRequestButton.Location = new System.Drawing.Point(209, 288);
            this.addRequestButton.Margin = new System.Windows.Forms.Padding(2);
            this.addRequestButton.Name = "addRequestButton";
            this.addRequestButton.Size = new System.Drawing.Size(102, 40);
            this.addRequestButton.TabIndex = 5;
            this.addRequestButton.Text = "Load Payments";
            this.addRequestButton.UseVisualStyleBackColor = true;
            this.addRequestButton.Click += new System.EventHandler(this.btnLoadPayments_Cick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(460, 288);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 40);
            this.button1.TabIndex = 6;
            this.button1.Text = "Main Menu";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnMainMenu_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(337, 288);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 40);
            this.button2.TabIndex = 7;
            this.button2.Text = "Pay Now";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnPayNow_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(309, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Payments History";
            // 
            // CustomerPaymentsUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(768, 357);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.addRequestButton);
            this.Controls.Add(this.paymentGrid);
            this.Name = "CustomerPaymentsUI";
            this.Text = "CustomerPaymentsUI";
            ((System.ComponentModel.ISupportInitialize)(this.paymentGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView paymentGrid;
        private System.Windows.Forms.Button addRequestButton;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
    }
}