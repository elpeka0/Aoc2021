using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aoc.Geometry;

namespace Aoc.y2026;

public class Day04 : DayBase
{
    public Day04() : base(4)
    {
    }

    private string FindPattern(string line)
    {
        var l = line.Select((c, i) => (c, i)).Where(t => t.c != '?').ToList();
        var sb = new StringBuilder();
        while (true)
        {
            for (var i = 0; i < sb.Length; i++)
            {
                sb[i] = '?';
            }
            sb.Append('?');

            var miss = false;
            foreach (var t in l)
            {
                var m = t.i % sb.Length;
                if (sb[m] == '?')
                {
                    sb[m] = t.c;
                }

                if (sb[m] != t.c)
                {
                    miss = true;
                    break;
                }
            }

            if (!miss)
            {
                for (var i = 0; i < sb.Length; i++)
                {
                    if (sb[i] == '?')
                    {
                        sb[i] = 'r';
                    }
                }
                return sb.ToString();
            }
        }
    }

    public override void Solve()
    {
        var sum = 0;
        foreach (var line in this.GetInputLines())
        {
            var pattern = FindPattern(line);
            sum += pattern.Length;
        }
        Console.WriteLine($"{sum}");
    }

    public override void SolveMain()
    {
        var sum = 0;
        var line = string.Join("", this.GetInputLines());
        var pattern = FindPattern(line);
        Console.WriteLine(pattern.Length);
    }
}
