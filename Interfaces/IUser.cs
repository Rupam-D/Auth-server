namespace User.API.Interfaces
{
    public interface IUser
    {
        int Id { get; set; }
        string Name { get; set; }
         string Email { get; set; }

         string? HashedPassword { get; set; }
        

    }
}
