namespace CSconnection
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
            add = new Button();
            dataGridView1 = new DataGridView();
            nametextBox = new TextBox();
            id = new NumericUpDown();
            remove = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)id).BeginInit();
            SuspendLayout();
            // 
            // add
            // 
            add.Location = new Point(35, 381);
            add.Name = "add";
            add.Size = new Size(75, 23);
            add.TabIndex = 1;
            add.Text = "追加";
            add.UseVisualStyleBackColor = true;
            add.Click += add_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(35, 42);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(730, 299);
            dataGridView1.TabIndex = 3;
            // 
            // nametextBox
            // 
            nametextBox.Location = new Point(162, 400);
            nametextBox.Name = "nametextBox";
            nametextBox.Size = new Size(100, 23);
            nametextBox.TabIndex = 4;
            // 
            // id
            // 
            id.Location = new Point(645, 401);
            id.Name = "id";
            id.Size = new Size(120, 23);
            id.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            id.TabIndex = 5;
            // 
            // remove
            // 
            remove.Location = new Point(477, 381);
            remove.Name = "remove";
            remove.Size = new Size(75, 23);
            remove.TabIndex = 6;
            remove.Text = "削除";
            remove.UseVisualStyleBackColor = true;
            remove.Click += remove_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(163, 366);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 7;
            label1.Text = "名前指定";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(643, 367);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 8;
            label2.Text = "ID指定";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 24);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 9;
            label3.Text = "データ一覧";
            label3.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(remove);
            Controls.Add(id);
            Controls.Add(nametextBox);
            Controls.Add(dataGridView1);
            Controls.Add(add);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)id).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button add;
        private DataGridView dataGridView1;
        private TextBox nametextBox;
        private NumericUpDown id;
        private Button remove;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
