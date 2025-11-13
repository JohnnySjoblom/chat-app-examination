using SocketIOClient;
using System;
using System.Dynamic;
using System.Threading.Tasks;

namespace chat_app_examination
{
    public class ChatUser
    {
        private SocketIOClient.SocketIO? _socket;
        public string Username { get; set; }

        public ChatUser(string username)
        {
            Username = username;
        }
        
        public async Task ConnectAsync()
        {
        
            _socket = new SocketIOClient.SocketIO("wss://api.leetcode.se", new SocketIOOptions
            {
                Path = "/sys25d"
            });

            _socket.On("newMessage", response =>
            {
                var receivedMessage = response.GetValue<string>();
                Console.WriteLine($"New message: {receivedMessage}");

            });

            _socket.OnConnected += async (sender, eventArgs) =>
            {
                Console.WriteLine($"Connected as {Username}");
                await _socket.EmitAsync("newMessage", $"{Username} has joined.");
            };

            _socket.OnDisconnected += (sender, eventArgs) =>
            {
                Console.WriteLine($"{Username} disconnected.");
            };

            await _socket.ConnectAsync();
            Console.WriteLine("Feel free to chat. Type 'exit' to disconnect.");

            while (true)
            {
                string? message = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(message))
                    continue;

                if (message.ToLower() == "exit")
                    break;

                await _socket.EmitAsync("newMessage", $"{Username}: {message}");
            }

            await _socket.DisconnectAsync();

        }
    }
}




        
    