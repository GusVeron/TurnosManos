using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using DominioTurnos;

namespace NegocioTurnos
{
    public class NegocioServicio
    {
        public List<Servicio> listar()
        {
			AccesoDatos datos = new AccesoDatos();
			List<Servicio> lista = new List<Servicio>();

			try
			{
				datos.setearConsulta("select S.Id, S.Nombre, S.DuracionMin, S.Precio, S.Activo from SERVICIOS S where S.Activo = 1");
				datos.ejecutarLectura();

				while (datos.Lector.Read())
				{
					Servicio aux = new Servicio();

					aux.Id = (int)datos.Lector["Id"];
					aux.Nombre = (string)datos.Lector["Nombre"];
					aux.DuracionMin = (int)datos.Lector["DuracionMin"];
					aux.Precio = (decimal)datos.Lector["Precio"];
					aux.Activo = (bool)datos.Lector["Activo"];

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

		public void agregar(Servicio nuevo)
		{
			AccesoDatos datos = new AccesoDatos();
			try
			{
				datos.setearConsulta("insert into SERVICIOS (Nombre, DuracionMin, Precio, Activo) values (@Nombre, @DuracionMin, @Precio, 1)");
				datos.setearParametro("@Nombre", nuevo.Nombre);
				datos.setearParametro("@DuracionMin", nuevo.DuracionMin);
				datos.setearParametro("@Precio", nuevo.Precio);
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

		public void modificar(Servicio servicio)
		{
			AccesoDatos datos = new AccesoDatos();

			try
			{
				datos.setearConsulta("update SERVICIOS set Nombre = @Nombre, DuracionMin = @DuracionMin, Precio = @Precio where Id = @Id");
				datos.setearParametro("@Nombre", servicio.Nombre);
				datos.setearParametro("@DuracionMin", servicio.DuracionMin);
				datos.setearParametro("@Precio", servicio.Precio);
				datos.setearParametro("@Id", servicio.Id);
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
                datos.setearConsulta("update SERVICIOS set Activo = 0 where Id = @Id");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
			catch (Exception ex)
			{

				throw ex;
			}
		}

		public List<Servicio> filtrar(string campo, string criterio, string filtro)
		{
			List<Servicio> lista = new List<Servicio>();
			AccesoDatos datos = new AccesoDatos();

			try
			{
				string consulta = "select S.Id, S.Nombre, S.DuracionMin, S.Precio, S.Activo from SERVICIOS S where S.Activo = 1 and ";

                if (campo == "Nombre")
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
                else
                {
                    switch (criterio)
                    {
                        case "Mayor a":
                            consulta += "S.Precio > " + filtro;
                            break;

                        case "Menor a":
                            consulta += "S.Precio < " + filtro;
                            break;

                        default:
                            consulta += "S.Precio = " + filtro;
                            break;
                    }
                }

				datos.setearConsulta(consulta);
				datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Servicio aux = new Servicio();

                    aux.Id = (int)datos.Lector["Id"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.DuracionMin = (int)datos.Lector["DuracionMin"];
                    aux.Precio = (decimal)datos.Lector["Precio"];
                    aux.Activo = (bool)datos.Lector["Activo"];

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
