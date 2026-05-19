using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
 
    using System;

    namespace ACT01_CAFETERIA
    {
        class Program
        {
            static void Main(string[] args)
            {

                Bebida bebida1 = new Bebida("Latte", "Grande", 85);
                Bebida bebida2 = new Bebida("Capuccino", "Mediano", 70);
                Bebida bebida3 = new Bebida("Mocha", "Chico", 60);

                //hacemos el descuento
                bebida1.Descuento(10);
                bebida2.Descuento(25);
                bebida3.Descuento(35);


            //Mostrar resultados
            Console.WriteLine(bebida1.preparar());
                Console.WriteLine(bebida1.Descripcion());

                Console.WriteLine();

                Console.WriteLine(bebida2.preparar());
                Console.WriteLine(bebida2.Descripcion());

                Console.WriteLine();

                Console.WriteLine(bebida3.preparar());
                Console.WriteLine(bebida3.Descripcion());

                Console.ReadKey();
            }
        }
    }
