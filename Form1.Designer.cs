namespace Sistema_Metro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            cborigen = new ComboBox();
            btniniciar = new Button();
            listRutas = new ListBox();
            panel2 = new Panel();
            rdDijkstra = new RadioButton();
            dfsbtn = new RadioButton();
            bfsbtn = new RadioButton();
            cbdestino = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            lbltiempo = new Label();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(224, 224, 224);
            panel1.Location = new Point(40, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(850, 578);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // cborigen
            // 
            cborigen.FormattingEnabled = true;
            cborigen.Location = new Point(908, 204);
            cborigen.Name = "cborigen";
            cborigen.Size = new Size(223, 23);
            cborigen.TabIndex = 1;
            // 
            // btniniciar
            // 
            btniniciar.Location = new Point(908, 302);
            btniniciar.Name = "btniniciar";
            btniniciar.Size = new Size(201, 23);
            btniniciar.TabIndex = 2;
            btniniciar.Text = "Iniciar";
            btniniciar.UseVisualStyleBackColor = true;
            btniniciar.Click += btniniciar_Click;
            // 
            // listRutas
            // 
            listRutas.FormattingEnabled = true;
            listRutas.ItemHeight = 15;
            listRutas.Location = new Point(910, 343);
            listRutas.Name = "listRutas";
            listRutas.Size = new Size(221, 244);
            listRutas.TabIndex = 0;
            listRutas.SelectedIndexChanged += listRutas_SelectedIndexChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.AliceBlue;
            panel2.Controls.Add(rdDijkstra);
            panel2.Controls.Add(dfsbtn);
            panel2.Controls.Add(bfsbtn);
            panel2.Location = new Point(908, 14);
            panel2.Name = "panel2";
            panel2.Size = new Size(350, 171);
            panel2.TabIndex = 3;
            // 
            // rdDijkstra
            // 
            rdDijkstra.AutoSize = true;
            rdDijkstra.Location = new Point(43, 120);
            rdDijkstra.Name = "rdDijkstra";
            rdDijkstra.Size = new Size(121, 19);
            rdDijkstra.TabIndex = 2;
            rdDijkstra.TabStop = true;
            rdDijkstra.Text = "Algoritmo Dijkstra";
            rdDijkstra.UseVisualStyleBackColor = true;
            // 
            // dfsbtn
            // 
            dfsbtn.AutoSize = true;
            dfsbtn.Location = new Point(44, 73);
            dfsbtn.Name = "dfsbtn";
            dfsbtn.Size = new Size(179, 19);
            dfsbtn.TabIndex = 1;
            dfsbtn.TabStop = true;
            dfsbtn.Text = "Algoritmo DFS (Profundidad)";
            dfsbtn.UseVisualStyleBackColor = true;
            // 
            // bfsbtn
            // 
            bfsbtn.AutoSize = true;
            bfsbtn.Location = new Point(43, 27);
            bfsbtn.Name = "bfsbtn";
            bfsbtn.Size = new Size(157, 19);
            bfsbtn.TabIndex = 0;
            bfsbtn.TabStop = true;
            bfsbtn.Text = "Algoritmo BFS (Anchura)";
            bfsbtn.UseVisualStyleBackColor = true;
            // 
            // cbdestino
            // 
            cbdestino.FormattingEnabled = true;
            cbdestino.Location = new Point(908, 255);
            cbdestino.Name = "cbdestino";
            cbdestino.Size = new Size(223, 23);
            cbdestino.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1146, 214);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 5;
            label1.Text = "Origen";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1146, 258);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 6;
            label2.Text = "Destino";
            // 
            // lbltiempo
            // 
            lbltiempo.AutoSize = true;
            lbltiempo.Location = new Point(910, 609);
            lbltiempo.Name = "lbltiempo";
            lbltiempo.Size = new Size(38, 15);
            lbltiempo.TabIndex = 7;
            lbltiempo.Text = "label3";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1289, 654);
            Controls.Add(lbltiempo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbdestino);
            Controls.Add(panel2);
            Controls.Add(listRutas);
            Controls.Add(btniniciar);
            Controls.Add(cborigen);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private ComboBox cborigen;
        private Button btniniciar;
        private ListBox listRutas;
        private Panel panel2;
        private RadioButton rdDijkstra;
        private RadioButton dfsbtn;
        private RadioButton bfsbtn;
        private ComboBox cbdestino;
        private Label label1;
        private Label label2;
        private Label lbltiempo;
    }
}
