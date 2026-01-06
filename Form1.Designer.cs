namespace Release_accounting
{
    partial class Form1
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
            System.Windows.Forms.Label label8;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.product_code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.workshop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.producted_at = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cost_price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.productsNames_box = new System.Windows.Forms.ComboBox();
            this.shiza_checkbox = new System.Windows.Forms.CheckBox();
            this.clear_workshop_btn = new System.Windows.Forms.Button();
            this.workshop_box = new System.Windows.Forms.ComboBox();
            this.delete_lower_then = new System.Windows.Forms.Button();
            this.find_cost = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.made_earlier_date = new System.Windows.Forms.DateTimePicker();
            this.made_earlier_btn = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.find_workshop_btn = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.delete_button = new System.Windows.Forms.Button();
            this.change_button = new System.Windows.Forms.Button();
            this.add_button = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.cost_name_input = new System.Windows.Forms.TextBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.costPrice_input = new System.Windows.Forms.TextBox();
            this.quantity_input = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.productedAt_input = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.code_input = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.workspace_input = new System.Windows.Forms.TextBox();
            this.name_input = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label13 = new System.Windows.Forms.Label();
            this.product_cost = new System.Windows.Forms.Label();
            this.panel12 = new System.Windows.Forms.Panel();
            this.product_amount = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panel10 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.total_profit_field = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel14.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel10.SuspendLayout();
            this.SuspendLayout();
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            label8.Location = new System.Drawing.Point(3, 3);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(38, 14);
            label8.TabIndex = 1;
            label8.Text = "Цена:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(45)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.name,
            this.product_code,
            this.workshop,
            this.producted_at,
            this.quantity,
            this.cost_price,
            this.cost});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(45)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(193)))), ((int)(((byte)(205)))));
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView1.Size = new System.Drawing.Size(743, 217);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // name
            // 
            this.name.HeaderText = "Изделие";
            this.name.Name = "name";
            this.name.ReadOnly = true;
            // 
            // product_code
            // 
            this.product_code.HeaderText = "Код продукта";
            this.product_code.Name = "product_code";
            this.product_code.ReadOnly = true;
            // 
            // workshop
            // 
            this.workshop.HeaderText = "Цех";
            this.workshop.Name = "workshop";
            this.workshop.ReadOnly = true;
            // 
            // producted_at
            // 
            this.producted_at.HeaderText = "Произведено";
            this.producted_at.Name = "producted_at";
            this.producted_at.ReadOnly = true;
            // 
            // quantity
            // 
            this.quantity.HeaderText = "Количество";
            this.quantity.Name = "quantity";
            this.quantity.ReadOnly = true;
            // 
            // cost_price
            // 
            this.cost_price.HeaderText = "Себестоимость";
            this.cost_price.Name = "cost_price";
            this.cost_price.ReadOnly = true;
            // 
            // cost
            // 
            this.cost.HeaderText = "Цена";
            this.cost.Name = "cost";
            this.cost.ReadOnly = true;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.productsNames_box);
            this.panel1.Controls.Add(this.shiza_checkbox);
            this.panel1.Controls.Add(this.clear_workshop_btn);
            this.panel1.Controls.Add(this.workshop_box);
            this.panel1.Controls.Add(this.delete_lower_then);
            this.panel1.Controls.Add(this.find_cost);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.made_earlier_date);
            this.panel1.Controls.Add(this.made_earlier_btn);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.find_workshop_btn);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.panel9);
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(761, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(211, 416);
            this.panel1.TabIndex = 1;
            // 
            // productsNames_box
            // 
            this.productsNames_box.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.productsNames_box.FormattingEnabled = true;
            this.productsNames_box.Location = new System.Drawing.Point(6, 297);
            this.productsNames_box.Name = "productsNames_box";
            this.productsNames_box.Size = new System.Drawing.Size(195, 22);
            this.productsNames_box.TabIndex = 22;
            this.productsNames_box.TextUpdate += new System.EventHandler(this.productsNames_box_TextUpdate);
            // 
            // shiza_checkbox
            // 
            this.shiza_checkbox.AutoSize = true;
            this.shiza_checkbox.Location = new System.Drawing.Point(6, 82);
            this.shiza_checkbox.Name = "shiza_checkbox";
            this.shiza_checkbox.Size = new System.Drawing.Size(180, 17);
            this.shiza_checkbox.TabIndex = 21;
            this.shiza_checkbox.Text = "Где себестоимость = Цена / 2";
            this.shiza_checkbox.UseVisualStyleBackColor = true;
            // 
            // clear_workshop_btn
            // 
            this.clear_workshop_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(71)))), ((int)(((byte)(66)))));
            this.clear_workshop_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear_workshop_btn.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.clear_workshop_btn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.clear_workshop_btn.Location = new System.Drawing.Point(6, 139);
            this.clear_workshop_btn.Name = "clear_workshop_btn";
            this.clear_workshop_btn.Size = new System.Drawing.Size(195, 31);
            this.clear_workshop_btn.TabIndex = 20;
            this.clear_workshop_btn.Text = "Очистить";
            this.clear_workshop_btn.UseVisualStyleBackColor = false;
            this.clear_workshop_btn.Click += new System.EventHandler(this.clear_workshop_btn_Click);
            // 
            // workshop_box
            // 
            this.workshop_box.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.workshop_box.FormattingEnabled = true;
            this.workshop_box.Location = new System.Drawing.Point(6, 55);
            this.workshop_box.Name = "workshop_box";
            this.workshop_box.Size = new System.Drawing.Size(195, 22);
            this.workshop_box.TabIndex = 19;
            // 
            // delete_lower_then
            // 
            this.delete_lower_then.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            this.delete_lower_then.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_lower_then.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.delete_lower_then.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.delete_lower_then.Location = new System.Drawing.Point(6, 380);
            this.delete_lower_then.Name = "delete_lower_then";
            this.delete_lower_then.Size = new System.Drawing.Size(195, 31);
            this.delete_lower_then.TabIndex = 18;
            this.delete_lower_then.Text = "Удалить с ценой ниже средней";
            this.delete_lower_then.UseVisualStyleBackColor = false;
            this.delete_lower_then.Click += new System.EventHandler(this.delete_lower_then_Click);
            // 
            // find_cost
            // 
            this.find_cost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            this.find_cost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.find_cost.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.find_cost.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.find_cost.Location = new System.Drawing.Point(6, 325);
            this.find_cost.Name = "find_cost";
            this.find_cost.Size = new System.Drawing.Size(195, 31);
            this.find_cost.TabIndex = 17;
            this.find_cost.Text = "Найти";
            this.find_cost.UseVisualStyleBackColor = false;
            this.find_cost.Click += new System.EventHandler(this.find_cost_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label15.Location = new System.Drawing.Point(3, 280);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(155, 14);
            this.label15.TabIndex = 15;
            this.label15.Text = "Цена изделия по названию:";
            // 
            // made_earlier_date
            // 
            this.made_earlier_date.Location = new System.Drawing.Point(6, 206);
            this.made_earlier_date.Name = "made_earlier_date";
            this.made_earlier_date.Size = new System.Drawing.Size(195, 20);
            this.made_earlier_date.TabIndex = 14;
            // 
            // made_earlier_btn
            // 
            this.made_earlier_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            this.made_earlier_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.made_earlier_btn.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.made_earlier_btn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.made_earlier_btn.Location = new System.Drawing.Point(6, 234);
            this.made_earlier_btn.Name = "made_earlier_btn";
            this.made_earlier_btn.Size = new System.Drawing.Size(195, 31);
            this.made_earlier_btn.TabIndex = 13;
            this.made_earlier_btn.Text = "Найти";
            this.made_earlier_btn.UseVisualStyleBackColor = false;
            this.made_earlier_btn.Click += new System.EventHandler(this.made_earlier_btn_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label14.Location = new System.Drawing.Point(3, 189);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(127, 14);
            this.label14.TabIndex = 11;
            this.label14.Text = "Изготовленных ранее:";
            // 
            // find_workshop_btn
            // 
            this.find_workshop_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            this.find_workshop_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.find_workshop_btn.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.find_workshop_btn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.find_workshop_btn.Location = new System.Drawing.Point(6, 102);
            this.find_workshop_btn.Name = "find_workshop_btn";
            this.find_workshop_btn.Size = new System.Drawing.Size(195, 31);
            this.find_workshop_btn.TabIndex = 10;
            this.find_workshop_btn.Text = "Найти";
            this.find_workshop_btn.UseVisualStyleBackColor = false;
            this.find_workshop_btn.Click += new System.EventHandler(this.find_workshop_btn_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.Location = new System.Drawing.Point(3, 38);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(30, 14);
            this.label10.TabIndex = 2;
            this.label10.Text = "Цех:";
            // 
            // panel9
            // 
            this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel9.Controls.Add(this.label9);
            this.panel9.Location = new System.Drawing.Point(-1, -1);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(211, 32);
            this.panel9.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(3, 8);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(110, 14);
            this.label9.TabIndex = 0;
            this.label9.Text = "Фильтры и запросы";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.delete_button);
            this.panel2.Controls.Add(this.change_button);
            this.panel2.Controls.Add(this.add_button);
            this.panel2.Controls.Add(this.panel7);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(12, 235);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(743, 193);
            this.panel2.TabIndex = 2;
            // 
            // delete_button
            // 
            this.delete_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(71)))), ((int)(((byte)(66)))));
            this.delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_button.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.delete_button.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.delete_button.Location = new System.Drawing.Point(337, 153);
            this.delete_button.Name = "delete_button";
            this.delete_button.Size = new System.Drawing.Size(155, 31);
            this.delete_button.TabIndex = 11;
            this.delete_button.Text = "Удалить";
            this.delete_button.UseVisualStyleBackColor = false;
            this.delete_button.Click += new System.EventHandler(this.delete_button_Click);
            // 
            // change_button
            // 
            this.change_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(148)))), ((int)(((byte)(30)))));
            this.change_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.change_button.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.change_button.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.change_button.Location = new System.Drawing.Point(173, 153);
            this.change_button.Name = "change_button";
            this.change_button.Size = new System.Drawing.Size(155, 31);
            this.change_button.TabIndex = 10;
            this.change_button.Text = "Изменить";
            this.change_button.UseVisualStyleBackColor = false;
            this.change_button.Click += new System.EventHandler(this.change_button_Click);
            // 
            // add_button
            // 
            this.add_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            this.add_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.add_button.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.add_button.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.add_button.Location = new System.Drawing.Point(9, 153);
            this.add_button.Name = "add_button";
            this.add_button.Size = new System.Drawing.Size(155, 31);
            this.add_button.TabIndex = 9;
            this.add_button.Text = "Добавить";
            this.add_button.UseVisualStyleBackColor = false;
            this.add_button.Click += new System.EventHandler(this.add_button_Click);
            // 
            // panel7
            // 
            this.panel7.Controls.Add(label8);
            this.panel7.Controls.Add(this.cost_name_input);
            this.panel7.Location = new System.Drawing.Point(9, 123);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(483, 24);
            this.panel7.TabIndex = 8;
            // 
            // cost_name_input
            // 
            this.cost_name_input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cost_name_input.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cost_name_input.Location = new System.Drawing.Point(47, 0);
            this.cost_name_input.Name = "cost_name_input";
            this.cost_name_input.Size = new System.Drawing.Size(201, 22);
            this.cost_name_input.TabIndex = 2;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.label6);
            this.panel6.Controls.Add(this.costPrice_input);
            this.panel6.Controls.Add(this.quantity_input);
            this.panel6.Controls.Add(this.label7);
            this.panel6.Location = new System.Drawing.Point(9, 93);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(483, 24);
            this.panel6.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(3, 3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 14);
            this.label6.TabIndex = 1;
            this.label6.Text = "Количество:";
            // 
            // costPrice_input
            // 
            this.costPrice_input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.costPrice_input.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.costPrice_input.Location = new System.Drawing.Point(368, 0);
            this.costPrice_input.Name = "costPrice_input";
            this.costPrice_input.Size = new System.Drawing.Size(115, 22);
            this.costPrice_input.TabIndex = 4;
            // 
            // quantity_input
            // 
            this.quantity_input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.quantity_input.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.quantity_input.Location = new System.Drawing.Point(84, 0);
            this.quantity_input.Name = "quantity_input";
            this.quantity_input.Size = new System.Drawing.Size(164, 22);
            this.quantity_input.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(272, 4);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 14);
            this.label7.TabIndex = 3;
            this.label7.Text = "Себестоимость:";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.productedAt_input);
            this.panel5.Controls.Add(this.label4);
            this.panel5.Controls.Add(this.code_input);
            this.panel5.Controls.Add(this.label5);
            this.panel5.Location = new System.Drawing.Point(9, 63);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(483, 24);
            this.panel5.TabIndex = 6;
            // 
            // productedAt_input
            // 
            this.productedAt_input.Location = new System.Drawing.Point(343, 2);
            this.productedAt_input.Name = "productedAt_input";
            this.productedAt_input.Size = new System.Drawing.Size(140, 20);
            this.productedAt_input.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(3, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 14);
            this.label4.TabIndex = 1;
            this.label4.Text = "Код изделия:";
            // 
            // code_input
            // 
            this.code_input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.code_input.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.code_input.Location = new System.Drawing.Point(84, 0);
            this.code_input.Name = "code_input";
            this.code_input.Size = new System.Drawing.Size(136, 22);
            this.code_input.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(226, 3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 14);
            this.label5.TabIndex = 3;
            this.label5.Text = "Дата изготовления:";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.workspace_input);
            this.panel4.Controls.Add(this.name_input);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Location = new System.Drawing.Point(9, 33);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(483, 24);
            this.panel4.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "Название:";
            // 
            // workspace_input
            // 
            this.workspace_input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.workspace_input.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.workspace_input.Location = new System.Drawing.Point(303, 0);
            this.workspace_input.Name = "workspace_input";
            this.workspace_input.Size = new System.Drawing.Size(180, 22);
            this.workspace_input.TabIndex = 4;
            // 
            // name_input
            // 
            this.name_input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.name_input.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.name_input.Location = new System.Drawing.Point(68, 0);
            this.name_input.Name = "name_input";
            this.name_input.Size = new System.Drawing.Size(180, 22);
            this.name_input.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(270, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 14);
            this.label3.TabIndex = 3;
            this.label3.Text = "Цех:";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(-1, -1);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(845, 28);
            this.panel3.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(6, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Добавить / Редактировать изделие";
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.panel11);
            this.panel8.Controls.Add(this.panel13);
            this.panel8.Controls.Add(this.panel14);
            this.panel8.Controls.Add(this.panel12);
            this.panel8.Controls.Add(this.panel10);
            this.panel8.Location = new System.Drawing.Point(12, 434);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(960, 138);
            this.panel8.TabIndex = 3;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(215)))), ((int)(((byte)(224)))));
            this.panel11.Location = new System.Drawing.Point(10, 49);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(483, 1);
            this.panel11.TabIndex = 1;
            // 
            // panel13
            // 
            this.panel13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(215)))), ((int)(((byte)(224)))));
            this.panel13.Location = new System.Drawing.Point(10, 89);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(483, 1);
            this.panel13.TabIndex = 1;
            // 
            // panel14
            // 
            this.panel14.Controls.Add(this.flowLayoutPanel1);
            this.panel14.Location = new System.Drawing.Point(10, 94);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(483, 34);
            this.panel14.TabIndex = 3;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel1.Controls.Add(this.label13);
            this.flowLayoutPanel1.Controls.Add(this.product_cost);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 8);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(483, 19);
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label13.Location = new System.Drawing.Point(3, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(44, 19);
            this.label13.TabIndex = 0;
            this.label13.Text = "Цена";
            // 
            // product_cost
            // 
            this.product_cost.AutoSize = true;
            this.product_cost.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.product_cost.Location = new System.Drawing.Point(53, 0);
            this.product_cost.Name = "product_cost";
            this.product_cost.Size = new System.Drawing.Size(41, 19);
            this.product_cost.TabIndex = 2;
            this.product_cost.Text = "1000";
            // 
            // panel12
            // 
            this.panel12.Controls.Add(this.product_amount);
            this.panel12.Controls.Add(this.label12);
            this.panel12.Location = new System.Drawing.Point(10, 53);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(483, 34);
            this.panel12.TabIndex = 2;
            // 
            // product_amount
            // 
            this.product_amount.AutoSize = true;
            this.product_amount.Font = new System.Drawing.Font("Calibri Light", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.product_amount.Location = new System.Drawing.Point(251, 7);
            this.product_amount.Name = "product_amount";
            this.product_amount.Size = new System.Drawing.Size(122, 19);
            this.product_amount.TabIndex = 1;
            this.product_amount.Text = "Выберите дату";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label12.Location = new System.Drawing.Point(4, 7);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(250, 19);
            this.label12.TabIndex = 0;
            this.label12.Text = "Общее количество изделий ранее:";
            // 
            // panel10
            // 
            this.panel10.Controls.Add(this.label11);
            this.panel10.Controls.Add(this.total_profit_field);
            this.panel10.Location = new System.Drawing.Point(10, 12);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(483, 34);
            this.panel10.TabIndex = 1;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label11.Location = new System.Drawing.Point(4, 7);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(254, 19);
            this.label11.TabIndex = 0;
            this.label11.Text = "Суммарная прибыль всех изделий:";
            // 
            // total_profit_field
            // 
            this.total_profit_field.AutoSize = true;
            this.total_profit_field.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.total_profit_field.Location = new System.Drawing.Point(254, 8);
            this.total_profit_field.Name = "total_profit_field";
            this.total_profit_field.Size = new System.Drawing.Size(41, 19);
            this.total_profit_field.TabIndex = 1;
            this.total_profit_field.Text = "1000";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(232)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(984, 584);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Text = "Учет выпуска изделий на заводе";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel14.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.panel10.ResumeLayout(false);
            this.panel10.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox name_input;
        private System.Windows.Forms.TextBox workspace_input;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox code_input;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button change_button;
        private System.Windows.Forms.Button add_button;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox costPrice_input;
        private System.Windows.Forms.TextBox quantity_input;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button delete_button;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridViewTextBoxColumn name;
        private System.Windows.Forms.DataGridViewTextBoxColumn product_code;
        private System.Windows.Forms.DataGridViewTextBoxColumn workshop;
        private System.Windows.Forms.DataGridViewTextBoxColumn producted_at;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn cost_price;
        private System.Windows.Forms.DataGridViewTextBoxColumn cost;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.TextBox cost_name_input;
        private System.Windows.Forms.DateTimePicker productedAt_input;
        private System.Windows.Forms.Button made_earlier_btn;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button find_workshop_btn;
        private System.Windows.Forms.Button find_cost;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DateTimePicker made_earlier_date;
        private System.Windows.Forms.Button delete_lower_then;
        private System.Windows.Forms.Label total_profit_field;
        private System.Windows.Forms.Label product_amount;
        private System.Windows.Forms.ComboBox workshop_box;
        private System.Windows.Forms.Button clear_workshop_btn;
        private System.Windows.Forms.CheckBox shiza_checkbox;
        private System.Windows.Forms.ComboBox productsNames_box;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label product_cost;
    }
}

