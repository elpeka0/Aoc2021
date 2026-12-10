using System;
using System.Collections.Generic;
using System.Linq;
using Aoc.Geometry;

namespace Aoc.y2026;

public class Day10 : DayBase
{
    public Day10() : base(10)
    {
    }

    public override void Solve()
    {
        var grids = this.GetInput();
        var res = grids.Aggregate(1L,
            (p, g) => p * g.Indexes().Where(i => g[i] == '@').Select(i =>
                    Utils.Bfs(i, x => g.Neighbors(x, false).Where(x => g[x] == '.' || g[x] == 'S'), x => g[x] == 'S')
                        .Count - 1)
                .Sum());
        Console.WriteLine(res);
    }

    private readonly struct LockStepGroup : IEquatable<LockStepGroup>
    {
        public LockStepGroup(Vector[] positions)
        {
            this.Positions = positions;
        }

        public readonly Vector[] Positions;

        public bool Equals(LockStepGroup other)
        {
            for (var i = 0; i < Positions.Length; i++)
            {
                if (Positions[i] != other.Positions[i])
                {
                    return false;
                }
            }

            return true;
        }

        public override bool Equals(object obj)
        {
            return obj is LockStepGroup other && Equals(other);
        }

        public override int GetHashCode()
        {
            var res = 0;
            for (var i = 0; i < Positions.Length; i++)
            {
                res *= 17;
                res += 19 * Positions[i].X + 23 * Positions[i].Y;
            }

            return res;
        }

        public LockStepGroup Move(Grid<char> grid, Vector delta)
        {
            var a = new Vector[Positions.Length];
            for (var i = 0; i < Positions.Length; i++)
            {
                var v = Positions[i] + delta;
                if (grid.IsInBounds(v) && grid[v] != '#')
                {
                    a[i] = v;
                }
                else
                {
                    a[i] = Positions[i];   
                }
            }
            return new LockStepGroup(a);
        }
    }
    
    public override void SolveMain()
    {
        var grids = this.GetInput();
        var res = 1L;
        var i = 0;
        foreach (var grid in grids)
        {
            var initial = new LockStepGroup(grid.Indexes().Where(i => grid[i] == '@').ToArray());
            var shortest = new Dictionary<Vector, int>();

            var l = Utils.AStar(initial, Step, l => l.Positions.All(p => grid[p] == 'S'),
                Heuristic).Count;
            res *= l;
            Console.WriteLine($"Grid {i}: {l}");
            i++;

            IEnumerable<(LockStepGroup, long)> Step(LockStepGroup l)
            {
                var dirs = new List<Vector> { new(1, 0), new(0, 1), new(-1, 0), new(0, -1) };
                foreach (var d in dirs)
                {
                    yield return (l.Move(grid, d), 1);
                }   
            }

            long Heuristic(LockStepGroup l)
            {
                var res = 0L;
                foreach (var p in l.Positions)
                {
                    if (!shortest.TryGetValue(p, out var v))
                    {
                        v = Utils.Bfs(p, x => grid.Neighbors(x, false).Where(y => grid[y] != '#'), x => grid[x] == 'S')
                            .Count - 1;
                        shortest[p] = v;
                    }
                
                    res = Math.Max(res, v);
                }
                
                return res;
            }
        }

        Console.WriteLine(res);
    }

    private IEnumerable<Grid<char>> GetInput()
    {
        var inputs = this.GetInputLines().ToList();
        var all = new List<List<string>>();
        var active = new List<string>();
        foreach (var line in inputs)
        {
            if (line.Length == 0)
            {
                if (active.Count > 0)
                {
                    all.Add(active);
                    active = new List<string>();
                }
            }
            else
            {
                active.Add(line);
            }
        }

        if (active.Count > 0)
        {
            all.Add(active);
        }

        var grids = all.Select(l => Grid<char>.FromLines(l, c => c));
        return grids;
    }
}
