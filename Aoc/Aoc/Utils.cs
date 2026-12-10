using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Aoc
{
    public static class Utils
    {
        public static int ExtractInt(string bullshit, bool signed)
        {
            return int.Parse(new string(bullshit.Where(c => char.IsDigit(c) || (c == '-' && signed)).ToArray()));
        }

        private record Link<T>(T Current, Link<T> Previous);

        public static List<T> AStar<T>(T initial, Func<T, IEnumerable<(T, long)>> step, Func<T, bool> done,
            Func<T, long> heuristic)
        {
            var open = new HashSet<T>();
            var q = new PriorityQueue<T, long>();
            q.Enqueue(initial, heuristic(initial));
            var cameFrom = new Dictionary<T, T>();
            var gScore = new Dictionary<T, long>();
            gScore[initial] = 0;
            while (q.TryDequeue(out var next, out _))
            {
                if (done(next))
                {
                    return ReconstructPath(next);
                }

                open.Remove(next);
                foreach (var (n, cost) in step(next))
                {
                    var tempScore = gScore.GetWithDefault(next, long.MaxValue) + cost;
                    if (tempScore < gScore.GetWithDefault(n, long.MaxValue))
                    {
                        cameFrom[n] = next;
                        gScore[n] = tempScore;
                        if (open.Add(n))
                        {
                            q.Enqueue(n, tempScore + heuristic(n));
                        }
                    }
                }
            }

            return null;

            List<T> ReconstructPath(T node)
            {
                var res = new List<T>();
                while (cameFrom.TryGetValue(node, out var prev))
                {
                    res.Add(prev);
                    node = prev;
                }

                res.Reverse();
                return res;
            }
        }

        public static List<T> Bfs<T>(T initial, Func<T, IEnumerable<T>> step, Func<T, bool> done)
        {
            var queue = new Queue<Link<T>>();
            queue.Enqueue(new Link<T>(initial, null));
            var visited = new HashSet<T>();
            while (queue.Any())
            {
                var next = queue.Dequeue();
                if (done(next.Current))
                {
                    var res = new List<T>();
                    for (var p = next; p != null; p = p.Previous)
                    {
                        res.Add(p.Current);
                    }
                    res.Reverse();
                    return res;
                }
                foreach (var e in step(next.Current))
                {
                    if (!visited.Contains(e))
                    {
                        visited.Add(e);
                        queue.Enqueue(new Link<T>(e, next));
                    }
                }
            }
            return null;
        }

        public static Dictionary<T, int> FloodFill<T>(T initial, Func<T, int, IEnumerable<T>> step)
        {
            var queue = new Queue<(T, int)>();
            queue.Enqueue((initial, 0));
            var visited = new Dictionary<T, int>();
            while (queue.TryDequeue(out var next))
            {
                if (!visited.ContainsKey(next.Item1))
                {
                    visited[next.Item1] = next.Item2;
                    foreach (var e in step(next.Item1, next.Item2))
                    {
                        queue.Enqueue((e, next.Item2 + 1));
                    }
                }
            }
            return visited;
        }

        public static Dictionary<T, long> Dijkstra<T>(
            T initial, 
            Func<T, IEnumerable<(T Value, long Cost)>> step)
        {
            var q = new SortedDictionary<long, List<T>>();
            var tentative = new Dictionary<T, long>();
            q[0] = new List<T> { initial };

            while (q.Any())
            {
                var l = q.First();
                var next = l.Value.Last();
                l.Value.RemoveAt(l.Value.Count - 1);
                if (l.Value.Count == 0)
                {
                    q.Remove(l.Key);
                }
                
                foreach (var n in step(next))
                {
                    var oldWeight = tentative.GetWithDefault(n.Value, long.MaxValue);
                    var newWeight = l.Key + n.Cost;

                    if (newWeight < oldWeight)
                    {
                        tentative[n.Value] = newWeight;
                        if (q.TryGetValue(oldWeight, out var s) && s.Contains(n.Value))
                        {
                            s.Remove(n.Value);
                            if (s.Count == 0)
                            {
                                q.Remove(oldWeight);
                            }
                        }

                        if (!q.TryGetValue(newWeight, out s))
                        {
                            s = new List<T>();
                            q[newWeight] = s;
                        }
                        s.Add(n.Value);
                    }
                }
            }

            return tentative;
        }

        public static List<T> Dfs<T>(T initial, Func<T, IEnumerable<T>> step, Func<T, bool> done)
        {
            var stack = new Stack<Link<T>>();
            stack.Push(new Link<T>(initial, null));
            var visited = new HashSet<T>();
            while (stack.Count > 0)
            {
                var next = stack.Pop();
                if (done(next.Current))
                {
                    var res = new List<T>();
                    for (var p = next; p != null; p = p.Previous)
                    {
                        res.Add(p.Current);
                    }
                    res.Reverse();
                    return res;
                }
                foreach (var e in step(next.Current))
                {
                    if (!visited.Contains(e))
                    {
                        visited.Add(e);
                        stack.Push(new Link<T>(e, next));
                    }
                }
            }

            return null;
        }

        public static TValue GetWithDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
        {
            if (!dictionary.TryGetValue(key, out TValue value))
            {
                return defaultValue;
            }

            return value;
        }

        public static bool Between(this int value, int a, int b)
        {
            return value >= Math.Min(a, b) && value <= Math.Max(a, b);
        }

        public static bool Between(this long value, long a, long b)
        {
            return value >= Math.Min(a, b) && value <= Math.Max(a, b);
        }

        public static IEnumerable<T> PartialSort<T>(this IEnumerable<T> input, Func<T, T, bool> comesBefore)
        {
            var l = input.ToList();
            for (var i = 0; i < l.Count; i++)
            {
                for (var j = i + 1; j < l.Count; j++)
                {
                    if (comesBefore(l[j], l[i]))
                    {
                        (l[i], l[j]) = (l[j], l[i]);
                    }
                }
            }
            return l;
        }

        public static IEnumerable<LinkedListNode<T>> EnumerateNodes<T>(this LinkedList<T> list)
        {
            for (var p = list.First; p != null; p = p.Next)
            {
                yield return p;
            }
        }

        public static int BinarySearch<T>(List<T> l, Func<T, int> comparer)
        {
            var down = 0;
            var up = l.Count;

            while (down < up)
            {
                var mid = (down + up) / 2;
                var c = comparer(l[mid]);
                if (c == 0)
                {
                    var j = mid - 1;
                    while (comparer(l[j]) == 0)
                    {
                        j--;
                    }

                    return j + 1;
                }
                
                if (c > 0)
                {
                    up = mid - 1;
                }
                else
                {
                    down = mid + 1;
                }
            }

            return down;
        }
    }
}
