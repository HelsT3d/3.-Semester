using ChatWithSignalR.Data;
namespace ChatWithSignalR.Models
{
    public class Message
    {
        public string? Text { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public string? ApplicationUserId { get; set; }
    }
}
