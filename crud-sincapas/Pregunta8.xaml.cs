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
    /// Lógica de interacción para Pregunta8.xaml
    /// </summary>
    public partial class Pregunta8 : Window
    {
        Conexiondb conexion = new Conexiondb();
        public Pregunta8()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<Proveedor> listaProveedores = new List<Proveedor>();

                using (SqlCommand cmd = new SqlCommand("BuscarProveedor", conexion.AbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parámetros
                    cmd.Parameters.AddWithValue("@nombrecontacto",
                        string.IsNullOrWhiteSpace(txtNombreContacto.Text) ? (object)DBNull.Value : txtNombreContacto.Text);

                    cmd.Parameters.AddWithValue("@ciudad",
                        string.IsNullOrWhiteSpace(txtCiudad.Text) ? (object)DBNull.Value : txtCiudad.Text);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Proveedor prov = new Proveedor
                            {
                                IdProveedor = reader.GetInt32(reader.GetOrdinal("IdProveedor")),
                                NombreCompañia = reader["NombreCompañia"].ToString(),
                                NombreContacto = reader["NombreContacto"].ToString(),
                                CargoContacto = reader["CargoContacto"].ToString(),
                                Direccion = reader["Direccion"].ToString(),
                                Ciudad = reader["Ciudad"].ToString(),
                                Region = reader["Region"].ToString(),
                                CodPostal = reader["CodPostal"].ToString(),
                                Pais = reader["Pais"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Fax = reader["Fax"].ToString(),
                                PaginaPrincipal = reader["PaginaPrincipal"].ToString()
                            };
                            listaProveedores.Add(prov);
                        }
                    }
                }

                // Mostrar en DataGrid
                dgProveedores.ItemsSource = listaProveedores;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar proveedores: " + ex.Message,
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }
    }
}
