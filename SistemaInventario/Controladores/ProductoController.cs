using SistemaInventario.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaInventario.Controladores
{
    public class ProductoController
    {

        private string stringConexion = ConfigurationManager.ConnectionStrings["CadenaInventario"].ConnectionString;

        public DataTable obtenerProductos()
        {
            DataTable tablaProductos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(stringConexion))
            {

                using (SqlCommand comando = new SqlCommand("spSeleccionarTodosProductos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        conexion.Open();
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            tablaProductos.Load(reader);
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al cargar productos de la base de datos.", ex);
                    }
                }
            }
            return tablaProductos;
        }

        public void registrarProducto(Producto productoNuevo)
        {
            using (SqlConnection conexion = new SqlConnection(stringConexion))
            {
                using (SqlCommand comando = new SqlCommand("spInsertarProducto", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.AddWithValue("@Nombre", productoNuevo.NombreProducto);
                    comando.Parameters.AddWithValue("@Precio", productoNuevo.PrecioProducto);
                    comando.Parameters.AddWithValue("@Cantidad", productoNuevo.CantidadProducto);
                    comando.Parameters.AddWithValue("@Descripcion", productoNuevo.DescripcionProducto);

                    try
                    {
                        conexion.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al insertar el producto.", ex);
                    }
                }
            }
        }

        public void actualizarProducto(Producto productoModificado)
        {
            using (SqlConnection conexion = new SqlConnection(stringConexion))
            {
                using (SqlCommand comando = new SqlCommand("spActualizarProducto", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.AddWithValue("@ID", productoModificado.IdProducto);
                    comando.Parameters.AddWithValue("@Nombre", productoModificado.NombreProducto);
                    comando.Parameters.AddWithValue("@Precio", productoModificado.PrecioProducto);
                    comando.Parameters.AddWithValue("@Cantidad", productoModificado.CantidadProducto);
                    comando.Parameters.AddWithValue("@Descripcion", productoModificado.DescripcionProducto);

                    try
                    {
                        conexion.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al actualizar el producto.", ex);
                    }
                }
            }
        }

        public void eliminarProducto(int idProducto)
        {
            using (SqlConnection conexion = new SqlConnection(stringConexion))
            {
                using (SqlCommand comando = new SqlCommand("spEliminarProducto", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@ID", idProducto);

                    try
                    {
                        conexion.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al eliminar el producto.", ex);
                    }
                }
            }
        }
    }
}