using Microsoft.AspNetCore.SignalR;

namespace PaaPindenBlazor.Models
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        public async Task SendImage(string user, string path)
        {
            await Clients.All.SendAsync("ReceiveImage", user, path);
        }
    }
}
