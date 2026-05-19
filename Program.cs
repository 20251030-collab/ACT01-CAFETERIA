using System.Runtime.InteropServices;

namespace ACT01_CAFETERIA
{
    //creamos la clase principal de Bebidas
     class Bebida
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

    }
}
