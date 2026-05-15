using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Metro
{
    internal class Grafo
    {
        public List<Estacion> Estaciones { get; set; } //crea una lista de la clase estacion
        public Grafo() //Es el constructor de la clase
        {
            Estaciones = new List<Estacion>(); //Inicializa la lista en memoria para que no sea nuela
        }
        public void AgregarEstacion(Estacion estacion)
        { 
        Estaciones.Add(estacion); //Con la funcion de agregar, añade las estaciones a la lista del grafoque queramos
        }

        //metodo que conecta 2 estaciones bidireccionalmente
        public void ConectarEstaciones(Estacion a, Estacion b, int tiempo, Color colorRuta)
        {
            a.Conexiones.Add(new Ruta(b, tiempo, colorRuta)); //conexion ida
            b.Conexiones.Add(new Ruta(a, tiempo, colorRuta)); // cuando regresa
        }

        public List<Estacion> RecorridoBFS(Estacion inicio)
        { 
            //AQUI SE USAN COLAS (PRIMERO EN ENTRAR, PRIMERO EN SALIR)

            //Primero sacamos la estacion de origen, al sacarlo metemos a la fila todos sus hijos directos (es decir las que estan conectados a el)
            //Luego los vas sacando de la cola de uno en uno, conforme vamos sacando a los hijos, vamos metiendo al final de la fila a los nietos
            //TODO LO PROCESA DE UNO EN UNO

            List<Estacion> visitados = new List<Estacion>(); //Guarda el orden final del recorrido
            Queue<Estacion> cola = new Queue<Estacion>(); //Controla cual es la estacion que sigue
            
            cola.Enqueue(inicio); //se ingresa la estacion de origen a la cola

            while (cola.Count > 0)
            {
                Estacion actual = cola.Dequeue(); //se saca el primero de la fila,    ES DECIR AQUI SACA AL PRIMERO PARA INGRESAR AL SEGUNDO, Y ASI SUCESIVAMENTE

                //si no hemos visitado esta estacion, la procesamos
                if(!visitados.Contains(actual))
                {
                    visitados.Add(actual);

                    //se revisa a donde se puede viajar desde aqui
                    foreach (Ruta conexion in actual.Conexiones)
                    {
                        if (!visitados.Contains(conexion.Destino))
                        {
                            cola.Enqueue(conexion.Destino); //ponemos a los vecinos en la cola
                        }
                    }
                }
            }
            return visitados;
        
        }

        public List<Estacion> RecorridoBDS(Estacion inicio)
        {
            //AQUI SE UTILIZAN PILAS (ULTIMO A ENTRAR, PRIMERO A SALIR)
            List<Estacion> visitados = new List<Estacion>();
            Stack<Estacion> pila = new Stack<Estacion>(); //usamos la pila

            pila.Push(inicio); //metemnos la estacion de origen a la pila

            while (pila.Count > 0)
            {
                Estacion actual = pila.Pop(); //Sacamos el ultimo que entro

                if(!visitados.Contains(actual))
                {
                    visitados.Add(actual);

                    foreach (Ruta conexion in actual.Conexiones)
                    {
                        if (!visitados.Contains(conexion.Destino))
                        {
                            pila.Push(conexion.Destino); //ponemos a los hijos en la pila
                        }
                    }
                }
            }

            return visitados;
        }

        public List<Estacion> RutaMasCortaDijkstra(Estacion origen, Estacion destino, out int tiempoTotal)
        {
            Dictionary<Estacion, int> distancias = new Dictionary<Estacion, int>();
            Dictionary<Estacion, Estacion> previos = new Dictionary<Estacion, Estacion>();
            List<Estacion> noVisitados = new List<Estacion>();

            // 1. INICIALIZACIÓN
            foreach (Estacion est in Estaciones)
            {
                distancias[est] = int.MaxValue; // Representa el "Infinito"
                previos[est] = null;            // Aún no sabemos de dónde venimos
                noVisitados.Add(est);
            }
            distancias[origen] = 0; // El tiempo para llegar al origen es 0

            // 2. PROCESAMIENTO MATEMÁTICO
            while (noVisitados.Count > 0)
            {
                // Ordenamos para sacar siempre la estación que tenga el menor tiempo acumulado
                noVisitados.Sort((a, b) => distancias[a].CompareTo(distancias[b]));
                Estacion actual = noVisitados[0];
                noVisitados.Remove(actual);

                // Si ya llegamos al destino, o si la distancia sigue siendo infinita (nodo aislado), detenemos la búsqueda
                if (actual == destino || distancias[actual] == int.MaxValue)
                    break;

                // Revisamos a los vecinos de la estación actual
                foreach (Ruta conexion in actual.Conexiones)
                {
                    Estacion vecino = conexion.Destino;

                    // Sumamos el tiempo que nos tomó llegar a la 'actual' + el tiempo de la ruta hacia el 'vecino'
                    tiempoTotal = distancias[actual] + conexion.TiempoMinutis;

                    // Si este nuevo camino es más rápido que el que el vecino ya tenía registrado...
                    if (tiempoTotal < distancias[vecino])
                    {
                        // ... ¡Lo actualizamos con el nuevo récord de tiempo!
                        distancias[vecino] = tiempoTotal;
                        previos[vecino] = actual; // Anotamos que llegamos aquí a través de la estación 'actual'
                    }
                }
            }

            // 3. RECONSTRUCCIÓN DE LA RUTA (Del destino hacia el origen)
            List<Estacion> rutaOptima = new List<Estacion>();
            Estacion paso = destino;

            // Si el destino tiene un 'previo', significa que el algoritmo sí encontró un camino viable
            if (previos[paso] != null || paso == origen)
            {
                while (paso != null)
                {
                    // Insertamos la estación al inicio de la lista (índice 0) para que quede en el orden correcto (Origen -> Destino)
                    rutaOptima.Insert(0, paso);
                    paso = previos[paso]; // Retrocedemos un paso hacia atrás
                }
            }

            // 2. NUEVO: Asignamos el tiempo que calculó Dijkstra a la variable de salida
            if (distancias[destino] == int.MaxValue)
            {
                tiempoTotal = 0; // Si es infinito, significa que no hay conexión posible
            }
            else
            {
                tiempoTotal = distancias[destino]; // El tiempo final guardado
            }

            

            return rutaOptima; // Devolvemos la lista final de las estaciones de la ruta óptima
        }


    }
}
