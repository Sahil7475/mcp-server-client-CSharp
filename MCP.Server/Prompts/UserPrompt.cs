using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MCP.Server.Prompts
{
    public class UserPrompt
    {

        [McpServerPrompt(Name = "simple_prompt"), Description("A prompt without arguments")]
        public string SimplePrompt() => "This is a simple prompt without arguments";


        [McpServerPrompt(Name = "generate-fake-user"), Description("Generate a fake user profile")]
        public IEnumerable<ChatMessage> GenerateFakeUserPrompt([Required,Description("Name of the user")] string name)
        {
            return [
                new ChatMessage(ChatRole.User,$"Generate a fake user profile for {name}.The user should have a realistic email, address and phone number"),
            ];
        }
    }
}
