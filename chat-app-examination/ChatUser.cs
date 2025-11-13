using SocketIOClient;
using System;
using System.Dynamic;
using System.Threading.Tasks;

namespace chat_app_examination
{
    public class ChatUser
    {
        private readonly SocketIOClient.SocketIO _socket;
        public string Username { get; }

        public ChatUser(string username)
        {
            Username = username;
             
            _socket = new SocketIOClient.SocketIO("wss://api.leetcode.se", new SocketIOOptions
            {
                Path = "/sys25d"
            });

            _socket.On("message", response =>
            {
                var receivedMessage = response.GetValue<string>();
                string timeStamp = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"[{timeStamp}] {receivedMessage}");

            });

            _socket.OnConnected += async (sender, eventArgs) =>
            {
                string timeStamp = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"[{timeStamp}]Connected as {Username}");
                await _socket.EmitAsync("message", $"[{timeStamp}] {Username} has joined.");
            };

            _socket.OnDisconnected += (sender, eventArgs) =>
            {
                string timeStamp = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"[{timeStamp}] {Username} has left the chat.");
            };
        }   
           
        public async Task ConnectAsync()
        {

                    await _socket.ConnectAsync();
                    Console.WriteLine("Feel free to chat. Type 'exit' to disconnect.");

                    while (true)
                    {
                        string? message = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(message))
                            continue;

                        if (message.ToLower() == "exit")
                            break;
                            
                        string messageTimeStamp = DateTime.Now.ToString("HH:mm:ss");
                        await _socket.EmitAsync("message", $"[{messageTimeStamp}] {Username}: {message}");
                    }

                    await _socket.DisconnectAsync();

        }
    }
}




        
    