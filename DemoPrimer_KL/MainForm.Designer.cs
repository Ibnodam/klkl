namespace DemoPrimer_KL
{
    partial class MainForm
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
            shoesGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)shoesGrid).BeginInit();
            SuspendLayout();
            // 
            // shoesGrid
            // 
            shoesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            shoesGrid.Location = new Point(12, 12);
            shoesGrid.Name = "shoesGrid";
            shoesGrid.Size = new Size(296, 111);
            shoesGrid.TabIndex = 0;
            shoesGrid.CellContentClick += dataGridView1_CellContentClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(shoesGrid);
            Name = "MainForm";
            Text = "MaimForm";
            ((System.ComponentModel.ISupportInitialize)shoesGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView shoesGrid;
    }
}