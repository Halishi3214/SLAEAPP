using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using Slae;

namespace SlaeGUI;

public partial class MainWindow : Window
{
    private TextBox[,] matrixCells;
    private TextBox[] vectorCells;
    private string fullReportForFile = "";
    
    private bool isLargeFile = false;
    private LinearSystem? currentSystem = null;

    public MainWindow()
    {
        InitializeComponent();

        txtN.TextChanged += (s, e) => {
            if (int.TryParse(txtN.Text, out int n) && (n >= 2 && n <= 10 || (isLargeFile && currentSystem != null && n == currentSystem.N))) 
            {
                txtN.Classes.Remove("error");
                ClearError("Помилка: N має бути від 2 до 10.");
            }
            else 
            {
                txtN.Classes.Add("error");
                ShowError("Помилка: N має бути від 2 до 10.");
            }
        };

        txtEps.TextChanged += (s, e) => {
            string val = txtEps.Text?.Replace(',', '.') ?? "";
            if (double.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double eps) 
                && eps >= 1e-15 && eps <= 1e-1)
            {
                txtEps.Classes.Remove("error");
                ClearError("Помилка: Eps має бути від 1e-15 до 1e-1.");
            }
            else
            {
                txtEps.Classes.Add("error");
                ShowError("Помилка: Eps має бути від 1e-15 до 1e-1.");
            }
        };

        txtMaxSteps.TextChanged += (s, e) => {
            if (int.TryParse(txtMaxSteps.Text, out int m) && m >= 1 && m <= 100000) 
            {
                txtMaxSteps.Classes.Remove("error");
                ClearError("Помилка: MaxIter має бути від 1 до 100 000.");
            }
            else 
            {
                txtMaxSteps.Classes.Add("error");
                ShowError("Помилка: MaxIter має бути від 1 до 100 000.");
            }
        };

