using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }
    }
}
