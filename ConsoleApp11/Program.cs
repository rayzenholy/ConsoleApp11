// Завдання 1 – Консольна версія (сервер + клієнт)
//using System;
//using System.Collections.Generic;
//using System.Net;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading.Tasks;

//class Server
//{
//    static List<(TcpClient client, string subscription)> clients = new();

//    static async Task Main()
//    {
//        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
//        listener.Start();
//        Console.WriteLine("Сервер запущено. Очікування клієнтів...");

//        _ = Task.Run(AcceptClientsAsync, listener);

//        while (true)
//        {
//            Console.WriteLine("\nВведіть повідомлення:");
//            string text = Console.ReadLine();

//            Console.Write("Вкажіть тип повідомлення (наприклад: Новини, HR, Оголошення): ");
//            string type = Console.ReadLine();

//            Console.Write("Це екстрене повідомлення? (y/n): ");
//            bool urgent = Console.ReadLine()?.ToLower() == "y";

//            await SendMessageToClientsAsync(text, type, urgent);
//        }
//    }

//    static async Task AcceptClientsAsync()
//    {
//        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
//        listener.Start();

//        while (true)
//        {
//            var client = await listener.AcceptTcpClientAsync();
//            NetworkStream stream = client.GetStream();

//            byte[] buffer = new byte[256];
//            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
//            string subscription = Encoding.UTF8.GetString(buffer, 0, bytesRead);

//            clients.Add((client, subscription));
//            Console.WriteLine($"Підключився клієнт із підпискою: {subscription}");
//        }
//    }

//    static async Task SendMessageToClientsAsync(string message, string type, bool urgent)
//    {
//        string formatted = urgent ? $"[ЕКСТРЕНЕ] {message}" : $"[{type}] {message}";
//        byte[] data = Encoding.UTF8.GetBytes(formatted);

//        List<(TcpClient, string)> toRemove = new();

//        foreach (var (client, sub) in clients)
//        {
//            try
//            {
//                if (urgent || sub.Equals(type, StringComparison.OrdinalIgnoreCase))
//                {
//                    await client.GetStream().WriteAsync(data, 0, data.Length);
//                }
//            }
//            catch
//            {
//                toRemove.Add((client, sub));
//            }
//        }

//        foreach (var item in toRemove)
//        {
//            clients.Remove(item);
//        }

//        Console.WriteLine($"Повідомлення '{formatted}' надіслано.");
//    }
//}
//Client.cs
//using System;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading.Tasks;

//class Client
//{
//    static async Task Main()
//    {
//        Console.Write("Введіть тип повідомлень для підписки (наприклад: Новини, HR, Оголошення): ");
//        string subscription = Console.ReadLine();

//        TcpClient client = new TcpClient();
//        await client.ConnectAsync("127.0.0.1", 5000);

//        NetworkStream stream = client.GetStream();
//        byte[] subData = Encoding.UTF8.GetBytes(subscription);
//        await stream.WriteAsync(subData, 0, subData.Length);

//        Console.WriteLine("Підключено до сервера. Очікування повідомлень...");

//        byte[] buffer = new byte[1024];
//        while (true)
//        {
//            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
//            if (bytes == 0) break;

//            string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
//            Console.WriteLine($"\n📩 {msg}");
//        }
//    }
//}




//Завдання 2 – Клієнт із віконним інтерфейсом
//clientform 
//using System;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using static System.Net.Mime.MediaTypeNames;

//public class ClientForm : Form
//{
//    TextBox txtSub = new TextBox { PlaceholderText = "Тип повідомлень (Новини, HR...)", Width = 200 };
//    Button btnConnect = new Button { Text = "Підключитись", Left = 210 };
//    TextBox txtMessages = new TextBox { Top = 40, Width = 400, Height = 200, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

//    TcpClient client;
//    NetworkStream stream;

//    public ClientForm()
//    {
//        Text = "Клієнт компанії";
//        Controls.Add(txtSub);
//        Controls.Add(btnConnect);
//        Controls.Add(txtMessages);
//        btnConnect.Click += async (s, e) => await ConnectAsync();
//    }

//    private async Task ConnectAsync()
//    {
//        try
//        {
//            client = new TcpClient();
//            await client.ConnectAsync("127.0.0.1", 5000);
//            stream = client.GetStream();

//            byte[] subData = Encoding.UTF8.GetBytes(txtSub.Text);
//            await stream.WriteAsync(subData, 0, subData.Length);

//            _ = Task.Run(ReceiveMessagesAsync);
//            txtMessages.AppendText("Підключено!\r\n");
//        }
//        catch (Exception ex)
//        {
//            MessageBox.Show("Помилка: " + ex.Message);
//        }
//    }

//    private async Task ReceiveMessagesAsync()
//    {
//        byte[] buffer = new byte[1024];
//        while (client.Connected)
//        {
//            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
//            if (bytes == 0) break;
//            string msg = Encoding.UTF8.GetString(buffer, 0, bytes);

//            Invoke((Action)(() => txtMessages.AppendText(msg + "\r\n")));
//        }
//    }

//    [STAThread]
//    static void Main()
//    {
//        Application.Run(new ClientForm());
//    }
//}
