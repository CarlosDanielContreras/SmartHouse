using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace SmartHouse.Models
{
    [Table("light_events")]
    public class LightEvent : BaseModel
    {
        [PrimaryKey("id")]
        public long Id { get; set; }

        [Column("light_id")]
        public long LightId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("action")]
        public string Action { get; set; } = string.Empty;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now; // Valor por defecto

        // Propiedades para la UI (no van a la BD)
        [Column(ignoreOnInsert: true, ignoreOnUpdate: true)]
        public string? LightName { get; set; }
        
        [Column(ignoreOnInsert: true, ignoreOnUpdate: true)]
        public string ActionDescription 
        { 
            get { return Action == "ON" ? "Encendida" : "Apagada"; } 
        }
        
        [Column(ignoreOnInsert: true, ignoreOnUpdate: true)]
        public string TimeDescription 
        { 
            get 
            { 
                if (CreatedAt == DateTime.MinValue || CreatedAt.Year == 1)
                    return "Fecha no disponible";
                    
                return CreatedAt.ToString("dd/MM/yyyy HH:mm"); 
            } 
        }
    }
}