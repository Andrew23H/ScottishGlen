namespace ScottishGlen.Forms
{
    partial class SoftwareAssetForm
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
            OSNameLbl = new Label();
            VersionLbl = new Label();
            ManufacturerLbl = new Label();
            OSNameBox = new TextBox();
            VersionBox = new TextBox();
            ManufacturerBox = new TextBox();
            CollectSoftwareBtn = new Button();
            AddSoftwareBtn = new Button();
            CollectSoftwareLbl = new Label();
            ViewSoftwareGrid = new DataGridView();
            editSoftwareBtn = new Button();
            DeleteSoftwareBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)ViewSoftwareGrid).BeginInit();
            SuspendLayout();
            // 
            // OSNameLbl
            // 
            OSNameLbl.AutoSize = true;
            OSNameLbl.Location = new Point(117, 119);
            OSNameLbl.Name = "OSNameLbl";
            OSNameLbl.Size = new Size(63, 15);
            OSNameLbl.TabIndex = 0;
            OSNameLbl.Text = "OS Name :";
            // 
            // VersionLbl
            // 
            VersionLbl.AutoSize = true;
            VersionLbl.Location = new Point(129, 161);
            VersionLbl.Name = "VersionLbl";
            VersionLbl.Size = new Size(51, 15);
            VersionLbl.TabIndex = 1;
            VersionLbl.Text = "Version :";
            // 
            // ManufacturerLbl
            // 
            ManufacturerLbl.AutoSize = true;
            ManufacturerLbl.Location = new Point(95, 203);
            ManufacturerLbl.Name = "ManufacturerLbl";
            ManufacturerLbl.Size = new Size(85, 15);
            ManufacturerLbl.TabIndex = 2;
            ManufacturerLbl.Text = "Manufacturer :";
            // 
            // OSNameBox
            // 
            OSNameBox.Location = new Point(194, 119);
            OSNameBox.Name = "OSNameBox";
            OSNameBox.Size = new Size(178, 23);
            OSNameBox.TabIndex = 3;
            // 
            // VersionBox
            // 
            VersionBox.Location = new Point(194, 161);
            VersionBox.Name = "VersionBox";
            VersionBox.Size = new Size(178, 23);
            VersionBox.TabIndex = 4;
            // 
            // ManufacturerBox
            // 
            ManufacturerBox.Location = new Point(194, 200);
            ManufacturerBox.Name = "ManufacturerBox";
            ManufacturerBox.Size = new Size(178, 23);
            ManufacturerBox.TabIndex = 5;
            // 
            // CollectSoftwareBtn
            // 
            CollectSoftwareBtn.Location = new Point(163, 274);
            CollectSoftwareBtn.Name = "CollectSoftwareBtn";
            CollectSoftwareBtn.Size = new Size(91, 23);
            CollectSoftwareBtn.TabIndex = 6;
            CollectSoftwareBtn.Text = "Collect Info";
            CollectSoftwareBtn.UseVisualStyleBackColor = true;
            CollectSoftwareBtn.Click += CollectSoftwareBtn_Click;
            // 
            // AddSoftwareBtn
            // 
            AddSoftwareBtn.Location = new Point(283, 274);
            AddSoftwareBtn.Name = "AddSoftwareBtn";
            AddSoftwareBtn.Size = new Size(89, 23);
            AddSoftwareBtn.TabIndex = 7;
            AddSoftwareBtn.Text = "Add";
            AddSoftwareBtn.UseVisualStyleBackColor = true;
            AddSoftwareBtn.Click += AddSoftwareBtn_Click;
            // 
            // CollectSoftwareLbl
            // 
            CollectSoftwareLbl.AutoSize = true;
            CollectSoftwareLbl.Location = new Point(378, 41);
            CollectSoftwareLbl.Name = "CollectSoftwareLbl";
            CollectSoftwareLbl.Size = new Size(93, 15);
            CollectSoftwareLbl.TabIndex = 8;
            CollectSoftwareLbl.Text = "Collect Software";
            // 
            // ViewSoftwareGrid
            // 
            ViewSoftwareGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ViewSoftwareGrid.Location = new Point(426, 119);
            ViewSoftwareGrid.MultiSelect = false;
            ViewSoftwareGrid.Name = "ViewSoftwareGrid";
            ViewSoftwareGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ViewSoftwareGrid.Size = new Size(333, 178);
            ViewSoftwareGrid.TabIndex = 9;
            ViewSoftwareGrid.CellContentClick += ViewSoftwareGrid_CellContentClick;
            // 
            // editSoftwareBtn
            // 
            editSoftwareBtn.Location = new Point(463, 315);
            editSoftwareBtn.Name = "editSoftwareBtn";
            editSoftwareBtn.Size = new Size(94, 23);
            editSoftwareBtn.TabIndex = 10;
            editSoftwareBtn.Text = "Edit";
            editSoftwareBtn.UseVisualStyleBackColor = true;
            editSoftwareBtn.Click += editSoftwareBtn_Click;
            // 
            // DeleteSoftwareBtn
            // 
            DeleteSoftwareBtn.Location = new Point(635, 315);
            DeleteSoftwareBtn.Name = "DeleteSoftwareBtn";
            DeleteSoftwareBtn.Size = new Size(89, 23);
            DeleteSoftwareBtn.TabIndex = 11;
            DeleteSoftwareBtn.Text = "Delete";
            DeleteSoftwareBtn.UseVisualStyleBackColor = true;
            DeleteSoftwareBtn.Click += DeleteSoftwareBtn_Click;
            // 
            // SoftwareAssetForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DeleteSoftwareBtn);
            Controls.Add(editSoftwareBtn);
            Controls.Add(ViewSoftwareGrid);
            Controls.Add(CollectSoftwareLbl);
            Controls.Add(AddSoftwareBtn);
            Controls.Add(CollectSoftwareBtn);
            Controls.Add(ManufacturerBox);
            Controls.Add(VersionBox);
            Controls.Add(OSNameBox);
            Controls.Add(ManufacturerLbl);
            Controls.Add(VersionLbl);
            Controls.Add(OSNameLbl);
            Name = "SoftwareAssetForm";
            Text = "SoftwareAssetForm";
            ((System.ComponentModel.ISupportInitialize)ViewSoftwareGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label OSNameLbl;
        private Label VersionLbl;
        private Label ManufacturerLbl;
        private TextBox OSNameBox;
        private TextBox VersionBox;
        private TextBox ManufacturerBox;
        private Button CollectSoftwareBtn;
        private Button AddSoftwareBtn;
        private Label CollectSoftwareLbl;
        private DataGridView ViewSoftwareGrid;
        private Button editSoftwareBtn;
        private Button DeleteSoftwareBtn;
    }
}