using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DominioTurnos
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int DuracionMin { get; set; }
        public decimal Precio { get; set; }
        public bool Activo { get; set; }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
