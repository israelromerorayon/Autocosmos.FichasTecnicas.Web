using Microsoft.AspNetCore.Mvc;
using Autocosmos.FichasTecnicas.Web.Models;

namespace HolaMundoMVCFull.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var message = new Mensaje { Texto = "¡Hola Mundo desde MVC!" };
            return View(message);
        }

        public ActionResult TechnicalSheet()
        {
            var viewModel = GetModel();

            return View(viewModel);

        }
        private static TechnicalSheet GetModel() {
            var categorias = new TechnicalSheet();


            categorias.Categorias["Motor"] = new Dictionary<string, string>
            {
                { "Combustible", "nafta" },
                { "Cilindrada", "1332 cc" },
                { "Potencia", "99/6000 cv/rpm" },
                { "Torque", "127/4000 N·m/rpm" },
                { "Alimentación", "inyección electrónica multipunto" },
                { "Cilindros", "4 en línea" },
                { "Válvulas", "8" },
                { "Sistema start / stop", "no" }
            };

            categorias.Categorias["Performance"] = new Dictionary<string, string>
            {
                { "Aceleración", "0-100 km/h  11,5 s" },
                { "Consumo en ciudad", "N/D" },
                { "Consumo en ruta", "N/D" },
                { "Consumo mixto", "N/D" },
                { "Velocidad máxima", "173 km/h" }
            };

            categorias.Categorias["Transmision_y_Chasis"] = new Dictionary<string, string>
            {
                { "Motor - tracción", "delantero - delantera" },
                { "Transmisión", "manual 5 velocidades" },
                { "Neumáticos", "185/60/R15" },
                { "Frenos (del. - tras.)", "discos sólidos - tambor" },
                { "Suspensión delantera", "independiente McPherson con brazos oscilantes transversales, resortes y barra estabilizadora" },
                { "Suspensión trasera", "semi-independiente con eje torsional con amortiguadores y resortes helicoidales" }
            };

            categorias.Categorias["Medidas_y_Capacidades"] = new Dictionary<string, string>
            {
                { "Largo", "3998 mm" },
                { "Ancho sin espejos", "N/D" },
                { "Ancho con espejos", "1724 mm" },
                { "Alto", "1501 mm" },
                { "Distancia entre ejes", "2521 mm" },
                { "Baúl", "300 dm3" },
                { "Tanque de combustible", "48 l" },
                { "Peso", "1114 kg" },
                { "Capacidad de carga", "N/D" },
                { "Altura de piso", "161 mm" },
                { "Remolque con frenos", "N/D" },
                { "Remolque sin frenos", "720 kg" }
            };

            categorias.Categorias["Equipamiento"] = new Dictionary<string, string>
            {
                { "Combustible", "Gasolina" },
                { "Cilindrada", "998 cc" },
                { "Potencia", "116/5800 hp/rpm" },
                { "Torque", "129/1500 lb·pie/rpm" },
                { "Cilindros", "3 en línea" }
            };

            categorias.Categorias["Comunicacion_y_entretenimiento"] = new Dictionary<string, string>
            {
                { "Equipo de música", "AM - FM, con lector de Mp3, con comandos de audio al volante" },
                { "Parlantes", "N/D" },
                { "Conexión auxiliar (iPod y Mp3)", "Sí" },
                { "Conexión USB", "Sí" },
                { "Interfaz bluetooth", "Sí" },
                { "Pantalla", "Táctil de 7''" },
                { "MirrorLink", "Sí" },
                { "Apple Carplay / Android Auto", "Sí" }
            };

            categorias.Categorias["Confort"] = new Dictionary<string, string>
            {
                { "Aire acondicionado", "manual" },
                { "Alarma de luces encendidas", "sí" },
                { "Asientos delanteros con ajuste en altura solo conductor, con ajuste", "manual" },
                { "Asientos traseros abatibles", "completos" },
                { "Tapizados", "tela" },
                { "Cierre de puertas", "centralizado con comando a distancia" },
                { "Vidrios (del. - tras.)", "eléctricos - eléctricos" },
                { "Espejos exteriores", "con luz de giro incorporadas, manuales" },
                { "Espejo interior antideslumbrante", "manual" },
                { "Faros delanteros", "con apagado automático, fijos" },
                { "Faros antiniebla", "N/D" },
                { "Computadora de a bordo", "sí" },
                { "Dirección asistida", "eléctrica progresiva" },
                { "Llantas", "aleación" },
                { "Limpialuneta", "sí" },
                { "Techo solar", "No" },
                { "Volante con ajuste en altura", "multifunción" },
                { "Sensores de estacionamiento", "traseros" },
                { "Cámara de visión", "trasera" }
            };

            categorias.Categorias["Seguridad"] = new Dictionary<string, string>
            {
                { "ABS", "sí" },
                { "Distribución electrónica de frenado", "sí" },
                { "Asistencia en frenada de emergencia", "sí" },
                { "Airbag", "conductor y acompañante" },
                { "Alarma e inmovilizador de motor", "alarma e inmovilizador de motor" },
                { "Anclaje para asientos infantiles", "sí" },
                { "Cinturones de seguridad", "delanteros inerciales, traseros inerciales" },
                { "Otros", "asistente para arranque en pendientes, indicador de presión de neumáticos" },
                { "Tercera luz de stop", "sí" },
                { "Autobloqueo de puertas con velocidad", "N/D" },
                { "Control de estabilidad", "sí" },
                { "Control de tracción", "sí" },
                { "Control de tracción duplicado test", "NO" }

            };
            return categorias;
        }
    }
}