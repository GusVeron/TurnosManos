using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DominioTurnos;
using Datos;

namespace NegocioTurnos
{
    public class NegocioCliente
    {
        public List<Cliente> listar()
        {
			List<Cliente> lista = new List<Cliente>();
			AccesoDatos datos = new AccesoDatos();

			try
			{
				datos.setearConsulta("select C.Id, C.Nombre, C.Telefono, C.Email, C.Observaciones, C.Activo from CLIENTES C where C.Activo = 1");
				datos.ejecutarLectura();

				while (datos.Lector.Read())
				{
					Cliente aux = new Cliente();

					aux.Id = (int)datos.Lector["Id"];
					aux.Nombre = (string)datos.Lector["Nombre"];
					aux.Telefono = (string)datos.Lector["Telefono"];

                    if (!(datos.Lector["Email"] is DBNull))
                        aux.Email = (string)datos.Lector["Email"];

                    if (!(datos.Lector["Observaciones"] is DBNull))
                        aux.Observaciones = (string)datos.Lector["Observaciones"];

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

		public void agregar(Cliente nuevoCliente)
		{
			AccesoDatos datos = new AccesoDatos();

			try
			{
				datos.setearConsulta("insert into CLIENTES (Nombre, Telefono, Email, Activo) values (@Nombre, @Telefono, @Email, 1)");
				datos.setearParametro("@Nombre", nuevoCliente.Nombre);
				datos.setearParametro("@Telefono", nuevoCliente.Telefono);
				datos.setearParametro("@Email", nuevoCliente.Email);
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

		public void modificar(Cliente cliente)
		{
			AccesoDatos datos = new AccesoDatos();

			try
			{
				datos.setearConsulta("update CLIENTES set Nombre = @Nombre, Telefono = @Telefono, Email = @Email where Id = @Id");
				datos.setearParametro("@Nombre", cliente.Nombre);
				datos.setearParametro("@Telefono", cliente.Telefono);
				datos.setearParametro("@Email", cliente.Email);
				datos.setearParametro("@Id", cliente.Id);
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
				datos.setearConsulta("update CLIENTES set Activo = 0 where Id = @Id");
				datos.setearParametro("@Id", id);
				datos.ejecutarAccion();
			}
			catch (Exception ex)
			{

				throw ex;
			}
		}

        public List<Cliente> filtrar(string filtro)
        {
            List<Cliente> lista = new List<Cliente>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                string consulta = "select Id, Nombre, Telefono, Email, Activo from CLIENTES where Activo = 1 and Nombre like '%" + filtro + "%'";

                datos.setearConsulta(consulta);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Cliente aux = new Cliente();

                    aux.Id = (int)datos.Lector["Id"];
                    aux.Nombre = (string)datos.Lector["Nombre"];

                    aux.Telefono = datos.Lector["Telefono"] != DBNull.Value ? (string)datos.Lector["Telefono"] : "";
                    aux.Email = datos.Lector["Email"] != DBNull.Value ? (string)datos.Lector["Email"] : "";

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
