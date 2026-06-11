namespace Zenith.Models.Dto
{
    public class UserInfoDto
    {
        public string Role { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string IDNumber { get; set; } = "";
        public string Details { get; set; } = "";
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    }

}
