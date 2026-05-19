using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace EjerciciosRazorPages.Pages
{
    public class CesarModel : PageModel
    {
        // El alfabeto de 25 letras EXACTO del PDF (Sin la 'W')
        private static readonly string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVXYZ";

        [BindProperty]
        public string Mensaje { get; set; }

        [BindProperty]
        public int N { get; set; }

        [BindProperty]
        public string Accion { get; set; }

        public string Resultado { get; set; }
        public bool MostrarResultado { get; set; } = false;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!string.IsNullOrEmpty(Mensaje) && N >= 0)
            {
                // 1. Convertimos a mayúsculas y removemos acentos automáticamente
                string textoLimpio = RemoverAcentos(Mensaje.ToUpper());

                // 2. Procesamos el cifrado
                Resultado = ProcesarCifrado(textoLimpio, N, Accion);
                MostrarResultado = true;
            }
        }

        private string ProcesarCifrado(string texto, int desplazamiento, string accion)
        {
            StringBuilder sb = new StringBuilder();
            int totalLetras = Alfabeto.Length; // 25 letras

            desplazamiento = desplazamiento % totalLetras;

            foreach (char c in texto)
            {
                int indiceActual = Alfabeto.IndexOf(c);

                if (indiceActual != -1)
                {
                    int nuevoIndice;

                    if (accion == "codificar")
                    {
                        nuevoIndice = (indiceActual + desplazamiento) % totalLetras;
                    }
                    else // decodificar
                    {
                        nuevoIndice = (indiceActual - desplazamiento + totalLetras) % totalLetras;
                    }

                    sb.Append(Alfabeto[nuevoIndice]);
                }
                else
                {
                    // Mantiene espacios, números o signos igual
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        // Función auxiliar para quitar acentos (Transforma Á->A, É->E, etc.)
        private string RemoverAcentos(string texto)
        {
            return texto.Replace("Á", "A")
                        .Replace("É", "E")
                        .Replace("Í", "I")
                        .Replace("Ó", "O")
                        .Replace("Ú", "U");
        }
    }
}