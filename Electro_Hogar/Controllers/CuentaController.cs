using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace Electro_Hogar.Controllers
{
    public class CuentaController : Controller
    {
        string cadena = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        // Vista de inicio de sesión
        public ActionResult Login()
        {
            return View();
        }

        // Procesa el inicio de sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string codigoUsuario, string contraseña)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Usuario WHERE CodigoUsuario = @usuario AND Contraseña = @clave", cn);
                cmd.Parameters.AddWithValue("@usuario", codigoUsuario);
                cmd.Parameters.AddWithValue("@clave", contraseña);

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    Session["usuario"] = codigoUsuario;
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.ErrorMessage = "Credenciales inválidas";
                return View();
            }
        }

        // Vista de registro
        public ActionResult Registrar()
        {
            return View();
        }

        // Procesa el registro de una nueva cuenta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registrar(string codigoUsuario, string contraseña)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();

                // Verificar si el usuario ya existe
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Usuario WHERE CodigoUsuario = @usuario", cn);
                checkCmd.Parameters.AddWithValue("@usuario", codigoUsuario);
                int existe = (int)checkCmd.ExecuteScalar();

                if (existe > 0)
                {
                    ViewBag.ErrorMessage = "El usuario ya existe.";
                    return View();
                }

                // Insertar el nuevo usuario
                SqlCommand cmd = new SqlCommand("INSERT INTO Usuario (CodigoUsuario, Contraseña) VALUES (@usuario, @clave)", cn);
                cmd.Parameters.AddWithValue("@usuario", codigoUsuario);
                cmd.Parameters.AddWithValue("@clave", contraseña);

                try
                {
                    cmd.ExecuteNonQuery();
                    TempData["RegistroExitoso"] = "Cuenta registrada con éxito. Ahora puedes iniciar sesión.";
                    return RedirectToAction("Login");
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = "Error al registrar: " + ex.Message;
                    return View();
                }
            }
        }

        // Cierra sesión
        public ActionResult CerrarSesion()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

    }
}
