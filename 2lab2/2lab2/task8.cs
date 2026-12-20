using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2lab2 {
  public partial class task8 : Form {
    public task8() {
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
        dgvA.Columns[col].Width = 56;
        dgvA.Columns[col].SortMode = DataGridViewColumnSortMode.NotSortable;
      }
      dgvA.Rows.Add(size);
      for (int row = 0; row < size; row++) {
        dgvA.Rows[row].HeaderCell.Value = (row + 1).ToString();
      }

      dgvB.Columns.Clear();
      dgvB.Rows.Clear();
      dgvB.Columns.Add("colB", "B");
      dgvB.Columns[0].Width = 80;
      dgvB.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
      dgvB.Rows.Add(size);

      dgvX0.Columns.Clear();
      dgvX0.Rows.Clear();
      dgvX0.Columns.Add("colX0", "X0");
      dgvX0.Columns[0].Width = 80;
      dgvX0.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
      dgvX0.Rows.Add(size);
      for (int row = 0; row < size; row++) {
        dgvX0.Rows[row].Cells[0].Value = "0";
      }

      dgvX.Columns.Clear();
      dgvX.Rows.Clear();
    }

    private async void MiCalc_Click(object sender, EventArgs e) {
      try {
        if (!TryParseDouble(txtEps.Text, out double eps) || eps <= 0)
          throw new Exception("Точность 'e' должна быть положительным числом.");
        if (!TryParseDouble(txtStep.Text, out double initialStep) || initialStep <= 0)
          throw new Exception("Начальный шаг 'h' должен быть положительным числом.");

        int size = (int)nudSize.Value;
        double[,] matrixA = ReadMatrixA(size);
        double[] vectorB = ReadVector(dgvB, size, "B");
        double[] startX = ReadVector(dgvX0, size, "X0");

        miCalc.Enabled = false;
        lblResult.Text = "Выполняется покоординатный спуск...";

        DescentResult result = await Task.Run(() => RunCoordinateDescent(matrixA, vectorB, startX, eps, initialStep));

        dgvX.Columns.Clear();
        dgvX.Rows.Clear();
        dgvX.Columns.Add("colIdx", "X");
        dgvX.Columns[0].Width = 48;
        dgvX.Columns.Add("colVal", "Значение");
        dgvX.Columns[1].Width = 120;

        for (int row = 0; row < size; row++) {
          dgvX.Rows.Add($"x{row + 1}", result.MinPoint[row].ToString("F6"));
        }

        lblResult.Text =
          $"Минимум функции: f(X_min) = {result.MinValue:F6}\r\n" +
          $"Итераций: {result.Iterations}   |   Время выполнения: {result.ElapsedMs:F3} мс";
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка расчёта", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        lblResult.Text = "Ошибка при расчёте. Проверьте входные данные.";
      }
      finally {
        miCalc.Enabled = true;
      }
    }

    private static DescentResult RunCoordinateDescent(double[,] a, double[] b, double[] startX, double eps, double step) {
      Stopwatch sw = Stopwatch.StartNew();
      int n = startX.Length;
      double[] x = (double[])startX.Clone();
      double currentVal = EvalQuadratic(a, b, x);
      int iterations = 0;
      const int maxIterations = 200000;

      while (step > eps && iterations < maxIterations) {
        bool improved = false;

        for (int coord = 0; coord < n; coord++) {
          iterations++;
          double original = x[coord];

          x[coord] = original + step;
          double valPlus = EvalQuadratic(a, b, x);
          if (valPlus < currentVal) {
            currentVal = valPlus;
            improved = true;
            continue;
          }

          x[coord] = original - step;
          double valMinus = EvalQuadratic(a, b, x);
          if (valMinus < currentVal) {
            currentVal = valMinus;
            improved = true;
            continue;
          }

          x[coord] = original;
        }

        if (!improved) {
          step /= 2.0;
        }
      }

      sw.Stop();
      return new DescentResult {
        MinPoint = x,
        MinValue = currentVal,
        Iterations = iterations,
        ElapsedMs = sw.Elapsed.TotalMilliseconds
      };
    }

    private static double EvalQuadratic(double[,] a, double[] b, double[] x) {
      int n = x.Length;
      double quadPart = 0.0;
      double linearPart = 0.0;

      for (int row = 0; row < n; row++) {
        linearPart += b[row] * x[row];
        double rowDot = 0.0;
        for (int col = 0; col < n; col++) {
          rowDot += a[row, col] * x[col];
        }
        quadPart += x[row] * rowDot;
      }

      return 0.5 * quadPart + linearPart;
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

    private double[] ReadVector(DataGridView grid, int size, string name) {
      double[] vector = new double[size];
      for (int row = 0; row < size; row++) {
        string text = grid.Rows[row].Cells[0].Value?.ToString();
        if (!TryParseDouble(text, out double val))
          throw new Exception($"Некорректное значение в векторе {name} [{row + 1}].");
        vector[row] = val;
      }
      return vector;
    }

    private void MiGen_Click(object sender, EventArgs e) {
      int size = (int)nudSize.Value;
      Random rnd = new Random();
      double[,] matrix = new double[size, size];

      for (int row = 0; row < size; row++) {
        for (int col = row + 1; col < size; col++) {
          int val = rnd.Next(-5, 6);
          matrix[row, col] = val;
          matrix[col, row] = val;
        }
      }

      for (int row = 0; row < size; row++) {
        double offDiagSum = 0;
        for (int col = 0; col < size; col++) {
          if (row != col) offDiagSum += Math.Abs(matrix[row, col]);
        }
        matrix[row, row] = offDiagSum + rnd.Next(2, 8);
      }

      for (int row = 0; row < size; row++) {
        for (int col = 0; col < size; col++) {
          dgvA.Rows[row].Cells[col].Value = matrix[row, col].ToString("G");
        }
        dgvB.Rows[row].Cells[0].Value = rnd.Next(-15, 16).ToString();
        dgvX0.Rows[row].Cells[0].Value = "0";
      }
    }

    private void MiClear_Click(object sender, EventArgs e) {
      ResizeGrids((int)nudSize.Value);
      lblResult.Text = "Данные очищены.";
    }

    private void MiExit_Click(object sender, EventArgs e) {
      Close();
    }

    private static bool TryParseDouble(string text, out double number) {
      number = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      text = text.Trim().Replace(',', '.');
      if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)) return false;
      return !double.IsNaN(number) && !double.IsInfinity(number);
    }
  }

  internal class DescentResult {
    public double[] MinPoint { get; set; }
    public double MinValue { get; set; }
    public int Iterations { get; set; }
    public double ElapsedMs { get; set; }
  }
}