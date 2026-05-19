using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EjerciciosRazorPages.Pages
{
    public class NumeroAleatorioModel : PageModel
    {
        // Propiedades de la pantalla
        public List<int> ArregloOriginal { get; set; } = new();
        public List<int> ArregloOrdenado { get; set; } = new();
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public string Moda { get; set; }
        public double Mediana { get; set; }
        public bool MostrarResultados { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            var random = new Random();

            // 1. Generar 20 números aleatorios (0 a 100)
            for (int i = 0; i < 20; i++)
            {
                ArregloOriginal.Add(random.Next(0, 101));
            }

            // 2. Cálculos base usando LINQ
            Suma = ArregloOriginal.Sum();
            Promedio = Math.Round(ArregloOriginal.Average(), 2);

            // 3. Crear el arreglo ordenado de menor a mayor
            ArregloOrdenado = ArregloOriginal.OrderBy(n => n).ToList();

            // 4. Calcular la Mediana (Promedio de las posiciones centrales 9 y 10)
            Mediana = (ArregloOrdenado[9] + ArregloOrdenado[10]) / 2.0;

            // 5. Calcular la Moda
            Moda = CalcularModa(ArregloOriginal);
            MostrarResultados = true;
        }

        private static string CalcularModa(List<int> numeros)
        {
            // Agrupar por número para contar las repeticiones
            var grupos = numeros.GroupBy(n => n)
                                .Select(g => new { Numero = g.Key, Conteo = g.Count() })
                                .ToList();

            int maxRepeticiones = grupos.Max(g => g.Conteo);

            // Si el número máximo de repeticiones es 1, no existe la moda
            if (maxRepeticiones == 1) return "No hay elementos repetidos";

            // Obtener todas las modas ordenadas (por si hay empates)
            var modas = grupos.Where(g => g.Conteo == maxRepeticiones)
                              .Select(g => g.Numero)
                              .OrderBy(n => n);

            return string.Join(" , ", modas);
        }
    }
}