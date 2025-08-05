namespace OmiZns.Data
{
	public class Ticket
	{
		public Guid Id { get; set; }
		public string? Status { get; set; }
		public string? Name { get; set; }
		public string? Topic { get; set; }
		public string? CurrentType { get; set; }
		public string? Description { get; set; }
		public string? ProfileCode { get; set; }
		public string? CustomerName { get; set; }
		public string? CustomerPhone { get; set; }
		public DateTime? ReceivedDate { get; set; }
		public DateTime? ExpectedCompletionDate { get; set; }
		public string? ReceiveAddress { get; set; }
		public string? AdditionalNote { get; set; }
		public string? AdditionalAddress { get; set; }
		public string? CancellationReason { get; set; }
		public string? ContactInformation { get; set; }
		public string? ZnsMessageId { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime UpdatedAt { get; set; }
		
	}
}
