using System;
using System.Linq;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
namespace MyRes
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a <see cref="Frame">.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        Employee employee = new Employee();
        public MainPage()
        {
            InitializeComponent();
        }
        public void SubmitNewRequest(object sender, RoutedEventArgs e)
        {
            int quantity = int.Parse(QuantityTextBox.Text);
            object foodType = ChickenRadio.IsChecked == true ? new ChickenOrder(quantity) : new EggOrder(quantity);
            var result = employee.NewRequest(quantity, foodType);

            string inspection = employee.Inspect(result);

            if (result is EggOrder)
            {
                EggQualityText.Text = inspection;

                bool parsed = int.TryParse(inspection, out int qualityValue);
                string status;

                if (!parsed)
                {
                    status = "Качество не проверено";
                }
                else if (qualityValue > 25)
                {
                    status = "Хорошее";
                }
                else
                {
                    status = "Тухлое";
                }

                ResultsTextBox.Text += $"Яйцо заказано. Качество: {status}" + Environment.NewLine;
            }

            else
            {
                EggQualityText.Text = "";
                ResultsTextBox.Text += "Курица заказана. Проверка не требуется." + Environment.NewLine;
            }

            QuantityTextBox.Text = "";
            ChickenRadio.IsChecked = false;
            EggRadio.IsChecked = false;
        }



        public void CopyPreviousRequest(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = employee.CopyRequest();
                if(result is EggOrder)
                {
                    ResultsTextBox.Text += "Яйцо заказано. Качество: " +  employee.Inspect(result) + "\n";
                }
                else
                {
                    EggQualityText.Text = "";
                    ResultsTextBox.Text += "Курица заказана. Проверка не требуется." + Environment.NewLine;
                }
              
            }
            catch (Exception ex)
            {
                ResultsTextBox.Text += $"Ошибка: {ex.Message}" + "\n";
            }
        }
        public void PrepareFood(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = employee.PrepareFood(employee._CurrentFood);
                ResultsTextBox.Text += result + "\n";
            }
            catch (Exception ex)
            {
                ResultsTextBox.Text += $"Ошибка: {ex.Message}" + "\n";
            }
        }
        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            string digitsOnly = string.Concat(textBox.Text.Where(char.IsDigit));

            if (textBox.Text != digitsOnly)
            {
                int cursorPos = textBox.SelectionStart;
                textBox.Text = digitsOnly;
                textBox.SelectionStart = Math.Min(cursorPos, digitsOnly.Length);
            }
        }

    }

}
