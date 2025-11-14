using System;
using System.Collections.Generic;
using System.Threading;

public class Game
{
    private int n = 20;
    private int iter;
    public Grid grid;
    public List<Coords> AliveCellsCoords;

    public Game(int nbCells, int nbIterations)
    {
        this.n = nbCells;
        this.iter = nbIterations;
        Console.WriteLine($"Itération 0/{iter}");

        AliveCellsCoords = new List<Coords>();

        List<Coords> aliveCells = new List<Coords>
        {
            new Coords(1, 1),
            new Coords(2, 2),
            new Coords(3, 3),
            new Coords(3, 1),
            new Coords(1, 3)
        };
        grid = new Grid(n, aliveCells);
    }

    public void RunGameConsole()
    {
        for (int t = 0; t < iter; t++)
        {
            Thread.Sleep(1000);

            //grid.UpdateGrid();
            Console.Clear();
            Console.WriteLine($"Itération {t + 1}/{iter}");
            grid.DisplayGrid();
        }
    }
}