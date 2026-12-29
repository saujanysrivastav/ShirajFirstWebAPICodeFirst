using System.ComponentModel.DataAnnotations;

namespace ShirajFirstWebAPICodeFirst.Models
{
    public class User
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public string? username { get; set; }

        public string? password { get; set; }

        [Required]
        public string? email { get; set; }

        [Required]

        public string? roleId { get; set; }

        public string? roleName { get; set; }
    }
}
