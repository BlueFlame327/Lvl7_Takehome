using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lvl7_Takehome.Models
{
    public class ActivityItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Text, ErrorMessage = "Please enter a name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date, ErrorMessage = "Date must be valid")]
        public string Date { get; set; } = string.Empty;
    }
}
