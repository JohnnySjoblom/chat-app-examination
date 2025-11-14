using System.Net.Sockets;
using SocketIOClient;
namespace chat_app_examination
{
    public class ChatUser
    {
        public SocketIOClient.SocketIO _socket;
        public string Username { get; }

        public ChatUser(string username)
        {
            Username = username;
             
            _socket = new SocketIOClient.SocketIO("wss://leetcode.se", new SocketIOOptions
            {
                Path = "/sys25d"
            });

            _socket.On("newMessage", response =>
            {
                var receivedMessage = response.GetValue<string>();
                string timeStamp = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"[{timeStamp}] {receivedMessage}");
            });

            _socket.OnConnected += async (sender, eventArgs) =>
            {
                string timeStamp = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"[{timeStamp}]Connected as {Username}");
                await _socket.EmitAsync("newMessage",$"[{timeStamp}] {Username} has joined.");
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

                await Task.Delay(2000);

                    while (true)
                    {
                        string? newMessage = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(newMessage))
                            continue;

                        if (newMessage.ToLower() == "exit")
                            break;
                                
                        string messageTimeStamp = DateTime.Now.ToString("HH:mm:ss");
                        await _socket.EmitAsync("newMessage", $"[{messageTimeStamp}] {Username}: {newMessage}");
                        }

                        await _socket.DisconnectAsync();

        }
    }
}




        
    