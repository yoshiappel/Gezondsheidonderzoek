using System.Windows.Forms.DataVisualization.Charting;

namespace Gezondsheidonderzoek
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            resizeImage = new PictureBox();
            tabPage2 = new TabPage();
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            radioButton5 = new RadioButton();
            button1 = new Button();
            comboBox1 = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            tabPage4 = new TabPage();
            dataGridView1 = new DataGridView();
            tabPage3 = new TabPage();
            tabPage5 = new TabPage();
            Verwijder_btn = new Button();
            button2 = new Button();
            exportBtn = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)resizeImage).BeginInit();
            tabPage2.SuspendLayout();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(32, 44);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(859, 428);
            tabControl1.TabIndex = 0;
            tabControl1.Click += tabControl1_Click;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(resizeImage);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(851, 390);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "overzicht";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // resizeImage
            // 
            resizeImage.Location = new Point(-4, 0);
            resizeImage.Name = "resizeImage";
            resizeImage.Size = new Size(855, 387);
            resizeImage.TabIndex = 3;
            resizeImage.TabStop = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(radioButton4);
            tabPage2.Controls.Add(radioButton3);
            tabPage2.Controls.Add(radioButton2);
            tabPage2.Controls.Add(radioButton1);
            tabPage2.Controls.Add(radioButton5);
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(comboBox1);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(textBox1);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(label1);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(851, 390);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "deelname";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton4.Location = new Point(705, 141);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(59, 25);
            radioButton4.TabIndex = 16;
            radioButton4.TabStop = true;
            radioButton4.Text = "> 3";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += radioButton4_CheckedChanged;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton3.Location = new Point(610, 141);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(44, 25);
            radioButton3.TabIndex = 15;
            radioButton3.TabStop = true;
            radioButton3.Text = "3";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton2.Location = new Point(512, 141);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(44, 25);
            radioButton2.TabIndex = 14;
            radioButton2.TabStop = true;
            radioButton2.Text = "2";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton1.Location = new Point(421, 141);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(44, 25);
            radioButton1.TabIndex = 13;
            radioButton1.TabStop = true;
            radioButton1.Text = "1";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged_1;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton5.Location = new Point(342, 139);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(59, 25);
            radioButton5.TabIndex = 12;
            radioButton5.TabStop = true;
            radioButton5.Text = "< 1";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += radioButton5_CheckedChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveBorder;
            button1.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(342, 254);
            button1.Name = "button1";
            button1.Size = new Size(422, 34);
            button1.TabIndex = 8;
            button1.Text = "verwerk data";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Niet", "1 keer", "2 keer", "3 keer", "meer dan 3" });
            comboBox1.Location = new Point(342, 191);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(422, 29);
            comboBox1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(77, 141);
            label4.Name = "label4";
            label4.Size = new Size(204, 21);
            label4.TabIndex = 5;
            label4.Text = "Hoeveel fruit eet jij per dag?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(77, 191);
            label3.Name = "label3";
            label3.Size = new Size(197, 21);
            label3.TabIndex = 3;
            label3.Text = "Hoe vaak sport je per week";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(342, 79);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(422, 29);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(77, 87);
            label2.Name = "label2";
            label2.Size = new Size(118, 21);
            label2.TabIndex = 1;
            label2.Text = "Wat is je naam?";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 35);
            label1.Name = "label1";
            label1.Size = new Size(263, 25);
            label1.TabIndex = 0;
            label1.Text = "VUL HIERONDER GEGEVENS IN:";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dataGridView1);
            tabPage4.Location = new Point(4, 34);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(851, 390);
            tabPage4.TabIndex = 2;
            tabPage4.Text = "Lijst";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(839, 378);
            dataGridView1.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 34);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(851, 390);
            tabPage3.TabIndex = 3;
            tabPage3.Text = "Grafiek";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            tabPage5.Location = new Point(4, 34);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(851, 390);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Grafiek 2";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // Verwijder_btn
            // 
            Verwijder_btn.Location = new Point(150, 4);
            Verwijder_btn.Name = "Verwijder_btn";
            Verwijder_btn.Size = new Size(112, 34);
            Verwijder_btn.TabIndex = 1;
            Verwijder_btn.Text = "Verwijder";
            Verwijder_btn.UseVisualStyleBackColor = true;
            Verwijder_btn.Click += Verwijder_btn_Click;
            // 
            // button2
            // 
            button2.Location = new Point(32, 4);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 2;
            button2.Text = "Sluit af";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // exportBtn
            // 
            exportBtn.Location = new Point(268, 4);
            exportBtn.Name = "exportBtn";
            exportBtn.Size = new Size(112, 34);
            exportBtn.TabIndex = 3;
            exportBtn.Text = "Export";
            exportBtn.UseVisualStyleBackColor = true;
            exportBtn.Click += exportBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 511);
            Controls.Add(exportBtn);
            Controls.Add(button2);
            Controls.Add(Verwijder_btn);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Leefstijl onderzoek";
            ResizeBegin += Form1_ResizeBegin;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)resizeImage).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private Label label4;
        private Label label3;
        private Button button1;
        private ComboBox comboBox1;
        private RadioButton radioButton5;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private TabPage tabPage4;
        private DataGridView dataGridView1;
        private Button Verwijder_btn;
        private Button button2;
        private PictureBox resizeImage;
        private TabPage tabPage3;
        private TabPage tabPage5;
        private Button exportBtn;
    }
}
