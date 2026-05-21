using Microsoft.Ajax.Utilities;
using PrincipalFCA.Clases;
using PrincipalFCA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PrincipalFCA.Controllers
{
    public class HomeController : Controller
    {
       
        public ActionResult Index()
        {

            var des = new DescripciónMetodo();
            var datos_lista_sec = des.ObtenerDescripción();
            var des1 = new DescripciónMetodo();
            var datos_lista_sec1 = des.ObtenerDescripción1();
            var des2 = new DescripciónMetodo();
            var datos_lista_sec2 = des.ObtenerDescripción2();
            var des3 = new DescripciónMetodo();
            var datos_lista_sec3 = des.ObtenerDescripción3();

            ViewData["Titulo"] = datos_lista_sec.Titulo;
            ViewData["Descripcion"] = datos_lista_sec.Descripcion;
            ViewData["Titulo1"] = datos_lista_sec1.Titulo;
            ViewData["Descripcion1"] = datos_lista_sec1.Descripcion;
            ViewData["Titulo2"] = datos_lista_sec2.Titulo;
            ViewData["Descripcion2"] = datos_lista_sec2.Descripcion;
            ViewData["Titulo3"] = datos_lista_sec3.Titulo;
            ViewData["Descripcion3"] = datos_lista_sec3.Descripcion;


            var not = new DescripciónMetodo();
            var datos_lista_noticia = not.ObtenerNoticia();
            var not1 = new DescripciónMetodo();
            var datos_lista_noticia1 = not.ObtenerNoticia1();
            var not2 = new DescripciónMetodo();
            var datos_lista_noticia2 = not.ObtenerNoticia2();

            ViewData["TituloNoticia"] = datos_lista_noticia.TituloNoticia;
            ViewData["DescNoticia"] = datos_lista_noticia.DescNoticia;
            ViewData["Fecha"] = datos_lista_noticia.Fecha;
            ViewData["TituloNoticia1"] = datos_lista_noticia1.TituloNoticia;
            ViewData["DescNoticia1"] = datos_lista_noticia1.DescNoticia;
            ViewData["Fecha1"] = datos_lista_noticia1.Fecha;
            ViewData["TituloNoticia2"] = datos_lista_noticia2.TituloNoticia;
            ViewData["DescNoticia2"] = datos_lista_noticia2.DescNoticia;
            ViewData["Fecha2"] = datos_lista_noticia2.Fecha;


            return View();

        }

        public ActionResult About()
        {
            return View();
        }


        public ActionResult Contact()
        {
            return View();
        }
        
        
        public ActionResult FrmInscripcion()
        {

            return View();
        }


        public ActionResult FrmMaestros()
        {

            return View();

        }

        public ActionResult DatosMaestro(string Maestro) 
        {
            var mat = new DescripciónMetodo();
            var lista_Maestros = mat.ObtenerListaMaestro();
            ViewData["nombre_maestro"] = Maestro;

            /*var resultado = lista_Maestros.Where(m =>
            m.nombre != null && m.nombre.Contains(Maestro.ToLower())
            ||(m.apellido != null && m.apellido.Contains(Maestro.ToLower()))
                ||(m.carrera != null && m.carrera.Contains(Maestro.ToLower()))
                ||(m.correo != null && m.correo.Contains(Maestro.ToLower()))).ToList();*/
            return View("DatosMaestro", lista_Maestros);
        }

        public ActionResult DatosInscripcion(FormCollection formCollection)
        {
            Estudiante e = new Estudiante();
            e.primer_nombre = formCollection["primer_nombre"];
            e.segundo_nombre = formCollection["segundo_nombre"];
            e.apellido_paterno = formCollection["apellido_paterno"];
            e.apellido_materno = formCollection["apellido_materno"];
            e.calle = formCollection["calle"];
            e.numero_exterior = formCollection["numero_exterior"];
            e.cruzamientos = formCollection["cruzamientos"];
            e.colonia = formCollection["colonia"];
            e.entidad = formCollection["entidad"];
            e.numero_telefonico = formCollection["numero_telefonico"];
            e.nacionalidad = formCollection["nacionalidad"];
            e.estado_civil = formCollection["estado_civil"];
            e.ocupacion = formCollection["ocupacion"]; 
            e.alergias = formCollection["alergias"];
            e.padecimiento = formCollection["padecimiento"];
            e.comentario = formCollection["comentario"];


            return View("DatosInscripcion", e);

        }

      




    }



}



