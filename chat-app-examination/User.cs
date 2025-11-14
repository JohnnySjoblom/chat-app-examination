using SocketIOClient;
namespace chat_app_examination
{
    public class User
    {        
        public string Username { get; }
        public User(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Please enter a username", nameof(username));
            }

            Username = username;
            
        }
    }           
}