namespace Kollok2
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
            textBox1 = new TextBox();
            Пункты = new MenuStrip();
            фильтрToolStripMenuItem = new ToolStripMenuItem();
            всеToolStripMenuItem = new ToolStripMenuItem();
            наРукахToolStripMenuItem = new ToolStripMenuItem();
            свободныеToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            radioButton1 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            listBox1 = new ListBox();
            Пункты.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 66);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(188, 23);
            textBox1.TabIndex = 1;
            textBox1.Text = "Например: Мастер и Маргарита";
            // 
            // Пункты
            // 
            Пункты.Items.AddRange(new ToolStripItem[] { фильтрToolStripMenuItem, справкаToolStripMenuItem });
            Пункты.Location = new Point(0, 0);
            Пункты.Name = "Пункты";
            Пункты.Size = new Size(800, 24);
            Пункты.TabIndex = 3;
            Пункты.Text = "menuStrip2";
            // 
            // фильтрToolStripMenuItem
            // 
            фильтрToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { всеToolStripMenuItem, наРукахToolStripMenuItem, свободныеToolStripMenuItem });
            фильтрToolStripMenuItem.Name = "фильтрToolStripMenuItem";
            фильтрToolStripMenuItem.Size = new Size(60, 20);
            фильтрToolStripMenuItem.Text = "Фильтр";
            // 
            // всеToolStripMenuItem
            // 
            всеToolStripMenuItem.Name = "всеToolStripMenuItem";
            всеToolStripMenuItem.Size = new Size(180, 22);
            всеToolStripMenuItem.Text = "все";
            // 
            // наРукахToolStripMenuItem
            // 
            наРукахToolStripMenuItem.Name = "наРукахToolStripMenuItem";
            наРукахToolStripMenuItem.Size = new Size(180, 22);
            наРукахToolStripMenuItem.Text = "на руках";
            // 
            // свободныеToolStripMenuItem
            // 
            свободныеToolStripMenuItem.Name = "свободныеToolStripMenuItem";
            свободныеToolStripMenuItem.Size = new Size(180, 22);
            свободныеToolStripMenuItem.Text = "свободные";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.BackColor = SystemColors.InactiveBorder;
            radioButton1.ForeColor = SystemColors.ControlText;
            radioButton1.Location = new Point(12, 93);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(44, 19);
            radioButton1.TabIndex = 4;
            radioButton1.TabStop = true;
            radioButton1.Text = "Все";
            radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(215, 95);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(88, 19);
            radioButton3.TabIndex = 6;
            radioButton3.TabStop = true;
            radioButton3.Text = "Свободные";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(97, 95);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(74, 19);
            radioButton2.TabIndex = 7;
            radioButton2.TabStop = true;
            radioButton2.Text = "На руках";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(243, 66);
            button1.Name = "button1";
            button1.Size = new Size(170, 22);
            button1.TabIndex = 8;
            button1.Text = "Например: Булгаков";
            button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 37);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 9;
            label1.Text = "Название книги:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(303, 37);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 10;
            label2.Text = "Автор:";
            // 
            // button2
            // 
            button2.Location = new Point(464, 65);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 11;
            button2.Text = "Добавить";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(361, 104);
            button3.Name = "button3";
            button3.Size = new Size(178, 23);
            button3.TabIndex = 12;
            button3.Text = "Сортировать по названию";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(394, 139);
            button4.Name = "button4";
            button4.Size = new Size(112, 23);
            button4.TabIndex = 13;
            button4.Text = "Выдать/Вернуть";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(394, 179);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 14;
            button5.Text = "Удалить";
            button5.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 16;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(75, 17);
            toolStripStatusLabel1.Text = "Всего книг 4";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(58, 17);
            toolStripStatusLabel2.Text = "Выдано 2";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(26, 139);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(277, 169);
            listBox1.TabIndex = 17;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(listBox1);
            Controls.Add(statusStrip1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(radioButton2);
            Controls.Add(radioButton3);
            Controls.Add(radioButton1);
            Controls.Add(textBox1);
            Controls.Add(Пункты);
            Name = "FormMain";
            Text = "Библиотека";
            Пункты.ResumeLayout(false);
            Пункты.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private MenuStrip Пункты;
        private ToolStripMenuItem фильтрToolStripMenuItem;
        private ToolStripMenuItem всеToolStripMenuItem;
        private ToolStripMenuItem наРукахToolStripMenuItem;
        private ToolStripMenuItem свободныеToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private RadioButton radioButton1;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private Button button1;
        private Label label1;
        private Label label2;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ListBox listBox1;

    }
}
