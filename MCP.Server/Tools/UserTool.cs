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
        public async Task<MessageContent[]> CreateUser(
        [Required,Description("Full name of the user")] string name,
        [Required,Description("Email address")] string email,
        [Required,Description("Physical address")] string address,
        [Required,Description("Phone number")] string phone)
        {
            try
            {
                Console.WriteLine(phone + "dfdfdfdf");

                var userId = await _userService.CreateUserAsync(name,email,address,phone);

                TextContentBlock contentBlock = new TextContentBlock { Text = "" }; 

                return new[]
                {
                   new MessageContent($"User {userId} created successfully.",$"User {userId} created successfully.")
                };
            }
            catch (Exception ex)
            {
                return new[]
                {
                  new MessageContent($"{ex} Failed to save User.",$"{ex} Failed to save User.")
                };
            }
        }
    }
}

