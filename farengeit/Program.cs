using System;
using System.Drawing;
using System.Windows.Forms;

namespace TemperatureConverter
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Создаём форму
            Form form = new Form()
            {
                Text = "Конвертер температур",
                ClientSize = new Size(350, 250),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            // Поля
            TextBox textBoxInput = new TextBox() { Location = new Point(30, 20), Width = 280 };
            ComboBox comboBoxFrom = new ComboBox() { Location = new Point(30, 60), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            ComboBox comboBoxTo = new ComboBox() { Location = new Point(180, 60), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            Button buttonConvert = new Button() { Text = "Конвертировать", Location = new Point(100, 110), Width = 130 };
            Label labelResult = new Label() { Location = new Point(30, 160), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };

            // Добавление шкал
            string[] scales = { "Цельсий (°C)", "Фаренгейт (°F)", "Кельвин (K)" };
            comboBoxFrom.Items.AddRange(scales);
            comboBoxTo.Items.AddRange(scales);
            comboBoxFrom.SelectedIndex = 0;
            comboBoxTo.SelectedIndex = 1;

            // Обработка нажатия кнопки
            buttonConvert.Click += (sender, e) =>
            {
                if (double.TryParse(textBoxInput.Text, out double inputTemp))
                {
                    string from = comboBoxFrom.SelectedItem.ToString();
                    string to = comboBoxTo.SelectedItem.ToString();

                    double celsius;

                    // В Цельсии
                    if (from.Contains("Цельсий")) celsius = inputTemp;
                    else if (from.Contains("Фаренгейт")) celsius = (inputTemp - 32) * 5 / 9;
                    else if (from.Contains("Кельвин")) celsius = inputTemp - 273.15;
                    else return;

                    double result;

                    // Из Цельсия в целевую
                    if (to.Contains("Цельсий")) result = celsius;
                    else if (to.Contains("Фаренгейт")) result = (celsius * 9 / 5) + 32;
                    else if (to.Contains("Кельвин")) result = celsius + 273.15;
                    else return;

                    string fromUnit = GetUnit(from);
                    string toUnit = GetUnit(to);

                    labelResult.Text = $"{inputTemp} {fromUnit} = {Math.Round(result, 2)} {toUnit}";
                }
                else
                {
                    MessageBox.Show("Введите корректное число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            // Добавление элементов на форму
            form.Controls.Add(textBoxInput);
            form.Controls.Add(comboBoxFrom);
            form.Controls.Add(comboBoxTo);
            form.Controls.Add(buttonConvert);
            form.Controls.Add(labelResult);

            Application.Run(form);
        }

        static string GetUnit(string scale)
        {
            if (scale.Contains("Цельсий")) return "°C";
            if (scale.Contains("Фаренгейт")) return "°F";
            if (scale.Contains("Кельвин")) return "K";
            return "";
        }
    }
}
