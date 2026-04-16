using User.API.Interfaces;

namespace User.API.Entities
{
    public class User:IUser
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public string Email { get; set; }=string.Empty;
        public string HashedPassword {  get; set; }=string.Empty;

        public DateTime CreatedAt {  get; set; } = DateTime.Now;
    }
}
