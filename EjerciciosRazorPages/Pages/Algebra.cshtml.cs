using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;

namespace EjerciciosRazorPages.Pages
{
    public class AlgebraModel : PageModel
    {
        [BindProperty]
        public double A { get; set; }

        [BindProperty]
        public double B { get; set; }

        [BindProperty]
        public double X { get; set; }

        [BindProperty]
        public double Y { get; set; }

        [BindProperty]
        public int N { get; set; }

        public double ResultadoTotal { get; set; }
        public List<TerminoDesglosado> HistorialPasos { get; set; } = new List<TerminoDesglosado>();
        public bool MostrarResultado { get; set; } = false;

        public void OnGet()
        {
            // Valores por defecto basados en el pizarrón para pruebas rápidas
            A = 2;
            B = 1;
            X = 3;
            Y = 2;
            N = 2;
        }

        public void OnPost()
        {
            if (N >= 0)
            {
                ResultadoTotal = 0;

                // Sumatoria desde k = 0 hasta n (Fórmula del Binomio)
                for (int k = 0; k <= N; k++)
                {
                    double combinacion = CalcularCombinacion(N, k);
                    double parteAX = Math.Pow(A * X, N - k);
                    double parteBY = Math.Pow(B * Y, k);

                    double valorTermino = combinacion * parteAX * parteBY;
                    ResultadoTotal += valorTermino;

                    // Guarda el desglose de cada término (ej. k=0 -> 36)
                    HistorialPasos.Add(new TerminoDesglosado
                    {
                        K = k,
                        Valor = valorTermino
                    });
                }

                MostrarResultado = true;
            }
        }

        // Calcula n! / (k! * (n-k)!)
        private double CalcularCombinacion(int n, int k)
        {
            return Factorial(n) / (Factorial(k) * Factorial(n - k));
        }

        // Función matemática para obtener el Factorial (!)
        private double Factorial(int numero)
        {
            if (numero <= 1) return 1;
            double resultado = 1;
            for (int i = 2; i <= numero; i++)
            {
                resultado *= i;
            }
            return resultado;
        }
    }

    // Clase auxiliar para estructurar los pasos del pizarrón
    public class TerminoDesglosado
    {
        public int K { get; set; }
        public double Valor { get; set; }
    }
}