using System.Net.Sockets;
using System.Net;
using System.Text;

namespace NP_WindowPractice1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () => {

                Socket socket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp);
            socket.Bind(new IPEndPoint(IPAddress.Any, 10000));
            socket.Listen(10);
            UpdateMessages(textBox1, "Server started listening at port:10000");
                while (true)
                {
                    Socket clientSocket = socket.Accept();
                    EndPoint? remoteEP = clientSocket.RemoteEndPoint;
                    if (remoteEP is not null && remoteEP is IPEndPoint remoteIPEndPoint)
                    {
                        UpdateMessages(textBox1, $"Client connected: {remoteIPEndPoint.Address}:{remoteIPEndPoint.Port}");
                    }
                    byte[] buff = new byte[4096];
                    int len = clientSocket.Receive(buff);
                    string receivedMessage = Encoding.UTF8.GetString(buff, 0, len);
                    UpdateMessages(textBox1, $"At {DateTime.Now.ToLongTimeString()} Received message from client: {receivedMessage}");
                    string respondMessage = "Hello client";
                    buff = Encoding.UTF8.GetBytes($"{respondMessage}. Time: {DateTime.Now.ToLongTimeString()}");
                    clientSocket.Send(buff);
                    UpdateMessages(textBox1, "Respond sent!");
                    clientSocket.Shutdown(SocketShutdown.Both);
                    clientSocket.Close();
                }
            });
        }
        private void UpdateMessages(TextBox textBox, string str)
        {
            textBox.BeginInvoke(() =>
            {
                StringBuilder sb = new StringBuilder(textBox.Text);
                sb.AppendLine(str);
                sb.AppendLine();
                textBox.Text = sb.ToString();
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                IPAddress localIP = IPAddress.Parse("127.0.0.1");
                IPEndPoint serverEP = new IPEndPoint(localIP, 10000);
                clientSocket.Connect(serverEP);
                string message = "Hello, server!";
                byte[] buff = Encoding.UTF8.GetBytes(message);
                clientSocket.Send(buff);
                buff = new byte[4096];
                int len = clientSocket.Receive(buff);
                string receivedMessage = Encoding.UTF8.GetString(buff, 0, len);
                UpdateMessages(textBox2,$"Response from server: {receivedMessage}");
            }
            finally
            {
                clientSocket.Shutdown(SocketShutdown.Both);
                clientSocket.Close();
            }
        }
    }
}
