using Microsoft.AspNetCore.SignalR;

namespace SignalR_D1.Web.Hubs;

public class ChatHub : Hub
{

    // 02 - build Service
   public void SendMessage(string name, string message)
    {

        //string connectionId = Context.ConnectionId;
        // adding into DB

        // broadcasting to all clients
        Clients.All.SendAsync("RecieveMessage",name,message);
    }


    public void JoinToGroup(string groupName, string username)
    {
        // adding member into group
        Groups.AddToGroupAsync(Context.ConnectionId, groupName);
       
        // send hello message for all membres in group that new member comes 
        Clients.OthersInGroup(groupName).SendAsync("newmember", groupName,username);

    }


    public void SendMessageToGroup(string message, string groupName, string username)
    {
        // ensure member in group 
        Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        // send message for all membres in group 
        //var execludedConnectionId = Context.ConnectionId;
        //Clients.GroupExcept(groupName, execludedConnectionId).SendAsync("NewMessageGroup", username, message, groupName);  // execlude specific one 
       

        //Clients.OthersInGroup(groupName).SendAsync("NewMessageGroup", username,message, groupName ); // without me 
        Clients.Group(groupName).SendAsync("NewMessageGroup", username, message, groupName);

        //Clients.Caller.SendAsync()
    }




    #region Hub Regions

    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        return base.OnDisconnectedAsync(exception);
    }
    #endregion




}
