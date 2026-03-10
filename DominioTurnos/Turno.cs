using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DominioTurnos
{
    public class Turno
    {
       public int Id { get; set; }
       public Cliente Cliente { get; set; }
       public Servicio Servicio { get; set; }
       public DateTime Fecha { get; set; }
       public TimeSpan HoraInicio { get; set; }
       public TimeSpan HoraFin { get; set; }
       public string Estado { get; set; }
       public string Observaciones { get; set; }
    }
}
