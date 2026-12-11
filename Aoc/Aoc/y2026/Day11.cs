using System;
using System.Collections.Generic;
using System.Linq;

namespace Aoc.y2026;

public class Day11 : DayBase
{
    public Day11() : base(11)
    {
    }
    
    [Flags]
    private enum InstructionFlags
    {
        None,
        Negate = 1,
        Less = 2,
        Greater = 4
    }
    
    private readonly struct Instruction
    {
        public Instruction(InstructionFlags flags, long value, long condition)
        {
            this.Flags = flags;
            this.Value = value;
            this.Condition = condition;
        }

        public InstructionFlags Flags { get; }
        public long Value { get; }
        public long Condition { get; }

        public long Apply(long acc)
        {
            if (Flags.HasFlag(InstructionFlags.Less) && acc >= Condition)
            {
                return acc;
            }
            if (Flags.HasFlag(InstructionFlags.Greater) && acc <= Condition)
            {
                return acc;
            }

            if (Flags.HasFlag(InstructionFlags.Negate))
            {
                acc = -acc;
            }

            return acc + Value;
        }

        public IEnumerable<long> Reverse(long acc)
        {
            var res = Flags.HasFlag(InstructionFlags.Negate) ? Value - acc : acc - Value;
            
            if (Flags.HasFlag(InstructionFlags.Less))
            {
                if (res < Condition)
                {
                    yield return res;
                }

                if (acc >= Condition)
                {
                    yield return acc;
                }
            }
            else if (Flags.HasFlag(InstructionFlags.Greater))
            {
                if (res > Condition)
                {
                    yield return res;
                }

                if (acc <= Condition)
                {
                    yield return acc;
                }
            }
            else
            {
                yield return res;   
            }
        }

        public override string ToString()
        {
            var res = "acc = ";
            if (Flags.HasFlag(InstructionFlags.Negate))
            {
                res += $"{Value} - acc";
            }
            else
            {
                res += $"acc + {Value}";
            }
        
            if (Flags.HasFlag(InstructionFlags.Less))
            {
                res += $" if acc < {Condition}";
            }
        
            if (Flags.HasFlag(InstructionFlags.Greater))
            {
                res += $" if acc > {Condition}";
            }

            return res;
        }
    }

    private IEnumerable<Instruction> GetInput()
    {
        foreach (var line in this.GetInputLines())
        {
            var flags = InstructionFlags.None;
            var cond = 0L;
            long value;
            var parts = line.Split(' ');
            // 0:acc 1:= 2:acc 3:+ 4:nr 5:if 6:acc 7:< 8:nr
            if (parts.Length == 9)
            {
                cond = long.Parse(parts[8]);
                if (parts[7] == "<")
                {
                    flags |= InstructionFlags.Less;
                }
                else if (parts[7] == ">")
                {
                    flags |= InstructionFlags.Greater;
                }
            }

            if (parts[3] == "+")
            {
                var idx = parts[2] == "acc" ? 4 : 2;
                value = long.Parse(parts[idx]);
            }
            else
            {
                if (parts[2] == "acc")
                {
                    value = -long.Parse(parts[4]);
                }
                else
                {
                    flags |= InstructionFlags.Negate;
                    value = long.Parse(parts[2]);
                }
            }
            yield return new Instruction(flags, value, cond);
        }
    }

    public override void Solve()
    {
        var res = this.GetInput().Aggregate(2026L, (acc, i) => i.Apply(acc));
        Console.WriteLine(res);
    }

    public override void SolveMain()
    {
        HashSet<long> acc = new() { 2026L };
        var instructions = this.GetInput().Reverse().ToList();
        var line = instructions.Count;
        foreach (var i in instructions)
        {
            Console.WriteLine($"Line {line}: {acc.Count} => {i}");
            var next = new HashSet<long>();
            foreach (var x in acc)
            {
                foreach (var h in i.Reverse(x))
                {
                    next.Add(h);
                }
            }
            acc = next;
            line--;
        }
        Console.WriteLine(acc.Count);
    }
}
