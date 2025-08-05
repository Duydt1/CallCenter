namespace OmiZns.Models.Responses
{
	public class ZaloOAResponseModel
	{
		public int Id { get; set; }
		public string Oa_Id { get; set; }
		public string Oa_Name { get; set; }
		public string App_Id { get; set; }
		public string Secret_Key { get; set; }
		public string Refresh_Token { get; set; }
		public string Access_Token { get; set; }
		public int Expires_In { get; set; }
		public DateTime Expires_Date { get; set; }
		public DateTime Refresh_Date { get; set; }
		public string Refresh_Result { get; set; }
		public string Exception { get; set; }
	}
}
