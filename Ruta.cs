using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Metro
{
    internal class Ruta
    {
        public Estacion Destino { get; set; } //destino de la clase de estacion
        public int TiempoMinutis { get; set; }
        public Color ColorLinea { get; set; } //propiedad para guardar el color de la linea
        public Ruta(Estacion destino, int tiempo, Color colorLinea) // al crear un nuevo objeto de ruta se pone los siguientes campos
        {
            Destino = destino;
            TiempoMinutis = tiempo;
            ColorLinea = colorLinea; // Guardamos el color
        }
    }
}
