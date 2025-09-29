using System.ComponentModel.DataAnnotations;

namespace _NET24FilmBorrowSystem.Models
{

    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public int ReleaseYear { get; set; }

        public List<UserMovies> UserMovies { get; set; }
    }

}
