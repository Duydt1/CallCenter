using Azure;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OmiZns.Models.Requests;
using OmiZns.Models.Responses;
using OmiZns.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OmiZns.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class OmiZnsController(ILogger<OmiZnsController> logger, IServiceProvider serviceProvider) : ControllerBase
	{
		private readonly ILogger<OmiZnsController> _logger = logger;
		private readonly IServiceProvider _serviceProvider = serviceProvider;

		[HttpGet]
		public string Get()
		{
			_logger.LogInformation($"OmiZns API is running.");
			return "OmiZns API is running.";
		}

		[HttpPost("SendZns")]
		public async Task<ActionResult<TicketResponseModel>> SendZns([FromBody] TicketRequestModel request)
		{
			var appKey = Request.Headers["AppSecret"].FirstOrDefault();
			var config = _serviceProvider.GetRequiredService<IConfiguration>();
			var expectedAppKey = config["ApiKey:AppSecret"];
			var result = new TicketResponseModel();

			if (appKey != expectedAppKey)
			{
				_logger.LogWarning("Unauthorized request: Invalid AppKey.");
				result.Message = "Unauthorized request: Invalid AppKey.";
				return result;
			}

			if (request == null)
			{
				_logger.LogError("Request is null.");
				result.Message = "Invalid request.";
				return result;
			}
			_logger.LogInformation($"Received request to send ZNS message. Request:{JsonConvert.SerializeObject(request)}");
			var znsService = _serviceProvider.GetRequiredService<IZnsService>();
			result = await znsService.SendZnsAsycn(request);

			return result;
		}
	}
}
