namespace PiRPP_Lab5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageBook = new System.Windows.Forms.TabPage();
            this.tabPageVisitor = new System.Windows.Forms.TabPage();

            // Компоненты для вкладки Book
            this.btnCreateMyBook = new System.Windows.Forms.Button();
            this.txtBookResult = new System.Windows.Forms.TextBox();
            this.lblBookTitle = new System.Windows.Forms.Label();
            this.groupBoxBook = new System.Windows.Forms.GroupBox();

            // Компоненты для вкладки Visitor
            this.btnCreateVisitors = new System.Windows.Forms.Button();
            this.txtVisitorResult = new System.Windows.Forms.TextBox();
            this.lblVisitorTitle = new System.Windows.Forms.Label();
            this.groupBoxVisitor = new System.Windows.Forms.GroupBox();

            // tabControl
            this.tabControl.SuspendLayout();
            this.tabPageBook.SuspendLayout();
            this.tabPageVisitor.SuspendLayout();
            this.groupBoxBook.SuspendLayout();
            this.groupBoxVisitor.SuspendLayout();
            this.SuspendLayout();

            // tabControl
            this.tabControl.Controls.Add(this.tabPageBook);
            this.tabControl.Controls.Add(this.tabPageVisitor);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(684, 461);
            this.tabControl.TabIndex = 0;

            // tabPageBook
            this.tabPageBook.Controls.Add(this.groupBoxBook);
            this.tabPageBook.Location = new System.Drawing.Point(4, 22);
            this.tabPageBook.Name = "tabPageBook";
            this.tabPageBook.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageBook.Size = new System.Drawing.Size(676, 435);
            this.tabPageBook.TabIndex = 0;
            this.tabPageBook.Text = "Задача 1: Книжная полка";
            this.tabPageBook.UseVisualStyleBackColor = true;

            // groupBoxBook
            this.groupBoxBook.Controls.Add(this.lblBookTitle);
            this.groupBoxBook.Controls.Add(this.btnCreateMyBook);
            this.groupBoxBook.Controls.Add(this.txtBookResult);
            this.groupBoxBook.Location = new System.Drawing.Point(6, 6);
            this.groupBoxBook.Name = "groupBoxBook";
            this.groupBoxBook.Size = new System.Drawing.Size(660, 420);
            this.groupBoxBook.TabIndex = 0;
            this.groupBoxBook.TabStop = false;
            this.groupBoxBook.Text = "Тестирование класса Book";

            // lblBookTitle
            this.lblBookTitle.AutoSize = true;
            this.lblBookTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblBookTitle.Location = new System.Drawing.Point(16, 30);
            this.lblBookTitle.Name = "lblBookTitle";
            this.lblBookTitle.Size = new System.Drawing.Size(341, 17);
            this.lblBookTitle.TabIndex = 0;
            this.lblBookTitle.Text = "Нажмите кнопку для создания книг и вывода информации:";

            // btnCreateMyBook
            this.btnCreateMyBook.Location = new System.Drawing.Point(19, 60);
            this.btnCreateMyBook.Name = "btnCreateMyBook";
            this.btnCreateMyBook.Size = new System.Drawing.Size(200, 30);
            this.btnCreateMyBook.TabIndex = 1;
            this.btnCreateMyBook.Text = "Создать и показать книги";
            this.btnCreateMyBook.UseVisualStyleBackColor = true;
            this.btnCreateMyBook.Click += new System.EventHandler(this.btnCreateMyBook_Click);

            // txtBookResult
            this.txtBookResult.Location = new System.Drawing.Point(19, 100);
            this.txtBookResult.Multiline = true;
            this.txtBookResult.Name = "txtBookResult";
            this.txtBookResult.ReadOnly = true;
            this.txtBookResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBookResult.Size = new System.Drawing.Size(620, 300);
            this.txtBookResult.TabIndex = 2;

            // tabPageVisitor
            this.tabPageVisitor.Controls.Add(this.groupBoxVisitor);
            this.tabPageVisitor.Location = new System.Drawing.Point(4, 22);
            this.tabPageVisitor.Name = "tabPageVisitor";
            this.tabPageVisitor.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageVisitor.Size = new System.Drawing.Size(676, 435);
            this.tabPageVisitor.TabIndex = 1;
            this.tabPageVisitor.Text = "Задача 2: Умный счетчик";
            this.tabPageVisitor.UseVisualStyleBackColor = true;

            // groupBoxVisitor
            this.groupBoxVisitor.Controls.Add(this.lblVisitorTitle);
            this.groupBoxVisitor.Controls.Add(this.btnCreateVisitors);
            this.groupBoxVisitor.Controls.Add(this.txtVisitorResult);
            this.groupBoxVisitor.Location = new System.Drawing.Point(6, 6);
            this.groupBoxVisitor.Name = "groupBoxVisitor";
            this.groupBoxVisitor.Size = new System.Drawing.Size(660, 420);
            this.groupBoxVisitor.TabIndex = 0;
            this.groupBoxVisitor.TabStop = false;
            this.groupBoxVisitor.Text = "Тестирование класса Visitor";

            // lblVisitorTitle
            this.lblVisitorTitle.AutoSize = true;
            this.lblVisitorTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblVisitorTitle.Location = new System.Drawing.Point(16, 30);
            this.lblVisitorTitle.Name = "lblVisitorTitle";
            this.lblVisitorTitle.Size = new System.Drawing.Size(386, 17);
            this.lblVisitorTitle.TabIndex = 0;
            this.lblVisitorTitle.Text = "Нажмите кнопку для создания посетителей и подсчета:";

            // btnCreateVisitors
            this.btnCreateVisitors.Location = new System.Drawing.Point(19, 60);
            this.btnCreateVisitors.Name = "btnCreateVisitors";
            this.btnCreateVisitors.Size = new System.Drawing.Size(200, 30);
            this.btnCreateVisitors.TabIndex = 1;
            this.btnCreateVisitors.Text = "Создать посетителей";
            this.btnCreateVisitors.UseVisualStyleBackColor = true;
            this.btnCreateVisitors.Click += new System.EventHandler(this.btnCreateVisitors_Click);

            // txtVisitorResult
            this.txtVisitorResult.Location = new System.Drawing.Point(19, 100);
            this.txtVisitorResult.Multiline = true;
            this.txtVisitorResult.Name = "txtVisitorResult";
            this.txtVisitorResult.ReadOnly = true;
            this.txtVisitorResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtVisitorResult.Size = new System.Drawing.Size(620, 300);
            this.txtVisitorResult.TabIndex = 2;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 461);
            this.Controls.Add(this.tabControl);
            this.Name = "Form1";
            this.Text = "PiRPP_Lab5 - Книжная полка и Умный счетчик";
            this.tabControl.ResumeLayout(false);
            this.tabPageBook.ResumeLayout(false);
            this.tabPageVisitor.ResumeLayout(false);
            this.groupBoxBook.ResumeLayout(false);
            this.groupBoxBook.PerformLayout();
            this.groupBoxVisitor.ResumeLayout(false);
            this.groupBoxVisitor.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageBook;
        private System.Windows.Forms.TabPage tabPageVisitor;
        private System.Windows.Forms.GroupBox groupBoxBook;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.Button btnCreateMyBook;
        private System.Windows.Forms.TextBox txtBookResult;
        private System.Windows.Forms.GroupBox groupBoxVisitor;
        private System.Windows.Forms.Label lblVisitorTitle;
        private System.Windows.Forms.Button btnCreateVisitors;
        private System.Windows.Forms.TextBox txtVisitorResult;
    }
}