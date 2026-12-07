using System;
using System.Collections.Generic;
using System.Linq;
using Aoc.Geometry;

namespace Aoc.y2026;

public class Day06: DayBase
{
    public Day06() : base(6)
    {
    }

    public override void Solve()
    {
        var grid = this.ConstructGrid();
        Console.WriteLine(grid[grid.MaxX/2, grid.MaxY/2]);
    }

    private Grid<int> ConstructGrid()
    {
        var input = new Dictionary<int, List<int>>();
        foreach (var line in this.GetInputLines())
        {
            var parts = line.Split('-');
            var head = int.Parse(parts[0]);
            var followers = parts[1].Split(',').Select(int.Parse).ToArray();
            if (!input.TryGetValue(head, out var l))
            {
                l = new  List<int>();
                input[head] = l;
            }
            l.AddRange(followers);
            foreach (var f in followers)
            {
                if (!input.TryGetValue(f, out l))
                {
                    l = new  List<int>();
                    input[f] = l;
                }
                l.Add(head);
            }
        }

        var grid = Grid<int>.Dynamic();
        var corner = input.First(x => x.Value.Count == 2);

        var x = 0;
        var y = 0;
        var last = false;
        while (true)
        {
            if (x == 0 && y == 0)
            {
                grid[x, y] = corner.Key;
                x++;
            } 
            else if (x == 1 && y == 0)
            {
                grid[x, y] = corner.Value[0];
                x++;
            } 
            else if (x == 0 && y == 1)
            {
                grid[x, y] = corner.Value[1];
                x++;
            }
            else if (y == 0)
            {
                var pred = grid[x - 1, y];
                var pred2 = grid[x - 2, y];
                var next = input[pred].First(t => t != pred2 && input[t].Count < 4);
                grid[x, y] = next;
                if (input[pred].Count == 2)
                {
                    y ++;
                    x = 0;
                }
                else
                {
                    x++;
                }
            }
            else if (x == 0)
            {
                var pred = grid[x, y - 1];
                var pred2 = grid[x, y - 2];
                var next = input[pred].First(t => t != pred2 && input[t].Count < 4);
                grid[x, y] = next;
                if (input[next].Count == 2)
                {
                    last = true;
                }

                x++;
            }
            else
            {
                var left = grid[x - 1, y];
                var top =  grid[x, y - 1];
                var next = input[left].First(t => input[top].Contains(t) && grid[x-1, y-1] != t);
                grid[x, y] = next;
                if (input[next].Count == 2)
                {
                    break;
                }
                
                if (input[next].Count == 3 && !last)
                {
                    y++;
                    x = 0;
                }
                else
                {
                    x++;
                }
            }
        }

        return grid;
    }

    public override void SolveMain()
    {
        var grid = this.ConstructGrid();

        var known = new List<Vector> { new(47, 30), new(29, 59), new(56, 35) };
        var anchors = grid.Indexes().Where(i => grid[i] == 1 || grid[i] == 2 || grid[i] == 3)
            .OrderBy(i => grid[i]).ToList();
        
        foreach (var p in AllPerms())
        {
            var delta = p(anchors[0]) - known[0];
            if (p(anchors[1]) - delta == known[1] && p(anchors[2]) - delta == known[2])
            {
                var target = grid.Indexes().First(i => grid[i] == 2026);
                Console.WriteLine(p(target) - delta);
            }
        }

        IEnumerable<Func<Vector, Vector>> AllPerms()
        {
            yield return v => v;
            yield return v => new Vector(v.Y, v.X);
            yield return v => new Vector(v.Y, grid.MaxY - v.X);
            yield return v => new Vector(grid.MaxY - v.X, v.Y);
            yield return v => new Vector(grid.MaxY - v.X, grid.MaxY - v.Y);
            yield return v => new Vector(grid.MaxY - v.Y, grid.MaxY - v.X);
            yield return v => new Vector(grid.MaxY - v.Y, grid.MaxY - grid.MaxY + v.X);
            yield return v => new Vector(grid.MaxY - grid.MaxY + v.X, grid.MaxY - v.Y);
        }
    }
}
