/*using OpenAI;
using OpenAI.API;
using OpenAI.API.Completions;
using OpenAI.Chat;
using OpenAI_API;
using OpenAI_API.Completions;

namespace WhatsappNet.Api.Services.OpenAI.ChatGPT
{
    public class ChatGPTService : IChatGPTService
    {
        public async Task<string> Execute(string textUser)
        {
            try
            {
                string apiKey = "YOUR_API_KEY";
                var openAiService = new OpenAIAPI(apiKey);
                var completion = new CompletionRequest
                {
                    Prompt = textUser,
                    Model = "text-davinci-003",
                    NumChoicesPerPrompt = 1,
                    MaxTokens = 200
                };
                var result = await openAiService.Completions.CreateCompletionAsync(completion);

                if (result != null && result.Completions.Count > 0)
                    return result.Completions[0].Text;

                return "Lo siento, sucedió un problema, inténtalo más tarde.";
            }
            catch (Exception e)
            {
                return "Lo siento, sucedió un problema, inténtalo más tarde.";
            }
        }
    }
}*/

using OpenAI.Chat;

namespace WhatsappNet.Api.Services.OpenAI.ChatGPT
{

    public class ChatGPTService : IChatGPTService
    {

        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly ILogger<ChatGPTService> _logger;
        public ChatGPTService(IConfiguration configuration, ILogger<ChatGPTService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _apiKey = _configuration["OpenAI:ApiKey"]
                ?? throw new ArgumentNullException("OpenAI API key not configured");
        }
        public async Task<string> Execute(string textUser)
        {
            try
            {
                // string apiKey = "YOUR_API_KEY";

                // ChatClient client = new(model: "gpt-3.5-turbo", apiKey);
                //ChatClient client = new(model: "gpt-4o mini", apiKey);

                /*List<ChatMessage> messages = new()
                 {
                     new UserChatMessage(textUser)
                 };*/
                var client = new ChatClient(model: "gpt-4o-mini", _apiKey); 

                var messages = new List<ChatMessage>
            {
                new UserChatMessage(textUser)
            };

                /*ChatCompletionOptions options = new()
                {
                    MaxOutputTokenCount = 200,
                    Temperature = 0.7f 
                };*/

                var options = new ChatCompletionOptions
                {
                    MaxOutputTokenCount = 200,
                    Temperature = 0.7f
                };

                 ChatCompletion completion = await client.CompleteChatAsync(messages, options);

                return completion.Content[0].Text
                ?? "Sorry, a problem occurred, please try again later.";

                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling OpenAI for message: {Text}", textUser);

                return "Sorry, a problem occurred, please try again later.";
            }
        }
    }
}