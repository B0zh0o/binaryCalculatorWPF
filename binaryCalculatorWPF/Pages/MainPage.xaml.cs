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

using binaryCalculatorWPF.Pages;

namespace binaryCalculatorWPF;

/// <summary>
/// Interaction logic for MainPage.xaml
/// </summary>
public partial class MainPage : Page
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void GoTo_BinaryToDecimalPage(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new BinaryToDecimalPage());
    }

    private void GoTo_DecimalToBinaryPage(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new DecimalToBinaryPage());
    }

    private void ThirdButton_Clicked(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Third Button Clicked");
    }
}
