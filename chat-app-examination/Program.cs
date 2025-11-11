using System;
using SocketIOClient;

namespace chat_app_examination
{


    class Program
    {
            private static SocketIO _socket;
            
            static async Task Main(string[] args) 
            {

                _socket = new SocketIO("wss://api.leetcode.se", new SocketIOOptions
                {
                    Path = "/sys25d"
                });

                //event handler for new messages
                _socket.On("newMessage", response =>
                {
                    var receivedMessage= response.GetValue<string>();
                    Console.WriteLine($"New message: {receivedMessage}");
                    
                });


                _socket.OnConnected += async (sender, eventArgs) =>  
                {
                    Console.WriteLine("Connected to the server.");
                    await _socket.EmitAsync("join", "Hello from Chat App!");
                };

                _socket.OnDisconnected += (sender, eventArgs) =>
                {
                    Console.WriteLine("Disconnected from the server.");
                };

                 await _socket.ConnectAsync().Wait();

                Console.WriteLine("Press a key to Exit...");
                Console.ReadKey();
                _socket.DisconnectAsync().Wait();

            }



    }    
}      

