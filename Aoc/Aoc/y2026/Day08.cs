using System;
using System.Linq;
using System.Security.AccessControl;
using System.Text;

namespace Aoc.y2026;

public class Day08 : DayBase
{
    // cwnfmhvt cnwmfn
    private readonly string _seed = "cwnfmhvt";
    private const int Start = 1347;
    private const int Length = 16;
    
    public Day08() : base(8)
    {
    }
    
    public override void Solve()
    {
        var res = this.FindPass(Start-1, Length);
        Console.WriteLine(res);
    }

    public override void SolveMain()
    {
        var start = 100000000000000L + Start;
        var res = this.FindPass(start-1, Length);
        Console.WriteLine(res);
    }

    private char CharAt(long index)
    {
        while (index >= this._seed.Length)
        {
            // s=n*(n+1)/2
            // n²+n=2s
            // n²+n-2s=0
            //n=(-1+sqrt(1+8s))/2
            var d = (Math.Sqrt(1 + 8 * (index-this._seed.Length)) - 1) / 2;
            var n = (long)d;
            var threshold = n * (n + 1) / 2;
            var offset = index - (this._seed.Length + threshold);
            index = 2 * n - offset;
        }
        return this._seed[(int)index];
    }

    private string FindPass(long start, long length)
    {
        var sb = new StringBuilder();
        for (var i = start; i < start + length; i++)
        {
            sb.Append(CharAt(i));
        }
        return sb.ToString();
    }
}
