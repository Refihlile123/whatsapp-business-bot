using WhatsappNet.Api.Services.OpenAI.ChatGPT;
using WhatsappNet.Api.Services.WhatsappCloud.SendMessage;
using WhatsappNet.Api.Util;

var builder = WebApplication.CreateBuilder(args);


builder.Configuration.AddJsonFile("appsettings.json")
    .AddEnvironmentVariables();


builder.Services.AddControllers();
builder.Services.AddSingleton<IUtil, Util>();
builder.Services.AddScoped<IChatGPTService, ChatGPTService>();


builder.Services.AddHttpClient<IWhatsappCloudSendMessage, WhatsappCloudSendMessage>(client =>
{
    client.BaseAddress = new Uri("https://graph.facebook.com");
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
