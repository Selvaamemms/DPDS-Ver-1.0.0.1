using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;

namespace EfCoreWinFormsApp.UserAccess
{
    /*
         * This class is used to manage user access and roles.
         * The following will be populated from the database:
            UserName
            Email
            Password
            Role[]
         */
    public class Actor
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class ActorProvider
    {
        private readonly ApplicationDbContext _dbContext;

        public ActorProvider(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Populates an Actor instance from aspnetusers, aspnetuserroles, and aspnetroles after authentication.
        /// </summary>
        /// <param name="userName">The authenticated user's username.</param>
        /// <returns>Populated Actor or null if not found.</returns>
        public Actor? GetActorByUserName(string userName)
        {
            var user = _dbContext.Aspnetusers
                .Where(u => u.UserName == userName)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    Password = u.PasswordHash ?? "",
                    Roles = u.Roles.Select(r => r.Name ?? string.Empty).ToList()
                })
                .FirstOrDefault();

            if (user == null)
                return null;

            return new Actor
            {
                Id = 0, // You can map to your own Actor Id if needed
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                Password = user.Password,
                Roles = user.Roles
            };
        }
    }

}
