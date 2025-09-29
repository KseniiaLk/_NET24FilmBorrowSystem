using System.ComponentModel.DataAnnotations;

namespace _NET24FilmBorrowSystem.Models
{
 
        public class User
        {
            [Key]
            public int Id { get; set; }

            public string Name { get; set; }

            public string Email { get; set; }

            public List<UserMovies> UserMovies { get; set; }
        }

    }
