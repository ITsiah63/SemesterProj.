namespace InventoryDB
{
    partial class DashboardForm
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
            this.productsBtn = new System.Windows.Forms.Button();
            this.locationsBtn = new System.Windows.Forms.Button();
            this.stocksBtn = new System.Windows.Forms.Button();
            this.locationLbl = new System.Windows.Forms.Label();
            this.locationBox = new System.Windows.Forms.ComboBox();
            this.refreshBtn = new System.Windows.Forms.Button();
            this.inventoryGrid = new System.Windows.Forms.DataGridView();
            this.logoutBtn = new System.Windows.Forms.Button();
            this.welcomeLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(360, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Inventory Dashboard";
            // 
            // productsBtn
            // 
            this.productsBtn.Location = new System.Drawing.Point(80, 93);
            this.productsBtn.Name = "productsBtn";
            this.productsBtn.Size = new System.Drawing.Size(187, 62);
            this.productsBtn.TabIndex = 1;
            this.productsBtn.Text = "Manage Products";
            this.productsBtn.UseVisualStyleBackColor = true;
            this.productsBtn.Click += new System.EventHandler(this.productsBtn_Click);
            // 
            // locationsBtn
            // 
            this.locationsBtn.Location = new System.Drawing.Point(329, 93);
            this.locationsBtn.Name = "locationsBtn";
            this.locationsBtn.Size = new System.Drawing.Size(188, 62);
            this.locationsBtn.TabIndex = 2;
            this.locationsBtn.Text = "Manage Locations";
            this.locationsBtn.UseVisualStyleBackColor = true;
            this.locationsBtn.Click += new System.EventHandler(this.locationsBtn_Click);
            // 
            // stocksBtn
            // 
            this.stocksBtn.Location = new System.Drawing.Point(568, 93);
            this.stocksBtn.Name = "stocksBtn";
            this.stocksBtn.Size = new System.Drawing.Size(190, 62);
            this.stocksBtn.TabIndex = 3;
            this.stocksBtn.Text = "Manage Stock";
            this.stocksBtn.UseVisualStyleBackColor = true;
            this.stocksBtn.Click += new System.EventHandler(this.stocksBtn_Click);
            // 
            // locationLbl
            // 
            this.locationLbl.AutoSize = true;
            this.locationLbl.Location = new System.Drawing.Point(122, 195);
            this.locationLbl.Name = "locationLbl";
            this.locationLbl.Size = new System.Drawing.Size(61, 16);
            this.locationLbl.TabIndex = 4;
            this.locationLbl.Text = "Location:";
            // 
            // locationBox
            // 
            this.locationBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.locationBox.FormattingEnabled = true;
            this.locationBox.Location = new System.Drawing.Point(223, 187);
            this.locationBox.Name = "locationBox";
            this.locationBox.Size = new System.Drawing.Size(419, 24);
            this.locationBox.TabIndex = 5;
            this.locationBox.SelectionChangeCommitted += new System.EventHandler(this.locationBox_SelectionChangeCommitted);
            // 
            // refreshBtn
            // 
            this.refreshBtn.Location = new System.Drawing.Point(658, 172);
            this.refreshBtn.Name = "refreshBtn";
            this.refreshBtn.Size = new System.Drawing.Size(109, 62);
            this.refreshBtn.TabIndex = 6;
            this.refreshBtn.Text = "Refresh";
            this.refreshBtn.UseVisualStyleBackColor = true;
            // 
            // inventoryGrid
            // 
            this.inventoryGrid.AllowUserToAddRows = false;
            this.inventoryGrid.AllowUserToDeleteRows = false;
            this.inventoryGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.inventoryGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.inventoryGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.inventoryGrid.Location = new System.Drawing.Point(56, 240);
            this.inventoryGrid.MultiSelect = false;
            this.inventoryGrid.Name = "inventoryGrid";
            this.inventoryGrid.ReadOnly = true;
            this.inventoryGrid.RowHeadersWidth = 51;
            this.inventoryGrid.RowTemplate.Height = 24;
            this.inventoryGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.inventoryGrid.Size = new System.Drawing.Size(759, 244);
            this.inventoryGrid.TabIndex = 7;
            // 
            // logoutBtn
            // 
            this.logoutBtn.Location = new System.Drawing.Point(329, 490);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(188, 51);
            this.logoutBtn.TabIndex = 8;
            this.logoutBtn.Text = "Logout";
            this.logoutBtn.UseVisualStyleBackColor = true;
            this.logoutBtn.Click += new System.EventHandler(this.logoutBtn_Click);
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Location = new System.Drawing.Point(403, 63);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(0, 16);
            this.welcomeLabel.TabIndex = 9;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.logoutBtn);
            this.Controls.Add(this.inventoryGrid);
            this.Controls.Add(this.refreshBtn);
            this.Controls.Add(this.locationBox);
            this.Controls.Add(this.locationLbl);
            this.Controls.Add(this.stocksBtn);
            this.Controls.Add(this.locationsBtn);
            this.Controls.Add(this.productsBtn);
            this.Controls.Add(this.label1);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory Tracking";
            ((System.ComponentModel.ISupportInitialize)(this.inventoryGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button productsBtn;
        private System.Windows.Forms.Button locationsBtn;
        private System.Windows.Forms.Button stocksBtn;
        private System.Windows.Forms.Label locationLbl;
        private System.Windows.Forms.ComboBox locationBox;
        private System.Windows.Forms.Button refreshBtn;
        private System.Windows.Forms.DataGridView inventoryGrid;
        private System.Windows.Forms.Button logoutBtn;
        private System.Windows.Forms.Label welcomeLabel;
    }
}