namespace HOMEWORK1
{
    partial class BookShop
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.MainGrid = new System.Windows.Forms.DataGridView();
            this.AuthorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rdBtnWithDisc = new System.Windows.Forms.RadioButton();
            this.rdBtnWithoutDisc = new System.Windows.Forms.RadioButton();
            this.txtboxAuthorName = new System.Windows.Forms.TextBox();
            this.txtboxName = new System.Windows.Forms.TextBox();
            this.cmbboxGenreFilter = new System.Windows.Forms.ComboBox();
            this.cmbBoxAuthorFilter = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.bookBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.MainGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // MainGrid
            // 
            this.MainGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.MainGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AuthorName});
            this.MainGrid.Location = new System.Drawing.Point(2, 33);
            this.MainGrid.Name = "MainGrid";
            this.MainGrid.RowHeadersWidth = 51;
            this.MainGrid.RowTemplate.Height = 24;
            this.MainGrid.Size = new System.Drawing.Size(574, 698);
            this.MainGrid.TabIndex = 2;
            this.MainGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.MainGrid_CellClick);
            // 
            // AuthorName
            // 
            this.AuthorName.HeaderText = "Author";
            this.AuthorName.MinimumWidth = 6;
            this.AuthorName.Name = "AuthorName";
            this.AuthorName.Width = 125;
            // 
            // rdBtnWithDisc
            // 
            this.rdBtnWithDisc.AutoSize = true;
            this.rdBtnWithDisc.Checked = true;
            this.rdBtnWithDisc.Enabled = false;
            this.rdBtnWithDisc.Location = new System.Drawing.Point(611, 316);
            this.rdBtnWithDisc.Name = "rdBtnWithDisc";
            this.rdBtnWithDisc.Size = new System.Drawing.Size(101, 20);
            this.rdBtnWithDisc.TabIndex = 4;
            this.rdBtnWithDisc.TabStop = true;
            this.rdBtnWithDisc.Text = "Со скидкой";
            this.rdBtnWithDisc.UseVisualStyleBackColor = true;
            // 
            // rdBtnWithoutDisc
            // 
            this.rdBtnWithoutDisc.AutoSize = true;
            this.rdBtnWithoutDisc.Enabled = false;
            this.rdBtnWithoutDisc.Location = new System.Drawing.Point(611, 342);
            this.rdBtnWithoutDisc.Name = "rdBtnWithoutDisc";
            this.rdBtnWithoutDisc.Size = new System.Drawing.Size(101, 20);
            this.rdBtnWithoutDisc.TabIndex = 5;
            this.rdBtnWithoutDisc.TabStop = true;
            this.rdBtnWithoutDisc.Text = "Без скидки";
            this.rdBtnWithoutDisc.UseVisualStyleBackColor = true;
            // 
            // txtboxAuthorName
            // 
            this.txtboxAuthorName.Location = new System.Drawing.Point(768, 45);
            this.txtboxAuthorName.Name = "txtboxAuthorName";
            this.txtboxAuthorName.Size = new System.Drawing.Size(134, 22);
            this.txtboxAuthorName.TabIndex = 6;
            // 
            // txtboxName
            // 
            this.txtboxName.Location = new System.Drawing.Point(768, 73);
            this.txtboxName.Name = "txtboxName";
            this.txtboxName.Size = new System.Drawing.Size(133, 22);
            this.txtboxName.TabIndex = 7;
            // 
            // cmbboxGenreFilter
            // 
            this.cmbboxGenreFilter.FormattingEnabled = true;
            this.cmbboxGenreFilter.Location = new System.Drawing.Point(768, 101);
            this.cmbboxGenreFilter.Name = "cmbboxGenreFilter";
            this.cmbboxGenreFilter.Size = new System.Drawing.Size(121, 24);
            this.cmbboxGenreFilter.TabIndex = 8;
            this.cmbboxGenreFilter.SelectedIndexChanged += new System.EventHandler(this.cmbboxGenreFilter_SelectedIndexChanged_1);
            // 
            // cmbBoxAuthorFilter
            // 
            this.cmbBoxAuthorFilter.FormattingEnabled = true;
            this.cmbBoxAuthorFilter.Location = new System.Drawing.Point(768, 131);
            this.cmbBoxAuthorFilter.Name = "cmbBoxAuthorFilter";
            this.cmbBoxAuthorFilter.Size = new System.Drawing.Size(121, 24);
            this.cmbBoxAuthorFilter.TabIndex = 9;
            this.cmbBoxAuthorFilter.SelectedIndexChanged += new System.EventHandler(this.cmbBoxAuthorFilter_SelectedIndexChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(2, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(86, 23);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(94, 4);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(75, 23);
            this.btnRemove.TabIndex = 11;
            this.btnRemove.Text = "Удалить";
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(176, 4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(89, 23);
            this.btnEdit.TabIndex = 12;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // bookBindingSource
            // 
            this.bookBindingSource.DataSource = typeof(ClassBook.Book);
            // 
            // BookShop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 697);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbBoxAuthorFilter);
            this.Controls.Add(this.cmbboxGenreFilter);
            this.Controls.Add(this.txtboxName);
            this.Controls.Add(this.txtboxAuthorName);
            this.Controls.Add(this.rdBtnWithoutDisc);
            this.Controls.Add(this.rdBtnWithDisc);
            this.Controls.Add(this.MainGrid);
            this.Name = "BookShop";
            this.Text = "BookShop";
            this.Load += new System.EventHandler(this.BookShop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MainGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView MainGrid;
        private System.Windows.Forms.RadioButton rdBtnWithDisc;
        private System.Windows.Forms.RadioButton rdBtnWithoutDisc;
        private System.Windows.Forms.BindingSource bookBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn AuthorName;
        private System.Windows.Forms.TextBox txtboxAuthorName;
        private System.Windows.Forms.TextBox txtboxName;
        private System.Windows.Forms.ComboBox cmbboxGenreFilter;
        private System.Windows.Forms.ComboBox cmbBoxAuthorFilter;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnEdit;
    }
}