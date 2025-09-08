using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

    [Required]
    public int AuthorId { get; set; }

        public int PublicationYear { get; set; }
    }
}
