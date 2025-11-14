using SocketIOClient;
namespace chat_app_examination
{

    class Program
    {
        static async Task Main(string[] args)
        {
            string username = "";

            while (true)
            {
                Console.WriteLine("Please enter your username:");
                username = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(username))
                {
                    Console.WriteLine("You must enter a username. Try again.");                   
                }
                else
                {
                    break;
                }
            }


            var user = new ChatUser(username);

            await user.ConnectAsync();

            Console.WriteLine("Disconnected from the chat. Press a key to exit.");
            Console.ReadKey();
        }


    }
}






           