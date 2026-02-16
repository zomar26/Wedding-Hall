namespace Event_2
{
    partial class Form5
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.staffManagementToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hallEquipmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryAndSupplyManagementToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.financialAspectsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.staffManagementToolStripMenuItem,
            this.hallEquipmentToolStripMenuItem,
            this.inventoryAndSupplyManagementToolStripMenuItem,
            this.financialAspectsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.menuStrip1.Size = new System.Drawing.Size(1924, 32);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // staffManagementToolStripMenuItem
            // 
            this.staffManagementToolStripMenuItem.Name = "staffManagementToolStripMenuItem";
            this.staffManagementToolStripMenuItem.Size = new System.Drawing.Size(146, 24);
            this.staffManagementToolStripMenuItem.Text = "Staff management";
            // 
            // hallEquipmentToolStripMenuItem
            // 
            this.hallEquipmentToolStripMenuItem.Name = "hallEquipmentToolStripMenuItem";
            this.hallEquipmentToolStripMenuItem.Size = new System.Drawing.Size(126, 24);
            this.hallEquipmentToolStripMenuItem.Text = "Hall equipment";
            // 
            // inventoryAndSupplyManagementToolStripMenuItem
            // 
            this.inventoryAndSupplyManagementToolStripMenuItem.Name = "inventoryAndSupplyManagementToolStripMenuItem";
            this.inventoryAndSupplyManagementToolStripMenuItem.Size = new System.Drawing.Size(256, 24);
            this.inventoryAndSupplyManagementToolStripMenuItem.Text = " Inventory and supply management";
            this.inventoryAndSupplyManagementToolStripMenuItem.Click += new System.EventHandler(this.inventoryAndSupplyManagementToolStripMenuItem_Click);
            // 
            // financialAspectsToolStripMenuItem
            // 
            this.financialAspectsToolStripMenuItem.Name = "financialAspectsToolStripMenuItem";
            this.financialAspectsToolStripMenuItem.Size = new System.Drawing.Size(134, 24);
            this.financialAspectsToolStripMenuItem.Text = "Financial aspects";
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1924, 1050);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form5";
            this.Load += new System.EventHandler(this.Form5_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem staffManagementToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hallEquipmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inventoryAndSupplyManagementToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem financialAspectsToolStripMenuItem;
    }
}