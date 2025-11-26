namespace CafeManagement
{
    partial class AdminAddProducs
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.DgvProducts = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.BtnClear = new System.Windows.Forms.Button();
            this.BtnDelete = new System.Windows.Forms.Button();
            this.BtnUpdate = new System.Windows.Forms.Button();
            this.BtnAdd = new System.Windows.Forms.Button();
            this.BtnImport = new System.Windows.Forms.Button();
            this.PtbPhotos = new System.Windows.Forms.PictureBox();
            this.CbxStatus = new System.Windows.Forms.ComboBox();
            this.TxtPrice = new System.Windows.Forms.TextBox();
            this.TxtStock = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.CbxType = new System.Windows.Forms.ComboBox();
            this.TxtProductName = new System.Windows.Forms.TextBox();
            this.TxtProduct = new System.Windows.Forms.TextBox();
            this.BtnType = new System.Windows.Forms.Label();
            this.BtnProductName = new System.Windows.Forms.Label();
            this.BtnProductID = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvProducts)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PtbPhotos)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.DgvProducts);
            this.panel1.Location = new System.Drawing.Point(16, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1718, 455);
            this.panel1.TabIndex = 0;
            // 
            // DgvProducts
            // 
            this.DgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvProducts.Location = new System.Drawing.Point(14, 18);
            this.DgvProducts.Name = "DgvProducts";
            this.DgvProducts.RowHeadersWidth = 51;
            this.DgvProducts.RowTemplate.Height = 24;
            this.DgvProducts.Size = new System.Drawing.Size(1689, 419);
            this.DgvProducts.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.BtnClear);
            this.panel2.Controls.Add(this.BtnDelete);
            this.panel2.Controls.Add(this.BtnUpdate);
            this.panel2.Controls.Add(this.BtnAdd);
            this.panel2.Controls.Add(this.BtnImport);
            this.panel2.Controls.Add(this.PtbPhotos);
            this.panel2.Controls.Add(this.CbxStatus);
            this.panel2.Controls.Add(this.TxtPrice);
            this.panel2.Controls.Add(this.TxtStock);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.CbxType);
            this.panel2.Controls.Add(this.TxtProductName);
            this.panel2.Controls.Add(this.TxtProduct);
            this.panel2.Controls.Add(this.BtnType);
            this.panel2.Controls.Add(this.BtnProductName);
            this.panel2.Controls.Add(this.BtnProductID);
            this.panel2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel2.Location = new System.Drawing.Point(16, 536);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1718, 449);
            this.panel2.TabIndex = 1;
            // 
            // BtnClear
            // 
            this.BtnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(90)))), ((int)(((byte)(102)))));
            this.BtnClear.Location = new System.Drawing.Point(1059, 276);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new System.Drawing.Size(220, 86);
            this.BtnClear.TabIndex = 18;
            this.BtnClear.Text = "CLEAR";
            this.BtnClear.UseVisualStyleBackColor = false;
            // 
            // BtnDelete
            // 
            this.BtnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(90)))), ((int)(((byte)(102)))));
            this.BtnDelete.Location = new System.Drawing.Point(767, 276);
            this.BtnDelete.Name = "BtnDelete";
            this.BtnDelete.Size = new System.Drawing.Size(220, 86);
            this.BtnDelete.TabIndex = 17;
            this.BtnDelete.Text = "DELETE";
            this.BtnDelete.UseVisualStyleBackColor = false;
            this.BtnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // BtnUpdate
            // 
            this.BtnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(90)))), ((int)(((byte)(102)))));
            this.BtnUpdate.Location = new System.Drawing.Point(466, 276);
            this.BtnUpdate.Name = "BtnUpdate";
            this.BtnUpdate.Size = new System.Drawing.Size(220, 86);
            this.BtnUpdate.TabIndex = 16;
            this.BtnUpdate.Text = "UPDATE";
            this.BtnUpdate.UseVisualStyleBackColor = false;
            this.BtnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);
            // 
            // BtnAdd
            // 
            this.BtnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(90)))), ((int)(((byte)(102)))));
            this.BtnAdd.Location = new System.Drawing.Point(204, 276);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Size = new System.Drawing.Size(220, 86);
            this.BtnAdd.TabIndex = 15;
            this.BtnAdd.Text = "ADD";
            this.BtnAdd.UseVisualStyleBackColor = false;
            this.BtnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // BtnImport
            // 
            this.BtnImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(90)))), ((int)(((byte)(102)))));
            this.BtnImport.Location = new System.Drawing.Point(1427, 266);
            this.BtnImport.Name = "BtnImport";
            this.BtnImport.Size = new System.Drawing.Size(199, 105);
            this.BtnImport.TabIndex = 14;
            this.BtnImport.Text = "IMPORT";
            this.BtnImport.UseVisualStyleBackColor = false;
            // 
            // PtbPhotos
            // 
            this.PtbPhotos.Location = new System.Drawing.Point(1427, 49);
            this.PtbPhotos.Name = "PtbPhotos";
            this.PtbPhotos.Size = new System.Drawing.Size(235, 211);
            this.PtbPhotos.TabIndex = 13;
            this.PtbPhotos.TabStop = false;
            // 
            // CbxStatus
            // 
            this.CbxStatus.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CbxStatus.FormattingEnabled = true;
            this.CbxStatus.Items.AddRange(new object[] {
            "Admin",
            "Cashier"});
            this.CbxStatus.Location = new System.Drawing.Point(736, 189);
            this.CbxStatus.Name = "CbxStatus";
            this.CbxStatus.Size = new System.Drawing.Size(220, 28);
            this.CbxStatus.TabIndex = 12;
            // 
            // TxtPrice
            // 
            this.TxtPrice.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtPrice.Location = new System.Drawing.Point(736, 112);
            this.TxtPrice.Name = "TxtPrice";
            this.TxtPrice.Size = new System.Drawing.Size(220, 27);
            this.TxtPrice.TabIndex = 11;
            // 
            // TxtStock
            // 
            this.TxtStock.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtStock.Location = new System.Drawing.Point(736, 46);
            this.TxtStock.Name = "TxtStock";
            this.TxtStock.Size = new System.Drawing.Size(220, 27);
            this.TxtStock.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(644, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Price";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(644, 189);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Status";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(644, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Stock";
            // 
            // CbxType
            // 
            this.CbxType.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CbxType.FormattingEnabled = true;
            this.CbxType.Items.AddRange(new object[] {
            "Admin",
            "Cashier"});
            this.CbxType.Location = new System.Drawing.Point(196, 177);
            this.CbxType.Name = "CbxType";
            this.CbxType.Size = new System.Drawing.Size(220, 28);
            this.CbxType.TabIndex = 6;
            // 
            // TxtProductName
            // 
            this.TxtProductName.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtProductName.Location = new System.Drawing.Point(196, 109);
            this.TxtProductName.Name = "TxtProductName";
            this.TxtProductName.Size = new System.Drawing.Size(220, 27);
            this.TxtProductName.TabIndex = 4;
            // 
            // TxtProduct
            // 
            this.TxtProduct.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtProduct.Location = new System.Drawing.Point(196, 43);
            this.TxtProduct.Name = "TxtProduct";
            this.TxtProduct.Size = new System.Drawing.Size(220, 27);
            this.TxtProduct.TabIndex = 3;
            // 
            // BtnType
            // 
            this.BtnType.AutoSize = true;
            this.BtnType.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnType.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnType.Location = new System.Drawing.Point(36, 189);
            this.BtnType.Name = "BtnType";
            this.BtnType.Size = new System.Drawing.Size(55, 20);
            this.BtnType.TabIndex = 2;
            this.BtnType.Text = "Type:";
            // 
            // BtnProductName
            // 
            this.BtnProductName.AutoSize = true;
            this.BtnProductName.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProductName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnProductName.Location = new System.Drawing.Point(36, 112);
            this.BtnProductName.Name = "BtnProductName";
            this.BtnProductName.Size = new System.Drawing.Size(131, 20);
            this.BtnProductName.TabIndex = 1;
            this.BtnProductName.Text = "Product Name:";
            // 
            // BtnProductID
            // 
            this.BtnProductID.AutoSize = true;
            this.BtnProductID.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProductID.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BtnProductID.Location = new System.Drawing.Point(36, 46);
            this.BtnProductID.Name = "BtnProductID";
            this.BtnProductID.Size = new System.Drawing.Size(101, 20);
            this.BtnProductID.TabIndex = 0;
            this.BtnProductID.Text = "Product ID:";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // AdminAddProducs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "AdminAddProducs";
            this.Size = new System.Drawing.Size(1751, 932);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvProducts)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PtbPhotos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView DgvProducts;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label BtnType;
        private System.Windows.Forms.Label BtnProductName;
        private System.Windows.Forms.Label BtnProductID;
        private System.Windows.Forms.TextBox TxtProductName;
        private System.Windows.Forms.TextBox TxtProduct;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ComboBox CbxType;
        private System.Windows.Forms.PictureBox PtbPhotos;
        private System.Windows.Forms.ComboBox CbxStatus;
        private System.Windows.Forms.TextBox TxtPrice;
        private System.Windows.Forms.TextBox TxtStock;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnAdd;
        private System.Windows.Forms.Button BtnImport;
        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.Button BtnDelete;
        private System.Windows.Forms.Button BtnUpdate;
    }
}
