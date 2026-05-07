using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvidenciaLogin
{
    public class Ficha
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public double Edad { get; set; }
        public string Ciudad { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public string Estudios { get; set; } = string.Empty;
        public string NivelIngles { get; set; } = string.Empty;
        public string Carnet { get; set; } = string.Empty; 
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
