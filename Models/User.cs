
using Microsoft.EntityFrameworkCore;

public class UserContext : DbContext
{
    public UserContext(DbContextOptions<UserContext> options) : base(options){}
}

public class User
{
    public int Id {get; set;}
    
    public required string Username {get; init;}
    public required string Salt {get; set;}
    public required string Password {get; set;}
}