using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace t1_fun_al
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declaramos variables
            int edad, tiempo;
            double sueldo, valorPropiedad;
            string riesgo, tienePropiedad;

            Console.WriteLine("Ingrese la edad del cliente:");
            edad = Convert.ToInt32(Console.ReadLine());

            // Evaluar Edad
            if (edad >= 18 && edad <= 25)
            {
                riesgo = "Alto";
            }
            else if (edad >= 26 && edad <= 35)
            {
                riesgo = "Moderado Alto";
            }
            else if (edad >= 36 && edad <= 50)
            {
                riesgo = "Moderado Medio";
            }
            else if (edad >= 51 && edad <= 65)
            {
                riesgo = "Bajo";
            }
            else if (edad >= 66)
            {
                riesgo = "Precaución";
            }
            else
            {
                riesgo = "";
            }

            // Evaluar Riesgo
            switch (riesgo)
            {
                case "Alto":
                    Console.WriteLine("Ingrese tiempo laborando (años):");
                    tiempo = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Ingrese sueldo:");
                    sueldo = Convert.ToDouble(Console.ReadLine());
                    if (sueldo > 1500 && tiempo > 1)
                    {
                        Console.WriteLine("Otorgar tarjeta de crédito con límite del 75% del sueldo");
                    }
                    else
                    {
                        Console.WriteLine("No se otorga nada");
                    }
                    break;

                case "Moderado Alto":
                    Console.WriteLine("Ingrese tiempo laborando (años):");
                    tiempo = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Ingrese sueldo:");
                    sueldo = Convert.ToDouble(Console.ReadLine());
                    if (sueldo >= 1200 && sueldo <= 4000 && tiempo > 2)
                    {
                        Console.WriteLine("Otorgar tarjeta de crédito con límite del 80% del sueldo");
                    }
                    else
                    {
                        Console.WriteLine("No se otorga nada");
                    }
                    break;

                case "Moderado Medio":
                    Console.WriteLine("Ingrese sueldo:");
                    sueldo = Convert.ToDouble(Console.ReadLine());
                    if (sueldo > 4500)
                    {
                        Console.WriteLine("Otorgar tarjeta de crédito de 15,000");
                    }
                    else if (sueldo >= 5000 && sueldo <= 6000)
                    {
                        Console.WriteLine("Otorgar préstamo de 10,000");
                    }
                    else if (sueldo > 6000 && sueldo <= 8000)
                    {
                        Console.WriteLine("Otorgar préstamo de 15,000");
                    }
                    else
                    {
                        Console.WriteLine("No se otorga nada");
                    }
                    break;

                case "Bajo":
                    Console.WriteLine("Ingrese tiempo laborando (años):");
                    tiempo = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Ingrese sueldo:");
                    sueldo = Convert.ToDouble(Console.ReadLine());
                    if (sueldo > 2500 && tiempo > 10)
                    {
                        if (sueldo >= 18000)
                        {
                            Console.WriteLine("Otorgar tarjeta de crédito de 18,000");
                        }
                        else
                        {
                            Console.WriteLine("Otorgar préstamo de 50,000");
                        }
                    }
                    else if (sueldo > 40000)
                    {
                        Console.WriteLine("Otorgar préstamo de 50,000");
                    }
                    else
                    {
                        Console.WriteLine("Otorgar préstamo de 10,000");
                    }
                    break;

                case "Precaución":
                    Console.WriteLine("¿Tiene propiedad? (SI/NO):");
                    tienePropiedad = Console.ReadLine().Trim().ToUpper();
                    if (tienePropiedad == "SI")
                    {
                        Console.WriteLine("Ingrese valor de la propiedad:");
                        valorPropiedad = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Otorgar préstamo del 30% del valor de la propiedad");
                    }
                    else
                    {
                        Console.WriteLine("No se otorga nada");
                    }
                    break;

                default:
                    Console.WriteLine("Riesgo no válido");
                    break;
            }
    }
}
