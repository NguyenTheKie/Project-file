namespace FoodOrderingSystem
{
    partial class ShipperForm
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
            this.dgvOrders3 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders3)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvOrders3
            // 
            this.dgvOrders3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders3.Location = new System.Drawing.Point(-110, 23);
            this.dgvOrders3.MultiSelect = false;
            this.dgvOrders3.Name = "dgvOrders3";
            this.dgvOrders3.ReadOnly = true;
            this.dgvOrders3.RowHeadersWidth = 62;
            this.dgvOrders3.RowTemplate.Height = 28;
            this.dgvOrders3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders3.Size = new System.Drawing.Size(898, 405);
            this.dgvOrders3.TabIndex = 2;
            // 
            // ShipperForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvOrders3);
            this.Name = "ShipperForm";
            this.Text = "ShipperForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvOrders3;
    }
}