using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace StudentWebApi.Models
{
    public class Student
    {
        [Key]
        public int Rn { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Batch { get; set; } = string.Empty;
        public int Marks { get; set; }
    }
}