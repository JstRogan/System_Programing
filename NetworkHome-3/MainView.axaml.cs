using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.Interactivity;
using ChatApp.UI;

namespace ChatApp.UI
{
    public partial class MainView : Window
    {
        private MsgServer _serverHost;
        private MsgClient _clientUser;
        private ObservableCollection<string> _chatHistory = new ObservableCollection<string>();

        public MainView()
        {
            InitializeComponent();
            MessagesListBox.ItemsSource = _chatHistory;
            IpTextBox.Text = RetrieveLocalIp();
            PortTextBox.Text = "5000";
        }

        private void StartButton_Click(object? sender, RoutedEventArgs e)
        {
            string hostIp = IpTextBox.Text;
            if(!int.TryParse(PortTextBox.Text, out int remotePort)) remotePort = 5000;
            if(!int.TryParse(MyPortTextBox.Text, out int localPort)) localPort = 6000;

            _serverHost = new MsgServer(localPort);
            _serverHost.MessageReceived += HandleIncomingMessage;
            _serverHost.Start();

            _clientUser = new MsgClient(hostIp, remotePort);
            _clientUser.Start();

            AppendLog("[System] Messaging Service Online.");
        }

        private void SendButton_Click(object? sender, RoutedEventArgs e)
        {
            string content = MessageTextBox.Text;
            if (!string.IsNullOrWhiteSpace(content))
            {
                _clientUser.SendMessage(content);
                AppendLog("[Me]: " + content);
                MessageTextBox.Text = string.Empty;
            }
        }

        private void HandleIncomingMessage(string msg)
        {
            Dispatcher.UIThread.Post(() =>
            {
                AppendLog("[Peer]: " + msg);
            });
        }

        private void AppendLog(string txt)
        {
            _chatHistory.Add(txt);
        }
        
        private string RetrieveLocalIp()
        {
            try {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            } catch {}
            return "127.0.0.1";
        }
        
    }
}