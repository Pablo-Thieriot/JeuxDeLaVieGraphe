using JeuxDeLaVieGraph.Controls;
using Timer = System.Windows.Forms.Timer;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace JeuxDeLaVieGraph
{
    public partial class Form1 : Form
    {
        private ChildPictureBox pctBox_main;
        private ChildLabel childLabel;
        private Grid grid;
        private int n;
        private Timer timer;
        private int generation;

        public Form1()
        {
            // Initialiser le formulaire (faire en premier pour éviter conflits avec le Designer)
            InitializeComponent();

            this.n = 70;
            generation = 0;

            // Création des contrôles
            pctBox_main = new ChildPictureBox(n)
            {
                // taille liée au nombre de cellules pour éviter cellSize==0
                Size = new Size(5 * n, 5 * n),
                BackColor = Color.Black
            };

            childLabel = new ChildLabel()
            {
                AutoSize = true,
                ForeColor = Color.Black,
                Text = "Génération : 0"
            };

            // Exemple d'initialisation : un "glider" au coin supérieur gauche
            /*var initialAlive = new List<Coords>
            {
                new Coords(1, 0),
                new Coords(2, 1),
                new Coords(0, 2),
                new Coords(1, 2),
                new Coords(2, 2)
            };*/

            Random rand = new Random();
            int nombreAleatoireCellule = rand.Next(1, n*n);

            var initialAlive = new List<Coords>
            {
            };

            for (int i = 0; i <= nombreAleatoireCellule; i++)
            {
                int positionAleatoireLigne = rand.Next(1, n);
                int positionAleatoireCol = rand.Next(1, n);
                initialAlive.Add(new Coords(positionAleatoireLigne, positionAleatoireCol));
            }

            // Créer la grille avec des cellules vivantes initiales
            grid = new Grid(n, initialAlive);

            // Ajouter les contrôles au formulaire
            this.Controls.Add(pctBox_main);
            this.Controls.Add(childLabel);

            // Positionnement initial
            pctBox_main.Location = new Point(20, 20);
            childLabel.Location = new Point(20, pctBox_main.Bottom + 10);

            // Paint event pour dessiner la grille
            pctBox_main.Paint += new PaintEventHandler(pctBox_main_Paint);

            // Timer pour mettre à jour la grille
            timer = new Timer();
            timer.Interval = 200;
            timer.Tick += UpdateGrid;
            timer.Start();
        }

        // Méthode Paint pour dessiner la grille
        private void pctBox_main_Paint(object sender, PaintEventArgs e)
        {
            if (grid == null || grid.TabCells == null) return;

            // Calculer une taille de cellule >= 1
            int cellSize = Math.Max(1, Math.Min(pctBox_main.Width / grid.n, pctBox_main.Height / grid.n));

            Brush aliveBrush = Brushes.White; // cellule vivante
            Brush deadBrush = Brushes.Black;  // cellule morte

            for (int i = 0; i < grid.n; i++)
            {
                for (int j = 0; j < grid.n; j++)
                {
                    var cell = grid.TabCells[i, j];
                    bool alive = (cell != null) && cell.isAlive;
                    Brush brush = alive ? aliveBrush : deadBrush;

                    // Dessin sécurisé (évite exceptions si cellSize très petit)
                    e.Graphics.FillRectangle(brush, i * cellSize, j * cellSize, cellSize, cellSize);
                }
            }
        }

        // Méthode appelée par le Timer
        private void UpdateGrid(object sender, EventArgs e)
        {
            if (grid == null) return;

            grid.UpdateGrid();
            generation++;
            childLabel.Text = $"Génération : {generation}";
            pctBox_main.Invalidate(); // rafraîchit le PictureBox
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Définir la taille de la fenêtre
            this.ClientSize = new Size(600, 400);
            this.Text = "Jeu de la Vie - Interface Graphique";

            // Centrer les contrôles
            int centerX = (this.ClientSize.Width - pctBox_main.Width) / 2;
            int centerLabelX = (this.ClientSize.Width - childLabel.Width) / 2;
            int centerY = (this.ClientSize.Height - (pctBox_main.Height + childLabel.Height + 10)) / 2;

            pctBox_main.Location = new Point(centerX, centerY);
            childLabel.Location = new Point(centerLabelX, centerY + pctBox_main.Height + 10);
        }
    }
}
