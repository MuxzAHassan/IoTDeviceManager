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

namespace IoTDeviceManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void PingButton_Click(object sender, RoutedEventArgs e)
        {
            //sender: the control that raised the event (button)
            // RoutedEventArgs: event data
            StatusText.Text = "Status: Pinging...🚨";

            //simulate network delay but not freezing UI
            await Task.Delay(1000);

            //Update UI after 'ping'
            StatusText.Text = "Status: Device is Online";
            MessageBox.Show("Ping Successful Yey!");
        }
    }
}
