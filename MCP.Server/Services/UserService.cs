using MCP.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;

namespace MCP.Server.Services
{
    public class UserService : IUserService
    {
        private readonly string _filePath;

        public UserService()
        {
            //_filePath = Path.Combine(AppContext.BaseDirectory, "Data", "users.json");
            _filePath = @"D:\Sahil Personal\MCP\BasicMCPFlow\MCP.Server\Data\users.json";
        }

        public async Task<int> CreateUserAsync(string name, string email, string address, string phone)
        {
        
            List<User> users;

            if (File.Exists(_filePath))
            {
                var json = await File.ReadAllTextAsync(_filePath);
                users = JsonSerializer.Deserialize<List<User>>(json) ?? new();
            }
            else
            {
                users = new List<User>();
            }

            int newId = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;

            var newUser = new User
            {
                Id = newId,
                Name = name,
                Email = email,
                Address = address,
                Phone = phone
            };

            users.Add(newUser);

            var updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            await File.WriteAllTextAsync(_filePath, updatedJson);

            return newId;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var jsonPath = _filePath;
            var json = await File.ReadAllTextAsync(jsonPath);
            return JsonSerializer.Deserialize<List<User>>(json)!;
        }

        public async Task<User> GetUserByUserIdAsync(int userId)
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var users = JsonSerializer.Deserialize<List<User>>(json);
            return users?.FirstOrDefault(u => u.Id == userId);
        }

    }
}
