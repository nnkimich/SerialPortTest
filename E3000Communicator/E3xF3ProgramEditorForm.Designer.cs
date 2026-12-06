namespace E3000Communicator
{
    partial class E3xF3ProgramEditorForm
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
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.FileOpen = new System.Windows.Forms.Button();
            this.listBoxSourcePrograms = new System.Windows.Forms.ListBox();
            this.button_cur_prog = new System.Windows.Forms.Button();
            this.button_name = new System.Windows.Forms.Button();
            this.button_IDLETEMP = new System.Windows.Forms.Button();
            this.button_ENTRYTEMP = new System.Windows.Forms.Button();
            this.button_PREDRYTIME = new System.Windows.Forms.Button();
            this.button_OPEN = new System.Windows.Forms.Button();
            this.button_CLOSE = new System.Windows.Forms.Button();
            this.button_F1TIME = new System.Windows.Forms.Button();
            this.button_F1TEMP = new System.Windows.Forms.Button();
            this.button_F1RATE = new System.Windows.Forms.Button();
            this.button_DR1TIME = new System.Windows.Forms.Button();
            this.button_DR1TEMP = new System.Windows.Forms.Button();
            this.button_DR1RATE = new System.Windows.Forms.Button();
            this.button_F2TIME = new System.Windows.Forms.Button();
            this.button_F2TEMP = new System.Windows.Forms.Button();
            this.button_F2RATE = new System.Windows.Forms.Button();
            this.button_F3TIME = new System.Windows.Forms.Button();
            this.button_F3TEMP = new System.Windows.Forms.Button();
            this.button_F3RATE = new System.Windows.Forms.Button();
            this.button_PRESSTIME = new System.Windows.Forms.Button();
            this.button_COOLTIME = new System.Windows.Forms.Button();
            this.button_COOLTEMP = new System.Windows.Forms.Button();
            this.button_VSTIME = new System.Windows.Forms.Button();
            this.button_VSTEMP = new System.Windows.Forms.Button();
            this.button_VRTEMP = new System.Windows.Forms.Button();
            this.textBoxErr = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.cbDR1 = new System.Windows.Forms.CheckBox();
            this.cbF1 = new System.Windows.Forms.CheckBox();
            this.cbF2 = new System.Windows.Forms.CheckBox();
            this.cbPR = new System.Windows.Forms.CheckBox();
            this.cbC1 = new System.Windows.Forms.CheckBox();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.textBoxCopy = new System.Windows.Forms.TextBox();
            this.buttonCopy = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.pb = new System.Windows.Forms.PictureBox();
            this.cbMode = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pb)).BeginInit();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // FileOpen
            // 
            this.FileOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FileOpen.Location = new System.Drawing.Point(12, 12);
            this.FileOpen.Name = "FileOpen";
            this.FileOpen.Size = new System.Drawing.Size(105, 32);
            this.FileOpen.TabIndex = 0;
            this.FileOpen.Text = "FileOpen";
            this.FileOpen.UseVisualStyleBackColor = true;
            this.FileOpen.Click += new System.EventHandler(this.FileOpen_Click);
            // 
            // listBoxSourcePrograms
            // 
            this.listBoxSourcePrograms.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxSourcePrograms.FormattingEnabled = true;
            this.listBoxSourcePrograms.Location = new System.Drawing.Point(12, 50);
            this.listBoxSourcePrograms.Name = "listBoxSourcePrograms";
            this.listBoxSourcePrograms.Size = new System.Drawing.Size(234, 511);
            this.listBoxSourcePrograms.TabIndex = 1;
            this.listBoxSourcePrograms.SelectedIndexChanged += new System.EventHandler(this.listBoxSourcePrograms_SelectedIndexChanged);
            // 
            // button_cur_prog
            // 
            this.button_cur_prog.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_cur_prog.ForeColor = System.Drawing.Color.Red;
            this.button_cur_prog.Location = new System.Drawing.Point(267, 9);
            this.button_cur_prog.Name = "button_cur_prog";
            this.button_cur_prog.Size = new System.Drawing.Size(212, 39);
            this.button_cur_prog.TabIndex = 2;
            this.button_cur_prog.Text = "button_cur_prog";
            this.button_cur_prog.UseVisualStyleBackColor = true;
            this.button_cur_prog.Click += new System.EventHandler(this.button_cur_prog_Click);
            // 
            // button_name
            // 
            this.button_name.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_name.Location = new System.Drawing.Point(485, 12);
            this.button_name.Name = "button_name";
            this.button_name.Size = new System.Drawing.Size(446, 36);
            this.button_name.TabIndex = 3;
            this.button_name.Text = "button_name";
            this.button_name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_name.UseVisualStyleBackColor = true;
            this.button_name.Click += new System.EventHandler(this.button_name_Click);
            // 
            // button_IDLETEMP
            // 
            this.button_IDLETEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_IDLETEMP.ForeColor = System.Drawing.Color.Red;
            this.button_IDLETEMP.Location = new System.Drawing.Point(267, 54);
            this.button_IDLETEMP.Name = "button_IDLETEMP";
            this.button_IDLETEMP.Size = new System.Drawing.Size(212, 39);
            this.button_IDLETEMP.TabIndex = 4;
            this.button_IDLETEMP.Text = "button1";
            this.button_IDLETEMP.UseVisualStyleBackColor = true;
            this.button_IDLETEMP.Click += new System.EventHandler(this.button_IDLETEMP_Click);
            // 
            // button_ENTRYTEMP
            // 
            this.button_ENTRYTEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_ENTRYTEMP.ForeColor = System.Drawing.Color.Red;
            this.button_ENTRYTEMP.Location = new System.Drawing.Point(485, 54);
            this.button_ENTRYTEMP.Name = "button_ENTRYTEMP";
            this.button_ENTRYTEMP.Size = new System.Drawing.Size(225, 39);
            this.button_ENTRYTEMP.TabIndex = 5;
            this.button_ENTRYTEMP.Text = "button2";
            this.button_ENTRYTEMP.UseVisualStyleBackColor = true;
            this.button_ENTRYTEMP.Click += new System.EventHandler(this.button_ENTRYTEMP_Click);
            // 
            // button_PREDRYTIME
            // 
            this.button_PREDRYTIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_PREDRYTIME.ForeColor = System.Drawing.Color.Red;
            this.button_PREDRYTIME.Location = new System.Drawing.Point(716, 54);
            this.button_PREDRYTIME.Name = "button_PREDRYTIME";
            this.button_PREDRYTIME.Size = new System.Drawing.Size(215, 39);
            this.button_PREDRYTIME.TabIndex = 6;
            this.button_PREDRYTIME.Text = "button3";
            this.button_PREDRYTIME.UseVisualStyleBackColor = true;
            this.button_PREDRYTIME.Click += new System.EventHandler(this.button_PREDRYTIME_Click);
            // 
            // button_OPEN
            // 
            this.button_OPEN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_OPEN.ForeColor = System.Drawing.Color.Red;
            this.button_OPEN.Location = new System.Drawing.Point(485, 99);
            this.button_OPEN.Name = "button_OPEN";
            this.button_OPEN.Size = new System.Drawing.Size(225, 39);
            this.button_OPEN.TabIndex = 8;
            this.button_OPEN.Text = "button2";
            this.button_OPEN.UseVisualStyleBackColor = true;
            this.button_OPEN.Click += new System.EventHandler(this.button_OPEN_Click);
            // 
            // button_CLOSE
            // 
            this.button_CLOSE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_CLOSE.ForeColor = System.Drawing.Color.Red;
            this.button_CLOSE.Location = new System.Drawing.Point(267, 99);
            this.button_CLOSE.Name = "button_CLOSE";
            this.button_CLOSE.Size = new System.Drawing.Size(212, 39);
            this.button_CLOSE.TabIndex = 7;
            this.button_CLOSE.Text = "button1";
            this.button_CLOSE.UseVisualStyleBackColor = true;
            this.button_CLOSE.Click += new System.EventHandler(this.button_CLOSE_Click);
            // 
            // button_F1TIME
            // 
            this.button_F1TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F1TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F1TIME.Location = new System.Drawing.Point(716, 191);
            this.button_F1TIME.Name = "button_F1TIME";
            this.button_F1TIME.Size = new System.Drawing.Size(215, 39);
            this.button_F1TIME.TabIndex = 11;
            this.button_F1TIME.Text = "button3";
            this.button_F1TIME.UseVisualStyleBackColor = true;
            this.button_F1TIME.Click += new System.EventHandler(this.button_F1TIME_Click);
            // 
            // button_F1TEMP
            // 
            this.button_F1TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F1TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F1TEMP.Location = new System.Drawing.Point(485, 191);
            this.button_F1TEMP.Name = "button_F1TEMP";
            this.button_F1TEMP.Size = new System.Drawing.Size(225, 39);
            this.button_F1TEMP.TabIndex = 10;
            this.button_F1TEMP.Text = "button2";
            this.button_F1TEMP.UseVisualStyleBackColor = true;
            this.button_F1TEMP.Click += new System.EventHandler(this.button_F1TEMP_Click);
            // 
            // button_F1RATE
            // 
            this.button_F1RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F1RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F1RATE.Location = new System.Drawing.Point(267, 191);
            this.button_F1RATE.Name = "button_F1RATE";
            this.button_F1RATE.Size = new System.Drawing.Size(212, 39);
            this.button_F1RATE.TabIndex = 9;
            this.button_F1RATE.Text = "button1";
            this.button_F1RATE.UseVisualStyleBackColor = true;
            this.button_F1RATE.Click += new System.EventHandler(this.button_F1RATE_Click);
            // 
            // button_DR1TIME
            // 
            this.button_DR1TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_DR1TIME.ForeColor = System.Drawing.Color.Red;
            this.button_DR1TIME.Location = new System.Drawing.Point(716, 146);
            this.button_DR1TIME.Name = "button_DR1TIME";
            this.button_DR1TIME.Size = new System.Drawing.Size(215, 39);
            this.button_DR1TIME.TabIndex = 14;
            this.button_DR1TIME.Text = "button3";
            this.button_DR1TIME.UseVisualStyleBackColor = true;
            this.button_DR1TIME.Click += new System.EventHandler(this.button_DR1TIME_Click);
            // 
            // button_DR1TEMP
            // 
            this.button_DR1TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_DR1TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_DR1TEMP.Location = new System.Drawing.Point(485, 146);
            this.button_DR1TEMP.Name = "button_DR1TEMP";
            this.button_DR1TEMP.Size = new System.Drawing.Size(225, 39);
            this.button_DR1TEMP.TabIndex = 13;
            this.button_DR1TEMP.Text = "button2";
            this.button_DR1TEMP.UseVisualStyleBackColor = true;
            this.button_DR1TEMP.Click += new System.EventHandler(this.button_DR1TEMP_Click);
            // 
            // button_DR1RATE
            // 
            this.button_DR1RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_DR1RATE.ForeColor = System.Drawing.Color.Red;
            this.button_DR1RATE.Location = new System.Drawing.Point(267, 146);
            this.button_DR1RATE.Name = "button_DR1RATE";
            this.button_DR1RATE.Size = new System.Drawing.Size(212, 39);
            this.button_DR1RATE.TabIndex = 12;
            this.button_DR1RATE.Text = "button1";
            this.button_DR1RATE.UseVisualStyleBackColor = true;
            this.button_DR1RATE.Click += new System.EventHandler(this.button_DR1RATE_Click);
            // 
            // button_F2TIME
            // 
            this.button_F2TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F2TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F2TIME.Location = new System.Drawing.Point(716, 236);
            this.button_F2TIME.Name = "button_F2TIME";
            this.button_F2TIME.Size = new System.Drawing.Size(215, 37);
            this.button_F2TIME.TabIndex = 20;
            this.button_F2TIME.Text = "button3";
            this.button_F2TIME.UseVisualStyleBackColor = true;
            this.button_F2TIME.Click += new System.EventHandler(this.button_F2TIME_Click);
            // 
            // button_F2TEMP
            // 
            this.button_F2TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F2TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F2TEMP.Location = new System.Drawing.Point(485, 236);
            this.button_F2TEMP.Name = "button_F2TEMP";
            this.button_F2TEMP.Size = new System.Drawing.Size(225, 37);
            this.button_F2TEMP.TabIndex = 19;
            this.button_F2TEMP.Text = "button2";
            this.button_F2TEMP.UseVisualStyleBackColor = true;
            this.button_F2TEMP.Click += new System.EventHandler(this.button_F2TEMP_Click);
            // 
            // button_F2RATE
            // 
            this.button_F2RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F2RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F2RATE.Location = new System.Drawing.Point(267, 236);
            this.button_F2RATE.Name = "button_F2RATE";
            this.button_F2RATE.Size = new System.Drawing.Size(212, 37);
            this.button_F2RATE.TabIndex = 18;
            this.button_F2RATE.Text = "button1";
            this.button_F2RATE.UseVisualStyleBackColor = true;
            this.button_F2RATE.Click += new System.EventHandler(this.button_F2RATE_Click);
            // 
            // button_F3TIME
            // 
            this.button_F3TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F3TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F3TIME.Location = new System.Drawing.Point(716, 281);
            this.button_F3TIME.Name = "button_F3TIME";
            this.button_F3TIME.Size = new System.Drawing.Size(215, 37);
            this.button_F3TIME.TabIndex = 17;
            this.button_F3TIME.Text = "button3";
            this.button_F3TIME.UseVisualStyleBackColor = true;
            this.button_F3TIME.Click += new System.EventHandler(this.button_F3TIME_Click);
            // 
            // button_F3TEMP
            // 
            this.button_F3TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F3TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F3TEMP.Location = new System.Drawing.Point(485, 281);
            this.button_F3TEMP.Name = "button_F3TEMP";
            this.button_F3TEMP.Size = new System.Drawing.Size(225, 37);
            this.button_F3TEMP.TabIndex = 16;
            this.button_F3TEMP.Text = "button2";
            this.button_F3TEMP.UseVisualStyleBackColor = true;
            this.button_F3TEMP.Click += new System.EventHandler(this.button_F3TEMP_Click);
            // 
            // button_F3RATE
            // 
            this.button_F3RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F3RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F3RATE.Location = new System.Drawing.Point(267, 281);
            this.button_F3RATE.Name = "button_F3RATE";
            this.button_F3RATE.Size = new System.Drawing.Size(212, 37);
            this.button_F3RATE.TabIndex = 15;
            this.button_F3RATE.Text = "button1";
            this.button_F3RATE.UseVisualStyleBackColor = true;
            this.button_F3RATE.Click += new System.EventHandler(this.button_F3RATE_Click);
            // 
            // button_PRESSTIME
            // 
            this.button_PRESSTIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_PRESSTIME.ForeColor = System.Drawing.Color.ForestGreen;
            this.button_PRESSTIME.Location = new System.Drawing.Point(264, 324);
            this.button_PRESSTIME.Name = "button_PRESSTIME";
            this.button_PRESSTIME.Size = new System.Drawing.Size(215, 37);
            this.button_PRESSTIME.TabIndex = 21;
            this.button_PRESSTIME.Text = "button3";
            this.button_PRESSTIME.UseVisualStyleBackColor = true;
            this.button_PRESSTIME.Click += new System.EventHandler(this.button_PRESSTIME_Click);
            // 
            // button_COOLTIME
            // 
            this.button_COOLTIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_COOLTIME.ForeColor = System.Drawing.Color.Red;
            this.button_COOLTIME.Location = new System.Drawing.Point(485, 366);
            this.button_COOLTIME.Name = "button_COOLTIME";
            this.button_COOLTIME.Size = new System.Drawing.Size(225, 37);
            this.button_COOLTIME.TabIndex = 23;
            this.button_COOLTIME.Text = "button2";
            this.button_COOLTIME.UseVisualStyleBackColor = true;
            this.button_COOLTIME.Click += new System.EventHandler(this.button_COOLTIME_Click);
            // 
            // button_COOLTEMP
            // 
            this.button_COOLTEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_COOLTEMP.ForeColor = System.Drawing.Color.Red;
            this.button_COOLTEMP.Location = new System.Drawing.Point(267, 366);
            this.button_COOLTEMP.Name = "button_COOLTEMP";
            this.button_COOLTEMP.Size = new System.Drawing.Size(212, 37);
            this.button_COOLTEMP.TabIndex = 22;
            this.button_COOLTEMP.Text = "button1";
            this.button_COOLTEMP.UseVisualStyleBackColor = true;
            this.button_COOLTEMP.Click += new System.EventHandler(this.button_COOLTEMP_Click);
            // 
            // button_VSTIME
            // 
            this.button_VSTIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_VSTIME.ForeColor = System.Drawing.Color.Red;
            this.button_VSTIME.Location = new System.Drawing.Point(716, 409);
            this.button_VSTIME.Name = "button_VSTIME";
            this.button_VSTIME.Size = new System.Drawing.Size(215, 37);
            this.button_VSTIME.TabIndex = 26;
            this.button_VSTIME.Text = "button3";
            this.button_VSTIME.UseVisualStyleBackColor = true;
            this.button_VSTIME.Click += new System.EventHandler(this.button_VSTIME_Click);
            // 
            // button_VSTEMP
            // 
            this.button_VSTEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_VSTEMP.ForeColor = System.Drawing.Color.Red;
            this.button_VSTEMP.Location = new System.Drawing.Point(485, 409);
            this.button_VSTEMP.Name = "button_VSTEMP";
            this.button_VSTEMP.Size = new System.Drawing.Size(225, 37);
            this.button_VSTEMP.TabIndex = 25;
            this.button_VSTEMP.Text = "button2";
            this.button_VSTEMP.UseVisualStyleBackColor = true;
            this.button_VSTEMP.Click += new System.EventHandler(this.button_VSTEMP_Click);
            // 
            // button_VRTEMP
            // 
            this.button_VRTEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_VRTEMP.ForeColor = System.Drawing.Color.Red;
            this.button_VRTEMP.Location = new System.Drawing.Point(267, 409);
            this.button_VRTEMP.Name = "button_VRTEMP";
            this.button_VRTEMP.Size = new System.Drawing.Size(212, 37);
            this.button_VRTEMP.TabIndex = 24;
            this.button_VRTEMP.Text = "button1";
            this.button_VRTEMP.UseVisualStyleBackColor = true;
            this.button_VRTEMP.Click += new System.EventHandler(this.button_VRTEMP_Click);
            // 
            // textBoxErr
            // 
            this.textBoxErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxErr.Location = new System.Drawing.Point(958, 16);
            this.textBoxErr.Multiline = true;
            this.textBoxErr.Name = "textBoxErr";
            this.textBoxErr.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxErr.Size = new System.Drawing.Size(234, 430);
            this.textBoxErr.TabIndex = 27;
            // 
            // buttonSave
            // 
            this.buttonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSave.Location = new System.Drawing.Point(141, 12);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(105, 32);
            this.buttonSave.TabIndex = 28;
            this.buttonSave.Text = "FileSave";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // cbDR1
            // 
            this.cbDR1.AutoSize = true;
            this.cbDR1.Location = new System.Drawing.Point(937, 154);
            this.cbDR1.Name = "cbDR1";
            this.cbDR1.Size = new System.Drawing.Size(15, 14);
            this.cbDR1.TabIndex = 29;
            this.cbDR1.UseVisualStyleBackColor = true;
            this.cbDR1.CheckedChanged += new System.EventHandler(this.cbDR1_CheckedChanged);
            // 
            // cbF1
            // 
            this.cbF1.AutoSize = true;
            this.cbF1.Location = new System.Drawing.Point(937, 199);
            this.cbF1.Name = "cbF1";
            this.cbF1.Size = new System.Drawing.Size(15, 14);
            this.cbF1.TabIndex = 30;
            this.cbF1.UseVisualStyleBackColor = true;
            this.cbF1.CheckedChanged += new System.EventHandler(this.cbF1_CheckedChanged);
            // 
            // cbF2
            // 
            this.cbF2.AutoSize = true;
            this.cbF2.Location = new System.Drawing.Point(937, 243);
            this.cbF2.Name = "cbF2";
            this.cbF2.Size = new System.Drawing.Size(15, 14);
            this.cbF2.TabIndex = 31;
            this.cbF2.UseVisualStyleBackColor = true;
            this.cbF2.CheckedChanged += new System.EventHandler(this.cbF2_CheckedChanged);
            // 
            // cbPR
            // 
            this.cbPR.AutoSize = true;
            this.cbPR.Location = new System.Drawing.Point(485, 331);
            this.cbPR.Name = "cbPR";
            this.cbPR.Size = new System.Drawing.Size(15, 14);
            this.cbPR.TabIndex = 32;
            this.cbPR.UseVisualStyleBackColor = true;
            this.cbPR.CheckedChanged += new System.EventHandler(this.cbPR_CheckedChanged);
            // 
            // cbC1
            // 
            this.cbC1.AutoSize = true;
            this.cbC1.Location = new System.Drawing.Point(716, 373);
            this.cbC1.Name = "cbC1";
            this.cbC1.Size = new System.Drawing.Size(15, 14);
            this.cbC1.TabIndex = 33;
            this.cbC1.UseVisualStyleBackColor = true;
            this.cbC1.CheckedChanged += new System.EventHandler(this.cbC1_CheckedChanged);
            // 
            // textBoxCopy
            // 
            this.textBoxCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxCopy.Location = new System.Drawing.Point(12, 600);
            this.textBoxCopy.Name = "textBoxCopy";
            this.textBoxCopy.Size = new System.Drawing.Size(234, 20);
            this.textBoxCopy.TabIndex = 34;
            // 
            // buttonCopy
            // 
            this.buttonCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCopy.Location = new System.Drawing.Point(12, 567);
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Size = new System.Drawing.Size(75, 27);
            this.buttonCopy.TabIndex = 35;
            this.buttonCopy.Text = "Copy";
            this.buttonCopy.UseVisualStyleBackColor = true;
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(0, 626);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(78, 27);
            this.button1.TabIndex = 36;
            this.button1.Text = "PasteAbove";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(84, 626);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(68, 27);
            this.button2.TabIndex = 37;
            this.button2.Text = "PasteOver";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.Location = new System.Drawing.Point(158, 626);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(77, 27);
            this.button3.TabIndex = 38;
            this.button3.Text = "PasteBelow";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.Location = new System.Drawing.Point(171, 567);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 27);
            this.button4.TabIndex = 39;
            this.button4.Text = "Delete";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // pb
            // 
            this.pb.BackColor = System.Drawing.Color.OldLace;
            this.pb.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pb.Location = new System.Drawing.Point(267, 460);
            this.pb.Name = "pb";
            this.pb.Size = new System.Drawing.Size(925, 364);
            this.pb.TabIndex = 70;
            this.pb.TabStop = false;
            this.pb.Paint += new System.Windows.Forms.PaintEventHandler(this.pb_Paint);
            // 
            // cbMode
            // 
            this.cbMode.AutoSize = true;
            this.cbMode.Location = new System.Drawing.Point(252, 470);
            this.cbMode.Name = "cbMode";
            this.cbMode.Size = new System.Drawing.Size(15, 14);
            this.cbMode.TabIndex = 71;
            this.cbMode.UseVisualStyleBackColor = true;
            this.cbMode.CheckedChanged += new System.EventHandler(this.cbMode_CheckedChanged);
            // 
            // E3xF3ProgramEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(17F, 33F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1201, 836);
            this.Controls.Add(this.cbMode);
            this.Controls.Add(this.pb);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonCopy);
            this.Controls.Add(this.textBoxCopy);
            this.Controls.Add(this.cbC1);
            this.Controls.Add(this.cbPR);
            this.Controls.Add(this.cbF2);
            this.Controls.Add(this.cbF1);
            this.Controls.Add(this.cbDR1);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textBoxErr);
            this.Controls.Add(this.button_VSTIME);
            this.Controls.Add(this.button_VSTEMP);
            this.Controls.Add(this.button_VRTEMP);
            this.Controls.Add(this.button_COOLTIME);
            this.Controls.Add(this.button_COOLTEMP);
            this.Controls.Add(this.button_PRESSTIME);
            this.Controls.Add(this.button_F2TIME);
            this.Controls.Add(this.button_F2TEMP);
            this.Controls.Add(this.button_F2RATE);
            this.Controls.Add(this.button_F3TIME);
            this.Controls.Add(this.button_F3TEMP);
            this.Controls.Add(this.button_F3RATE);
            this.Controls.Add(this.button_DR1TIME);
            this.Controls.Add(this.button_DR1TEMP);
            this.Controls.Add(this.button_DR1RATE);
            this.Controls.Add(this.button_F1TIME);
            this.Controls.Add(this.button_F1TEMP);
            this.Controls.Add(this.button_F1RATE);
            this.Controls.Add(this.button_OPEN);
            this.Controls.Add(this.button_CLOSE);
            this.Controls.Add(this.button_PREDRYTIME);
            this.Controls.Add(this.button_ENTRYTEMP);
            this.Controls.Add(this.button_IDLETEMP);
            this.Controls.Add(this.button_name);
            this.Controls.Add(this.button_cur_prog);
            this.Controls.Add(this.listBoxSourcePrograms);
            this.Controls.Add(this.FileOpen);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(8);
            this.Name = "E3xF3ProgramEditorForm";
            this.Text = "E3000/PRESS PRO  PROGRAM EDITOR";
            this.Load += new System.EventHandler(this.E3xF3ProgramEditorForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button FileOpen;
        private System.Windows.Forms.ListBox listBoxSourcePrograms;
        private System.Windows.Forms.Button button_cur_prog;
        private System.Windows.Forms.Button button_name;
        private System.Windows.Forms.Button button_IDLETEMP;
        private System.Windows.Forms.Button button_ENTRYTEMP;
        private System.Windows.Forms.Button button_PREDRYTIME;
        private System.Windows.Forms.Button button_OPEN;
        private System.Windows.Forms.Button button_CLOSE;
        private System.Windows.Forms.Button button_F1TIME;
        private System.Windows.Forms.Button button_F1TEMP;
        private System.Windows.Forms.Button button_F1RATE;
        private System.Windows.Forms.Button button_DR1TIME;
        private System.Windows.Forms.Button button_DR1TEMP;
        private System.Windows.Forms.Button button_DR1RATE;
        private System.Windows.Forms.Button button_F2TIME;
        private System.Windows.Forms.Button button_F2TEMP;
        private System.Windows.Forms.Button button_F2RATE;
        private System.Windows.Forms.Button button_F3TIME;
        private System.Windows.Forms.Button button_F3TEMP;
        private System.Windows.Forms.Button button_F3RATE;
        private System.Windows.Forms.Button button_PRESSTIME;
        private System.Windows.Forms.Button button_COOLTIME;
        private System.Windows.Forms.Button button_COOLTEMP;
        private System.Windows.Forms.Button button_VSTIME;
        private System.Windows.Forms.Button button_VSTEMP;
        private System.Windows.Forms.Button button_VRTEMP;
        private System.Windows.Forms.TextBox textBoxErr;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.CheckBox cbDR1;
        private System.Windows.Forms.CheckBox cbF1;
        private System.Windows.Forms.CheckBox cbF2;
        private System.Windows.Forms.CheckBox cbPR;
        private System.Windows.Forms.CheckBox cbC1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.TextBox textBoxCopy;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.PictureBox pb;
        private System.Windows.Forms.CheckBox cbMode;
    }
}