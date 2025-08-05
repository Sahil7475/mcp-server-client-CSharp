using MCP.Server.Models;
using MCP.Server.Services;
using MCPSharp;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;


namespace MCP.Server.Resources
{
    [McpServerResourceType]
    public class UserResource
    {
        private readonly IUserService _userService;

        public UserResource(IUserService userService)
        {
            _userService = userService;
        }


        [McpServerResource(UriTemplate = "users://all", Name = "Users", MimeType = "application/json")]
        [Description("All users in the database")]
        public async Task<ResourceContents> AllUsers()
        {
            var users = await _userService.GetAllUsersAsync();

            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            return new TextResourceContents
            {
                Text =json,
                MimeType = "application/json",
                Uri ="users://all",
            };
        }

        [McpServerResource(UriTemplate = "users://{userId}/profile", Name = "User Profile" , MimeType = "application/json")]
        [Description("A resource which takes userId")]
        public async Task<ResourceContents> UserByUserId(RequestContext<ReadResourceRequestParams> requestContext, int userId)
        {
            
            var user = await _userService.GetUserByUserIdAsync(userId);

            var json = JsonSerializer.Serialize(user, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            if(user == null)
            {
                return new TextResourceContents
                {
                    Text = "User not found",
                    MimeType = "application/json",
                    Uri = "users://{userId}/profile",
                };
            }

            return new TextResourceContents
            {
                Text = json,
                MimeType = "application/json",
                Uri = "users://{userId}/profile",
            };

        }

        
    }
}
