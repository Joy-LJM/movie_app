using System.ComponentModel.DataAnnotations;

namespace MoviesApp.Entities
{
//class name same as DB name, property same as DB column
    public class Movie
    {
      
        public int MovieId { get; set; } //classname+ID will set as primary key
        [Required(ErrorMessage = "Name is required.")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Rating is required.")]
        [Range(1,5, ErrorMessage = "Rating is between 1 and 5.")]
        public int? Rating { get; set; }
        [Required(ErrorMessage = "Year is required.")]
        [Range(1830, int.MaxValue, ErrorMessage = "Year can not be less than 1830.")]
        public int? Year { get; set; }

    }
}
