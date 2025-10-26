using Electro_Hogar.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using DinkToPdf;
using DinkToPdf.Contracts;

namespace Electro_Hogar.Controllers
{
    public class ProductosController : Controller
    {

        string cadena = ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;

        IEnumerable<Productos> productos()
        {
            List<Productos> listado = new List<Productos>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cm = new SqlCommand("sp_listar_productos", cn);
                SqlDataReader dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    Productos producto = new Productos()
                    {
                        Id_Producto = dr.GetInt32(0),
                        Nombre = dr.GetString(1),
                        Descripcion = dr.GetString(2),
                        Categoria = dr.GetString(3),
                        Stock = dr.GetInt32(4),         
                        Precio = dr.GetDecimal(5)       
                    };
                    listado.Add(producto);
                }
                dr.Close();
            }
            return listado;
        }
        IEnumerable<Productos> paginarProductos(IEnumerable<Productos> productos, int pagina, int tamanoPagina)
        {
            return productos
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToList();
        }



        Productos obtenerProducto(int Id_Producto)
        {
            Productos producto = new Productos();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_obtener_producto @Id_Producto", cn);
                cmd.Parameters.AddWithValue("@Id_Producto", Id_Producto);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    producto = new Productos()
                    {
                        Id_Producto = dr.GetInt32(0),
                        Nombre = dr.GetString(1),
                        Descripcion = dr.GetString(2),
                        Categoria = dr.GetString(3),
                        Stock = dr.GetInt32(4),
                        Precio = dr.GetDecimal(5)
                    };
                }
                dr.Close();
            }
            return producto;
        }

        IEnumerable<Productos> filtrarProductos(string filtro)
        {
            List<Productos> filtroProductos = new List<Productos>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_filtrar_productos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@filtro", filtro);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    filtroProductos.Add(new Productos()
                    {
                        Id_Producto = dr.GetInt32(0),
                        Nombre = dr.GetString(1),
                        Descripcion = dr.GetString(2),
                        Categoria = dr.GetString(3),
                        Stock = dr.GetInt32(4),
                        Precio = dr.GetDecimal(5),
                    });
                }
                dr.Close();
            }
            return filtroProductos;
        }

        public ActionResult Index(string filtro = "", int pagina = 1)
        {
            if (Session["carrito"] == null)
            {
                Session["carrito"] = JsonConvert.SerializeObject(new List<Productos>());
            }

            var listadoProductos = filtrarProductos(filtro);
            int tamanoPagina = 12; 

            
            var productosPaginados = paginarProductos(listadoProductos, pagina, tamanoPagina);
            int totalRegistros = listadoProductos.Count();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / tamanoPagina);

           
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.pagproductos = filtro;
            ViewBag.nroRegistros = totalRegistros;
            ViewBag.HayFiltro = !string.IsNullOrEmpty(filtro);

            return View(productosPaginados);
        }

        public ActionResult Select(int Id = 0)
        {
            Productos reg = obtenerProducto(Id);
            Registro registro = new Registro()
            {
                Id_Producto = reg.Id_Producto,
                Nombre = reg.Nombre,
                Descripcion = reg.Descripcion,
                Categoria = reg.Categoria,
                Precio = reg.Precio,
            };

            return View(registro);
        }

        [HttpPost]
        public ActionResult Select(int Id, int cantidad)
        {
            Productos reg = obtenerProducto(Id);
            List<Registro> auxiliar = new List<Registro>();
            if (Session["carrito"] != null)
            {
                auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);
            }

            Registro item = auxiliar.FirstOrDefault(p => p.Id_Producto == Id);
            if (item != null)
            {
                item.Cantidad += cantidad;
            }
            else
            {
                item = new Registro()
                {
                    Id_Producto = reg.Id_Producto,
                    Nombre = reg.Nombre,
                    Descripcion = reg.Descripcion,
                    Categoria = reg.Categoria,
                    Precio = reg.Precio,
                    Cantidad = cantidad
                };
                auxiliar.Add(item);
            }

            Session["carrito"] = JsonConvert.SerializeObject(auxiliar);
            return RedirectToAction("Carrito");
        }

        public ActionResult Carrito()
        {
            if (Session["carrito"] == null)
                return RedirectToAction("Index");

            List<Registro> auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);

            if (auxiliar.Count == 0)
                return RedirectToAction("Index");

            return View(auxiliar);
        }

        public ActionResult Delete(int id)
        {
            List<Registro> auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);
            Registro item = auxiliar.FirstOrDefault(s => s.Id_Producto == id);
            if (item != null)
            {
                auxiliar.Remove(item);
                Session["carrito"] = JsonConvert.SerializeObject(auxiliar);
            }
            return RedirectToAction("Carrito");
        }

        public ActionResult Pedido()
        {
            var jsonCarrito = Session["carrito"] as string;
            if (string.IsNullOrEmpty(jsonCarrito)) return RedirectToAction("Index");

            var auxiliar = JsonConvert.DeserializeObject<List<Registro>>(jsonCarrito);
            if (auxiliar == null || auxiliar.Count == 0) return RedirectToAction("Index");

            ViewBag.carrito = auxiliar;
            return View(new Pedido());
        }

        [HttpPost]
        public ActionResult Pedido(Pedido reg)
        {
            if (!ModelState.IsValid)
            {
                var jsonCarrit = Session["carrito"] as string;
                if (string.IsNullOrEmpty(jsonCarrit)) return RedirectToAction("Index", "Mensaje");

                var auxiliar = JsonConvert.DeserializeObject<List<Registro>>(jsonCarrit);
                ViewBag.carrito = auxiliar;
                return View(reg);
            }

            var jsonCarrito = Session["carrito"] as string;
            if (string.IsNullOrEmpty(jsonCarrito)) return RedirectToAction("Index", "Mensaje");

            var carritoItems = JsonConvert.DeserializeObject<List<Registro>>(jsonCarrito);
            if (carritoItems == null || carritoItems.Count == 0) return RedirectToAction("Index", "Mensaje");

            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["cadena"].ConnectionString))
            {
                cn.Open();
                SqlTransaction tr = cn.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    IEnumerable<Registro> auxiliar = JsonConvert.DeserializeObject<List<Registro>>((string)Session["carrito"]);

                    SqlCommand cmd = new SqlCommand("sp_insertar_clientes", cn, tr);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@NumPedido", SqlDbType.VarChar, 8).Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@Dni", reg.Dni);
                    cmd.Parameters.AddWithValue("@Nombre", reg.Nombre);
                    cmd.Parameters.AddWithValue("@Telefono", reg.Telefono);
                    cmd.Parameters.AddWithValue("@Correo", reg.Correo);
                    cmd.Parameters.AddWithValue("@Direccion", reg.Direccion);
                    cmd.ExecuteNonQuery();

                    string IdPedido = cmd.Parameters["@NumPedido"].Value.ToString();

                    foreach (var item in auxiliar)
                    {
                        cmd = new SqlCommand("sp_insertar_Pedido_detalle", cn, tr);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NumPedido", IdPedido);
                        cmd.Parameters.AddWithValue("@Id_Producto", item.Id_Producto);
                        cmd.Parameters.AddWithValue("@Precio", item.Precio);
                        cmd.Parameters.AddWithValue("@Cantidad", item.Cantidad);
                        cmd.ExecuteNonQuery();
                    }

                    tr.Commit();
                    mensaje = $"Se ha registrado el pedido de número {IdPedido} exitosamente";
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                    tr.Rollback();
                }
                finally { cn.Close(); }
            }
            return RedirectToAction("Mensaje", new { msj = mensaje });
        }

        public ActionResult Mensaje(string msj)
        {
            ViewBag.mensaje = msj;
            Session.Abandon();
            return View();
        }

        public ActionResult ExportarProductosExcel()
        {
            // Obtener productos del carrito
            var jsonCarrito = Session["carrito"] as string;
            if (string.IsNullOrEmpty(jsonCarrito))
                return RedirectToAction("Carrito");

            var listado = JsonConvert.DeserializeObject<List<Registro>>(jsonCarrito);

            ExcelPackage.License.SetNonCommercialPersonal("Electro_Hogar");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("ProductosCarrito");
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Nombre";
                worksheet.Cells[1, 3].Value = "Cantidad";
                worksheet.Cells[1, 4].Value = "Precio Unitario";
                worksheet.Cells[1, 5].Value = "Subtotal";

                using (var range = worksheet.Cells[1, 1, 1, 5])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }

                int row = 2;
                foreach (var item in listado)
                {
                    worksheet.Cells[row, 1].Value = item.Id_Producto;
                    worksheet.Cells[row, 2].Value = item.Nombre;
                    worksheet.Cells[row, 3].Value = item.Cantidad;
                    worksheet.Cells[row, 4].Value = item.Precio;
                    worksheet.Cells[row, 5].Value = item.Precio * item.Cantidad;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CarritoProductos.xlsx");
            }
        }


        public ActionResult ExportarProductosCsv()
        {
            // Obtener productos del carrito
            var jsonCarrito = Session["carrito"] as string;
            if (string.IsNullOrEmpty(jsonCarrito))
                return RedirectToAction("Carrito");

            var listado = JsonConvert.DeserializeObject<List<Registro>>(jsonCarrito);

            var sb = new StringBuilder();
            sb.AppendLine("ID,Nombre,Cantidad,Precio Unitario,Subtotal");

            foreach (var item in listado)
            {
                decimal subtotal = item.Precio * item.Cantidad;
                sb.AppendLine($"{item.Id_Producto},{item.Nombre},{item.Cantidad},{item.Precio},{subtotal}");
            }

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", "Pedido_Productos.csv");
        }

        public ActionResult ExportarProductosPdf()
        {
            // Obtener los ítems del carrito
            var jsonCarrito = Session["carrito"] as string;
            if (string.IsNullOrEmpty(jsonCarrito))
                return RedirectToAction("Carrito");

            var listado = JsonConvert.DeserializeObject<List<Registro>>(jsonCarrito);

            // Construir HTML para los productos del pedido
            string html = "<h2 style='text-align:center;'>Productos del Pedido</h2>";
            html += "<table border='1' cellspacing='0' cellpadding='5' style='width:100%; font-family:sans-serif;'>";
            html += "<thead><tr><th>ID</th><th>Nombre</th><th>Cantidad</th><th>Precio</th><th>Total</th></tr></thead><tbody>";

            foreach (var item in listado)
            {
                decimal total = item.Precio * item.Cantidad;
                html += $"<tr><td>{item.Id_Producto}</td><td>{item.Nombre}</td><td>{item.Cantidad}</td><td>{item.Precio.ToString("C", new CultureInfo("es-PE"))}</td><td>{total.ToString("C", new CultureInfo("es-PE"))}</td></tr>";
            }

            html += "</tbody></table>";

            // Asegurar que la DLL nativa esté accesible
            string dllPath = Server.MapPath("~/DinkToPdf/libwkhtmltox.dll");
            string dllDir = Path.GetDirectoryName(dllPath);
            string envPath = Environment.GetEnvironmentVariable("PATH");
            if (!envPath.Split(';').Any(p => p.Equals(dllDir, StringComparison.InvariantCultureIgnoreCase)))
            {
                Environment.SetEnvironmentVariable("PATH", envPath + ";" + dllDir);
            }

            // Crear el convertidor y generar el PDF
            var converter = new SynchronizedConverter(new PdfTools());
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings =
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4
                },
                Objects =
                {
                    new ObjectSettings
                    {
                        HtmlContent = html
                    }
                }
            };

            byte[] pdf = converter.Convert(doc);
            return File(pdf, "application/pdf", "Pedido_Productos.pdf");
        }


    }
}