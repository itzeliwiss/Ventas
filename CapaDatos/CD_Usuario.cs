using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

using System.Linq.Expressions;

namespace CapaDatos
{
    public class CD_Usuario
    {
        
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();

            //Esta linea se refiere a la configuracion realizada en la clase conexion.cs para realizar la conexion a la BD.
            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                //Verificacion de conexion.
                try{
                    //Consulta
                    string query = "select IdUsuario,Documento,NombreCompleto,Correo,Clave,Estado from usuario";

                    //SqlCommand se encarga de ejecutar los comandos.
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;




                    //Se abre la conexion.
                    oconexion.Open();


                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()){
                            // Agregar cada registro a la lista de usuarios.
                            lista.Add(new Usuario
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Documento = dr["Documento"].ToString(),
                                NombreCompleto = dr["NombreCompleto"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Clave = dr["Clave"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    //Error: Entregara tabla vacia.
                    lista = new List<Usuario>();
                    Console.WriteLine("Error al obtener usuarios: " + ex.Message);
                }
            }
            return lista;
        }
    }
}
