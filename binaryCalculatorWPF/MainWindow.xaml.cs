using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using binaryCalculatorWPF.Pages;

namespace binaryCalculatorWPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : NavigationWindow
{
    private MainPage mainPage;
    private BinaryToDecimalPage binaryToDecimalPage;
    private DecimalToBinaryPage decimalToBinaryPage = new DecimalToBinaryPage();

    public MainWindow()
    {
        InitializeComponent();
        mainPage = new MainPage();
        binaryToDecimalPage = new BinaryToDecimalPage();
        this.Navigate(mainPage);
    }

    public void GoToMainPage()
    {
        this.Navigate(mainPage);
    }
    //private void myComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //{
    //    ComboBox comboBox = sender as ComboBox;
    //    string selectedValue = (comboBox.SelectedItem as ComboBoxItem).Content.ToString();
    //    MessageBox.Show("You selected: " + selectedValue);
    //}

}