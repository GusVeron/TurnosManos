using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DominioTurnos;
using Datos;

namespace NegocioTurnos
{
    public class NegocioTurno
    {
        public List<Turno> listar()
        {
			AccesoDatos datos = new AccesoDatos();
			List<Turno> lista = new List<Turno>();

			try
			{
				datos.setearConsulta("select T.Id, C.Nombre as Cliente, S.Nombre as Servicio, T.Fecha, T.HoraInicio, T.HoraFin, T.Estado from TURNOS T join CLIENTES C on T.IdCliente = C.Id join SERVICIOS S on T.IdServicio = S.Id where T.Estado != 'Cancelado'");
				datos.ejecutarLectura();

				while (datos.Lector.Read())
				{
					Turno aux = new Turno();

					aux.Id = (int)datos.Lector["Id"];
					aux.Cliente = new Cliente();
					aux.Cliente.Nombre = (string)datos.Lector["Cliente"];
					aux.Servicio = new Servicio();
					aux.Servicio.Nombre = (string)datos.Lector["Servicio"];
					aux.Fecha = (DateTime)datos.Lector["Fecha"];
					aux.HoraInicio = (TimeSpan)datos.Lector["HoraInicio"];
					aux.HoraFin = (TimeSpan)datos.Lector["HoraFin"];
					aux.Estado = (string)datos.Lector["Estado"];

					lista.Add(aux);
				}

				return lista;
			}
			catch (Exception ex)
			{

				throw ex;
			}
			finally
			{
				datos.cerrarConexion();
			}
        }

		public void agregar(Turno nuevo)
		{
			AccesoDatos datos = new AccesoDatos();

			try
			{
				datos.setearConsulta("insert into TURNOS (IdCliente, IdServicio, Fecha, HoraInicio, HoraFin, Estado, Observaciones) values (@IdCliente, @IdServicio, @Fecha, @HoraInicio, @HoraFin, @Estado, @Observaciones)");
				datos.setearParametro("@IdCliente", nuevo.Cliente.Id);
				datos.setearParametro("@IdServicio", nuevo.Servicio.Id);
				datos.setearParametro("@Fecha", nuevo.Fecha);
				datos.setearParametro("@HoraInicio", nuevo.HoraInicio);
				datos.setearParametro("@HoraFin", nuevo.HoraFin);
				datos.setearParametro("@Estado", nuevo.Estado);
				datos.setearParametro("@Observaciones", nuevo.Observaciones ?? (object)DBNull.Value);
				datos.ejecutarAccion();
			}
			catch (Exception ex)
			{

				throw ex;
			}
			finally
			{
				datos.cerrarConexion();
			}
		}

		public void modificar(Turno turno)
		{
			AccesoDatos datos = new AccesoDatos();
			try
			{
				datos.setearConsulta("update TURNOS set IdCliente = @Cliente, IdServicio = @Servicio, Fecha = @Fecha, HoraInicio = @HoraInicio, HoraFin = @HoraFin, Estado = @Estado where Id = @Id");
				datos.setearParametro("@Cliente", turno.Cliente.Id);
				datos.setearParametro("@Servicio", turno.Servicio.Id);
				datos.setearParametro("@Fecha", turno.Fecha);
				datos.setearParametro("@HoraInicio", turno.HoraInicio);
				datos.setearParametro("@HoraFin", turno.HoraFin);
				datos.setearParametro("@Estado", turno.Estado);
				datos.setearParametro("@Id", turno.Id);
				datos.ejecutarAccion();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				datos.cerrarConexion();
			}
		}

		public void eliminar(int id)
		{
			AccesoDatos datos = new AccesoDatos();

			try
			{
                datos.setearConsulta("update TURNOS set Estado = 'Cancelado' where Id = @Id");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
			catch (Exception ex)
			{

				throw ex;
			}
		}

		public List<Turno> filtrar(string campo, string criterio, string filtro)
		{
			List<Turno> lista = new List<Turno>();
			AccesoDatos datos = new AccesoDatos();

			try
			{
				string consulta = "select T.Id, C.Nombre as Cliente, S.Nombre as Servicio, T.Fecha, T.HoraInicio, T.HoraFin, T.Estado from TURNOS T join CLIENTES C on T.IdCliente = C.Id join SERVICIOS S on T.IdServicio = S.Id where T.Estado != 'Cancelado' and ";

				if (campo == "Cliente")
				{
					switch (criterio)
					{
						case "Comienza con":
							consulta += "C.Nombre like '" + filtro + "%' ";
							break;
						case "Termina con":
							consulta += "C.Nombre like '%" + filtro + "'";
							break;
						default:
							consulta += "C.Nombre like '%" + filtro + "%'";
							break;
					}
				}
				else if (campo == "Servicio")
				{
					switch (criterio)
					{
						case "Comienza con":
							consulta += "S.Nombre like '" + filtro + "%' ";
							break;
						case "Termina con":
							consulta += "S.Nombre like '%" + filtro + "'";
							break;
						default:
							consulta += "S.Nombre like '%" + filtro + "%'";
							break;
					}
				}
				else if (campo == "Estado")
				{
					switch (criterio)
					{
						case "Comienza con":
							consulta += "T.Estado like '" + filtro + "%' ";
							break;
						case "Termina con":
							consulta += "T.Estado like '%" + filtro + "'";
							break;
						default:
							consulta += "T.Estado like '%" + filtro + "%'";
							break;
					}
				}
				else
				{
                    DateTime fecha = DateTime.Parse(filtro);

                    switch (criterio)
                    {
                        case "Mayor a":
                            consulta += "T.Fecha > '" + fecha.ToString("yyyy-MM-dd") + "'";
                            break;

                        case "Menor a":
                            consulta += "T.Fecha < '" + fecha.ToString("yyyy-MM-dd") + "'";
                            break;

                        default:
                            consulta += "T.Fecha = '" + fecha.ToString("yyyy-MM-dd") + "'";
                            break;
                    }
                }

				datos.setearConsulta(consulta);
				datos.ejecutarLectura();

				while (datos.Lector.Read())
				{
					Turno aux = new Turno();
					aux.Id = (int)datos.Lector["Id"];
					aux.Cliente = new Cliente();
					aux.Cliente.Nombre = (string)datos.Lector["Cliente"];
					aux.Servicio = new Servicio();
					aux.Servicio.Nombre = (string)datos.Lector["Servicio"];
					aux.Fecha = (DateTime)datos.Lector["Fecha"];
					aux.HoraInicio = (TimeSpan)datos.Lector["HoraInicio"];
					aux.HoraFin = (TimeSpan)datos.Lector["HoraFin"];
					aux.Estado = (string)datos.Lector["Estado"];

					lista.Add(aux);
				}

				return lista;
			}
			catch (Exception ex)
			{

				throw ex;
			}
		}
    }
}
