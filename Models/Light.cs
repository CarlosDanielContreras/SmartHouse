using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace SmartHouse.Models
{
    [Table("lights")]
    public class Light : BaseModel
    {
        [PrimaryKey("id")]
        public long Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("is_on")]
        public bool IsOn { get; set; }

        [Column("owner")]
        public string? Owner { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}