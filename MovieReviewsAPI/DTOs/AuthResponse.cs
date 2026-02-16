namespace DTOs
{
    public class AuthResponse
    {
        public int AccountId { get; set; }
        public string Username { get; set; } = null!;
        public string Message { get; set; } = null!;
        public bool Success { get; set; }
        public string Token { get; set; } = null!;
    }
}
