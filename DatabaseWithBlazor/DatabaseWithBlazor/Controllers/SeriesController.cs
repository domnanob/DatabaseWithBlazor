using DatabaseWithBlazor.Models;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseWithBlazor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeriesController : Controller
    {
        private AppDbContext _context;

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.series.ToList());
        }
        [HttpGet("[action]")]
        public IActionResult First()
        {
            return Ok(_context.series.ToList().First());
        }
        [HttpGet("{seriesId}")]
        public IActionResult Get(int seriesId)
        {
            return Ok(_context.series.ToList().Single(x => x.Id == seriesId));
        }
        [HttpPost]
        public async Task<IActionResult> AddSeries(Series s) {
            _context.series.Add(s);
            _context.SaveChanges();
            return Created();
        }
        public SeriesController(AppDbContext context) {
            _context = context;
        }
    }
}
