using System;
using System.Threading.Tasks;

namespace chat_app_examination
{
    class Program
    {
        private static SocketIOClient.SocketIO? _socket;

        static async Task Main(string[] args)
        {

        
            _socket = new SocketIOClient.SocketIO("wss://api.leetcode.se", new SocketIOClient.SocketIOOptions
                { 
                    Path = "/sys25d"
                });          
                    
            _socket.On("newMessage", response =>
                {
                    var receivedMessage= response.GetValue<string>();
                    Console.WriteLine($"New message: {receivedMessage}");
                        
                });
            _socket.OnConnected += async (sender, eventArgs) =>  
                {
                    Console.WriteLine("Connected to the server.");
                    await _socket.EmitAsync("newMessage", "Welcome to the chat!");
                };
            _socket.OnDisconnected += (sender, eventArgs) =>
                {
                    Console.WriteLine("Disconnected from the server.");
                };
                    await _socket.ConnectAsync();
                    await Task.Delay(1000);

                    Console.WriteLine("Successfully connected. Feel free to chat. Type 'exit' to disconnect.");

            while (true)
            {

                string? message = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(message))
                    continue;

                if (message.ToLower() == "exit")
                    break;


                await _socket.EmitAsync("newMessage", message);
            }

         await _socket.DisconnectAsync();
         Console.WriteLine("Disconnected. Press a key to exit.");
         Console.ReadKey();


                    
                    

        }

    }    
}      