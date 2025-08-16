using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BotanicaPeru.Models
{
    public class Planta
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }
        public string Origen { get; set; }
        public string Especie { get; set; }

        [Column("Altura_maxima")] 
        public decimal? AlturaMaxima { get; set; } 
        public string Notas { get; set; }
        public string ImagenUrl { get; set; }
    }
}