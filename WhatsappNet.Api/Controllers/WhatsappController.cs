using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Diagnostics.Eventing.Reader;
using System.Security.Cryptography;
using System.Text;
using WhatsappNet.Api.Models.WhatsappCloud;
using WhatsappNet.Api.Services.OpenAI.ChatGPT;
using WhatsappNet.Api.Services.WhatsappCloud.SendMessage;
using WhatsappNet.Api.Util;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WhatsappNet.Api.Controllers
{
    [ApiController]
    [Route("Api/whatsapp")]
    public class WhatsappController : Controller
    {

        private readonly IWhatsappCloudSendMessage _whatsappCloudSendMessage;
        private readonly IUtil _util;
        private readonly IChatGPTService _chatGPTService;
        private List<object> listObjectMessage;
        private readonly ILogger<WhatsappController> _logger;
        private readonly IConfiguration _configuration;


        public WhatsappController(IWhatsappCloudSendMessage whatsappCloudSendMessage, IUtil util, IChatGPTService chatGPTService, ILogger<WhatsappController>logger, IConfiguration configuration) 
       {
            _whatsappCloudSendMessage = whatsappCloudSendMessage;
            _util = util;
            _chatGPTService = chatGPTService;
            _logger = logger;
            _configuration = configuration;

        }


        [HttpGet("test")]
        public async Task<IActionResult> Testing()
        {
            var data = new
            {
                messaging_product = "whatsapp",
                to = "27813029091",
                type = "text",
                text = new
                {
                    body = "This is a text message!"
                }
            };

            var result = await _whatsappCloudSendMessage.Execute(data);
            _logger.LogInformation("Test message sent, result: {Result}", result);

            return Ok("okay for Testing");
        }

        [HttpGet]
        public IActionResult VerifyToken()
        {
            
            try 
            { 
            
                   var verifyToken = _configuration["WhatsApp:VerifyToken"];

                   var token = Request.Query["hub.verify_token"].ToString();
                   var challenge = Request.Query["hub.challenge"].ToString();

                   _logger.LogInformation("Webhook verification attempt - Token: {Token}", token);

                    if (!string.IsNullOrEmpty(challenge) && token == verifyToken)
                    {
                         _logger.LogInformation("Webhook verified successfully");
                         return Ok(challenge);
                    }
            
                         _logger.LogWarning("Webhook verification failed. Token provided: {Token}", token);
                         return Unauthorized();


            }catch (Exception ex)
            {
                    _logger.LogError(ex, "Error during webhook verification");
                    return BadRequest();
            }

    
        }

        [HttpPost]

        public async Task<IActionResult> ReceivedMessage([FromBody] WhatsAppCloudModel body)
        {
            try
            {
               
                if (!IsValidWebhook(Request))
                {
                    _logger.LogWarning("Invalid webhook signature detected");

                    return Unauthorized();
                }


                var Message = body.Entry[0]?.Changes[0]?.Value?.Messages?[0];
                
                if (Message != null)
                {
                    var userNumber = Message.From;
                    var userText = GetUserText(Message);

                    //List<object> listObjectsMessage = new List<object>();

                    //#region chatgpt
                    //var responseChatGPT = await _chatGPTService.Execute(userText);
                    //var objectMesage = _util.TextMessage(responseChatGPT, userNumber);
                    //listObjectMessage.Add(objectMesage);
                    //#endregion

                    //foreach (var item in listObjectsMessage)
                    //{
                    //    await _whatsappCloudSendMessage.Execute(item);

                    //}

                    // Process asynchronously to avoid timeout
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            var responseChatGPT = await _chatGPTService.Execute(userText);
                            var objectMessage = _util.TextMessage(responseChatGPT, userNumber);
                            await _whatsappCloudSendMessage.Execute(objectMessage);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error processing message for {User}", userNumber);
                        }
                    });
                }

                return Ok("EVENT_RECEIVED");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in webhook");
                
                return Ok("EVENT_RECEIVED");

            }

        }

        private string GetUserText(Message message)
        {
            string TypeMessage = message.Type;

            if (TypeMessage.ToUpper() == "TEXT")
            {
                return message.Text.Body;
            }
            else if (TypeMessage.ToUpper() == "INTERACTIVE")
            {
                string interactiveType = message.Interactive.Type;

                if (interactiveType.ToUpper() == "LIST_REPLY")
                {
                    return message.Interactive.List_Reply.Title;
                }
                else if (interactiveType.ToUpper() == "BUTTON_REPLY")
                {
                    return message.Interactive.Button_Reply.Title;
                }
                else
                {
                    return string.Empty;
                }
            }
            else
            {
                return string.Empty;
            }
        }

        private bool IsValidWebhook(HttpRequest request)
        {
            try
            {
                
                string signature = request.Headers["X-Hub-Signature-256"].ToString();

                if (string.IsNullOrEmpty(signature))
                {
                    return false;
                }

               
                string requestBody;
                using (var reader = new StreamReader(request.Body, Encoding.UTF8, true, 1024, true))
                {
                    requestBody = reader.ReadToEndAsync().Result;
                }

                
                string appSecret = _configuration["WhatsApp:AppSecret"];

                
                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(appSecret));
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(requestBody));
                string expectedSignature = "sha256=" + BitConverter.ToString(hash).Replace("-", "").ToLower();

                
                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(signature),
                    Encoding.UTF8.GetBytes(expectedSignature));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating webhook");
                return false;
            }
        }
    }


}
