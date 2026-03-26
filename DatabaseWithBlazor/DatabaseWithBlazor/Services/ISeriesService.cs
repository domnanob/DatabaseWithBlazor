using DatabaseWithBlazor.Models;

namespace DatabaseWithBlazor.Services
{
    public interface ISeriesService
    {
        Task<List<Series>> GetAll();
        Task<Series> Get(int id);
        Task Create(Series series);
        Task Delete(int id);
        Task Update(Series series, int id);
    }
}
