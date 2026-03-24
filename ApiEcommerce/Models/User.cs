namespace ApiEcommerce.Models
{
    public class User
    {
        public string Id { get; set; }= string.Empty;
        public string? Name { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Role { get; set; }
    }

}
