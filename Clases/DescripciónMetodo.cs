using PrincipalFCA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Web;

namespace PrincipalFCA.Clases
{
    public class DescripciónMetodo
    {

        public Models.Descripción ObtenerDescripción()
        {
            return new Models.Descripción()
            {
                Titulo = "Sobre Nosotros",
                Descripcion = "Creada en 1962 como Escuela de Comercio y Administración, la Facultad de Contaduría y Administración de la Universidad Autónoma de Yucatán, es el plantel más grande de la institución, con relación al número de estudiantes que atiende.\r\n\r\nForma parte del Campus de Ciencias Sociales Económico-Administrativas y Humanidades de la UADY."

            };

        }

        public Models.Descripción ObtenerDescripción1()
        {
            return new Models.Descripción()
            {

                Titulo = "Nuestros Servicios",
                Descripcion = "La labor del Departamento de Control Escolar es fundamental para la Facultad, pues en él se desarrollan múltiples procesos de administración y control de la información de los alumnos.\r\n\r\nEntre los servicios que prestamos a nuestros alumnos se encuentran:\r\nConstancias diversas.\r\nAfiliación al Seguro Facultativo del IMSS.\r\nKárdex.\r\nHistorial académico.\r\nCertificados (parciales o completos).\r\nSituación académica (estatus)."
            };

        }

        public Models.Descripción ObtenerDescripción2()
        {
            return new Models.Descripción()
            {

                Titulo = "Carreras",
                Descripcion = "La Facultad de Contaduría y Administración ofrece cuatro programas de licenciatura:\r\n\r\nLa Licenciatura de Contador Público\r\nLa Licenciatura en Mercadotecnia y Negocios Internacionales\r\nLa Licenciatura en Administración de Tecnologías de Información\r\nLa Licenciatura en Administración\r\n\r\nTodas ellas alineadas al Modelo Educativo para la Formación Integral (MEFI) de la UADY, en su actualización de 2019."
            };

        }


        public Models.Descripción ObtenerDescripción3()
        {
            return new Models.Descripción()
            {
                Titulo = "Movilidad Internacional",
                Descripcion = "La movilidad es muy popular en FCA, para estudiantes que llegan de otros lugares o que se trasladan a diferentes entidades y países. \r\n\r\nLa Facultad recibe principalmente alumnos de Alemania, España y Colombia, así como de varias entidades mexicanas. Los destinos internacionales más comunes para los estudiantes son Canadá, España y Alemania.\r\n\r\n"
            };

        }


        public Models.Noticia ObtenerNoticia()
        {
            return new Models.Noticia()
            {
                TituloNoticia = "De Finibus Bonorum et Malorum",
                DescNoticia = "Ed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.",
                Fecha = 290824

            };


        }

        public Models.Noticia ObtenerNoticia1()

        { return new Models.Noticia()
        {

            TituloNoticia = "Ex ea commodi consequatur?",
            DescNoticia = "Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt..",
            Fecha = 270824

        };
        }


        public Models.Noticia ObtenerNoticia2()
        {
            return new Models.Noticia()
            {
                TituloNoticia = "Ut enim ad minima veniam",
                DescNoticia = "Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam..",
                Fecha = 230824
            };





        }


        public List<Models.Maestro> ObtenerListaMaestro()
        {
            
            var mat1 = new Models.Maestro() 
            {
             nombre = "Alejandro",
             apellido = "Góngora",
             carrera = "Licenciatura en Administración de Tecnologías de Información",
             correo = "alejandro.gongora@correo.uady.mx"
            };


            var mat2 = new Models.Maestro()
            {
                nombre = "Ileana",
                apellido = "Vázquez",
                carrera = "Licenciatura en Administración de Tecnologías de Información",
                correo = "Ileana.vazquez@correo.uady.mx"


            };

            var mat3 = new Models.Maestro()
            {
                nombre = "Rafael",
                apellido = "Aguirre",
                carrera = "Licenciatura en Contabilidad",
                correo = "ivan.aguirre@correo.uady.mx"
            };

            var mat4 = new Models.Maestro()
            {
                nombre = "Vanessa",
                apellido = "Rodríguez",
                carrera = "Licenciatura en Contabilidad",
                correo = "vanessa.rodriguez@correo.uady.mx"
            };

            var mat5 = new Models.Maestro()
            {
                nombre = "María",
                apellido = "Rachó",
                carrera = "Licenciatura en Mercadotecnia",
                correo = "maricarmen.racho@correo.uady.mx"
            };

            var mat6 = new Models.Maestro()
            {
                nombre = "Marby",
                apellido = "Yerves",
                carrera = "Licenciatura en Mercadotecnia",
                correo = "marby.yerves@correo.uady.mx"
            };

            var mat7 = new Models.Maestro()
            {
                nombre = "Rosa",
                apellido = "Pereyra",
                carrera = "Licenciatura en Administración",
                correo = "rosa.pereyra@correo.uady.mx"
            };

            var mat8 = new Models.Maestro()
            {
                nombre = "Jennifer",
                apellido = "Encalada",
                carrera = "Licenciatura en Administración",
                correo = "jeni.mul@correo.uady.mx"
            };


            return new List<Models.Maestro> { mat1, mat2, mat3, mat4, mat5, mat6, mat7, mat8};


        }




    }
        
    }




