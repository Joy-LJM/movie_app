using Microsoft.AspNetCore.Mvc;
using MoviesApp.Entities;

namespace MoviesApp.Controllers
{
    public class MovieController : Controller
    {
        MovieDbContext _movieDbContext;
        // constructor function: name same as class nam; will be called when new class
        public MovieController(MovieDbContext movieDbContext)
        {
            // assign it to our private data field so that it is avaliable for use in action methods:
            _movieDbContext = movieDbContext;
        }
        public IActionResult List()
        {
            List<Movie> movies =_movieDbContext.Movies.ToList();
            return View(movies);
        }

		[HttpGet()]
		public IActionResult Create()
        {
            return View(new Movie());
        }

        [HttpPost()]
        public IActionResult Create(Movie movie)
        {
// if the validation pass
            if (ModelState.IsValid)
            {
                _movieDbContext.Movies.Add(movie);
                _movieDbContext.SaveChanges();

                return RedirectToAction("List", "Movie");// redirect to Movie controller , List action
            }
            else
            {
                return View(movie);// movie is model pass to Create view
            }
        }
    }
}
