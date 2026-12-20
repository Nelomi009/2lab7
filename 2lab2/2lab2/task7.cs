using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _2lab2 {
  public partial class task7 : Form {
    private double[] _lastGauss;
    private double[] _lastJordan;
    private double[] _lastCramer;

    public task7() {
      InitializeComponent();
      ResizeGrids((int)nudSize.Value);
    }

    private void NudSize_ValueChanged(object sender, EventArgs e) {
      ResizeGrids((int)nudSize.Value);
    }

    private void ResizeGrids(int size) {
      dgvA.Columns.Clear();
      dgvA.Rows.Clear();
      for (int col = 0; col < size; col++) {
        dgvA.Columns.Add($"colA{col}", $"a{col + 1}");
        dgvA.Columns[col].Width = 58;
        dgvA.Columns[col].SortMode = DataGridViewColumnSortMode.NotSortable;
      }
      dgvA.Rows.Add(size);
      for (int row = 0; row < size; row++) {
        dgvA.Rows[row].HeaderCell.Value = (row + 1).ToString();
      }

      dgvB.Columns.Clear();
      dgvB.Rows.Clear();
      dgvB.Columns.Add("colB", "B");
      dgvB.Columns[0].Width = 85;
      dgvB.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
      dgvB.Rows.Add(size);

      dgvX.Columns.Clear();
      dgvX.Rows.Clear();
      _lastGauss = null;
      _lastJordan = null;
      _lastCramer = null;
    }

    private async void MiCalc_Click(object sender, EventArgs e) {
      try {
        if (!chkGauss.Checked && !chkJordan.Checked && !chkCramer.Checked)
          throw new Exception("Выберите хотя бы один метод решения СЛАУ.");

        int size = (int)nudSize.Value;
        double[,] matrixA = ReadMatrixA(size);
        double[] vectorB = ReadVectorB(size);

        // Уравнение A*X + B = 0 => A*X = -B
        double[] rhs = new double[size];
        for (int row = 0; row < size; row++) {
          rhs[row] = -vectorB[row];
        }

        miCalc.Enabled = false;
        lblTime.Text = "Выполняется асинхронный расчёт...";

        bool runGauss = chkGauss.Checked;
        bool runJordan = chkJordan.Checked;
        bool runCramer = chkCramer.Checked;

        Task<SolveResult> taskGauss = runGauss
          ? Task.Run(() => RunTimed("Метод Гаусса", () => SolveGauss(matrixA, rhs)))
          : Task.FromResult<SolveResult>(null);

        Task<SolveResult> taskJordan = runJordan
          ? Task.Run(() => RunTimed("Метод Жордана–Гаусса", () => SolveJordanGauss(matrixA, rhs)))
          : Task.FromResult<SolveResult>(null);

        Task<SolveResult> taskCramer = runCramer
          ? Task.Run(() => RunTimed("Метод Крамера", () => SolveCramer(matrixA, rhs)))
          : Task.FromResult<SolveResult>(null);

        await Task.WhenAll(taskGauss, taskJordan, taskCramer);

        SolveResult resGauss = taskGauss.Result;
        SolveResult resJordan = taskJordan.Result;
        SolveResult resCramer = taskCramer.Result;

        _lastGauss = resGauss?.VectorX;
        _lastJordan = resJordan?.VectorX;
        _lastCramer = resCramer?.VectorX;

        ShowResults(size, resGauss, resJordan, resCramer);
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка расчёта", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        lblTime.Text = "Ошибка при расчёте. Проверьте входные данные.";
      }
      finally {
        miCalc.Enabled = true;
      }
    }

    private static SolveResult RunTimed(string title, Func<double[]> solver) {
      Stopwatch sw = Stopwatch.StartNew();
      double[] x = solver();
      sw.Stop();
      return new SolveResult {
        Title = title,
        VectorX = x,
        ElapsedMs = sw.Elapsed.TotalMilliseconds
      };
    }

    private void ShowResults(int size, SolveResult gauss, SolveResult jordan, SolveResult cramer) {
      dgvX.Columns.Clear();
      dgvX.Rows.Clear();

      dgvX.Columns.Add("colIdx", "X");
      dgvX.Columns[0].Width = 48;

      if (gauss != null) dgvX.Columns.Add("colG", "Гаусс");
      if (jordan != null) dgvX.Columns.Add("colJ", "Жордан–Гаусс");
      if (cramer != null) dgvX.Columns.Add("colC", "Крамер");

      for (int row = 0; row < size; row++) {
        List<object> cells = new List<object> { $"x{row + 1}" };
        if (gauss != null) cells.Add(gauss.VectorX[row].ToString("F6"));
        if (jordan != null) cells.Add(jordan.VectorX[row].ToString("F6"));
        if (cramer != null) cells.Add(cramer.VectorX[row].ToString("F6"));
        dgvX.Rows.Add(cells.ToArray());
      }

      List<string> info = new List<string>();
      if (gauss != null) info.Add($"{gauss.Title}: {gauss.ElapsedMs:F3} мс");
      if (jordan != null) info.Add($"{jordan.Title}: {jordan.ElapsedMs:F3} мс");
      if (cramer != null) info.Add($"{cramer.Title}: {cramer.ElapsedMs:F3} мс");
      lblTime.Text = string.Join(Environment.NewLine, info);
    }

    private double[,] ReadMatrixA(int size) {
      double[,] matrix = new double[size, size];
      for (int row = 0; row < size; row++) {
        for (int col = 0; col < size; col++) {
          string text = dgvA.Rows[row].Cells[col].Value?.ToString();
          if (!TryParseDouble(text, out double val))
            throw new Exception($"Некорректное значение в матрице A [{row + 1}, {col + 1}].");
          matrix[row, col] = val;
        }
      }
      return matrix;
    }

    private double[] ReadVectorB(int size) {
      double[] vector = new double[size];
      for (int row = 0; row < size; row++) {
        string text = dgvB.Rows[row].Cells[0].Value?.ToString();
        if (!TryParseDouble(text, out double val))
          throw new Exception($"Некорректное значение в векторе B [{row + 1}].");
        vector[row] = val;
      }
      return vector;
    }

    private static double[] SolveGauss(double[,] a, double[] b) {
      int n = b.Length;
      double[,] m = (double[,])a.Clone();
      double[] r = (double[])b.Clone();

      for (int k = 0; k < n; k++) {
        int pivotRow = k;
        for (int row = k + 1; row < n; row++) {
          if (Math.Abs(m[row, k]) > Math.Abs(m[pivotRow, k])) pivotRow = row;
        }

        if (Math.Abs(m[pivotRow, k]) < 1e-12)
          throw new Exception("Матрица A вырождена (определитель равен 0), единственного решения нет.");

        if (pivotRow != k) {
          for (int col = k; col < n; col++) {
            double tmp = m[k, col];
            m[k, col] = m[pivotRow, col];
            m[pivotRow, col] = tmp;
          }
          double tmpB = r[k];
          r[k] = r[pivotRow];
          r[pivotRow] = tmpB;
        }

        for (int row = k + 1; row < n; row++) {
          double factor = m[row, k] / m[k, k];
          for (int col = k; col < n; col++) m[row, col] -= factor * m[k, col];
          r[row] -= factor * r[k];
        }
      }

      double[] x = new double[n];
      for (int row = n - 1; row >= 0; row--) {
        double sum = r[row];
        for (int col = row + 1; col < n; col++) sum -= m[row, col] * x[col];
        x[row] = sum / m[row, row];
      }
      return x;
    }

    private static double[] SolveJordanGauss(double[,] a, double[] b) {
      int n = b.Length;
      double[,] m = (double[,])a.Clone();
      double[] r = (double[])b.Clone();

      for (int k = 0; k < n; k++) {
        int pivotRow = k;
        for (int row = k + 1; row < n; row++) {
          if (Math.Abs(m[row, k]) > Math.Abs(m[pivotRow, k])) pivotRow = row;
        }

        if (Math.Abs(m[pivotRow, k]) < 1e-12)
          throw new Exception("Матрица A вырождена (определитель равен 0), единственного решения нет.");

        if (pivotRow != k) {
          for (int col = 0; col < n; col++) {
            double tmp = m[k, col];
            m[k, col] = m[pivotRow, col];
            m[pivotRow, col] = tmp;
          }
          double tmpB = r[k];
          r[k] = r[pivotRow];
          r[pivotRow] = tmpB;
        }

        double pivot = m[k, k];
        for (int col = 0; col < n; col++) m[k, col] /= pivot;
        r[k] /= pivot;

        for (int row = 0; row < n; row++) {
          if (row == k) continue;
          double factor = m[row, k];
          for (int col = 0; col < n; col++) m[row, col] -= factor * m[k, col];
          r[row] -= factor * r[k];
        }
      }

      return r;
    }

    private static double[] SolveCramer(double[,] a, double[] b) {
      int n = b.Length;
      double detMain = Determinant(a);
      if (Math.Abs(detMain) < 1e-12)
        throw new Exception("Определитель матрицы A равен 0. Метод Крамера неприменим.");

      double[] x = new double[n];
      for (int col = 0; col < n; col++) {
        double[,] temp = (double[,])a.Clone();
        for (int row = 0; row < n; row++) {
          temp[row, col] = b[row];
        }
        x[col] = Determinant(temp) / detMain;
      }
      return x;
    }

    private static double Determinant(double[,] matrix) {
      int n = matrix.GetLength(0);
      double[,] m = (double[,])matrix.Clone();
      double det = 1.0;

      for (int k = 0; k < n; k++) {
        int pivotRow = k;
        for (int row = k + 1; row < n; row++) {
          if (Math.Abs(m[row, k]) > Math.Abs(m[pivotRow, k])) pivotRow = row;
        }

        if (Math.Abs(m[pivotRow, k]) < 1e-12) return 0.0;

        if (pivotRow != k) {
          for (int col = k; col < n; col++) {
            double tmp = m[k, col];
            m[k, col] = m[pivotRow, col];
            m[pivotRow, col] = tmp;
          }
          det = -det;
        }

        det *= m[k, k];
        for (int row = k + 1; row < n; row++) {
          double factor = m[row, k] / m[k, k];
          for (int col = k + 1; col < n; col++) m[row, col] -= factor * m[k, col];
        }
      }

      return det;
    }

    private void MiGen_Click(object sender, EventArgs e) {
      int size = (int)nudSize.Value;
      Random rnd = new Random();

      for (int row = 0; row < size; row++) {
        double rowSum = 0;
        for (int col = 0; col < size; col++) {
          if (row == col) continue;
          int val = rnd.Next(-10, 11);
          rowSum += Math.Abs(val);
          dgvA.Rows[row].Cells[col].Value = val.ToString();
        }
        int diag = (int)rowSum + rnd.Next(1, 10);
        if (rnd.Next(2) == 0) diag = -diag;
        dgvA.Rows[row].Cells[row].Value = diag.ToString();

        dgvB.Rows[row].Cells[0].Value = rnd.Next(-20, 21).ToString();
      }
    }

    private void MiLoadFile_Click(object sender, EventArgs e) {
      using (OpenFileDialog ofd = new OpenFileDialog()) {
        ofd.Filter = "Excel, CSV и текстовые файлы (*.xlsx;*.csv;*.txt)|*.xlsx;*.csv;*.txt|Все файлы (*.*)|*.*";
        if (ofd.ShowDialog() != DialogResult.OK) return;

        try {
          List<double[]> rows = Path.GetExtension(ofd.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
            ? ReadXlsxMatrix(ofd.FileName)
            : ParseTextMatrix(File.ReadAllLines(ofd.FileName));

          ApplyLoadedMatrix(rows);
        }
        catch (Exception ex) {
          MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
      }
    }

    private void MiLoadGoogle_Click(object sender, EventArgs e) {
      string url = AskUrl();
      if (string.IsNullOrWhiteSpace(url)) return;

      try {
        Match match = Regex.Match(url, @"/spreadsheets/d/([a-zA-Z0-9-_]+)");
        if (!match.Success)
          throw new Exception("Неверная ссылка на Google Таблицу.");

        string csvUrl = $"https://docs.google.com/spreadsheets/d/{match.Groups[1].Value}/export?format=csv";
        using (WebClient wc = new WebClient { Encoding = Encoding.UTF8 }) {
          string content = wc.DownloadString(csvUrl);
          List<double[]> rows = ParseTextMatrix(content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries));
          ApplyLoadedMatrix(rows);
        }
      }
      catch (Exception ex) {
        MessageBox.Show($"Ошибка загрузки Google Таблицы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void ApplyLoadedMatrix(List<double[]> rows) {
      int size = rows.Count;
      if (size < 2 || size > 50)
        throw new Exception($"Размер системы должен быть от 2 до 50 (найдено строк: {size}).");

      foreach (double[] row in rows) {
        if (row.Length < size + 1)
          throw new Exception($"В каждой строке должно быть минимум {size + 1} чисел (N коэффициентов A и 1 элемент B).");
      }

      nudSize.Value = size;
      ResizeGrids(size);

      for (int row = 0; row < size; row++) {
        for (int col = 0; col < size; col++) {
          dgvA.Rows[row].Cells[col].Value = rows[row][col].ToString("G");
        }
        dgvB.Rows[row].Cells[0].Value = rows[row][size].ToString("G");
      }
    }

    private void MiExport_Click(object sender, EventArgs e) {
      try {
        int size = (int)nudSize.Value;
        double[,] matrixA = ReadMatrixA(size);
        double[] vectorB = ReadVectorB(size);

        using (SaveFileDialog sfd = new SaveFileDialog()) {
          sfd.Filter = "Файл Excel (CSV)|*.csv";
          sfd.FileName = "SLAU_Result.csv";
          if (sfd.ShowDialog() != DialogResult.OK) return;

          StringBuilder sb = new StringBuilder();
          List<string> header = new List<string>();
          for (int col = 0; col < size; col++) header.Add($"a{col + 1}");
          header.Add("B");
          if (_lastGauss != null) header.Add("X_Gauss");
          if (_lastJordan != null) header.Add("X_JordanGauss");
          if (_lastCramer != null) header.Add("X_Cramer");
          sb.AppendLine(string.Join(";", header));

          for (int row = 0; row < size; row++) {
            List<string> line = new List<string>();
            for (int col = 0; col < size; col++) line.Add(matrixA[row, col].ToString("G"));
            line.Add(vectorB[row].ToString("G"));
            if (_lastGauss != null) line.Add(_lastGauss[row].ToString("F6"));
            if (_lastJordan != null) line.Add(_lastJordan[row].ToString("F6"));
            if (_lastCramer != null) line.Add(_lastCramer[row].ToString("F6"));
            sb.AppendLine(string.Join(";", line));
          }

          File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
          MessageBox.Show("Данные успешно экспортированы.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
      }
      catch (Exception ex) {
        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void MiClear_Click(object sender, EventArgs e) {
      ResizeGrids((int)nudSize.Value);
      lblTime.Text = "Данные очищены.";
    }

    private void MiExit_Click(object sender, EventArgs e) {
      Close();
    }

    private string AskUrl() {
      using (Form dlg = new Form()) {
        dlg.Text = "Google Таблица";
        dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
        dlg.StartPosition = FormStartPosition.CenterParent;
        dlg.ClientSize = new Size(420, 105);
        dlg.MaximizeBox = false;
        dlg.MinimizeBox = false;

        Label lbl = new Label { Text = "Вставьте ссылку на Google Таблицу (N столбцов A + 1 столбец B):", Left = 12, Top = 12, AutoSize = true };
        TextBox txt = new TextBox { Left = 12, Top = 34, Width = 396 };
        Button ok = new Button { Text = "Загрузить", Left = 248, Top = 68, Width = 78, DialogResult = DialogResult.OK };
        Button cancel = new Button { Text = "Отмена", Left = 332, Top = 68, Width = 76, DialogResult = DialogResult.Cancel };

        dlg.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
        dlg.AcceptButton = ok;
        dlg.CancelButton = cancel;

        return dlg.ShowDialog(this) == DialogResult.OK ? txt.Text.Trim() : null;
      }
    }

    private static List<double[]> ParseTextMatrix(string[] lines) {
      List<double[]> result = new List<double[]>();
      foreach (string line in lines) {
        string[] parts = line.Split(new[] { ';', '\t', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        List<double> nums = new List<double>();
        foreach (string part in parts) {
          if (TryParseDouble(part, out double val)) nums.Add(val);
        }
        if (nums.Count >= 3) result.Add(nums.ToArray());
      }
      return result;
    }

    private static List<double[]> ReadXlsxMatrix(string path) {
      List<double[]> result = new List<double[]>();
      XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

      using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
      using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Read)) {
        List<string> shared = new List<string>();
        ZipArchiveEntry ssEntry = zip.GetEntry("xl/sharedStrings.xml");
        if (ssEntry != null) {
          using (Stream st = ssEntry.Open()) {
            XDocument doc = XDocument.Load(st);
            foreach (XElement si in doc.Descendants(ns + "si"))
              shared.Add(string.Concat(si.Descendants(ns + "t").Select(t => t.Value)));
          }
        }

        ZipArchiveEntry sheet = zip.GetEntry("xl/worksheets/sheet1.xml")
          ?? zip.Entries.FirstOrDefault(en => en.FullName.StartsWith("xl/worksheets/sheet") && en.FullName.EndsWith(".xml"));
        if (sheet == null) return result;

        using (Stream st = sheet.Open()) {
          XDocument doc = XDocument.Load(st);
          foreach (XElement row in doc.Descendants(ns + "row")) {
            List<double> nums = new List<double>();
            foreach (XElement c in row.Elements(ns + "c")) {
              string type = (string)c.Attribute("t");
              string text = null;
              if (type == "s") {
                string v = (string)c.Element(ns + "v");
                if (int.TryParse(v, out int idx) && idx >= 0 && idx < shared.Count) text = shared[idx];
              }
              else if (type == "inlineStr") {
                XElement isEl = c.Element(ns + "is");
                if (isEl != null) text = string.Concat(isEl.Descendants(ns + "t").Select(t => t.Value));
              }
              else {
                text = (string)c.Element(ns + "v");
              }
              if (TryParseDouble(text, out double d)) nums.Add(d);
            }
            if (nums.Count >= 3) result.Add(nums.ToArray());
          }
        }
      }
      return result;
    }

    private static bool TryParseDouble(string text, out double number) {
      number = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      text = text.Trim().Replace(',', '.');
      if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)) return false;
      return !double.IsNaN(number) && !double.IsInfinity(number);
    }
  }

  internal class SolveResult {
    public string Title { get; set; }
    public double[] VectorX { get; set; }
    public double ElapsedMs { get; set; }
  }
}