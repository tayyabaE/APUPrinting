namespace APUPrintingServiceApplication.Model
{
    internal class User
    {
        public string Username { get; set; } // Primary key
        public string Password { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
    }
}