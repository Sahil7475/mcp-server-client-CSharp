using MCP.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCP.Server.Services
{
    public interface IUserService
    {
        Task<int> CreateUserAsync(string name, string email, string address, string phone);
        Task<List<User>> GetAllUsersAsync();
        Task<User> GetUserByUserIdAsync(int userId);
    }
}
