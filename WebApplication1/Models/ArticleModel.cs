using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Article
    {
        [Required]
        public string Title { get; set; } = "";
        [Required]
        public string Content { get; set; }="";

    }
}
