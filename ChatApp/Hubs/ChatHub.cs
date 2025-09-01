using ChatApp.DataService;
using ChatApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace ChatApp.Hubs
{
	public class ChatHub : Hub
	{
		private readonly SharedDb _sharedDb;

		public ChatHub(SharedDb sharedDb)
		{
			_sharedDb = sharedDb;
		}

		//rollen skickas också med när man går in i ett chattrum
		public async Task JoinChatRoom(string userName, string chatRoom, string role)
		{
			await Groups.AddToGroupAsync(Context.ConnectionId, chatRoom);
			_sharedDb.Connection[Context.ConnectionId] = new UserConnection { UserName = userName, ChatRoom = chatRoom, Role = role };


			//olika meddelande om man gått in i announcement-kanalen
			if (chatRoom == "Announcement")
			{
				await Clients.Group(chatRoom).SendAsync("ReceiveMessage", "admin", $"{userName} ({role} ) has joined the Announcement room");
			}
			else
			{
				await Clients.Group(chatRoom).SendAsync("ReceiveMessage", "admin", $"{userName} has joined the chat room {chatRoom} as {role}");
			}
		}



		public async Task SendMessage(string chatRoom, string userName, string role, string message)
		{
			//inte skicka tomma meddelande
			if (message != null)
			{
				//om rummet är announcement måste man vara lärare för att skicka
				if (chatRoom == "Announcement" && role == "Teacher")
				{
					await Clients.Group(chatRoom).SendAsync("ReceiveMessage", userName, message, role);
				}
				//annars kan alla skicka
				if (chatRoom != "Announcement")
				{
					await Clients.Group(chatRoom).SendAsync("ReceiveMessage", userName, message, role);
				}
			}
		}
		
		//när koppling mot hub abslutas kallas denna metod
		public override async Task OnDisconnectedAsync(Exception? exception)
		{
			//försöker ta bort den unika användaren från db
			//returnerar true om den lyckats ta bort
			if (_sharedDb.Connection.TryRemove(Context.ConnectionId, out var userConnection))
			{
				await Groups.RemoveFromGroupAsync(Context.ConnectionId, userConnection.ChatRoom);
				await Clients.Group(userConnection.ChatRoom).SendAsync("ReceiveMessage", "admin", $"{userConnection.UserName} has left the chat room.");
			}

			await base.OnDisconnectedAsync(exception);
		}
		
    }
}