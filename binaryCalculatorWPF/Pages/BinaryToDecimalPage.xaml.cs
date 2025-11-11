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

using ConversionLogicLibrary;

namespace binaryCalculatorWPF
{
    public partial class BinaryToDecimalPage : Page
    {
        public List<char> inputDigits = new List<char>();
        public List<char> outputDigits = new List<char>();

        public BinaryToDecimalPage()
        {
            InitializeComponent();            
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();// Focus the page to capture input immediately
            for (int i = 0; i < 16; i++)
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
            for (int j = 0; j < 5; j++)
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



        private void BinaryInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            char input = e.Text[0];
            if (input!='0'&&input!='1')
            {
                //e.Handled = true;
                MessageBox.Show("You can only enter 0 or 1.");
                return;
            }

            inputDigits.Add(input);
            if(inputDigits.Count > 16)
            {
                return;
            }

            int emptySlots = 16-inputDigits.Count;
            for (int i = 0; i < 16; i++)
            {
                var border = (Border)InputGrid.Children[i];
                var label = (Label)border.Child;
                if (i<emptySlots)
                {
                    label.Content = "";
                }
                else
                {
                    label.Content = inputDigits[i-emptySlots].ToString();
                }
            }
        }


        private List<char> BinaryInput_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            List<char> pastedData = e.DataObject.GetData(DataFormats.Text).ToString().ToList();
            bool allAreZeroOrOne = pastedData.All(c => c == '0' || c == '1');

            if (!allAreZeroOrOne)
            {
                e.CancelCommand();
            }
            return pastedData;
        }

        private void ConvertFromBinaryToDecimalOnClick(object sender, RoutedEventArgs e)
        {
            List<char> result = Converter.BinaryToDecimal(String.Join(String.Empty, inputDigits)).ToString().ToList();
            int emptySlots = 5 - result.Count;
            for (int i = 0; i < 5; i++)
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
                    outputDigits.Add(result[i - emptySlots]);
                }
            }
        }

        private void SaveToClipboard_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(String.Join(String.Empty, outputDigits));
        }

        private void Paste_Click(object sender, MouseButtonEventHandler e)
        {
            inputDigits = BinaryInput_Pasting(sender, e);
        }
        private void DeleteInput_Click(object sender, RoutedEventArgs e)
        {

        }
        private void History_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
