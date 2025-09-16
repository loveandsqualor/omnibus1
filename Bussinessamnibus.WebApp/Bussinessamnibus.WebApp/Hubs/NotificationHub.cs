using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Bussinessamnibus.WebApp.Hubs
{
    public class NotificationHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
