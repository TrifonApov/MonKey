namespace MonKey.Data.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Common;
    using Microsoft.EntityFrameworkCore;

    [Comment("The Category of the Transaction Performed")]
    [Index(nameof(OwnerId), nameof(CategoryType), nameof(Name), IsUnique = true)]
    public class Category
    {
        [Comment("Category's GUID")]
        [Key]
        public Guid Id { get; set; }

        [Comment("Category's Name")]
        [MaxLength(EntityValidation.Category.CategoryNameMaxLength)]
        public string Name { get; set; } = null!;

        [Comment("Category's Type(Income/Outcome)")]
        public CategoryType CategoryType { get; set; }

        [Comment("Category's Icon")]
        [ForeignKey(nameof(Icon))]
        public Guid IconId { get; set; }

        public Icon Icon { get; set; } = null!;

        [Comment("Category Owner's ID")]
        [ForeignKey(nameof(Owner))]
        public Guid OwnerId { get; set; }

        public ApplicationUser Owner { get; set; } = null!;

        [Comment("All Category's Transactions")]
        public ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}
