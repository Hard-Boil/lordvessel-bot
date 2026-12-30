using System.Net;
using System.Text;
using System.Text.Json;
using NetCord;
using NetCord.Gateway;
using NetCord.Logging;

using NetCord.Rest;

public class Program
{

    private const int ServerPort = 7777;
    private GatewayClient client;
    private MessageList currentMessages = new();

    public static void Main(string[] args)
    {
        new Program();
    }

    public Program()
    {
        InitializeBot();
        InitializeHTTPServer();

        Console.WriteLine("Server started.");

        while (true)
        {
            Thread.Sleep(20);
        }
    }

    public async void InitializeHTTPServer()
    {
        HttpListener listener = new HttpListener();
        listener.Prefixes.Add("http://+:8080/");
        listener.Start();
        while (true)
        {
            var context = await listener.GetContextAsync();
            _ = Task.Run(() => HandleRequest(context));
        }
    }

    public async void InitializeBot()
    {
        client = new(new BotToken("token"), new GatewayClientConfiguration
        {
            Logger = new ConsoleLogger(),
        });

        await client.StartAsync();
        await Task.Delay(-1);
    }

    public async void SendToDiscord(string message, ulong channelID)
    {
        MessageProperties p = new MessageProperties();
        p.Content = message;
        await client.Rest.SendMessageAsync(channelID, p);
    }

    public void HandleRequest(HttpListenerContext context)
    {
        try
        {
            Console.WriteLine("Received request");
            string path = context.Request.Url.AbsolutePath;

            if (path == "/error")
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                SendToDiscord("**" + reader.ReadToEnd() + "**", 1562265436396068864);

                context.Response.StatusCode = 200;
                context.Response.Close();
            } else
            if (path == "/score")
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                SendToDiscord("**" + reader.ReadToEnd() + "**", 1562265378938159125);

                context.Response.StatusCode = 200;
                context.Response.Close();
            } else
            if (path == "/feedback")
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                SendToDiscord("**" + reader.ReadToEnd() + "**", 1562885365822521445);

                context.Response.StatusCode = 200;
                context.Response.Close();
            } else
            if(path == "/message")
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                string[] splitMessage = reader.ReadToEnd().Split(',');
                string name = splitMessage[0];
                Message msg = new Message
                {
                    Content = splitMessage[1],
                    XLoc = float.Parse(splitMessage[2]),
                    YLoc = float.Parse(splitMessage[3]),
                    ZLoc = float.Parse(splitMessage[4])
                };
                currentMessages.Messages.Add(msg);

                SendToDiscord("```ansi\n\u001b[1;32m" + name + "\u001b[0m has left a message at (\u001b[1;36m" + msg.XLoc + "\u001b[0m, \u001b[1;36m" + msg.YLoc + "\u001b[0m, \u001b[1;36m" + msg.ZLoc + "\u001b[0m):\n\u001b[1;33m" + msg.Content + "\u001b[0m\n```", 1587643449144770761);
                
                context.Response.StatusCode = 200;
                context.Response.Close();
            } else
            if(path == "/messagerequest")
            {
                Console.WriteLine("Current Message: " + JsonSerializer.Serialize(currentMessages.Messages.ToArray()) + " " + currentMessages.Messages.Count);
                var options = new JsonSerializerOptions()
                {
                    IncludeFields = true,
                };
                string jsonResponse = JsonSerializer.Serialize(currentMessages.Messages.ToArray(), options);
                byte[] buffer = Encoding.UTF8.GetBytes(jsonResponse);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.StatusCode = 200;
                context.Response.Close();
            }
            else
            {
                context.Response.StatusCode = 404;
                context.Response.Close();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

}

[Serializable]
public class MessageList
{
    public List<Message> Messages = new();
}

[Serializable]
public class Message
{
    public string Content = "";
    public float XLoc;
    public float YLoc;
    public float ZLoc;
}