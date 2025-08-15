using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A8Etapa3OGLYGP.Models
{
    public class Solicitud
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Curp { get; set; } = "";
        public string Nss { get; set; } = "";
        public string? Comentarios { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
