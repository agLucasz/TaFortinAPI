namespace TaFortin.Application.Common.Models
{
    public class AccessToken
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
