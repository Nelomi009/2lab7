namespace _2lab2 {
  partial class task7 {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    private void InitializeComponent() {
      this.menuStrip1 = new System.Windows.Forms.MenuStrip();
      this.miCalc = new System.Windows.Forms.ToolStripMenuItem();
      this.miGen = new System.Windows.Forms.ToolStripMenuItem();
      this.miLoad = new System.Windows.Forms.ToolStripMenuItem();
      this.miLoadFile = new System.Windows.Forms.ToolStripMenuItem();
      this.miLoadGoogle = new System.Windows.Forms.ToolStripMenuItem();
      this.miExport = new System.Windows.Forms.ToolStripMenuItem();
      this.miClear = new System.Windows.Forms.ToolStripMenuItem();
      this.miExit = new System.Windows.Forms.ToolStripMenuItem();
      this.topPanel = new System.Windows.Forms.Panel();
      this.chkCramer = new System.Windows.Forms.CheckBox();
      this.chkJordan = new System.Windows.Forms.CheckBox();
      this.chkGauss = new System.Windows.Forms.CheckBox();
      this.nudSize = new System.Windows.Forms.NumericUpDown();
      this.lblN = new System.Windows.Forms.Label();
      this.lblTime = new System.Windows.Forms.Label();
      this.mainTable = new System.Windows.Forms.TableLayoutPanel();
      this.gbA = new System.Windows.Forms.GroupBox();
      this.dgvA = new System.Windows.Forms.DataGridView();
      this.gbB = new System.Windows.Forms.GroupBox();
      this.dgvB = new System.Windows.Forms.DataGridView();
      this.gbX = new System.Windows.Forms.GroupBox();
      this.dgvX = new System.Windows.Forms.DataGridView();
      this.menuStrip1.SuspendLayout();
      this.topPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.nudSize)).BeginInit();
      this.mainTable.SuspendLayout();
      this.gbA.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvA)).BeginInit();
      this.gbB.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvB)).BeginInit();
      this.gbX.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvX)).BeginInit();
      this.SuspendLayout();

      this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCalc,
            this.miGen,
            this.miLoad,
            this.miExport,
            this.miClear,
            this.miExit});
      this.menuStrip1.Location = new System.Drawing.Point(0, 0);
      this.menuStrip1.Name = "menuStrip1";
      this.menuStrip1.Size = new System.Drawing.Size(1060, 24);
      this.menuStrip1.TabIndex = 0;

      this.miCalc.Name = "miCalc";
      this.miCalc.Size = new System.Drawing.Size(80, 20);
      this.miCalc.Text = "Рассчитать";
      this.miCalc.Click += new System.EventHandler(this.MiCalc_Click);

      this.miGen.Name = "miGen";
      this.miGen.Size = new System.Drawing.Size(102, 20);
      this.miGen.Text = "Сгенерировать";
      this.miGen.Click += new System.EventHandler(this.MiGen_Click);

      this.miLoad.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miLoadFile,
            this.miLoadGoogle});
      this.miLoad.Name = "miLoad";
      this.miLoad.Size = new System.Drawing.Size(74, 20);
      this.miLoad.Text = "Загрузить";

      this.miLoadFile.Name = "miLoadFile";
      this.miLoadFile.Size = new System.Drawing.Size(220, 22);
      this.miLoadFile.Text = "Из файла (Excel / CSV / TXT)";
      this.miLoadFile.Click += new System.EventHandler(this.MiLoadFile_Click);

      this.miLoadGoogle.Name = "miLoadGoogle";
      this.miLoadGoogle.Size = new System.Drawing.Size(220, 22);
      this.miLoadGoogle.Text = "Из Google Таблиц (URL)";
      this.miLoadGoogle.Click += new System.EventHandler(this.MiLoadGoogle_Click);

      this.miExport.Name = "miExport";
      this.miExport.Size = new System.Drawing.Size(124, 20);
      this.miExport.Text = "Экспорт в Excel";
      this.miExport.Click += new System.EventHandler(this.MiExport_Click);

      this.miClear.Name = "miClear";
      this.miClear.Size = new System.Drawing.Size(71, 20);
      this.miClear.Text = "Очистить";
      this.miClear.Click += new System.EventHandler(this.MiClear_Click);

      this.miExit.Name = "miExit";
      this.miExit.Size = new System.Drawing.Size(54, 20);
      this.miExit.Text = "Выход";
      this.miExit.Click += new System.EventHandler(this.MiExit_Click);

      this.topPanel.Controls.Add(this.chkCramer);
      this.topPanel.Controls.Add(this.chkJordan);
      this.topPanel.Controls.Add(this.chkGauss);
      this.topPanel.Controls.Add(this.nudSize);
      this.topPanel.Controls.Add(this.lblN);
      this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
      this.topPanel.Location = new System.Drawing.Point(0, 24);
      this.topPanel.Name = "topPanel";
      this.topPanel.Size = new System.Drawing.Size(1060, 48);
      this.topPanel.TabIndex = 1;

      this.lblN.AutoSize = true;
      this.lblN.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblN.Location = new System.Drawing.Point(14, 15);
      this.lblN.Name = "lblN";
      this.lblN.Size = new System.Drawing.Size(124, 17);
      this.lblN.Text = "Размер N (2..50):";

      this.nudSize.Location = new System.Drawing.Point(144, 14);
      this.nudSize.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
      this.nudSize.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
      this.nudSize.Name = "nudSize";
      this.nudSize.Size = new System.Drawing.Size(65, 20);
      this.nudSize.Value = new decimal(new int[] { 3, 0, 0, 0 });
      this.nudSize.ValueChanged += new System.EventHandler(this.NudSize_ValueChanged);

      this.chkGauss.AutoSize = true;
      this.chkGauss.Checked = true;
      this.chkGauss.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkGauss.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.chkGauss.Location = new System.Drawing.Point(245, 14);
      this.chkGauss.Name = "chkGauss";
      this.chkGauss.Size = new System.Drawing.Size(112, 21);
      this.chkGauss.Text = "Метод Гаусса";

      this.chkJordan.AutoSize = true;
      this.chkJordan.Checked = true;
      this.chkJordan.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkJordan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.chkJordan.Location = new System.Drawing.Point(375, 14);
      this.chkJordan.Name = "chkJordan";
      this.chkJordan.Size = new System.Drawing.Size(172, 21);
      this.chkJordan.Text = "Метод Жордана–Гаусса";

      this.chkCramer.AutoSize = true;
      this.chkCramer.Checked = true;
      this.chkCramer.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkCramer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.chkCramer.Location = new System.Drawing.Point(565, 14);
      this.chkCramer.Name = "chkCramer";
      this.chkCramer.Size = new System.Drawing.Size(124, 21);
      this.chkCramer.Text = "Метод Крамера";

      this.lblTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.lblTime.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.lblTime.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
      this.lblTime.ForeColor = System.Drawing.Color.DarkGreen;
      this.lblTime.Location = new System.Drawing.Point(0, 560);
      this.lblTime.Name = "lblTime";
      this.lblTime.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
      this.lblTime.Size = new System.Drawing.Size(1060, 80);
      this.lblTime.Text = "СЛАУ вида A*X + B = 0. Введите данные или нажмите «Сгенерировать», затем «Рассчитать».";

      this.mainTable.ColumnCount = 3;
      this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
      this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
      this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
      this.mainTable.Controls.Add(this.gbA, 0, 0);
      this.mainTable.Controls.Add(this.gbB, 1, 0);
      this.mainTable.Controls.Add(this.gbX, 2, 0);
      this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
      this.mainTable.Location = new System.Drawing.Point(0, 72);
      this.mainTable.Name = "mainTable";
      this.mainTable.Padding = new System.Windows.Forms.Padding(8);
      this.mainTable.RowCount = 1;
      this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.mainTable.Size = new System.Drawing.Size(1060, 488);
      this.mainTable.TabIndex = 2;

      this.gbA.Controls.Add(this.dgvA);
      this.gbA.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbA.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbA.Name = "gbA";
      this.gbA.Padding = new System.Windows.Forms.Padding(6);
      this.gbA.Text = "Матрица A (N × N)";

      this.dgvA.AllowUserToAddRows = false;
      this.dgvA.AllowUserToDeleteRows = false;
      this.dgvA.BackgroundColor = System.Drawing.Color.White;
      this.dgvA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvA.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvA.Name = "dgvA";
      this.dgvA.RowHeadersWidth = 50;

      this.gbB.Controls.Add(this.dgvB);
      this.gbB.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbB.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbB.Name = "gbB";
      this.gbB.Padding = new System.Windows.Forms.Padding(6);
      this.gbB.Text = "Вектор B";

      this.dgvB.AllowUserToAddRows = false;
      this.dgvB.AllowUserToDeleteRows = false;
      this.dgvB.BackgroundColor = System.Drawing.Color.White;
      this.dgvB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvB.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvB.Name = "dgvB";
      this.dgvB.RowHeadersVisible = false;

      this.gbX.Controls.Add(this.dgvX);
      this.gbX.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbX.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbX.Name = "gbX";
      this.gbX.Padding = new System.Windows.Forms.Padding(6);
      this.gbX.Text = "Результат — Вектор X";

      this.dgvX.AllowUserToAddRows = false;
      this.dgvX.AllowUserToDeleteRows = false;
      this.dgvX.BackgroundColor = System.Drawing.Color.White;
      this.dgvX.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvX.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvX.Name = "dgvX";
      this.dgvX.ReadOnly = true;
      this.dgvX.RowHeadersVisible = false;

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1060, 640);
      this.Controls.Add(this.mainTable);
      this.Controls.Add(this.lblTime);
      this.Controls.Add(this.topPanel);
      this.Controls.Add(this.menuStrip1);
      this.MainMenuStrip = this.menuStrip1;
      this.MinimumSize = new System.Drawing.Size(850, 520);
      this.Name = "task7";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Задание 7 — Методы решения СЛАУ (A·X + B = 0)";
      this.menuStrip1.ResumeLayout(false);
      this.menuStrip1.PerformLayout();
      this.topPanel.ResumeLayout(false);
      this.topPanel.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.nudSize)).EndInit();
      this.mainTable.ResumeLayout(false);
      this.gbA.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvA)).EndInit();
      this.gbB.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvB)).EndInit();
      this.gbX.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvX)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem miCalc;
    private System.Windows.Forms.ToolStripMenuItem miGen;
    private System.Windows.Forms.ToolStripMenuItem miLoad;
    private System.Windows.Forms.ToolStripMenuItem miLoadFile;
    private System.Windows.Forms.ToolStripMenuItem miLoadGoogle;
    private System.Windows.Forms.ToolStripMenuItem miExport;
    private System.Windows.Forms.ToolStripMenuItem miClear;
    private System.Windows.Forms.ToolStripMenuItem miExit;
    private System.Windows.Forms.Panel topPanel;
    private System.Windows.Forms.Label lblN;
    private System.Windows.Forms.NumericUpDown nudSize;
    private System.Windows.Forms.CheckBox chkGauss;
    private System.Windows.Forms.CheckBox chkJordan;
    private System.Windows.Forms.CheckBox chkCramer;
    private System.Windows.Forms.Label lblTime;
    private System.Windows.Forms.TableLayoutPanel mainTable;
    private System.Windows.Forms.GroupBox gbA;
    private System.Windows.Forms.DataGridView dgvA;
    private System.Windows.Forms.GroupBox gbB;
    private System.Windows.Forms.DataGridView dgvB;
    private System.Windows.Forms.GroupBox gbX;
    private System.Windows.Forms.DataGridView dgvX;
  }
}