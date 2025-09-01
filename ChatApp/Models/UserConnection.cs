namespace ChatApp.Models
{
    public class UserConnection
    {
	//lagt till role
	public string Role { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string ChatRoom { get; set; } = string.Empty;
    }
}