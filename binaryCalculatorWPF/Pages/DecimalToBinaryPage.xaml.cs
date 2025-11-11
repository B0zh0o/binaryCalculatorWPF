using ConversionLogicLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace binaryCalculatorWPF.Pages
{
    /// <summary>
    /// Interaction logic for DecimalToBinaryPage.xaml
    /// </summary>
    public partial class DecimalToBinaryPage : Page
    {
        public List<char> inputDigits = new List<char>();
        public DecimalToBinaryPage()
        {
            InitializeComponent();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();// Focus the page to capture input immediately
            for (int i = 0; i < 5; i++)
            {
                var inputLabel = new Label //Not TextBlock because it doesn't center the right way
                {
                    Content = "",
                    Width = 40,
                    Height = 40,
                    Background = (Brush)new BrushConverter().ConvertFromString("#242442"),
                    Foreground = (Brush)new BrushConverter().ConvertFromString("#FFD500"),
                    FontFamily = new FontFamily("Courier New"),
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    FontSize = 20,
                    Padding = new Thickness(0),
                    Margin = new Thickness(0)
                };

                var inputBorder = new Border()
                {
                    BorderBrush = (Brush)new BrushConverter().ConvertFromString("#FFD500"),
                    BorderThickness = new Thickness(2),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = inputLabel
                };
                InputGrid.Children.Add(inputBorder);
            }
            for (int j = 0; j < 16; j++)
            {
                var outputLabel = new Label
                {
                    Content = "",
                    Width = 40,
                    Height = 40,
                    Background = (Brush)new BrushConverter().ConvertFromString("#242442"),
                    Foreground = (Brush)new BrushConverter().ConvertFromString("#FFD500"),
                    FontFamily = new FontFamily("Courier New"),
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    FontSize = 20,
                    Padding = new Thickness(0),
                    Margin = new Thickness(0)
                };

                var outputBorder = new Border()
                {
                    BorderBrush = (Brush)new BrushConverter().ConvertFromString("#665607"),
                    BorderThickness = new Thickness(2),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = outputLabel
                };
                OutputGrid.Children.Add(outputBorder);
            }
        }

        private void Skull_Click(object sender, MouseButtonEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.GoToMainPage();
        }

        private void DecimalInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            char input = e.Text[0];
            if ((int)input < 48 || (int)input > 57)
            {
                //e.Handled = true;
                MessageBox.Show("You can only enter numbers.");
                return;
            }

            inputDigits.Add(input);
            if (inputDigits.Count > 5)
            {
                return;
            }

            int emptySlots = 5 - inputDigits.Count;
            for (int i = 0; i < 5; i++)
            {
                var border = (Border)InputGrid.Children[i];
                var label = (Label)border.Child;
                if (i < emptySlots)
                {
                    label.Content = "";
                }
                else
                {
                    label.Content = inputDigits[i - emptySlots].ToString();
                }
            }
        }
        private void ConvertFromDecimalToBinaryOnClick(object sender, RoutedEventArgs e)
        {
            List<char> result = Converter.DecimalToBinary(String.Join(String.Empty, inputDigits)).ToString().ToList();
            int emptySlots = 16 - result.Count;
            for (int i = 0; i < 16; i++)
            {
                var border = (Border)OutputGrid.Children[i];
                var label = (Label)border.Child;
                if (i < emptySlots)
                {
                    label.Content = "";

                }
                else
                {
                    label.Content = result[i - emptySlots].ToString();
                    border.BorderBrush = (Brush)new BrushConverter().ConvertFromString("#FFD500");
                }
            }   
        }
    }
}
