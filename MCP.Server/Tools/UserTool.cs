using System.ComponentModel;
using ModelContextProtocol.Server;
using MCP.Server.Services;
using MCP.Server.Models;
using System.ComponentModel.DataAnnotations;
using ModelContextProtocol.Protocol;


namespace MCP.Server.Tools
{
    [McpServerToolType]
    public class UserTool
    {
        private readonly IUserService _userService;

        public UserTool(IUserService userService)
        {
            _userService = userService;
        }

        [McpServerTool, Description("Create a new user in the file")]
        public async Task<ContentBlock[]> CreateUser(
        [Required,Description("Full name of the user")] string name,
        [Required,Description("Email address")] string email,
        [Required,Description("Physical address")] string address,
        [Required,Description("Phone number")] string phone)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name) ||
                            string.IsNullOrWhiteSpace(email) ||
                            string.IsNullOrWhiteSpace(address) ||
                            string.IsNullOrWhiteSpace(phone))
                {
                    return [new TextContentBlock { Text = "❌ Missing required fields." }];
                }



                var userId = await _userService.CreateUserAsync(name,email,address,phone);

                return [
                            new TextContentBlock { Text = $"✅ User with userId {userId} created successfully." }
                       ];

            }
            catch (Exception ex)
            {
                return [
                           new TextContentBlock { Text = $"❌ Failed to create user: {ex.Message}" }
                      ];
            }
        }
    }
}

