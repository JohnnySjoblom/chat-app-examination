using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace chat_app_examination
{

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Please enter your username:");
            string username = Console.ReadLine() ?? "User";

            ChatUser user = new ChatUser(username);

            await user.ConnectAsync();

            Console.WriteLine("Disconnected from the chat. Press a key to exit.");
            Console.ReadKey();
        }


    }
}






           