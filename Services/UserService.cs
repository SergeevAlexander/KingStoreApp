using KingStoreApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class UserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<List<UserWithRoles>> GetUsersWithRolesAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var userWithRoles = new List<UserWithRoles>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userWithRoles.Add(new UserWithRoles
            {
                User = user,
                Roles = roles.ToList()
            });
        }

        return userWithRoles;
    }

    public async Task AddToRoleAsync(ApplicationUser user, string role)
    {
        await _userManager.AddToRoleAsync(user, role);
    }

    public async Task RemoveFromRoleAsync(ApplicationUser user, string role)
    {
        await _userManager.RemoveFromRoleAsync(user, role);
    }


}

public class UserWithRoles
{
    public ApplicationUser User { get; set; }
    public List<string> Roles { get; set; }
    public string SelectedRole { get; set; } // Добавлено для хранения выбранной роли
}