namespace Lab4_Builder
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            this.grpOutput = new System.Windows.Forms.GroupBox();
            this.tbOutput = new System.Windows.Forms.TextBox();
            this.grpSteps = new System.Windows.Forms.GroupBox();
            this.lbSteps = new System.Windows.Forms.ListBox();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.tbInput = new System.Windows.Forms.TextBox();
            this.panelTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBuilder = new System.Windows.Forms.Label();
            this.cbBuilder = new System.Windows.Forms.ComboBox();
            this.lblMode = new System.Windows.Forms.Label();
            this.cbMode = new System.Windows.Forms.ComboBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnAll = new System.Windows.Forms.Button();
            this.tbNewWord = new System.Windows.Forms.TextBox();
            this.btnAddWord = new System.Windows.Forms.Button();
            this.grpOutput.SuspendLayout();
            this.grpSteps.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOutput
            // 
            this.grpOutput.Controls.Add(this.tbOutput);
            this.grpOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOutput.Name = "grpOutput";
            this.grpOutput.Text = "Продукт (звіт)";
            // 
            // tbOutput
            // 
            this.tbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbOutput.Font = new System.Drawing.Font("Consolas", 10F);
            this.tbOutput.Multiline = true;
            this.tbOutput.Name = "tbOutput";
            this.tbOutput.ReadOnly = true;
            this.tbOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbOutput.WordWrap = false;
            // 
            // grpSteps
            // 
            this.grpSteps.Controls.Add(this.lbSteps);
            this.grpSteps.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpSteps.Name = "grpSteps";
            this.grpSteps.Size = new System.Drawing.Size(300, 400);
            this.grpSteps.Text = "Кроки будівельника";
            // 
            // lbSteps
            // 
            this.lbSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbSteps.FormattingEnabled = true;
            this.lbSteps.HorizontalScrollbar = true;
            this.lbSteps.ItemHeight = 15;
            this.lbSteps.Name = "lbSteps";
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.tbInput);
            this.grpInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(1000, 110);
            this.grpInput.Text = "Повідомлення";
            // 
            // tbInput
            // 
            this.tbInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbInput.Multiline = true;
            this.tbInput.Name = "tbInput";
            this.tbInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbInput.Text = "Привіт! Сьогодні о шостій годинні в коледжі буде лекцiя, прийду разом з друзямі.";
            this.tbInput.WordWrap = true;
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblBuilder);
            this.panelTop.Controls.Add(this.cbBuilder);
            this.panelTop.Controls.Add(this.lblMode);
            this.panelTop.Controls.Add(this.cbMode);
            this.panelTop.Controls.Add(this.btnStart);
            this.panelTop.Controls.Add(this.btnNext);
            this.panelTop.Controls.Add(this.btnAll);
            this.panelTop.Controls.Add(this.tbNewWord);
            this.panelTop.Controls.Add(this.btnAddWord);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(6);
            this.panelTop.Size = new System.Drawing.Size(800, 40);
            // 
            // lblBuilder
            // 
            this.lblBuilder.AutoSize = true;
            this.lblBuilder.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblBuilder.Name = "lblBuilder";
            this.lblBuilder.Text = "Будівельник:";
            // 
            // cbBuilder
            // 
            this.cbBuilder.Items.AddRange(new object[] {
            "Текст",
            "HTML",
            "Markdown"
            });
            this.cbBuilder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBuilder.FormattingEnabled = true;
            this.cbBuilder.Name = "cbBuilder";
            this.cbBuilder.Size = new System.Drawing.Size(120, 23);
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblMode.Name = "lblMode";
            this.lblMode.Text = "Директор:";
            // 
            // cbMode
            // 
            this.cbMode.Items.AddRange(new object[] {
            "Повна перевірка",
            "Швидка перевірка"
            });
            this.cbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMode.FormattingEnabled = true;
            this.cbMode.Name = "cbMode";
            this.cbMode.Size = new System.Drawing.Size(150, 23);
            // 
            // btnStart
            // 
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(80, 27);
            this.btnStart.Text = "Почати";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnNext
            // 
            this.btnNext.Enabled = false;
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(130, 27);
            this.btnNext.Text = "Наступний крок ▶";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnAll
            // 
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(110, 27);
            this.btnAll.Text = "Виконати все";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // tbNewWord
            // 
            this.tbNewWord.Name = "tbNewWord";
            this.tbNewWord.PlaceholderText = "нове слово";
            this.tbNewWord.Size = new System.Drawing.Size(120, 23);
            // 
            // btnAddWord
            // 
            this.btnAddWord.Name = "btnAddWord";
            this.btnAddWord.Size = new System.Drawing.Size(100, 27);
            this.btnAddWord.Text = "До словника";
            this.btnAddWord.UseVisualStyleBackColor = true;
            this.btnAddWord.Click += new System.EventHandler(this.btnAddWord_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.grpOutput);
            this.Controls.Add(this.grpSteps);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.panelTop);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лаб. 4 — Будівельник: перевірка орфографії повідомлення";
            this.grpOutput.ResumeLayout(false);
            this.grpSteps.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpOutput;
        private System.Windows.Forms.TextBox tbOutput;
        private System.Windows.Forms.GroupBox grpSteps;
        private System.Windows.Forms.ListBox lbSteps;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.TextBox tbInput;
        private System.Windows.Forms.FlowLayoutPanel panelTop;
        private System.Windows.Forms.Label lblBuilder;
        private System.Windows.Forms.ComboBox cbBuilder;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cbMode;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.TextBox tbNewWord;
        private System.Windows.Forms.Button btnAddWord;
    }
}
