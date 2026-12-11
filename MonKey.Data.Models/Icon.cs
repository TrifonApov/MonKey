namespace MonKey.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Icon
    {
        [Key]
        public Guid Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = null!;

        [MaxLength(260)] 
        public string Url { get; set; } = null!;

        public ICollection<Category> Categories { get; set; } 
            = new List<Category>();
    }
}
