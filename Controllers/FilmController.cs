using Microsoft.AspNetCore.Mvc;

namespace FilmAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmController : ControllerBase
    {
        private static List<Film> filmler = new List<Film>
        {
            new Film { Id = 1, Baslik = "Inception", Yonetmen = "Christopher Nolan", Yil = 2010 },
            new Film { Id = 2, Baslik = "The Matrix", Yonetmen = "Wachowski", Yil = 1999 }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(filmler);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var film = filmler.FirstOrDefault(f => f.Id == id);
            if (film == null) return NotFound();
            return Ok(film);
        }

        [HttpPost]
        public IActionResult Add(Film film)
        {
            film.Id = filmler.Count + 1;
            filmler.Add(film);
            return Ok(film);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var film = filmler.FirstOrDefault(f => f.Id == id);
            if (film == null) return NotFound();
            filmler.Remove(film);
            return Ok("Silindi!");
        }
    }

    public class Film
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Yonetmen { get; set; }
        public int Yil { get; set; }
    }
}