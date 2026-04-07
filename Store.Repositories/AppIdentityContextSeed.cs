using Microsoft.AspNetCore.Identity;
using Store.Data.Entities.IdentityEntities;


namespace Store.Repositories
{
    public class AppIdentityContextSeed
    {
        public static async Task SeedUsersAsync(UserManager<AppUser> userManager)
        {
            if (!userManager.Users.Any())
            {
                var user = new AppUser
                {
                    DisplayName = "Guirguis Hedia",
                    Email = "guirguishedia@gmail.com",
                    UserName = "guirguishedia",
                    Address = new Address
                    {
                        FirstName = "Guirguis",
                        LastName = "Hedia",
                        Street = "123 Main St",
                        City = "Cairo",
                        State = "CA",
                        ZipCode = "90001"
                    }
                };

                await userManager.CreateAsync(user, "Password123$");
            }
        }
    }
}
