using System;
using System.Collections.Generic;
using System.Linq;
using Aoc.Geometry;

namespace Aoc.y2026;

public class Day07 : DayBase
{
    public Day07() : base(7)
    {
    }

    private class Entry
    {
        private Vector _position;

        public Vector Position
        {
            get => this._position;
            set 
            { 
                this._position = value;
                Set = true;
            }
        }

        public List<Action> Updates { get; } = new();

        public bool Set { get; private set; }
        
        
    }

    public override void Solve()
    {
        var lookup = this.LoadLookup();
        var res = lookup["SHOVEL"];
        Console.WriteLine(res.Position);
    }

    private Dictionary<string, Entry> LoadLookup()
    {
        var lookup = new Dictionary<string, Entry>();
        var q = new Queue<Action>();
        foreach (var line in this.GetInputLines())
        {
            var normalized = line.Replace(" is at ", ";").Replace(" is between ", ";").Replace(" is ", ";")
                .Replace(" from ", ";").Replace(" and ", ";");
            
            var parts = normalized.Split(';');
            var head = parts[0];
            if (parts.Length == 2)
            {
                q.Enqueue(() => Assign(head, ParseVec(parts[1])));
            } 
            else if (parts[1].Contains(","))
            {
                var v = ParseVec(parts[1]);
                var target = parts[2];
                QueueUp(target, () => Assign(head, lookup[target].Position + v));
                QueueUp(head, () => Assign(target, lookup[head].Position - v));
            }
            else
            {
                var a = parts[1];
                var b = parts[2];

                QueueUp(a, () => 
                {
                    UpdateAction(a, b, head, (a, b) => (a + b) / 2);
                    UpdateAction(a, head, b, (a, h) => h+(h-a));
                });
                QueueUp(b, () => 
                {
                    UpdateAction(a, b, head, (a, b) => (a + b) / 2);
                    UpdateAction(b, head, a, (b, h) => h+(h-b));
                });
                QueueUp(head, () => 
                {
                    UpdateAction(a, head, b, (a, h) => h+(h-a));
                    UpdateAction(b, head, a, (b, h) => h+(h-b));
                });

                void Alias(string a, string b)
                {
                    QueueUp(a, () => Assign(b, lookup[a].Position));
                    QueueUp(b, () => Assign(a, lookup[b].Position));
                }

                void UpdateAction(string a, string b, string c, Func<Vector, Vector, Vector> op)
                {
                    if (lookup.TryGetValue(a, out var entryA) 
                        && lookup.TryGetValue(b, out var entryB)
                        && entryA.Set 
                        && entryB.Set)
                    {
                        Assign(c, op(lookup[a].Position, lookup[b].Position));
                    }
                }
            }
        }

        while (q.TryDequeue(out var action))
        {
            action();
        }

        return lookup;

        Vector ParseVec(string s)
        {
            var sub = s.Split(',').Select(int.Parse).ToList();
            return new Vector(sub[0], sub[1]);
        }

        void QueueUp(string id, Action action)
        {
            if (!lookup.TryGetValue(id, out var entry))
            {
                entry = new Entry();
                lookup[id] = entry;
            }

            if (entry.Set)
            {
                throw new InvalidOperationException("What the fuck???");
            }

            entry.Updates.Add(action);
        }

        void Assign(string id, Vector value)
        {
            if (!lookup.TryGetValue(id, out var entry))
            {
                entry = new Entry();
                lookup[id] = entry;
            }

            if (!entry.Set)
            {
                entry.Position = value;
                foreach (var a in entry.Updates)
                {
                    q.Enqueue(a);
                }
            }
        }
    }

    public override void SolveMain()
    {
        var lookup = this.LoadLookup();
        var missing = lookup.Where(kv => !kv.Value.Set).Select(kv => kv.Key).ToHashSet();
        Console.WriteLine(missing.Count);
        Console.WriteLine(lookup["X"].Position);
    }
}
