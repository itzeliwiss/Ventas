using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Usuario
    {
        // Se creó una instancia para llamar la capa CD_Usuario de la capa de datos.
        public CD_Usuario objcd_usuario = new CD_Usuario();

        public List<Usuario> Listar()
        {
            // Llama al método Listar() de CD_Usuario y devuelve la lista de usuarios.
            return objcd_usuario.Listar();
        }
    }
}
