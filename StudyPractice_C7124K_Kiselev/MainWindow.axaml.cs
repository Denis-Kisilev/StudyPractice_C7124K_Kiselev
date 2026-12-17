using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Globalization;
using System;
using System.IO;

namespace StudyPractice_C7124K_Kiselev;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        string? shipName = InputName.Text;
        string? tonnageText = InputTonnage.Text;
        string? crewText = InputCrew.Text;

        if (string.IsNullOrWhiteSpace(shipName) ||
            string.IsNullOrWhiteSpace(tonnageText) ||
            string.IsNullOrWhiteSpace(crewText))
        {
            ShowError("Заполните все поля ввода!");
            return;
        }

        tonnageText = tonnageText.Replace(',', '.');
        if (!double.TryParse(tonnageText, NumberStyles.Any, CultureInfo.InvariantCulture, out double tonnage))
        {
            ShowError("Тоннаж должен быть корректным числом!");
            return;
        }

        if (!int.TryParse(crewText.Trim(), out int crew))
        {
            ShowError("Численность экипажа должна быть целым числом!");
            return;
        }

        if (tonnage <= 0)
        {
            ShowError("Тоннаж судна должен быть строго больше 0!");
            return;
        }

        if (crew <= 0)
        {
            ShowError("Численность экипажа должна быть строго больше 0!");
            return;
        }

        string shipClass;
        int normCrew;
        if (tonnage < 1000)
        {
            shipClass = "Малотоннажное судно (до 1 000 т)";
            normCrew = 10;
        }
        else if (tonnage <= 10000)
        {
            shipClass = "Среднетоннажное судно (1 000 – 10 000 т)";
            normCrew = 25;
        }
        else
        {
            shipClass = "Крупнотоннажное судно (свыше 10 000 т)";
            normCrew = 45;
        }

        string output = $"Судно «{shipName.Trim()}»:\n";

        if (RadioTonnagePerCrew.IsChecked == true)
        {
            double perCrew = tonnage / crew;
            output += $"Тоннаж на 1 члена экипажа: {perCrew:F2} т/чел.";
        }
        else if (RadioShipClass.IsChecked == true)
        {
            output += $"Класс судна: {shipClass}.";
        }
        else if (RadioStaffing.IsChecked == true)
        {
            if (crew < normCrew)
                output += $"Недоукомплектование (не хватает {normCrew - crew} чел. до нормы).";
            else if (crew == normCrew)
                output += "Экипаж укомплектован строго по норме.";
            else
                output += $"Полная укомплектованность (сверх нормы на {crew - normCrew} чел.).";
        }

        if (CheckShowNorm.IsChecked == true)
        {
            output += $"\nСправочно: норма экипажа для данного класса — {normCrew} чел.";
        }

        ResultText.Foreground = Brushes.Green;
        ResultText.Text = output;
    
    }

    private void ShowError(string message)
    {
        ResultText.Foreground = Brushes.Red;
        ResultText.Text = $"Ошибка: {message}";
    }
    private void MenuClear_Click(object? sender, RoutedEventArgs e)
    {
        InputName.Text = string.Empty;
        InputTonnage.Text = string.Empty;
        InputCrew.Text = string.Empty;
        RadioTonnagePerCrew.IsChecked = true;
        CheckShowNorm.IsChecked = false;
        ResultText.Foreground = Brushes.Blue;
        ResultText.Text = "Поля очищены. Введите новые данные.";
    }

    private void ToggleToolBar_Click(object? sender, RoutedEventArgs e)
    {
        ToolBarPanel.IsVisible = !ToolBarPanel.IsVisible;
    }

    private void MenuExit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void MenuSettings_Click(object? sender, RoutedEventArgs e)
    {
        var settingsWin = new SettingsWindow();
        await settingsWin.ShowDialog(this);

        if (settingsWin.IsApplied)
        {
            ApplyWindowSettings(settingsWin.SelectedWidth, settingsWin.SelectedBgColor);
            SaveSettingsToFile(settingsWin.SelectedWidth, settingsWin.SelectedBgColor);
        }
    }

    private void ApplyWindowSettings(int width, string colorName)
    {
        this.Width = width;
        this.Background = colorName == "LightGray" ? Brushes.LightGray : Brushes.White;
    }

    private void SaveSettingsToFile(int width, string colorName)
    {
        try
        {
            using var writer = new StreamWriter("settings.txt", append: false);
            writer.WriteLine($"{width};{colorName}");
        }
        catch (Exception ex)
        {
            ShowError($"Ошибка сохранения настроек: {ex.Message}");
        }
    }

    private void LoadSettingsFromFile()
    {
        if (!File.Exists("settings.txt")) return;
        try
        {
            using var reader = new StreamReader("settings.txt");
            string? line = reader.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(';');
                if (parts.Length == 2 && int.TryParse(parts[0], out int w))
                {
                    ApplyWindowSettings(w, parts[1]);
                }
            }
        }
        catch { }
    }
    private async void MenuAbout_Click(object? sender, RoutedEventArgs e)
    {
        var aboutWin = new AboutWindow();
        await aboutWin.ShowDialog(this);
    }
}
