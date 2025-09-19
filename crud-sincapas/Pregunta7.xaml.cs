using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace crud_sincapas
{
    /// <summary>
    /// Lógica de interacción para Pregunta7.xaml
    /// </summary>
    public partial class Pregunta7 : Window

    {
        Conexiondb conexion = new Conexiondb();
        public Pregunta7()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, RoutedEventArgs e)
        {
            {
                List<Producto> productos = new List<Producto>();

                try
                {
                    using (SqlCommand cmd = new SqlCommand("ObtenerProductos", conexion.AbrirConexion()))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Producto prod = new Producto
                                {
                                    IdProducto = reader.GetInt32(reader.GetOrdinal("idproducto")),
                                    NombreProducto = reader["nombreProducto"].ToString(),
                                    IdProveedor = reader.GetInt32(reader.GetOrdinal("idProveedor")),
                                    IdCategoria = reader.GetInt32(reader.GetOrdinal("idCategoria")),
                                    CantidadPorUnidad = reader["cantidadPorUnidad"].ToString(),
                                    PrecioUnidad = reader.GetDecimal(reader.GetOrdinal("precioUnidad")),
                                    UnidadesEnExistencia = reader.GetInt16(reader.GetOrdinal("unidadesEnExistencia")),
                                    UnidadesEnPedido = reader.GetInt16(reader.GetOrdinal("unidadesEnPedido")),
                                    NivelNuevoPedido = reader.GetInt16(reader.GetOrdinal("nivelNuevoPedido")),
                                    Suspendido = reader.GetBoolean(reader.GetOrdinal("suspendido")),
                                    CategoriaProducto = reader["categoriaProducto"].ToString()
                                };
                                productos.Add(prod);
                            }
                        }
                    }

                    dgProductos.ItemsSource = productos;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar productos: " + ex.Message,
                                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    conexion.CerrarConexion();
                }
            }
        }
    }
}
