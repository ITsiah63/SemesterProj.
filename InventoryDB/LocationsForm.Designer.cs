namespace InventoryDB
{
    partial class LocationsForm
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
            this.locationsGrid = new System.Windows.Forms.DataGridView();
            this.clearBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.updateBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            this.locationLbl = new System.Windows.Forms.Label();
            this.addressBox = new System.Windows.Forms.TextBox();
            this.addressLbl = new System.Windows.Forms.Label();
            this.locationNameBox = new System.Windows.Forms.TextBox();
            this.locationNameLbl = new System.Windows.Forms.Label();
            this.locationIdBox = new System.Windows.Forms.TextBox();
            this.locationIdLbl = new System.Windows.Forms.Label();
            this.typeBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.locationsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // locationsGrid
            // 
            this.locationsGrid.AllowUserToAddRows = false;
            this.locationsGrid.AllowUserToDeleteRows = false;
            this.locationsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.locationsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.locationsGrid.Location = new System.Drawing.Point(77, 264);
            this.locationsGrid.MultiSelect = false;
            this.locationsGrid.Name = "locationsGrid";
            this.locationsGrid.ReadOnly = true;
            this.locationsGrid.RowHeadersWidth = 51;
            this.locationsGrid.RowTemplate.Height = 24;
            this.locationsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.locationsGrid.Size = new System.Drawing.Size(654, 174);
            this.locationsGrid.TabIndex = 35;
            this.locationsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.locationsGrid_CellClick);
            // 
            // clearBtn
            // 
            this.clearBtn.Location = new System.Drawing.Point(567, 200);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(148, 46);
            this.clearBtn.TabIndex = 31;
            this.clearBtn.Text = "Clear";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.Location = new System.Drawing.Point(401, 200);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(148, 46);
            this.deleteBtn.TabIndex = 30;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.UseVisualStyleBackColor = true;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // updateBtn
            // 
            this.updateBtn.Location = new System.Drawing.Point(233, 200);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(148, 46);
            this.updateBtn.TabIndex = 29;
            this.updateBtn.Text = "Update";
            this.updateBtn.UseVisualStyleBackColor = true;
            this.updateBtn.Click += new System.EventHandler(this.updateBtn_Click);
            // 
            // addBtn
            // 
            this.addBtn.Location = new System.Drawing.Point(68, 200);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(148, 46);
            this.addBtn.TabIndex = 28;
            this.addBtn.Text = "Add";
            this.addBtn.UseVisualStyleBackColor = true;
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // locationLbl
            // 
            this.locationLbl.AutoSize = true;
            this.locationLbl.Location = new System.Drawing.Point(168, 162);
            this.locationLbl.Name = "locationLbl";
            this.locationLbl.Size = new System.Drawing.Size(96, 16);
            this.locationLbl.TabIndex = 26;
            this.locationLbl.Text = "Location Type:";
            // 
            // addressBox
            // 
            this.addressBox.Location = new System.Drawing.Point(277, 121);
            this.addressBox.Name = "addressBox";
            this.addressBox.Size = new System.Drawing.Size(298, 22);
            this.addressBox.TabIndex = 25;
            // 
            // addressLbl
            // 
            this.addressLbl.AutoSize = true;
            this.addressLbl.Location = new System.Drawing.Point(199, 124);
            this.addressLbl.Name = "addressLbl";
            this.addressLbl.Size = new System.Drawing.Size(61, 16);
            this.addressLbl.TabIndex = 24;
            this.addressLbl.Text = "Address:";
            // 
            // locationNameBox
            // 
            this.locationNameBox.Location = new System.Drawing.Point(277, 82);
            this.locationNameBox.Name = "locationNameBox";
            this.locationNameBox.Size = new System.Drawing.Size(298, 22);
            this.locationNameBox.TabIndex = 23;
            // 
            // locationNameLbl
            // 
            this.locationNameLbl.AutoSize = true;
            this.locationNameLbl.Location = new System.Drawing.Point(167, 88);
            this.locationNameLbl.Name = "locationNameLbl";
            this.locationNameLbl.Size = new System.Drawing.Size(104, 16);
            this.locationNameLbl.TabIndex = 22;
            this.locationNameLbl.Text = "Location Name: ";
            // 
            // locationIdBox
            // 
            this.locationIdBox.Location = new System.Drawing.Point(277, 43);
            this.locationIdBox.Name = "locationIdBox";
            this.locationIdBox.ReadOnly = true;
            this.locationIdBox.Size = new System.Drawing.Size(298, 22);
            this.locationIdBox.TabIndex = 21;
            // 
            // locationIdLbl
            // 
            this.locationIdLbl.AutoSize = true;
            this.locationIdLbl.Location = new System.Drawing.Point(187, 49);
            this.locationIdLbl.Name = "locationIdLbl";
            this.locationIdLbl.Size = new System.Drawing.Size(77, 16);
            this.locationIdLbl.TabIndex = 20;
            this.locationIdLbl.Text = "Location ID:";
            // 
            // typeBox
            // 
            this.typeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.typeBox.FormattingEnabled = true;
            this.typeBox.Items.AddRange(new object[] {
            "Storefront",
            "Warehouse"});
            this.typeBox.Location = new System.Drawing.Point(277, 162);
            this.typeBox.Name = "typeBox";
            this.typeBox.Size = new System.Drawing.Size(298, 24);
            this.typeBox.TabIndex = 36;
            // 
            // LocationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.typeBox);
            this.Controls.Add(this.locationsGrid);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.updateBtn);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.locationLbl);
            this.Controls.Add(this.addressBox);
            this.Controls.Add(this.addressLbl);
            this.Controls.Add(this.locationNameBox);
            this.Controls.Add(this.locationNameLbl);
            this.Controls.Add(this.locationIdBox);
            this.Controls.Add(this.locationIdLbl);
            this.Name = "LocationsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Locations";
            ((System.ComponentModel.ISupportInitialize)(this.locationsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView locationsGrid;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Button updateBtn;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.Label locationLbl;
        private System.Windows.Forms.TextBox addressBox;
        private System.Windows.Forms.Label addressLbl;
        private System.Windows.Forms.TextBox locationNameBox;
        private System.Windows.Forms.Label locationNameLbl;
        private System.Windows.Forms.TextBox locationIdBox;
        private System.Windows.Forms.Label locationIdLbl;
        private System.Windows.Forms.ComboBox typeBox;
    }
}