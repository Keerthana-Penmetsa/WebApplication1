using System;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionApp1.ServiceBusTrigger;

public class Function
{

    private readonly ILogger<Function> _logger;


    public Function(ILogger<Function> logger)

    {

        _logger = logger;

    }


    [Function(nameof(Function))]

    public async Task Run(

        [ServiceBusTrigger("Keerthana", Connection = "Servicebus")]

       string message)

    {

        _logger.LogInformation($"Received: {message}");

    }

}