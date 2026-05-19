using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double ResultadoIMC { get; set; }
        public string Clasificacion { get; set; }
        public string ImagenRecomendacion { get; set; }
        public string RecomendacionTexto { get; set; } // Nueva variable para el consejo
        public bool MostrarResultado { get; set; } = false;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (Altura > 0 && Peso > 0)
            {
                ResultadoIMC = Peso / (Altura * Altura);
                MostrarResultado = true;

                if (ResultadoIMC < 18)
                {
                    Clasificacion = "Peso Bajo";
                    ImagenRecomendacion = "bajo_peso.png";
                    RecomendacionTexto = "Debes de mejorar tu alimentación. Es importante aumentar las calorías de forma saludable e incluir más nutrientes en tus comidas.";
                }
                else if (ResultadoIMC >= 18 && ResultadoIMC < 25)
                {
                    Clasificacion = "Peso Normal";
                    ImagenRecomendacion = "peso_normal.png";
                    RecomendacionTexto = "¡Excelente! Te encuentras en un rango saludable. Continúa manteniendo una dieta equilibrada y haciendo ejercicio regularmente.";
                }
                else if (ResultadoIMC >= 25 && ResultadoIMC < 27)
                {
                    Clasificacion = "Sobre peso";
                    ImagenRecomendacion = "sobrepeso.png";
                    RecomendacionTexto = "Atención: Debes de mejorar tu alimentación y cuidar las porciones. Reducir azúcares y grasas te ayudará a volver a tu peso ideal.";
                }
                else if (ResultadoIMC >= 27 && ResultadoIMC < 30)
                {
                    Clasificacion = "Obesidad grado I";
                    ImagenRecomendacion = "obesidad_grado1.png";
                    RecomendacionTexto = "Es altamente recomendable que comiences a ajustar tu dieta. Considera realizar una consulta con un especialista en nutrición para un plan a tu medida.";
                }
                else if (ResultadoIMC >= 30 && ResultadoIMC < 40)
                {
                    Clasificacion = "Obesidad grado II";
                    ImagenRecomendacion = "obesidad_grado2.png";
                    RecomendacionTexto = "Riesgo moderado: Debes de ir con un especialista médico o nutriólogo para diseñar una estrategia integral de salud y alimentación.";
                }
                else // Mayor o igual a 40
                {
                    Clasificacion = "Obesidad grado III";
                    ImagenRecomendacion = "obesidad_grado3.png";
                    RecomendacionTexto = "Alerta de salud: Debes de ir con un especialista de inmediato de forma prioritaria. Tu salud puede estar en riesgo severo.";
                }
            }
        }
    }
}