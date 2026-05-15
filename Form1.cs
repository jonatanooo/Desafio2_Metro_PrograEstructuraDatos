using System.Drawing.Drawing2D;

namespace Sistema_Metro
{
    public partial class Form1 : Form
    {
        Grafo mapaTechno;
        public Form1()
        {
            InitializeComponent();
            mapaTechno = new Grafo();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            //CREAMOS LAS ESTACIONES Y AJUSTAMOS X y Y para que aparezca en el formulario
            //Linea 1
            Estacion Albrook = new Estacion("Albrook", 100, 400);
            Estacion CincoMayo = new Estacion("5 de Mayo", 180, 450);
            Estacion Cordoba = new Estacion("Cordoba", 260, 300);
            Estacion Pueblo = new Estacion("Pueblo Nuevo", 290, 245);
            Estacion SanMiguelito = new Estacion("San Miguelito", 310, 190);
            Estacion Isidro = new Estacion("San Isidro", 290, 130);

            //Linea 2
            Estacion Brisas = new Estacion("Brisas del Golf", 500, 230);
            Estacion Corredor = new Estacion("Corredor Sur", 600, 150);
            Estacion Tocumen = new Estacion("Altos de Tocumen", 700, 100);

            mapaTechno.AgregarEstacion(Albrook);
            mapaTechno.AgregarEstacion(CincoMayo);
            mapaTechno.AgregarEstacion(Cordoba);
            mapaTechno.AgregarEstacion(Pueblo);
            mapaTechno.AgregarEstacion(SanMiguelito);
            mapaTechno.AgregarEstacion(Isidro);

            mapaTechno.AgregarEstacion(Brisas);
            mapaTechno.AgregarEstacion(Corredor);
            mapaTechno.AgregarEstacion(Tocumen);

            //conectamos las estaciones con los tiempo (minutos)
            mapaTechno.ConectarEstaciones(Albrook, CincoMayo, 5, Color.Red);
            mapaTechno.ConectarEstaciones(CincoMayo, Cordoba, 10, Color.Red);
            mapaTechno.ConectarEstaciones(Cordoba, Pueblo, 7, Color.Red);
            mapaTechno.ConectarEstaciones(Pueblo, SanMiguelito, 5, Color.Red);
            mapaTechno.ConectarEstaciones(SanMiguelito, Isidro, 15, Color.Red);


            mapaTechno.ConectarEstaciones(SanMiguelito, Brisas, 25, Color.Blue);
            mapaTechno.ConectarEstaciones(Brisas, Corredor, 25, Color.Blue);
            mapaTechno.ConectarEstaciones(Corredor, Tocumen, 23, Color.Blue);

            panel1.Invalidate();

            foreach (Estacion est in mapaTechno.Estaciones)
            {
                cborigen.Items.Add(est.Nombre);
                cbdestino.Items.Add(est.Nombre);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; //Creamos el lienzo para dibujar

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; //suaviza los bordes del circulo

            //Herramientas para dibujar
            Pen bordeNodo = new Pen(Color.DarkOrange, 3);
            Font fuentetext = new Font("Arial", 10, FontStyle.Bold);

            if (mapaTechno == null || mapaTechno.Estaciones.Count == 0) return;

            //Dibujmos las Rutas y cuanto tardan
            foreach (Estacion origen in mapaTechno.Estaciones)
            {
                foreach (Ruta conexion in origen.Conexiones)
                {
                    Estacion destino = conexion.Destino;

                    Pen lapizRuta = new Pen(conexion.ColorLinea, 3);

                    //Se dibuja la linea de una estacion a otra
                    g.DrawLine(lapizRuta, origen.PosX, origen.PosY, destino.PosX, destino.PosY);

                    //calculo para encontrar el punto medio de la lionea y poner el tiempo
                    int medioX = (origen.PosX + destino.PosX) / 2;
                    int medioY = (origen.PosY + destino.PosY) / 2;

                    //Se dibuja el tiempo
                    g.DrawString(conexion.TiempoMinutis + "min", fuentetext, Brushes.Black, medioX, medioY);
                }
            }

            //Dibujar circulos
            int radio = 12;
            foreach (Estacion esta in mapaTechno.Estaciones)
            {
                //Las elipses se dibujan desde la esquina superior izquierda, asi que restamos el radio a X y Y para que la coordenada (PosX, PosY) quede exactamente en el centro
                int puntoX = esta.PosX - radio;
                int puntoY = esta.PosY - radio;
                int diametro = radio * 2;

                SolidBrush brochaDinamica = new SolidBrush(esta.ColorFondo);

                //Rellenamos el circulo y le ponemos el borde
                g.FillEllipse(brochaDinamica, puntoX, puntoY, diametro, diametro);
                g.DrawEllipse(bordeNodo, puntoX, puntoY, diametro, diametro);

                //ponemos el nombre de la estacion
                g.DrawString(esta.Nombre, fuentetext, Brushes.Black, esta.PosX - radio, esta.PosY + radio + 5);
            }

        }

        private  async void btniniciar_Click(object sender, EventArgs e)
        {
            if (listRutas != null)
            {
                listRutas.Items.Clear();
            }
    
            if (cborigen == null)
            {
                MessageBox.Show("Debe elegir un origen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //se busca el nombre de la estacion que se escogio
            string nombreorigen = cborigen.SelectedItem.ToString();

            //buscamos el objeto "Estacion" dentro de nuestro grafo que tenga el mismo nombre
            //Usamos una expresion (x=> x.Nombre == ...) para buscarlo rapido en la lista

         
            Estacion inicio = mapaTechno.Estaciones.Find(x => x.Nombre == cborigen.SelectedItem.ToString());
            

            //se crea la lista vacia para guardar el resultado del algoritmo
            List<Estacion> resultado = new List<Estacion>();
            int tiempoDijkstra = 0; // Variable para atrapar el tiempo

            if (bfsbtn.Checked)
            {
                resultado = mapaTechno.RecorridoBFS(inicio);
                lbltiempo.Text = "Modo exploración (No aplica tiempo)";
            }

            else if (dfsbtn.Checked)
            {
                resultado = mapaTechno.RecorridoBDS(inicio);
                lbltiempo.Text = "Modo exploración (No aplica tiempo)";
            }

            else if (rdDijkstra.Checked)
            {
                if (cbdestino.SelectedItem == null)
                {
                    MessageBox.Show("Para la ruta más corta, debes seleccionar un Destino.");
                    return;
                }

                Estacion fin = mapaTechno.Estaciones.Find(x => x.Nombre == cbdestino.SelectedItem.ToString());

                resultado = mapaTechno.RutaMasCortaDijkstra(inicio, fin, out tiempoDijkstra);
                lbltiempo.Text = "Tiempo de viaje estimado: " + tiempoDijkstra + " minutos";
    
            }

            else
            {
                MessageBox.Show("Selecciona un metodo de busqueda");
                return;
            }
           


            foreach (Estacion est in mapaTechno.Estaciones)
            {
                est.ColorFondo = Color.Orange;
            }
            panel1.Invalidate(); //se actualiza el panel

            foreach (Estacion est in resultado)
            {
                //ES DECIR QUE POR CADA NODO QUE ENTRE SE PINTA DE OTRO COLOR

                listRutas.Items.Add(est.Nombre); //se agrega a la lista, TOMA EL NOBRE DE LA ESTACION QUE LE TOCA Y LOS ESCRIBE EN LA LISTA DEL FORMULARIO

                est.ColorFondo = Color.Fuchsia; //cambia el color de nodo activo
                panel1.Invalidate();//se vuelve a dibujar

                await Task.Delay(500); //CONGELA UNICAMENTE ESE BLOQUE DE CODIGO DURANTE 0.5 s. AL TERMINAR LA PAUSA EL CICLO DA LA VUELTA Y REPITE LOS PASOS
            }
        }

        private void listRutas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
