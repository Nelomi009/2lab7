namespace _2lab2 {
  partial class task8 {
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
      this.miClear = new System.Windows.Forms.ToolStripMenuItem();
      this.miExit = new System.Windows.Forms.ToolStripMenuItem();
      this.topPanel = new System.Windows.Forms.Panel();
      this.txtStep = new System.Windows.Forms.TextBox();
      this.lblStep = new System.Windows.Forms.Label();
      this.txtEps = new System.Windows.Forms.TextBox();
      this.lblEps = new System.Windows.Forms.Label();
      this.nudSize = new System.Windows.Forms.NumericUpDown();
      this.lblN = new System.Windows.Forms.Label();
      this.lblResult = new System.Windows.Forms.Label();
      this.mainTable = new System.Windows.Forms.TableLayoutPanel();
      this.gbA = new System.Windows.Forms.GroupBox();
      this.dgvA = new System.Windows.Forms.DataGridView();
      this.gbB = new System.Windows.Forms.GroupBox();
      this.dgvB = new System.Windows.Forms.DataGridView();
      this.gbX0 = new System.Windows.Forms.GroupBox();
      this.dgvX0 = new System.Windows.Forms.DataGridView();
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
      this.gbX0.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvX0)).BeginInit();
      this.gbX.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvX)).BeginInit();
      this.SuspendLayout();

      this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCalc,
            this.miGen,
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

      this.miClear.Name = "miClear";
      this.miClear.Size = new System.Drawing.Size(71, 20);
      this.miClear.Text = "Очистить";
      this.miClear.Click += new System.EventHandler(this.MiClear_Click);

      this.miExit.Name = "miExit";
      this.miExit.Size = new System.Drawing.Size(54, 20);
      this.miExit.Text = "Выход";
      this.miExit.Click += new System.EventHandler(this.MiExit_Click);

      this.topPanel.Controls.Add(this.txtStep);
      this.topPanel.Controls.Add(this.lblStep);
      this.topPanel.Controls.Add(this.txtEps);
      this.topPanel.Controls.Add(this.lblEps);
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
      this.lblN.Size = new System.Drawing.Size(118, 17);
      this.lblN.Text = "Размер N (2..9):";

      this.nudSize.Location = new System.Drawing.Point(138, 14);
      this.nudSize.Maximum = new decimal(new int[] { 9, 0, 0, 0 });
      this.nudSize.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
      this.nudSize.Name = "nudSize";
      this.nudSize.Size = new System.Drawing.Size(60, 20);
      this.nudSize.Value = new decimal(new int[] { 3, 0, 0, 0 });
      this.nudSize.ValueChanged += new System.EventHandler(this.NudSize_ValueChanged);

      this.lblEps.AutoSize = true;
      this.lblEps.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblEps.Location = new System.Drawing.Point(225, 15);
      this.lblEps.Name = "lblEps";
      this.lblEps.Size = new System.Drawing.Size(80, 17);
      this.lblEps.Text = "Точность e:";

      this.txtEps.Location = new System.Drawing.Point(311, 14);
      this.txtEps.Name = "txtEps";
      this.txtEps.Size = new System.Drawing.Size(85, 20);
      this.txtEps.Text = "0,0001";

      this.lblStep.AutoSize = true;
      this.lblStep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblStep.Location = new System.Drawing.Point(425, 15);
      this.lblStep.Name = "lblStep";
      this.lblStep.Size = new System.Drawing.Size(115, 17);
      this.lblStep.Text = "Начальный шаг h:";

      this.txtStep.Location = new System.Drawing.Point(546, 14);
      this.txtStep.Name = "txtStep";
      this.txtStep.Size = new System.Drawing.Size(75, 20);
      this.txtStep.Text = "1";

      this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.lblResult.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.lblResult.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
      this.lblResult.ForeColor = System.Drawing.Color.DarkGreen;
      this.lblResult.Location = new System.Drawing.Point(0, 560);
      this.lblResult.Name = "lblResult";
      this.lblResult.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
      this.lblResult.Size = new System.Drawing.Size(1060, 80);
      this.lblResult.Text = "Минимум функции f(X) = 0.5 * X^T * A * X + B^T * X.\r\nЗаполните данные или нажмите «Сгенерировать», затем «Рассчитать».";

      this.mainTable.ColumnCount = 4;
      this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
      this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
      this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
      this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
      this.mainTable.Controls.Add(this.gbA, 0, 0);
      this.mainTable.Controls.Add(this.gbB, 1, 0);
      this.mainTable.Controls.Add(this.gbX0, 2, 0);
      this.mainTable.Controls.Add(this.gbX, 3, 0);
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
      this.gbA.Text = "Матрица A (симметричная)";

      this.dgvA.AllowUserToAddRows = false;
      this.dgvA.AllowUserToDeleteRows = false;
      this.dgvA.BackgroundColor = System.Drawing.Color.White;
      this.dgvA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvA.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvA.Name = "dgvA";
      this.dgvA.RowHeadersWidth = 48;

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

      this.gbX0.Controls.Add(this.dgvX0);
      this.gbX0.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbX0.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbX0.Name = "gbX0";
      this.gbX0.Padding = new System.Windows.Forms.Padding(6);
      this.gbX0.Text = "Старт X0";

      this.dgvX0.AllowUserToAddRows = false;
      this.dgvX0.AllowUserToDeleteRows = false;
      this.dgvX0.BackgroundColor = System.Drawing.Color.White;
      this.dgvX0.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvX0.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvX0.Name = "dgvX0";
      this.dgvX0.RowHeadersVisible = false;

      this.gbX.Controls.Add(this.dgvX);
      this.gbX.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbX.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gbX.Name = "gbX";
      this.gbX.Padding = new System.Windows.Forms.Padding(6);
      this.gbX.Text = "Точка минимума X";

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
      this.Controls.Add(this.lblResult);
      this.Controls.Add(this.topPanel);
      this.Controls.Add(this.menuStrip1);
      this.MainMenuStrip = this.menuStrip1;
      this.MinimumSize = new System.Drawing.Size(860, 520);
      this.Name = "task8";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Задание 8 — Метод покоординатного спуска";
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
      this.gbX0.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvX0)).EndInit();
      this.gbX.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvX)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem miCalc;
    private System.Windows.Forms.ToolStripMenuItem miGen;
    private System.Windows.Forms.ToolStripMenuItem miClear;
    private System.Windows.Forms.ToolStripMenuItem miExit;
    private System.Windows.Forms.Panel topPanel;
    private System.Windows.Forms.Label lblN;
    private System.Windows.Forms.NumericUpDown nudSize;
    private System.Windows.Forms.Label lblEps;
    private System.Windows.Forms.TextBox txtEps;
    private System.Windows.Forms.Label lblStep;
    private System.Windows.Forms.TextBox txtStep;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.TableLayoutPanel mainTable;
    private System.Windows.Forms.GroupBox gbA;
    private System.Windows.Forms.DataGridView dgvA;
    private System.Windows.Forms.GroupBox gbB;
    private System.Windows.Forms.DataGridView dgvB;
    private System.Windows.Forms.GroupBox gbX0;
    private System.Windows.Forms.DataGridView dgvX0;
    private System.Windows.Forms.GroupBox gbX;
    private System.Windows.Forms.DataGridView dgvX;
  }
}