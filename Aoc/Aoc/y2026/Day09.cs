using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using Aoc.Geometry;

namespace Aoc.y2026;

public class Day09 : DayBase
{
    public Day09() : base(9)
    {
    }

    private enum ConnectionState
    {
        Open,
        Blocked,
        Unknown
    }

    private ConnectionState GetConnectionState(char c, Vector v)
    {
        return c switch
        {
            '.' => ConnectionState.Unknown,
            '#' => ConnectionState.Blocked,
            '|' => C(v.Y != 0),
            '-' => C(v.X != 0),
            'F' => C(v.Y > 0 || v.X > 0),
            '7' => C(v.Y > 0 || v.X < 0),
            'L' => C(v.Y < 0 || v.X > 0),
            'J' => C(v.Y < 0 || v.X < 0)
        };
        
        ConnectionState C(bool b) => b ? ConnectionState.Open : ConnectionState.Blocked;
    }

    private char MakeLink(Vector a, Vector b)
    {
        var c = "|-F7LJ".FirstOrDefault(c =>
                   GetConnectionState(c, a) == ConnectionState.Open &&
                   GetConnectionState(c, b) == ConnectionState.Open);
        return c == 0 ? '.' : c;
    }

    public override void Solve()
    {
        var grid = this.GetInput();
        this.PartialRepair(grid);
        var sum = Evaluate(grid);
        Console.WriteLine(sum);
    }

    private static long Evaluate(Grid<char> grid)
    {
        var sum = grid.Indexes().Select(i => (grid[i] switch
        {
            '|' => 2L,
            '-' => 3L,
            'F' => 5L,
            '7' => 7L,
            'L' => 11L,
            'J' => 13L,
            _ => 0
        })*(1 + 1000L*i.X + i.Y)).Sum();
        return sum;
    }

    private void PartialRepair(Grid<char> grid)
    {
        var effective = true;
        while (effective)
        {
            effective = false;
            foreach (var i in grid.Indexes())
            {
                if (grid[i] != '.')
                {
                    continue;
                }

                var n = i.Neighbors(false).Select(v => (i - v, grid.IsInBounds(v) ? grid[v] : '#'))
                    .Select(t => (this.GetConnectionState(t.Item2, t.Item1), -t.Item1))
                    .ToList();
                var open = n.Where(x => x.Item1 == ConnectionState.Open).ToList();
                var closed = n.Where(c => c.Item1 == ConnectionState.Blocked).ToList();
                if (open.Count == 2)
                {
                    grid[i] = this.MakeLink(open[0].Item2, open[1].Item2);
                    effective = true;
                }

                if (closed.Count == 2)
                {
                    open = n.Where(x => !closed.Contains(x)).ToList();
                    grid[i] = this.MakeLink(open[0].Item2, open[1].Item2);
                    effective = true;
                }
            }
        }
    }

    private Grid<char> GetInput()
    {
        var grid = Grid<char>.FromLines(this.GetInputLines().ToList(), c => c);
        return grid;
    }

    private (Vector, Vector)? ToNext(Grid<char> grid, Vector prev, Vector i)
    {
        var seen = new HashSet<Vector>();
        while (grid[i] != '.')
        {
            if (!seen.Add(i))
            {
                return null;
            }

            var n = i.Neighbors(false)
                .Single(v => this.GetConnectionState(grid[i], v - i) == ConnectionState.Open && v != prev);
            prev = i;
            i = n;
        }

        return (prev, i);
    }

    private string PrettyPrint(Grid<char> grid)
    {
        return grid.ToString().Replace("L", "└").Replace("J", "┘").Replace("F", "┌").Replace("7", "┐").Replace("-", "─")
            .Replace("|", "│").Replace(".", " ").Replace("#", "█");
    }

    private DateTime last;
    private bool BruteForceRepair(Grid<char> grid, Vector prev, Vector i, int remaining)
    {
        //Console.WriteLine(PrettyPrint(grid));
        if (DateTime.Now > this.last + TimeSpan.FromSeconds(1))
        {
            Console.Clear();
            Console.WriteLine($"R:{remaining} P:{i}");
            last = DateTime.Now;
        }

        if (remaining == 0)
        {
            return true;
        }

        var n = i.Neighbors(false).Select(v => (i - v, grid.IsInBounds(v) ? grid[v] : '#'))
            .Select(t => (this.GetConnectionState(t.Item2, t.Item1), -t.Item1))
            .ToList();
        var open = n.Where(x => x.Item1 == ConnectionState.Open).ToList();
        var unknown = n.Where(x => x.Item1 == ConnectionState.Unknown).ToList();

        if (open.Count == 2)
        {
            grid[i] = MakeLink(open[0].Item2, open[1].Item2);
            var t = ToNext(grid, prev, i);
            if (t == null && remaining > 1)
            {
                grid[i] = '.';
                return false;
            }

            if (t == null)
            {
                return true;
            }

            if (BruteForceRepair(grid, t.Value.Item1, t.Value.Item2, remaining - 1))
            {
                return true;
            }

            grid[i] = '.';
            return false;
        }

        if (open.Count > 2)
        {
            return false;
        }

        if (unknown.Count < 1)
        {
            return false;
        }

        foreach (var b in unknown)
        {
            grid[i] = MakeLink(open[0].Item2, b.Item2);
            var t = ToNext(grid, prev, i);
            if (t == null && remaining > 1)
            {
                return false;
            }

            if (t == null)
            {
                return true;
            }

            if (BruteForceRepair(grid, t.Value.Item1, t.Value.Item2, remaining - 1))
            {
                return true;
            }
            grid[i] = '.';
        }

        return false;
    }

    public override void SolveMain()
    {
        var grid = this.GetInput();
        this.PartialRepair(grid);
        var (prev, i) = ToNext(grid, new(0, 0, 0), new(1, 0, 0)).Value;
        if (!this.BruteForceRepair(grid, prev, i, grid.Count(c => c == '.')))
        {
            Console.WriteLine("FAILED!");
        }

        var sum = Evaluate(grid);
        Console.WriteLine(sum);
    }
}
