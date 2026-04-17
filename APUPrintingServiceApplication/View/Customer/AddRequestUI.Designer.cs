namespace APUPrintingServiceApplication.View
{
    partial class AddRequestUI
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
            this.urgentCheckBox = new System.Windows.Forms.CheckBox();
            this.paymentButton = new System.Windows.Forms.Button();
            this.cancelLastEntityButton = new System.Windows.Forms.Button();
            this.addProductButton = new System.Windows.Forms.Button();
            this.totalAmountField = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.feeLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.serviceDropDown = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.quantityField = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuButton = new System.Windows.Forms.Button();
            this.productListBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // urgentCheckBox
            // 
            this.urgentCheckBox.AutoSize = true;
            this.urgentCheckBox.Location = new System.Drawing.Point(492, 40);
            this.urgentCheckBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.urgentCheckBox.Name = "urgentCheckBox";
            this.urgentCheckBox.Size = new System.Drawing.Size(75, 17);
            this.urgentCheckBox.TabIndex = 26;
            this.urgentCheckBox.Text = "Is Urgent?";
            this.urgentCheckBox.UseVisualStyleBackColor = true;
            // 
            // paymentButton
            // 
            this.paymentButton.Location = new System.Drawing.Point(40, 338);
            this.paymentButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.paymentButton.Name = "paymentButton";
            this.paymentButton.Size = new System.Drawing.Size(101, 32);
            this.paymentButton.TabIndex = 25;
            this.paymentButton.Text = "Submit Request";
            this.paymentButton.UseVisualStyleBackColor = true;
            this.paymentButton.Click += new System.EventHandler(this.paymentButton_Click);
            // 
            // cancelLastEntityButton
            // 
            this.cancelLastEntityButton.Location = new System.Drawing.Point(162, 338);
            this.cancelLastEntityButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cancelLastEntityButton.Name = "cancelLastEntityButton";
            this.cancelLastEntityButton.Size = new System.Drawing.Size(105, 32);
            this.cancelLastEntityButton.TabIndex = 24;
            this.cancelLastEntityButton.Text = "Cancel Last Entity";
            this.cancelLastEntityButton.UseVisualStyleBackColor = true;
            this.cancelLastEntityButton.Click += new System.EventHandler(this.cancelLastEntityButton_Click);
            // 
            // addProductButton
            // 
            this.addProductButton.Location = new System.Drawing.Point(265, 75);
            this.addProductButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.addProductButton.Name = "addProductButton";
            this.addProductButton.Size = new System.Drawing.Size(80, 32);
            this.addProductButton.TabIndex = 23;
            this.addProductButton.Text = "Add product";
            this.addProductButton.UseVisualStyleBackColor = true;
            this.addProductButton.Click += new System.EventHandler(this.addProductButton_Click);
            // 
            // totalAmountField
            // 
            this.totalAmountField.Location = new System.Drawing.Point(113, 296);
            this.totalAmountField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.totalAmountField.Name = "totalAmountField";
            this.totalAmountField.ReadOnly = true;
            this.totalAmountField.Size = new System.Drawing.Size(103, 20);
            this.totalAmountField.TabIndex = 22;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(34, 298);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "Amount Due";
            // 
            // feeLabel
            // 
            this.feeLabel.AutoSize = true;
            this.feeLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.feeLabel.Location = new System.Drawing.Point(265, 41);
            this.feeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.feeLabel.Name = "feeLabel";
            this.feeLabel.Size = new System.Drawing.Size(2, 15);
            this.feeLabel.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(209, 41);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 15);
            this.label3.TabIndex = 18;
            this.label3.Text = "Fee (RM)";
            // 
            // serviceDropDown
            // 
            this.serviceDropDown.FormattingEnabled = true;
            this.serviceDropDown.Location = new System.Drawing.Point(101, 38);
            this.serviceDropDown.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.serviceDropDown.Name = "serviceDropDown";
            this.serviceDropDown.Size = new System.Drawing.Size(86, 21);
            this.serviceDropDown.TabIndex = 17;
            this.serviceDropDown.Text = "Select service";
            this.serviceDropDown.SelectedIndexChanged += new System.EventHandler(this.serviceDropDown_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 40);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Service";
            // 
            // quantityField
            // 
            this.quantityField.Location = new System.Drawing.Point(374, 41);
            this.quantityField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.quantityField.Name = "quantityField";
            this.quantityField.Size = new System.Drawing.Size(86, 20);
            this.quantityField.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(308, 41);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Quantity";
            // 
            // menuButton
            // 
            this.menuButton.Location = new System.Drawing.Point(489, 338);
            this.menuButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(77, 32);
            this.menuButton.TabIndex = 28;
            this.menuButton.Text = "Main Menu";
            this.menuButton.UseVisualStyleBackColor = true;
            this.menuButton.Click += new System.EventHandler(this.menuButton_Click);
            // 
            // productListBox
            // 
            this.productListBox.FormattingEnabled = true;
            this.productListBox.Location = new System.Drawing.Point(37, 123);
            this.productListBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.productListBox.Name = "productListBox";
            this.productListBox.Size = new System.Drawing.Size(530, 160);
            this.productListBox.TabIndex = 29;
            // 
            // AddRequestUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 392);
            this.Controls.Add(this.productListBox);
            this.Controls.Add(this.menuButton);
            this.Controls.Add(this.urgentCheckBox);
            this.Controls.Add(this.paymentButton);
            this.Controls.Add(this.cancelLastEntityButton);
            this.Controls.Add(this.addProductButton);
            this.Controls.Add(this.totalAmountField);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.feeLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.serviceDropDown);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.quantityField);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AddRequestUI";
            this.Text = "AddRequestUI";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox urgentCheckBox;
        private System.Windows.Forms.Button paymentButton;
        private System.Windows.Forms.Button cancelLastEntityButton;
        private System.Windows.Forms.Button addProductButton;
        private System.Windows.Forms.TextBox totalAmountField;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label feeLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox serviceDropDown;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox quantityField;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button menuButton;
        private System.Windows.Forms.ListBox productListBox;
    }
}