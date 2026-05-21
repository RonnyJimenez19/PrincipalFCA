 using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PrincipalFCA.Models
{
    public class Descripción
    {
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
    }

    public class Noticia
    {
        public string TituloNoticia { get; set; }
        public string DescNoticia { get; set; }
        public int Fecha { get; set; }
    }

    public class Estudiante
    {
        public string primer_nombre { get; set; }

        public string segundo_nombre {  get; set; }

        public string apellido_paterno { get; set; }

        public string apellido_materno { get; set; }

        public string calle { get; set; }

        public string numero_exterior {  get; set; }

        public string cruzamientos { get; set; }

        public string colonia { get; set; }

        public string entidad {  get; set; }

        public string numero_telefonico {  get; set; }

        public string nacionalidad { get; set; }

        public string estado_civil { get; set; }

        public string ocupacion { get; set; }

        public string alergias { get; set; }

        public string padecimiento { get; set; }  

        public string comentario { get; set; }


        }


    public class Maestro
    {
        public string nombre { get; set; }

        public string apellido { get; set; }

        public string carrera { get; set; }

        public string correo { get; set; }

      
        
    
    }
}