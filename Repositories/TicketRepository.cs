using Microsoft.EntityFrameworkCore;
using OmiZns.Data;

namespace OmiZns.Repositories
{
	public interface ITicketRepository
	{
		Task<IEnumerable<Ticket>> GetAllAsync();
		Task<Ticket?> GetByIdAsync(Guid id);
		Task<Ticket> CreateAsync(Ticket ticket);
		Task<bool> UpdateAsync(Ticket ticket);
		Task<bool> DeleteAsync(Guid id);
	}
	public class TicketRepository(AppDBContext context) : ITicketRepository
	{
		private readonly AppDBContext _context = context;

		public async Task<IEnumerable<Ticket>> GetAllAsync()
		{
			return await _context.Set<Ticket>().ToListAsync();
		}

		public async Task<Ticket?> GetByIdAsync(Guid id)
		{
			return await _context.Set<Ticket>().FindAsync(id);
		}

		public async Task<Ticket> CreateAsync(Ticket ticket)
		{
			ticket.Id = Guid.NewGuid();
			ticket.CreatedAt = DateTime.UtcNow;
			_context.Set<Ticket>().Add(ticket);
			await _context.SaveChangesAsync();
			return ticket;
		}

		public async Task<bool> UpdateAsync(Ticket ticket)
		{
			var existing = await _context.Set<Ticket>().FindAsync(ticket.Id);
			if (existing == null) return false;
			ticket.UpdatedAt = DateTime.UtcNow;
			_context.Entry(existing).CurrentValues.SetValues(ticket);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> DeleteAsync(Guid id)
		{
			var ticket = await _context.Set<Ticket>().FindAsync(id);
			if (ticket == null) return false;

			_context.Set<Ticket>().Remove(ticket);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
