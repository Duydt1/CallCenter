namespace OmiZns.Models.Responses
{
	public class ZnsQuota
	{
		public string DailyQuota { get; set; } = default!;
		public string RemainingQuota { get; set; } = default!;
	}

	public class ZnsData
	{
		public string Msg_Id { get; set; } = default!;
		public string Sent_Time { get; set; } = default!;
		public string Sending_Mode { get; set; } = default!;
		public ZnsQuota Quota { get; set; } = default!;
	}

	public class ZnsResponseModel
	{
		public int Error { get; set; }
		public string Message { get; set; } = default!;
		public ZnsData? Data { get; set; }
	}
}
