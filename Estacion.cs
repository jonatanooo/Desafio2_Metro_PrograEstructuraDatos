using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Metro
{
    internal class Estacion
    {
        public string Nombre { get; set; }
        public int PosX { get; set; } //Coordena X en el mapa
        public int PosY { get; set; }//Coordena Y en el mapa
        public Color ColorFondo { get; set; }
        public List<Ruta> Conexiones { get; set; } //crea una lista vacia para que se guarden los objetos de ruta
       
        //cuando se crea un objeto de estacion
        public Estacion(string nombre, int x, int y)
        {
            Nombre = nombre;
            PosX = x;
            PosY = y;
            Conexiones = new List<Ruta>(); //crea una lista vacia para que se guarden los objetos de ruta
            ColorFondo = Color.Orange;
        }
    }
}
