using System.ComponentModel;
using ModelContextProtocol.Server;
using MCP.Server.Services;
using MCP.Server.Models;
using System.ComponentModel.DataAnnotations;
using ModelContextProtocol.Protocol;
using System.Text.Json;
using ModelContextProtocol;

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
        [Required, Description("Full name of the user")] string name,
        [Required, Description("Email address")] string email,
        [Required, Description("Physical address")] string address,
        [Required, Description("Phone number")] string phone)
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



                var userId = await _userService.CreateUserAsync(name, email, address, phone);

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



        [McpServerTool(Name = "create-random-user")]
        [Description("Create a random user with fake data")]
        public async Task<ContentBlock[]> CreateRandomUser()
        {

            try
            {



                return [new TextContentBlock { Text = $"✅ Random user created with ID ." }];
            }
            catch (Exception ex) 
            {
                return [new TextContentBlock { Text = $"❌ Failed to create random user: {ex.Message}" }];
            }


        }

        [McpServerTool(Name = "create-random-user"), Description("Create a random user with fake data")]
        public static async Task<string> SampleLLM(
        IMcpServer server,
        [Description("The prompt to send to the LLM")] string prompt,
        [Description("Maximum number of tokens to generate")] int maxTokens,
        CancellationToken cancellationToken)
        {
            var samplingParams = CreateRequestSamplingParams(prompt ?? string.Empty, "sampleLLM", maxTokens);
            var sampleResult = await server.SampleAsync(samplingParams, cancellationToken);

            return $"LLM sampling result: {(sampleResult.Content as TextContentBlock)?.Text}";
        }

        private static CreateMessageRequestParams CreateRequestSamplingParams(string context, string uri, int maxTokens = 100)
        {
            return new CreateMessageRequestParams
            {
                Messages = [new SamplingMessage
                {
                    Role = Role.User,
                    Content = new TextContentBlock { Text = $"Resource {uri} context: {context}" },
                }],
                SystemPrompt = "You are a helpful test server.",
                MaxTokens = maxTokens,
                Temperature = 0.7f,
                IncludeContext = ContextInclusion.ThisServer
            };
        }

        [McpServerTool(Name = "create-random-user")]
        [Description("Create a random user with fake data")]
        public async Task<ContentBlock[]> CreateRandomUserAsync(IMcpServer server, CancellationToken cancellationToken)
        {
            // Step 1: Prepare the prompt to generate a fake user profile
            var prompt = "Generate a random user profile with a realistic name, email, address and phone number. " +
                         "Return this data as a JSON object with no other text or formatter so it can be used with JSON.parse.";

            var requestParams = new CreateMessageRequestParams
            {
                Messages = new[]
                {
                    new SamplingMessage
                    {
                        Role = Role.User,
                        Content = new TextContentBlock { Text = prompt }
                    }
                },
                MaxTokens = 1024,
                Temperature = 0.7f,
                IncludeContext = ContextInclusion.ThisServer
            };

            // Step 2: Call the model
            var result = await server.SampleAsync(requestParams, cancellationToken);

        

            if (result.Content is not TextContentBlock textContent)
            {
                return [new TextContentBlock { Text = "❌ Failed to generate random user data." }];
            }

            // Step 3: Clean and parse the JSON response
            var json = textContent.Text
                .Trim()
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

            User? user;

            try
            {
                user = JsonSerializer.Deserialize<User>(json);
            }
            catch (Exception)
            {
                return [new TextContentBlock { Text = "❌ Could not parse generated JSON data." }];
            }

            if (user is null || string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            {
                return [new TextContentBlock { Text = "❌ Generated user data is incomplete." }];
            }

            // Step 4: Save using your service
            try
            {
                var userId = await _userService.CreateUserAsync(user.Name, user.Email, user.Address, user.Phone);
                return [new TextContentBlock { Text = $"✅ Random user created with ID {userId}." }];
            }
            catch (Exception ex)
            {
                return [new TextContentBlock { Text = $"❌ Failed to save user: {ex.Message}" }];
            }
        }



    }

  


}

