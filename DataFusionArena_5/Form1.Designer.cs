namespace DataFusionArena_5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			dataGridView = new DataGridView();
			sqliteCommand1 = new Microsoft.Data.Sqlite.SqliteCommand();
			chart1 = new System.Drawing.Printing.PrintDocument();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// dataGridView
			// 
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Location = new Point(-1, 1);
			dataGridView.Name = "dataGridView";
			dataGridView.Size = new Size(352, 123);
			dataGridView.TabIndex = 0;
			// 
			// sqliteCommand1
			// 
			sqliteCommand1.CommandTimeout = 30;
			sqliteCommand1.Connection = null;
			sqliteCommand1.Transaction = null;
			sqliteCommand1.UpdatedRowSource = System.Data.UpdateRowSource.None;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(351, 450);
			Controls.Add(dataGridView);
			Name = "Form1";
			Text = "Form1";
			Load += Form1_Load;
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView dataGridView;
		private Microsoft.Data.Sqlite.SqliteCommand sqliteCommand1;
		private System.Drawing.Printing.PrintDocument chart1;
	}
}
