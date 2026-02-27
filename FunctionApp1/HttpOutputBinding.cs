using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionApp1;

public class HttpOutputBinding
{
    private readonly ILogger<HttpOutputBinding> _logger;

    public HttpOutputBinding(ILogger<HttpOutputBinding> logger)
    {
        _logger = logger;
    }

    [Function("HttpOutputBinding")]
    public MultiResponse Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        var message = "Hello,  Azure Functions with HTTP output binding!";
        //Return response to both http trigger and storage output binding.
        return new MultiResponse()
        {
            Messages = new string[] { message },
            HttpResponse = new OkObjectResult("Message sent to the queue successfully!")
        };
    }
}

//Allow you to write to the Storage Queue named outqueue and HTTP success message.
public class MultiResponse
{//multiple messages to be sent to the queue as QueueOutput attribute is applied to the string array. 
    [QueueOutput("outqueue", Connection ="AzureWebJobsStorage")]
    public string[] Messages { get; set; }
    [HttpResult]
    public IActionResult HttpResponse { get; set; }
}