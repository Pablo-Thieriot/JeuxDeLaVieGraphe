using System;
using System.Collections.Generic; // Pour List<T>
using System.Linq;

public class Grid
{
    // Taille de la grille
    private int _n = 200;
    public int n { get { return _n; } set { _n = value; } }
    // Tableau 2D de cellules
    public Cell[,] TabCells;

    // ★★★ Constructeur : initialise la grille et les cellules
    public Grid(int nbCells, List<Coords> AliveCellsCoords)
    {
        this.n = nbCells;
        TabCells = new Cell[n, n];

        // Remplissage du tableau : pour chaque position (i,j) on crée une Cell
        // vivante si la liste AliveCellsCoords contient ces coordonnées, sinon morte.
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                bool isAlive = false;
                if (AliveCellsCoords != null)
                {
                    // On ignore les coordonnées hors bornes et on compare par valeurs x/y
                    foreach (var coord in AliveCellsCoords)
                    {
                        if (coord != null && coord.x == i && coord.y == j)
                        {
                            isAlive = true;
                            break;
                        }
                    }
                }
                TabCells[i, j] = new Cell(isAlive);
            }
        }
    }

    public int getNbAliveNeighboor(int i, int j)
    {
        if (TabCells == null) return 0;

        int count = 0;
        for (int di = -1; di <= 1; di++)
        {
            for (int dj = -1; dj <= 1; dj++)
            {
                if (di == 0 && dj == 0) continue;
                int ni = i + di;
                int nj = j + dj;
                if (ni >= 0 && ni < n && nj >= 0 && nj < n)
                {
                    var neighbor = TabCells[ni, nj];
                    if (neighbor != null && neighbor.isAlive) count++;
                }
            }
        }
        return count;
    }

    public List<Coords> getCoordsCellsAlive()
    {
        var result = new List<Coords>();
        if (TabCells == null) return result;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                var cell = TabCells[i, j];
                if (cell != null && cell.isAlive)
                {
                    result.Add(new Coords(i, j));
                }
            }
        }
        return result;
    }

    public void DisplayGrid()
    {
        string sep = string.Concat(Enumerable.Repeat("+---", n)) + "+";

        // Correction : itérer jusqu'à n-1 (éviter IndexOutOfRange)
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(sep);
            Console.Write("|");
            for (int j = 0; j < n; j++)
            {
                string cellContent = "   ";
                if (TabCells != null)
                {
                    var cell = TabCells[i, j];
                    if (cell != null && cell.isAlive)
                    {
                        cellContent = " X ";
                    }
                }
                Console.Write(cellContent + "|");
            }
            Console.WriteLine();
        }
        Console.WriteLine(sep);
    }

    public void UpdateGrid()
    {
        if (TabCells == null) return;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                TabCells[i, j] ??= new Cell(false);

                int aliveNeigh = getNbAliveNeighboor(i, j);

                if (TabCells[i, j].isAlive)
                {
                    if (aliveNeigh == 2 || aliveNeigh == 3)
                        TabCells[i, j].ComeAlive();
                    else
                        TabCells[i, j].PassAway();
                }
                else
                {
                    if (aliveNeigh == 3)
                        TabCells[i, j].ComeAlive();
                    else
                        TabCells[i, j].PassAway();
                }
            }
        }

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                var cell = TabCells[i, j];
                if (cell != null)
                {
                    cell.Update();
                }
            }
        }
    }
}