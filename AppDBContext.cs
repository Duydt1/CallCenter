using Microsoft.EntityFrameworkCore;
using OmiZns.Data;

namespace OmiZns
{
	public class AppDBContext : DbContext
	{
		public AppDBContext(DbContextOptions<AppDBContext> options)
		   : base(options)
		{
		}
		public DbSet<Ticket> Tickets { get; set; }
	}
}