        BuildGrid(3);
    }

    private void ShowError(string message)
    {
        textStatus.Foreground = Brushes.Red;
        textStatus.Text = message;
    }

    private void ShowSuccess(string message)
    {
        textStatus.Foreground = Brushes.Green;
        textStatus.Text = message;
    }

    private void ClearError(string expectedMessage)
    {
        if (textStatus.Text == expectedMessage)
        {
            textStatus.Text = "";
        }
    }

    private void AttachValidation(TextBox tb)
    {
        tb.TextChanged += (s, e) => {
            string val = tb.Text?.Replace(',', '.') ?? "";
            if (double.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out _))
            {
                tb.Classes.Remove("error");
                ClearError("Помилка: Некоректне значення у матриці!");
            }
            else
            {
                tb.Classes.Add("error");
                ShowError("Помилка: Некоректне значення у матриці!");
            }
        };
    }

    private void BuildGrid(int n, bool showPreviewDots = false)
    {
        matrixGrid.RowDefinitions.Clear();
        matrixGrid.ColumnDefinitions.Clear();
        matrixGrid.Children.Clear();
        
        textStatus.Text = "";
        graphBorder.IsVisible = false;

        matrixCells = new TextBox[n, n];
        vectorCells = new TextBox[n];

        for (int i = 0; i < n; i++) 
        {
            matrixGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }
        for (int j = 0; j < n * 2 + 1; j++) 
        {
            matrixGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        }

        for (int i = 0; i < n; i++) 
        {
            for (int j = 0; j < n; j++) 
            {
                TextBox txt = new TextBox();
                txt.Width = 55;
                txt.MinWidth = 0; 
                txt.Margin = new Avalonia.Thickness(2, 3);
                txt.Text = "0";
                txt.TextAlignment = TextAlignment.Center;
                AttachValidation(txt);
                
                Grid.SetRow(txt, i); 
                Grid.SetColumn(txt, j * 2);
                matrixGrid.Children.Add(txt);
                matrixCells[i, j] = txt;

                TextBlock lbl = new TextBlock();
                if (j == n - 1) 
                {
                    lbl.Text = $"x{j + 1} =";
                }
                else 
                {
                    lbl.Text = $"x{j + 1} +";
                }
                lbl.VerticalAlignment = VerticalAlignment.Center;
                lbl.Margin = new Avalonia.Thickness(3, 0, 8, 0);
                
                Grid.SetRow(lbl, i); 
                Grid.SetColumn(lbl, j * 2 + 1);
                matrixGrid.Children.Add(lbl);
            }
            
            TextBox txtB = new TextBox();
            txtB.Width = 65;
            txtB.MinWidth = 0; 
            txtB.Margin = new Avalonia.Thickness(5, 3, 2, 3); 
            txtB.Text = "0";
            txtB.Background = Brushes.WhiteSmoke;
            txtB.TextAlignment = TextAlignment.Center;
            AttachValidation(txtB);
            
            Grid.SetRow(txtB, i); 
            Grid.SetColumn(txtB, n * 2);
            matrixGrid.Children.Add(txtB);
            vectorCells[i] = txtB;
        }

        if (showPreviewDots)
        {
            matrixGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            for (int j = 0; j < n; j++)
            {
                TextBlock vDots = new TextBlock { Text = "⋮", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, FontSize = 16, FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(0, 5) };
                Grid.SetRow(vDots, n); 
                Grid.SetColumn(vDots, j * 2);
                matrixGrid.Children.Add(vDots);
            }
            
            TextBlock vDotsB = new TextBlock { Text = "⋮", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, FontSize = 16, FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(0, 5) };
            Grid.SetRow(vDotsB, n); 
            Grid.SetColumn(vDotsB, n * 2);
            matrixGrid.Children.Add(vDotsB);

            matrixGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            for (int i = 0; i < n; i++)
            {
                TextBlock hDots = new TextBlock { Text = "...", VerticalAlignment = VerticalAlignment.Center, FontSize = 16, FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(10, 0) };
                Grid.SetRow(hDots, i); 
                Grid.SetColumn(hDots, n * 2 + 1);
                matrixGrid.Children.Add(hDots);
            }
            
            TextBlock dDots = new TextBlock { Text = "⋱", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 16, FontWeight = FontWeight.Bold, Margin = new Avalonia.Thickness(10, 5) };
            Grid.SetRow(dDots, n); 
            Grid.SetColumn(dDots, n * 2 + 1);
            matrixGrid.Children.Add(dDots);
        }
    }

    private void BtnBuild_Click(object? sender, RoutedEventArgs e) 
    {
        if (int.TryParse(txtN.Text, out int n) && n >= 2 && n <= 10) 
        {
            isLargeFile = false;
            currentSystem = null;
            txtLoadedFileInfo.Text = "";
            txtN.Classes.Remove("error");
            ClearError("Помилка: N має бути від 2 до 10.");
            BuildGrid(n);
        }
        else 
        {
            ShowError("Помилка: N має бути від 2 до 10.");
        }
    }

    // Основна логіка взаємодії користувача з програмою
    private void BtnSolve_Click(object? sender, RoutedEventArgs e) 
    {
        textStatus.Text = "";
        graphBorder.IsVisible = false;
        LinearSystem system;
        
        if (isLargeFile == true && currentSystem != null) 
        {
            system = currentSystem;
        } 
        else 
        {
            if (int.TryParse(txtN.Text, out int n) == false || n < 2 || n > 10) 
            {
                ShowError("Помилка: N має бути від 2 до 10.");
                return;
            }
            
            system = new LinearSystem(n);
            try 
            {
                for (int i = 0; i < n; i++) 
                {
                    for (int j = 0; j < n; j++) 
                    {
                        string textVal = matrixCells[i, j].Text?.Replace(",", ".") ?? "0";
                        if (!double.TryParse(textVal, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double val)) val = 0;
                        system.SetMatrix(i, j, val);
                    }
                    string textB = vectorCells[i].Text?.Replace(",", ".") ?? "0";
                    if (!double.TryParse(textB, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double valB)) valB = 0;
                    system.SetVector(i, valB);
                }
            } 
            catch 
            {
                ShowError("Помилка: Введіть коректні значення у матрицю."); 
                return; 
            }
        }
        
        string epsStr = txtEps.Text?.Replace(",", ".") ?? "";
        if (!double.TryParse(epsStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double eps) || eps < 1e-15 || eps > 1e-1)
        {
            ShowError("Помилка: Eps має бути від 1e-15 до 1e-1.");
            return;
        }

        if (!int.TryParse(txtMaxSteps.Text, out int maxSteps) || maxSteps < 1 || maxSteps > 100000)
        {
            ShowError("Помилка: MaxIter має бути від 1 до 100 000.");
            return;
        }

        ComboBoxItem selectedItem = (ComboBoxItem)comboMethod.SelectedItem!;
        string method = selectedItem.Content!.ToString()!;
        
        MatrixChecker mChecker = new MatrixChecker();

        if (method != "Найшвидший спуск")
        {
            if (system.N != 2)
            {
                if (mChecker.CheckDiagonalDominance(system) == false)
                {
                    ShowError("Відсутня діагональна перевага."); 
                    return;
                }
            }
        }
        
        if (method == "Найшвидший спуск")
        {
            if (system.N != 2)
            {
                if (mChecker.CheckSymmetry(system) == false)
                {
                    ShowError("Матриця не симетрична."); 
                    return;
                }
            }
        }

        Result res = new Result();
        // Обчислюємо систему вибраним методом
        if (method == "Метод Якобі")
        {
            JacobiMethod jacobi = new JacobiMethod();
            res = jacobi.Solve(system, eps, maxSteps);
        }
        else if (method == "Метод Зейделя")
        {
            SeidelMethod seidel = new SeidelMethod();
            res = seidel.Solve(system, eps, maxSteps);
        }
        else if (method == "Найшвидший спуск")
        {
            GradientMethod grad = new GradientMethod();
            res = grad.Solve(system, eps, maxSteps);
        }

        if (res.Success == true) 
        {
            txtStats.Text = "Метод: " + method + "  Розмірність: " + system.N + "x" + system.N + "\nЧас: " + res.Time + " мс  Ітерацій: " + res.Iterations;
            
            string rootsUI = "";
            string rootsFull = "";
            
            for (int i = 0; i < system.N; i++) 
            {
                string row = "x" + (i + 1) + " = " + Math.Round(res.Answers[i], 6).ToString() + "\n";
                rootsFull = rootsFull + row;
                if (i < 20) 
                {
                    rootsUI = rootsUI + row + "\n";
                }
            }
            
            if (system.N > 20) 
            {
                txtRoots.Text = rootsUI + "... (інші у файлі)";
            }
            else 
            {
                txtRoots.Text = rootsUI;
            }

            string errUI = "";
            string errFull = "";
            SolutionChecker solChecker = new SolutionChecker();
            double[] errors = solChecker.CalculateErrors(system, res);
            
            for (int i = 0; i < system.N; i++) 
            {
                string eq = "Рівняння " + (i + 1) + ": ";
                double sum = 0;
                
                for (int j = 0; j < system.N; j++) 
                {
                    sum = sum + system.Matrix[i, j] * res.Answers[j];
                    if (system.N <= 5) 
                    {
                        eq = eq + "(" + system.Matrix[i, j] + ")*(" + Math.Round(res.Answers[j], 3) + ") ";
                        if (j != system.N - 1) 
                        {
                            eq = eq + "+ ";
                        }
                    }
                }
                
                string resultLine = "\nСума: " + Math.Round(sum, 6) + "  Очікувалось: " + system.Vector[i] + "  Похибка: " + errors[i].ToString("E2") + "\n\n";
                errFull = errFull + eq + resultLine;
                
                if (i < 10) 
                {
                    errUI = errUI + eq + resultLine;
                }
            }
            
            if (system.N > 10) 
            {
                txtErrors.Text = errUI + "... (решта у файлі)";
            }
            else 
            {
                txtErrors.Text = errUI;
            }

            fullReportForFile = txtStats.Text + "\n\nКорені:\n" + rootsFull + "\n\nПеревірка:\n" + errFull;
            panelResultOverlay.IsVisible = true;
        } 
        else 
        {
            if (system.N == 2)
            {
                double a1 = system.Matrix[0, 0], b1 = system.Matrix[0, 1], c1 = system.Vector[0];
                double a2 = system.Matrix[1, 0], b2 = system.Matrix[1, 1], c2 = system.Vector[1];
                double det = a1 * b2 - a2 * b1;

                if (Math.Abs(det) > 1e-9)
                {
                    double exactX = (c1 * b2 - c2 * b1) / det;
                    double exactY = (a1 * c2 - a2 * c1) / det;

                    txtStats.Text = "Увага: Ітераційний метод не зійшовся!\nАле знайдено точний аналітичний розв'язок.";
                    txtRoots.Text = $"x1 = {Math.Round(exactX, 6)}\nx2 = {Math.Round(exactY, 6)}";
                    txtErrors.Text = "-";
                    
                    fullReportForFile = txtStats.Text + "\n\nКорені (аналітично):\n" + txtRoots.Text;
                    panelResultOverlay.IsVisible = true;
                    
                    graphBorder.IsVisible = true;
                    GraphDrawer drawer = new GraphDrawer(graphCanvas);
                    drawer.Clear();
                    drawer.DrawAxes();
                    drawer.DrawSystem(system);
                }
                else
                {
                    ShowError("Алгоритм не зійшовся. Визначник = 0 (рішень немає або безліч).");
                    graphBorder.IsVisible = false;
                }
            }
            else
            {
                ShowError("Алгоритм не зійшовся: " + res.Info);
                graphBorder.IsVisible = false;
            }
        }

        if (system.N == 2 && panelResultOverlay.IsVisible) 
        {
            graphBorder.IsVisible = true;
            GraphDrawer drawer = new GraphDrawer(graphCanvas);
            drawer.DrawSystem(system);
        }
        else
        {
            graphBorder.IsVisible = false;
        }
    }

    private async void BtnLoad_Click(object? sender, RoutedEventArgs e) 
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var storage = topLevel.StorageProvider;
        var options = new FilePickerOpenOptions();
        options.Title = "Відкрити матрицю";
        
        var files = await storage.OpenFilePickerAsync(options);
        
        if (files.Count > 0) 
        {
            try 
            {
                string path = files[0].Path.LocalPath;
                FileHandler handler = new FileHandler();
                LinearSystem system = handler.LoadFromFile(path);
                
                currentSystem = system;
                isLargeFile = system.N > 10;
                txtN.Text = system.N.ToString();
                
                if (isLargeFile) 
                {
                    BuildGrid(10, true);
                    
                    for (int i = 0; i < 10; i++) 
                    {
                        for (int j = 0; j < 10; j++) 
                        {
                            matrixCells[i, j].Text = system.Matrix[i, j].ToString(System.Globalization.CultureInfo.InvariantCulture);
                            matrixCells[i, j].IsReadOnly = true;
                        }
                        vectorCells[i].Text = system.Vector[i].ToString(System.Globalization.CultureInfo.InvariantCulture);
                        vectorCells[i].IsReadOnly = true;
                    }

                    txtLoadedFileInfo.Text = "Файл: " + files[0].Name + " (" + system.N + "x" + system.N + ")";
                    ShowSuccess("Файл матриці завантажено (прев'ю).");
                } 
                else 
                {
                    BuildGrid(system.N);
                    for (int i = 0; i < system.N; i++) 
                    {
                        for (int j = 0; j < system.N; j++) 
                        {
                            matrixCells[i, j].Text = system.Matrix[i, j].ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        vectorCells[i].Text = system.Vector[i].ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }
                    txtLoadedFileInfo.Text = "Файл: " + files[0].Name;
                    ShowSuccess("Файл матриці завантажено.");
                }
            } 
            catch (Exception ex) 
            { 
                ShowError("Помилка файлу: " + ex.Message); 
            }
        }
    }

    private async void BtnSave_Click(object? sender, RoutedEventArgs e) 
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var storage = topLevel.StorageProvider;
        var options = new FilePickerSaveOptions();
        options.Title = "Зберегти звіт";
        options.DefaultExtension = ".txt";
        
        var file = await storage.SaveFilePickerAsync(options);
        
        if (file != null) 
        {
            string path = file.Path.LocalPath;
            await File.WriteAllTextAsync(path, fullReportForFile);
            panelResultOverlay.IsVisible = false;
            ShowSuccess("Звіт успішно збережено.");
        }
    }

    private void BtnCloseResult_Click(object? sender, RoutedEventArgs e)
    {
        panelResultOverlay.IsVisible = false;
    }
}