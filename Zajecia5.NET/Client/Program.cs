using System;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            TcpClient client = new TcpClient("127.0.0.1", 8000);
            Console.WriteLine("Connected to server.");

            using (NetworkStream stream = client.GetStream())
            {
                Console.Write("Enter message: ");
                string message = Console.ReadLine();
                
                byte[] data = Encoding.ASCII.GetBytes(message);
                stream.Write(data, 0, data.Length);
                Console.WriteLine("Message sent.");
            }

            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Client error: {ex.Message}");
        }
    }
}
