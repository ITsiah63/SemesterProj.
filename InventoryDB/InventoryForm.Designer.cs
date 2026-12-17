namespace InventoryDB
{
    partial class InventoryForm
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
            this.productBox = new System.Windows.Forms.ComboBox();
            this.stockGrid = new System.Windows.Forms.DataGridView();
            this.clearBtn = new System.Windows.Forms.Button();
            this.removeStockBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            this.quantityLbl = new System.Windows.Forms.Label();
            this.currentStockBox = new System.Windows.Forms.TextBox();
            this.currentStockLbl = new System.Windows.Forms.Label();
            this.quantityBox = new System.Windows.Forms.TextBox();
            this.locationNameLbl = new System.Windows.Forms.Label();
            this.productLbl = new System.Windows.Forms.Label();
            this.locationBox = new System.Windows.Forms.ComboBox();
            this.backBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.stockGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // productBox
            // 
            this.productBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.productBox.FormattingEnabled = true;
            this.productBox.Items.AddRange(new object[] {
            "Storefront",
            "Warehouse"});
            this.productBox.Location = new System.Drawing.Point(278, 31);
            this.productBox.Name = "productBox";
            this.productBox.Size = new System.Drawing.Size(298, 24);
            this.productBox.TabIndex = 49;
            this.productBox.SelectionChangeCommitted += new System.EventHandler(this.productBox_SelectionChangeCommitted);
            // 
            // stockGrid
            // 
            this.stockGrid.AllowUserToAddRows = false;
            this.stockGrid.AllowUserToDeleteRows = false;
            this.stockGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.stockGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.stockGrid.Location = new System.Drawing.Point(78, 249);
            this.stockGrid.MultiSelect = false;
            this.stockGrid.Name = "stockGrid";
            this.stockGrid.ReadOnly = true;
            this.stockGrid.RowHeadersWidth = 51;
            this.stockGrid.RowTemplate.Height = 24;
            this.stockGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.stockGrid.Size = new System.Drawing.Size(654, 174);
            this.stockGrid.TabIndex = 48;
            this.stockGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.stockGrid_CellClick);
            // 
            // clearBtn
            // 
            this.clearBtn.Location = new System.Drawing.Point(513, 185);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(148, 46);
            this.clearBtn.TabIndex = 47;
            this.clearBtn.Text = "Clear";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // removeStockBtn
            // 
            this.removeStockBtn.Location = new System.Drawing.Point(323, 185);
            this.removeStockBtn.Name = "removeStockBtn";
            this.removeStockBtn.Size = new System.Drawing.Size(148, 46);
            this.removeStockBtn.TabIndex = 46;
            this.removeStockBtn.Text = "Remove Stock";
            this.removeStockBtn.UseVisualStyleBackColor = true;
            this.removeStockBtn.Click += new System.EventHandler(this.removeStockBtn_Click);
            // 
            // addBtn
            // 
            this.addBtn.Location = new System.Drawing.Point(137, 185);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(148, 46);
            this.addBtn.TabIndex = 44;
            this.addBtn.Text = "Add Stock";
            this.addBtn.UseVisualStyleBackColor = true;
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // quantityLbl
            // 
            this.quantityLbl.AutoSize = true;
            this.quantityLbl.Location = new System.Drawing.Point(207, 150);
            this.quantityLbl.Name = "quantityLbl";
            this.quantityLbl.Size = new System.Drawing.Size(58, 16);
            this.quantityLbl.TabIndex = 43;
            this.quantityLbl.Text = "Quantity:";
            // 
            // currentStockBox
            // 
            this.currentStockBox.Location = new System.Drawing.Point(278, 106);
            this.currentStockBox.Name = "currentStockBox";
            this.currentStockBox.Size = new System.Drawing.Size(298, 22);
            this.currentStockBox.TabIndex = 42;
            // 
            // currentStockLbl
            // 
            this.currentStockLbl.AutoSize = true;
            this.currentStockLbl.Location = new System.Drawing.Point(176, 112);
            this.currentStockLbl.Name = "currentStockLbl";
            this.currentStockLbl.Size = new System.Drawing.Size(89, 16);
            this.currentStockLbl.TabIndex = 41;
            this.currentStockLbl.Text = "Current Stock:";
            // 
            // quantityBox
            // 
            this.quantityBox.Location = new System.Drawing.Point(278, 150);
            this.quantityBox.Name = "quantityBox";
            this.quantityBox.Size = new System.Drawing.Size(298, 22);
            this.quantityBox.TabIndex = 40;
            // 
            // locationNameLbl
            // 
            this.locationNameLbl.AutoSize = true;
            this.locationNameLbl.Location = new System.Drawing.Point(201, 73);
            this.locationNameLbl.Name = "locationNameLbl";
            this.locationNameLbl.Size = new System.Drawing.Size(64, 16);
            this.locationNameLbl.TabIndex = 39;
            this.locationNameLbl.Text = "Location: ";
            // 
            // productLbl
            // 
            this.productLbl.AutoSize = true;
            this.productLbl.Location = new System.Drawing.Point(205, 34);
            this.productLbl.Name = "productLbl";
            this.productLbl.Size = new System.Drawing.Size(56, 16);
            this.productLbl.TabIndex = 37;
            this.productLbl.Text = "Product:";
            // 
            // locationBox
            // 
            this.locationBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.locationBox.FormattingEnabled = true;
            this.locationBox.Items.AddRange(new object[] {
            "Storefront",
            "Warehouse"});
            this.locationBox.Location = new System.Drawing.Point(278, 70);
            this.locationBox.Name = "locationBox";
            this.locationBox.Size = new System.Drawing.Size(298, 24);
            this.locationBox.TabIndex = 50;
            this.locationBox.SelectionChangeCommitted += new System.EventHandler(this.locationBox_SelectionChangeCommitted);
            // 
            // backBtn
            // 
            this.backBtn.Location = new System.Drawing.Point(312, 441);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(148, 46);
            this.backBtn.TabIndex = 51;
            this.backBtn.Text = "Back";
            this.backBtn.UseVisualStyleBackColor = true;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            // 
            // InventoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 516);
            this.Controls.Add(this.backBtn);
            this.Controls.Add(this.locationBox);
            this.Controls.Add(this.productBox);
            this.Controls.Add(this.stockGrid);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.removeStockBtn);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.quantityLbl);
            this.Controls.Add(this.currentStockBox);
            this.Controls.Add(this.currentStockLbl);
            this.Controls.Add(this.quantityBox);
            this.Controls.Add(this.locationNameLbl);
            this.Controls.Add(this.productLbl);
            this.Name = "InventoryForm";
            this.Text = "InventoryForm";
            ((System.ComponentModel.ISupportInitialize)(this.stockGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox productBox;
        private System.Windows.Forms.DataGridView stockGrid;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Button removeStockBtn;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.Label quantityLbl;
        private System.Windows.Forms.TextBox currentStockBox;
        private System.Windows.Forms.Label currentStockLbl;
        private System.Windows.Forms.TextBox quantityBox;
        private System.Windows.Forms.Label locationNameLbl;
        private System.Windows.Forms.Label productLbl;
        private System.Windows.Forms.ComboBox locationBox;
        private System.Windows.Forms.Button backBtn;
    }
}