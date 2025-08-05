using OmiZns.Commons;
using OmiZns.Data;
using OmiZns.Models.Requests;
using OmiZns.Models.Responses;
using OmiZns.Repositories;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace OmiZns.Services
{
	public interface IZnsService
	{
		Task<TicketResponseModel> SendZnsAsycn(TicketRequestModel request);
	}
	public class ZnsService(IServiceProvider serviceProvider, ILogger<ZnsService> logger) : IZnsService
	{
		private readonly ILogger<ZnsService> _logger = logger;
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		public async Task<TicketResponseModel> SendZnsAsycn(TicketRequestModel request)
		{
			var result = new TicketResponseModel();
			var url = "https://business.openapi.zalo.me/message/template";
			var templateId = 0;
			switch (request.Status)
			{
				case "Đang tiếp nhận":
					templateId = (int)ZnsTemplate.ReceivedProfileSuccess; // Template ID for Ticket
					break;
				case "Đang xử lý":
					templateId = (int)ZnsTemplate.ProcessingProfile; // Template ID for Profile
					break;
				case "Huỷ":
				case "Hủy":
					templateId = (int)ZnsTemplate.CancelledProfile; // Template ID for Profile
					break;
				case "Cần bổ sung":
					templateId = (int)ZnsTemplate.AdditionalProfile; // Template ID for Profile
					break;
				case "Hoàn thành":
					templateId = (int)ZnsTemplate.CompletedProfile; // Template ID for Profile
					break;
				default:
					_logger.LogError("Trạng thái bị sai");
					return result;
			}

			var payload = new ZnsRequestModel
			{
				Phone = NormalizePhone(request.CustomerPhone),
				TemplateId = templateId.ToString(),
				TrackingId = Guid.NewGuid().ToString(),
				TemplateData = new TemplateData
				{
					ReceivedTime = request.ReceivedDate ?? DateTime.Now.ToString("HH:mm dd/MM/yyyy"),
					ExpectedDate = request.ExpectedCompletionDate ?? DateTime.Now.ToString("HH:mm dd/MM/yyyy"),
					ReceivingLocation = request.ReceiveAddress ?? string.Empty,
					FileCode = request.ProfileCode ?? string.Empty,
					CustomerName = request.CustomerName ?? string.Empty,
					CompletedDate = DateTime.Now.ToString("HH:mm dd/MM/yyyy"),
					SupplementalInfo = request.AdditionalNote ?? string.Empty,
					CancelReason = request.CancellationReason ?? string.Empty,
					ContactInfo = request.ContactInformation ?? string.Empty
				}
			};

			var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
			{
				PropertyNamingPolicy = null, // dùng khi đã gắn JsonPropertyName
				WriteIndented = false
			});

			var sendZns = new HttpRequestMessage(HttpMethod.Post, url);

			var zaloOaService = _serviceProvider.GetRequiredService<IZaloOaService>();
			var accessToken = await zaloOaService.GetAccessTokenAsync();
			sendZns.Headers.Add("access_token", accessToken);
			sendZns.Content = new StringContent(json, Encoding.UTF8, "application/json");

			var httpClient = _serviceProvider.GetRequiredService<HttpClient>();
			try
			{
				var response = await httpClient.SendAsync(sendZns);
				if (response.IsSuccessStatusCode)
				{
					var responseContent = await response.Content.ReadAsStringAsync();
					var znsResponse = JsonSerializer.Deserialize<ZnsResponseModel>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

					if (znsResponse != null)
					{
						if (znsResponse.Error == 0)
						{
							_logger.LogInformation("✅ ZNS sent successfully!");
							result.Message = "ZNS message sent successfully.";
							result.isSuccessed = true;
							var repository = _serviceProvider.GetRequiredService<ITicketRepository>();
							await repository.CreateAsync(new Ticket
							{
								Name = request.Name,
								Topic = request.Topic,
								CurrentType = request.CurrentType,
								Description = request.Description,
								CustomerName = request.CustomerName,
								CustomerPhone = request.CustomerPhone,
								ProfileCode = request.ProfileCode,
								Status = request.Status,
								ReceivedDate = !string.IsNullOrEmpty(request.ReceivedDate) ? DateTime.ParseExact(request.ReceivedDate, "HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture) : null,
								ExpectedCompletionDate = !string.IsNullOrEmpty(request.ExpectedCompletionDate) ? DateTime.ParseExact(request.ExpectedCompletionDate, "HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture) : null,
								ReceiveAddress = request.ReceiveAddress,
								AdditionalNote = request.AdditionalNote,
								AdditionalAddress = request.AdditionalAddress,
								CancellationReason = request.CancellationReason,
								ContactInformation = request.ContactInformation,
								ZnsMessageId = znsResponse.Data != null ? znsResponse.Data.Msg_Id : "",
							});

						}
						else
						{
							_logger.LogError($"❌ ZNS failed: {znsResponse.Error} - {znsResponse.Message}");
							result.Message = $"ZNS message failed: {znsResponse.Error} - {znsResponse.Message}";
						}
					}
					else
					{
						_logger.LogError("❌ Failed to parse ZNS response JSON.");
						result.Message = "Failed to parse ZNS response JSON.";
					}
				}
				else
				{
					var errorContent = await response.Content.ReadAsStringAsync();
					_logger.LogError($"Failed to send ZNS message. Status Code: {response.StatusCode}, Error: {errorContent}");
					result.Message = $"Failed to send ZNS message. Status Code: {response.StatusCode}, Error: {errorContent}";
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "An error occurred while sending ZNS message.");
				result.Message = $"An error occurred while sending ZNS message: {ex.Message}";
			}
			return result;
		}

		private string NormalizePhone(string rawPhone)
		{
			if (string.IsNullOrWhiteSpace(rawPhone))
				return string.Empty;

			rawPhone = rawPhone.Trim();

			if (rawPhone.StartsWith("0"))
				return $"84{rawPhone[1..]}";

			return rawPhone;
		}
	}
}
