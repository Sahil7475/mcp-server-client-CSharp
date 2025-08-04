using System.ComponentModel;
using ModelContextProtocol.Server;
using MCP.Server.Services;
using MCP.Server.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;


namespace MCP.Server.Tools
{
    [McpServerToolType]
    public class UserTool
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserTool> _logger;

        public UserTool(IUserService userService, ILogger<UserTool> logger)
        {
            _userService = userService;
            _logger = logger;
            _logger.LogInformation("UserTool initialized!");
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

                return new[]
                {
                   new MessageContent("text",$"User {userId} created successfully.")
                };
            }
            catch (Exception ex)
            {
                return new[]
                {
                  new MessageContent("text",$"{ex} Failed to save User.")
                };
            }
        }
    }
}

