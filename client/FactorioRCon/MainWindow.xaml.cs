using FactorioRCon.Classes;
using FactorioRCon.Models;
using FactorioRCon.RCons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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

namespace FactorioRCon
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

        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string serverIp = this.ServerIp.Text;
                string serverPort = this.ServerPort.Text;
                string password = this.Password.Text;
                IPAddress ip = IPAddress.Parse(serverIp);
                ushort port = ushort.Parse(serverPort);
                RCon.Instance.Connect(ip, port, password);
            }
            catch(Exception ex)
            {
                Logger.Error(ex);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var model = new MainModel();
            this.DataContext = model;
        }
        private MainModel Model => this.DataContext as MainModel;
        private void SendCommand_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CommandAsync();
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        private async void CommandAsync()
        {
            string command = this.Command.Text;
            var message = await RCon.Instance.SendCommandAsync(command);
            Model.Response = message;
        }
    }
}
