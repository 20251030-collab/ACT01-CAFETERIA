using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ACT01_CAFETERIA
{
    //creamos la clase principal de Bebidas
     public class Bebida
    {
        private string nombre;
        private string tamaño;
        private float precio;

        //constructor vacio
        public Bebida()
        {
            nombre = "";
            tamaño = "";
            precio =0.0f;
        }

        //creamos el constructor
        public Bebida(string nombre, string tamaño, float precio)
        {
            this.nombre = nombre;
            this.tamaño = tamaño;
            this.precio = precio;
        }

        //creamos el metodo para preparar la bebida
        public string preparar()
        {
            return "Preparando: " + nombre + "tamaño: " + tamaño + "....";
        }

        //metodo para aplicar el descuento
        public void Descuento(float porcentaje)
        {
            precio = precio - (precio * porcentaje) / 100;
        }

        //metodo para mostrar las descripciones
        public string Descripcion()
        {
            return "Esto es un " + nombre + " de tamaño " + tamaño +" con un costo de $" + precio;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Bebida bebida1 = new Bebida("Latte", "Grande", 85);
            Bebida bebida2 = new Bebida("Capuccino", "Mediano", 70);
            Bebida bebida3 = new Bebida("Mocha", "Chico", 60);

            //aplicamos el % de descuento
            bebida1.Descuento(10);
            bebida2.Descuento(25);
            bebida3.Descuento(35);

            //retornamos

            bebida1.preparar();
            bebida1.Descripcion();

            bebida2.preparar();
            bebida2.Descripcion();

            bebida3.preparar();
            bebida3.Descripcion();

            Console.ReadKey();
        }
    }
}
