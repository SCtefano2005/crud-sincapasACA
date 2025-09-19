using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;




namespace crud_sincapas
{
    internal class Conexiondb
    {
        private SqlConnection conexion = new SqlConnection(
            "Server=localhost;Database=Neptuno;User Id=Stefano;Password=mankaUqiti;TrustServerCertificate=True;"
        );

        public SqlConnection AbrirConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();
            return conexion;
        }

        public SqlConnection CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
            return conexion;
        }
    }
}
