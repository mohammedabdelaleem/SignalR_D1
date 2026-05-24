using Microsoft.AspNetCore.SignalR;

namespace SignalR_D1.Web.Hubs;

public class ChatHub : Hub
{

    // 02 - build Service
   public void SendMessage(string name, string message)
    {
        // adding into DB

        // broadcasting to all clients
        Clients.All.SendAsync("RecieveMessage",name,message);
    }
}
