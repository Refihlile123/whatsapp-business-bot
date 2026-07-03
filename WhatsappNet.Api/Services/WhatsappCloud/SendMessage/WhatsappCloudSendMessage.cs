/*using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace WhatsappNet.Api.Services.WhatsappCloud.SendMessage
{
    public class WhatsappCloudSendMessage : IWhatsappCloudSendMessage

    {
        public async Task<bool> Execute(object model)
        {
            var client = new HttpClient();
            var byteData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model));

            using (var content = new ByteArrayContent(byteData))
            {
                string endpoint = "https://graph.facebook.com";
                string phoneNumberId = "1089190527604090";
                string accessToken = "EAALaEsIweycBQw7i3pRXD7h1K1kSIqZCKHDqvkygMxqPKpEY0UqsgdXZAZBrkQzTS36pD1ZAF5eyUhSxY4hvkKVcD4x4kbOPdcAeIbLE2LX7rqiGyi8gfKoiOBPSIZCRlsbNgZCGJUj6jXSZCZBk2IMluTOvk2VZAjUl8ysv9ZBArjkSv3gOrotCdnwjiPkv1wZA41ogcMmBTy3OBXGdO9Jov6TqdBESjCN9wJNVD8bvdVA";
                string uri = $"{endpoint}/v22.0/{phoneNumberId}/messages";

                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");

                var response = await client.PostAsync(uri, content);

                if(response.IsSuccessStatusCode)
                {
                    return true;
                }
                return false;
            }
        }
    }
}*/


using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using WhatsappNet.Api.Services.WhatsappCloud.SendMessage;

public class WhatsappCloudSendMessage : IWhatsappCloudSendMessage
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<WhatsappCloudSendMessage> _logger;

    public WhatsappCloudSendMessage(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<WhatsappCloudSendMessage> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> Execute(object model)
    {
        try
        {
            var phoneNumberId = _configuration["WhatsApp:PhoneNumberId"];
            var accessToken = _configuration["WhatsApp:AccessToken"];
            var apiVersion = _configuration["WhatsApp:ApiVersion"] ?? "v22.0";

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.PostAsync(
                $"{apiVersion}/{phoneNumberId}/messages",
                content);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Message sent successfully");
                return true;
            }

            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to send message: {StatusCode} - {Error}",
                response.StatusCode, error);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message");
            return false;
        }
    }
}