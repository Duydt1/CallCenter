using OmiZns.Models.Responses;
using System.Text.Json;

namespace OmiZns.Services
{
	public interface IZaloOaService
	{
		Task<string> GetAccessTokenAsync();
	}
	public class ZaloOaService(IServiceProvider serviceProvider, ILogger<ZaloOaService> logger) : IZaloOaService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ILogger<ZaloOaService> _logger = logger;
		public async Task<string> GetAccessTokenAsync()
		{
			var config = _serviceProvider.GetRequiredService<IConfiguration>();
			var httpClient = _serviceProvider.GetRequiredService<HttpClient>();
			var oaId = config["ZaloOA:OaId"];
			var url = $"https://app.trananh.org/SMS/rest/api/GetZaloToken?oaid={oaId}";

			using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
			requestMessage.Headers.Add("X-Contacts-AppId", config["ApiKey:X-Contacts-AppId"]);
			requestMessage.Headers.Add("X-Contacts-Key", config["ApiKey:X-Contacts-Key"]);

			var response = await httpClient.SendAsync(requestMessage);
			if (!response.IsSuccessStatusCode)
			{
				_logger.LogError($"Lỗi khi gọi API lấy token: {response.StatusCode}");
			}

			var content = await response.Content.ReadAsStringAsync();
			var tokenResponse = JsonSerializer.Deserialize<ZaloOAResponseModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

			if (tokenResponse == null)
			{
				_logger.LogError("Không thể deserialize token response.");
				return string.Empty;
			}

			var accessToken = tokenResponse?.Access_Token;
			return accessToken;
		}
	}
}
