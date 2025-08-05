using System.Text.Json.Serialization;
namespace OmiZns.Models.Requests
{
	public class ZnsRequestModel
	{
		[JsonPropertyName("phone")]
		public string Phone { get; set; }

		[JsonPropertyName("template_id")]
		public string TemplateId { get; set; }

		[JsonPropertyName("tracking_id")]
		public string TrackingId { get; set; }

		[JsonPropertyName("template_data")]
		public TemplateData TemplateData { get; set; }
	}

	public class TemplateData
	{
		[JsonPropertyName("received_time")]
		public string ReceivedTime { get; set; }

		[JsonPropertyName("expected_date")]
		public string ExpectedDate { get; set; }

		[JsonPropertyName("receiving_location")]
		public string ReceivingLocation { get; set; }

		[JsonPropertyName("file_code")]
		public string FileCode { get; set; }

		[JsonPropertyName("customer_name")]
		public string CustomerName { get; set; }

		[JsonPropertyName("completed_date")]
		public string CompletedDate { get; set; }

		[JsonPropertyName("supplemental_info")]
		public string SupplementalInfo { get; set; }

		[JsonPropertyName("cancel_reason")]
		public string CancelReason { get; set; }

		[JsonPropertyName("contact_info")]
		public string ContactInfo { get; set; }
	}

}
