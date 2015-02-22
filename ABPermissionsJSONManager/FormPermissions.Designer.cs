namespace AB.Permissions.Manager
{
    partial class FormPermissions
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label usernameLabel;
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPermissions));
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_delete = new System.Windows.Forms.Button();
            this.button_new = new System.Windows.Forms.Button();
            this.button_edit = new System.Windows.Forms.Button();
            this.groupBox_data = new System.Windows.Forms.GroupBox();
            this.button_undo = new System.Windows.Forms.Button();
            this.button_save = new System.Windows.Forms.Button();
            this.groupBox_users = new System.Windows.Forms.GroupBox();
            this.button_users_save = new System.Windows.Forms.Button();
            this.button_users_undo = new System.Windows.Forms.Button();
            this.groupBox_users_data = new System.Windows.Forms.GroupBox();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.permissionsUsersJSONBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.button_users_delete = new System.Windows.Forms.Button();
            this.button_users_new = new System.Windows.Forms.Button();
            this.dataGridView_users_main = new System.Windows.Forms.DataGridView();
            this.usernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_users_edit = new System.Windows.Forms.Button();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.permissionsPermissionsJSONBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView_main = new System.Windows.Forms.DataGridView();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.comboBox_search_modules = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox_search_applications = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            usernameLabel = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox_data.SuspendLayout();
            this.groupBox_users.SuspendLayout();
            this.groupBox_users_data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.permissionsUsersJSONBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_users_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.permissionsPermissionsJSONBindingSource)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_main)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new System.Drawing.Point(6, 16);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new System.Drawing.Size(58, 13);
            usernameLabel.TabIndex = 0;
            usernameLabel.Text = "Username:";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(6, 16);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(38, 13);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Name:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_delete);
            this.panel1.Controls.Add(this.button_new);
            this.panel1.Controls.Add(this.button_edit);
            this.panel1.Controls.Add(this.groupBox_data);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(284, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(300, 562);
            this.panel1.TabIndex = 0;
            // 
            // button_delete
            // 
            this.button_delete.Location = new System.Drawing.Point(168, 9);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(75, 23);
            this.button_delete.TabIndex = 7;
            this.button_delete.Text = "Delete";
            this.button_delete.UseVisualStyleBackColor = true;
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            // 
            // button_new
            // 
            this.button_new.Location = new System.Drawing.Point(6, 9);
            this.button_new.Name = "button_new";
            this.button_new.Size = new System.Drawing.Size(75, 23);
            this.button_new.TabIndex = 6;
            this.button_new.Text = "New";
            this.button_new.UseVisualStyleBackColor = true;
            this.button_new.Click += new System.EventHandler(this.button_new_Click);
            // 
            // button_edit
            // 
            this.button_edit.Location = new System.Drawing.Point(87, 9);
            this.button_edit.Name = "button_edit";
            this.button_edit.Size = new System.Drawing.Size(75, 23);
            this.button_edit.TabIndex = 5;
            this.button_edit.Text = "Edit";
            this.button_edit.UseVisualStyleBackColor = true;
            this.button_edit.Click += new System.EventHandler(this.button_edit_Click);
            // 
            // groupBox_data
            // 
            this.groupBox_data.Controls.Add(this.button_undo);
            this.groupBox_data.Controls.Add(this.button_save);
            this.groupBox_data.Controls.Add(nameLabel);
            this.groupBox_data.Controls.Add(this.groupBox_users);
            this.groupBox_data.Controls.Add(this.nameTextBox);
            this.groupBox_data.Location = new System.Drawing.Point(6, 38);
            this.groupBox_data.Name = "groupBox_data";
            this.groupBox_data.Size = new System.Drawing.Size(282, 443);
            this.groupBox_data.TabIndex = 1;
            this.groupBox_data.TabStop = false;
            this.groupBox_data.Text = "Data";
            // 
            // button_undo
            // 
            this.button_undo.Location = new System.Drawing.Point(201, 58);
            this.button_undo.Name = "button_undo";
            this.button_undo.Size = new System.Drawing.Size(75, 23);
            this.button_undo.TabIndex = 8;
            this.button_undo.Text = "Cancel";
            this.button_undo.UseVisualStyleBackColor = true;
            this.button_undo.Click += new System.EventHandler(this.button_undo_Click);
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(120, 58);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(75, 23);
            this.button_save.TabIndex = 7;
            this.button_save.Text = "Save";
            this.button_save.UseVisualStyleBackColor = true;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // groupBox_users
            // 
            this.groupBox_users.Controls.Add(this.button_users_save);
            this.groupBox_users.Controls.Add(this.button_users_undo);
            this.groupBox_users.Controls.Add(this.groupBox_users_data);
            this.groupBox_users.Controls.Add(this.button_users_delete);
            this.groupBox_users.Controls.Add(this.button_users_new);
            this.groupBox_users.Controls.Add(this.dataGridView_users_main);
            this.groupBox_users.Controls.Add(this.button_users_edit);
            this.groupBox_users.Location = new System.Drawing.Point(9, 87);
            this.groupBox_users.Name = "groupBox_users";
            this.groupBox_users.Size = new System.Drawing.Size(267, 349);
            this.groupBox_users.TabIndex = 0;
            this.groupBox_users.TabStop = false;
            this.groupBox_users.Text = "Users";
            // 
            // button_users_save
            // 
            this.button_users_save.Location = new System.Drawing.Point(105, 317);
            this.button_users_save.Name = "button_users_save";
            this.button_users_save.Size = new System.Drawing.Size(75, 23);
            this.button_users_save.TabIndex = 7;
            this.button_users_save.Text = "Save";
            this.button_users_save.UseVisualStyleBackColor = true;
            this.button_users_save.Click += new System.EventHandler(this.button_users_save_Click);
            // 
            // button_users_undo
            // 
            this.button_users_undo.Location = new System.Drawing.Point(186, 317);
            this.button_users_undo.Name = "button_users_undo";
            this.button_users_undo.Size = new System.Drawing.Size(75, 23);
            this.button_users_undo.TabIndex = 6;
            this.button_users_undo.Text = "Cancel";
            this.button_users_undo.UseVisualStyleBackColor = true;
            this.button_users_undo.Click += new System.EventHandler(this.button_users_undo_Click);
            // 
            // groupBox_users_data
            // 
            this.groupBox_users_data.Controls.Add(usernameLabel);
            this.groupBox_users_data.Controls.Add(this.usernameTextBox);
            this.groupBox_users_data.Location = new System.Drawing.Point(6, 251);
            this.groupBox_users_data.Name = "groupBox_users_data";
            this.groupBox_users_data.Size = new System.Drawing.Size(255, 60);
            this.groupBox_users_data.TabIndex = 5;
            this.groupBox_users_data.TabStop = false;
            this.groupBox_users_data.Text = "Data";
            // 
            // usernameTextBox
            // 
            this.usernameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.permissionsUsersJSONBindingSource, "Username", true));
            this.usernameTextBox.Location = new System.Drawing.Point(9, 32);
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(200, 20);
            this.usernameTextBox.TabIndex = 1;
            // 
            // permissionsUsersJSONBindingSource
            // 
            this.permissionsUsersJSONBindingSource.DataSource = typeof(AB.Permissions.Objects.PermissionsUsersJSON);
            this.permissionsUsersJSONBindingSource.CurrentChanged += new System.EventHandler(this.permissionsUsersJSONBindingSource_CurrentChanged);
            // 
            // button_users_delete
            // 
            this.button_users_delete.Location = new System.Drawing.Point(168, 222);
            this.button_users_delete.Name = "button_users_delete";
            this.button_users_delete.Size = new System.Drawing.Size(75, 23);
            this.button_users_delete.TabIndex = 4;
            this.button_users_delete.Text = "Delete";
            this.button_users_delete.UseVisualStyleBackColor = true;
            this.button_users_delete.Click += new System.EventHandler(this.button_users_delete_Click);
            // 
            // button_users_new
            // 
            this.button_users_new.Location = new System.Drawing.Point(6, 222);
            this.button_users_new.Name = "button_users_new";
            this.button_users_new.Size = new System.Drawing.Size(75, 23);
            this.button_users_new.TabIndex = 3;
            this.button_users_new.Text = "New";
            this.button_users_new.UseVisualStyleBackColor = true;
            this.button_users_new.Click += new System.EventHandler(this.button_users_new_Click);
            // 
            // dataGridView_users_main
            // 
            this.dataGridView_users_main.AllowUserToAddRows = false;
            this.dataGridView_users_main.AllowUserToDeleteRows = false;
            this.dataGridView_users_main.AllowUserToResizeColumns = false;
            this.dataGridView_users_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView_users_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_users_main.AutoGenerateColumns = false;
            this.dataGridView_users_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_users_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.usernameDataGridViewTextBoxColumn});
            this.dataGridView_users_main.DataSource = this.permissionsUsersJSONBindingSource;
            this.dataGridView_users_main.Location = new System.Drawing.Point(6, 16);
            this.dataGridView_users_main.MultiSelect = false;
            this.dataGridView_users_main.Name = "dataGridView_users_main";
            this.dataGridView_users_main.ReadOnly = true;
            this.dataGridView_users_main.RowHeadersVisible = false;
            this.dataGridView_users_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_users_main.Size = new System.Drawing.Size(255, 200);
            this.dataGridView_users_main.TabIndex = 2;
            // 
            // usernameDataGridViewTextBoxColumn
            // 
            this.usernameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.usernameDataGridViewTextBoxColumn.DataPropertyName = "Username";
            this.usernameDataGridViewTextBoxColumn.HeaderText = "Username";
            this.usernameDataGridViewTextBoxColumn.Name = "usernameDataGridViewTextBoxColumn";
            this.usernameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // button_users_edit
            // 
            this.button_users_edit.Location = new System.Drawing.Point(87, 222);
            this.button_users_edit.Name = "button_users_edit";
            this.button_users_edit.Size = new System.Drawing.Size(75, 23);
            this.button_users_edit.TabIndex = 1;
            this.button_users_edit.Text = "Edit";
            this.button_users_edit.UseVisualStyleBackColor = true;
            this.button_users_edit.Click += new System.EventHandler(this.button_users_edit_Click);
            // 
            // nameTextBox
            // 
            this.nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.permissionsPermissionsJSONBindingSource, "Name", true));
            this.nameTextBox.Location = new System.Drawing.Point(9, 32);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(200, 20);
            this.nameTextBox.TabIndex = 1;
            // 
            // permissionsPermissionsJSONBindingSource
            // 
            this.permissionsPermissionsJSONBindingSource.DataSource = typeof(AB.Permissions.Objects.PermissionsPermissionsJSON);
            this.permissionsPermissionsJSONBindingSource.CurrentChanged += new System.EventHandler(this.permissionsPermissionsJSONBindingSource_CurrentChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView_main);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(284, 562);
            this.panel2.TabIndex = 1;
            // 
            // dataGridView_main
            // 
            this.dataGridView_main.AllowUserToAddRows = false;
            this.dataGridView_main.AllowUserToDeleteRows = false;
            this.dataGridView_main.AllowUserToResizeColumns = false;
            this.dataGridView_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView_main.AutoGenerateColumns = false;
            this.dataGridView_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameDataGridViewTextBoxColumn});
            this.dataGridView_main.DataSource = this.permissionsPermissionsJSONBindingSource;
            this.dataGridView_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_main.Location = new System.Drawing.Point(0, 100);
            this.dataGridView_main.MultiSelect = false;
            this.dataGridView_main.Name = "dataGridView_main";
            this.dataGridView_main.ReadOnly = true;
            this.dataGridView_main.RowHeadersVisible = false;
            this.dataGridView_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_main.Size = new System.Drawing.Size(284, 462);
            this.dataGridView_main.TabIndex = 2;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.comboBox_search_modules);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.comboBox_search_applications);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(284, 100);
            this.panel3.TabIndex = 0;
            // 
            // comboBox_search_modules
            // 
            this.comboBox_search_modules.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_search_modules.FormattingEnabled = true;
            this.comboBox_search_modules.Location = new System.Drawing.Point(9, 65);
            this.comboBox_search_modules.Name = "comboBox_search_modules";
            this.comboBox_search_modules.Size = new System.Drawing.Size(150, 21);
            this.comboBox_search_modules.TabIndex = 5;
            this.comboBox_search_modules.SelectedIndexChanged += new System.EventHandler(this.comboBox_search_modules_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Module";
            // 
            // comboBox_search_applications
            // 
            this.comboBox_search_applications.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_search_applications.FormattingEnabled = true;
            this.comboBox_search_applications.Location = new System.Drawing.Point(9, 25);
            this.comboBox_search_applications.Name = "comboBox_search_applications";
            this.comboBox_search_applications.Size = new System.Drawing.Size(150, 21);
            this.comboBox_search_applications.TabIndex = 3;
            this.comboBox_search_applications.SelectedIndexChanged += new System.EventHandler(this.comboBox_search_applications_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Application";
            // 
            // FormPermissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 562);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormPermissions";
            this.Text = "Permissions";
            this.Activated += new System.EventHandler(this.FormPermissions_Activated);
            this.Deactivate += new System.EventHandler(this.FormPermissions_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormPermissions_FormClosing);
            this.Load += new System.EventHandler(this.FormPermissions_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox_data.ResumeLayout(false);
            this.groupBox_data.PerformLayout();
            this.groupBox_users.ResumeLayout(false);
            this.groupBox_users_data.ResumeLayout(false);
            this.groupBox_users_data.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.permissionsUsersJSONBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_users_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.permissionsPermissionsJSONBindingSource)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_main)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox comboBox_search_modules;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox_search_applications;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_users_edit;
        private System.Windows.Forms.GroupBox groupBox_users;
        private System.Windows.Forms.Button button_users_save;
        private System.Windows.Forms.Button button_users_undo;
        private System.Windows.Forms.GroupBox groupBox_users_data;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.Button button_users_delete;
        private System.Windows.Forms.Button button_users_new;
        private System.Windows.Forms.DataGridView dataGridView_users_main;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource permissionsUsersJSONBindingSource;
        private System.Windows.Forms.DataGridView dataGridView_main;
        private System.Windows.Forms.GroupBox groupBox_data;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource permissionsPermissionsJSONBindingSource;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.Button button_new;
        private System.Windows.Forms.Button button_edit;
        private System.Windows.Forms.Button button_undo;
        private System.Windows.Forms.Button button_save;
    }
}