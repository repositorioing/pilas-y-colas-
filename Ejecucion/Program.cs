using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using MiBiblioteca;

namespace Ejecucion
{
    internal class Program
    {
        static Cola cola = new Cola();
        static Pila pila = new Pila();

        static ListaEnlazadaSimple salidaPalabraPila = new ListaEnlazadaSimple();
        static ListaEnlazadaSimple salidaPalabraCola = new ListaEnlazadaSimple();
        static void Main(string[] args)
        {
            

           


            Console.WriteLine("Ingresa la palabra para verificar si es palindroma. ");
            string palabra = Console.ReadLine();

            foreach (char c in palabra)
            {
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    pila.Apilar(c);
                    cola.Encolar(c);
                }
            }

           

            if (VerificarResultado())
            {
                Console.WriteLine("La palabra es palindroma");
                
            }
            else
            {
                Console.WriteLine("La palabra no es palindroma");
            }





        }
        static bool VerificarResultado()
        {
            while (pila.cima != null)
            {
                char letraPila = pila.Desapilar();
                salidaPalabraPila.InsertarDatos(letraPila);

                char letraCola = cola.Desencolar();
                salidaPalabraCola.InsertarDatos(letraCola);

                if (letraCola != letraPila)
                {
                    return false;
                }
            }
            return true;

        }
    }
}
