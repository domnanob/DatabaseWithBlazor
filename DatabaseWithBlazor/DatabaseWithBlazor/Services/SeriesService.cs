using DatabaseWithBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseWithBlazor.Services
{
    public class SeriesService : ISeriesService
    {
        private readonly AppDbContext _context;
        public SeriesService(AppDbContext context) { 
            _context = context;
        }
        public async Task<Series> Get(int id)
        {
            return _context.series.Single(x => x.Id == id);
        }

        public async Task<List<Series>> GetAll()
        {
            return await _context.series.ToListAsync();
        }
        public async Task Create(Series series)
        {
           _context.series.Add(series);
            await _context.SaveChangesAsync();
        }
        public async Task Delete(int id) {
            Series s = _context.series.Single(x => x.Id == id);
            _context.series.Remove(s);
            await _context.SaveChangesAsync();
        }
        public async Task Update(Series series, int id) { 
            Series s = _context.series.Single(y => y.Id == id);
            s.Title = series.Title;
            await _context.SaveChangesAsync();
        }
    }
}
