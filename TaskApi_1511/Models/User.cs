using System.ComponentModel.DataAnnotations;

namespace TaskApi_1511.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;
    }
}
