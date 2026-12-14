using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// How many questions a mock test takes from each practice category. UNVERIFIED game assumption: the DVSA does not publish exact weights.
    /// Optional file content/quizzes/gb/mock_blueprint.json: {"total":50,"categories":{"alertness":3,"attitude":3,...}}.
    /// </summary>
    public sealed class MockBlueprint
    {
        public const int DefaultTotal = 50, MinPerCategory = 2;
        public Dictionary<string, int> Counts = new Dictionary<string, int>();
        public int Total => Counts.Values.Sum();

        public static MockBlueprint FromJson(string json)
        {
            var o = MiniJson.Obj(MiniJson.Parse(json));
            var bp = new MockBlueprint();
            if (o.Get("categories") is Dictionary<string, object?> cs)
                foreach (var kv in cs)
                    if (PracticeCategories.IsCategory(kv.Key) && kv.Value is double d && d > 0) bp.Counts[kv.Key] = (int)d;
            return bp;
        }

        /// <summary>The blueprint from the file text if given and usable (at least one category), else <see cref="Default"/>.</summary>
        public static MockBlueprint LoadOrDefault(string? json, IEnumerable<TheorySetDef.Question> pool, int total = DefaultTotal)
        {
            if (!string.IsNullOrWhiteSpace(json))
            {
                try { var bp = FromJson(json!); if (bp.Counts.Count > 0) return bp; } catch (FormatException) { }
            }
            return Default(pool, total);
        }

        /// <summary>Counts proportional to category sizes in the pool (largest remainder), at least 2 per category (or the whole category if smaller), summing to <paramref name="total"/> when the pool is big enough.</summary>
        public static MockBlueprint Default(IEnumerable<TheorySetDef.Question> pool, int total = DefaultTotal)
        {
            var size = new Dictionary<string, int>();
            foreach (var q in pool.GroupBy(q => q.Id).Select(g => g.First())) { var c = q.PracticeCategory; size[c] = size.TryGetValue(c, out var n) ? n + 1 : 1; }
            var cats = size.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();
            int all = size.Values.Sum();
            var bp = new MockBlueprint();
            if (all == 0) return bp;
            total = Math.Min(total, all);
            var ideal = cats.ToDictionary(c => c, c => size[c] * (double)total / all);
            var alloc = cats.ToDictionary(c => c, c => Math.Min(size[c], Math.Max(Math.Min(MinPerCategory, size[c]), (int)Math.Floor(ideal[c]))));
            while (alloc.Values.Sum() < total)
            {
                var c = cats.Where(k => alloc[k] < size[k]).OrderByDescending(k => ideal[k] - alloc[k]).First();
                alloc[c]++;
            }
            while (alloc.Values.Sum() > total)
            {
                var c = cats.Where(k => alloc[k] > Math.Min(MinPerCategory, size[k])).OrderBy(k => ideal[k] - alloc[k]).FirstOrDefault();
                if (c == null) break;
                alloc[c]--;
            }
            foreach (var c in PracticeCategories.All.Where(alloc.ContainsKey)) bp.Counts[c] = alloc[c];
            foreach (var c in cats.Where(c => !bp.Counts.ContainsKey(c))) bp.Counts[c] = alloc[c];
            return bp;
        }
    }

    public static class MockBuilder
    {
        /// <summary>
        /// A mock test: distinct question ids honouring the blueprint counts per category, then mixed. Deterministic for a seed. A category too small for its count
        /// is topped up from the other categories. <paramref name="usage"/> (id to times used in earlier mocks) makes less-used questions come first, which keeps
        /// overlap between mocks low; it is updated by <see cref="BuildSeries"/>.
        /// </summary>
        public static List<string> Build(IEnumerable<TheorySetDef.Question> pool, MockBlueprint blueprint, int seed, IReadOnlyDictionary<string, int>? usage = null)
        {
            var uniq = pool.Where(q => q.Id.Length > 0).GroupBy(q => q.Id).Select(g => g.First()).OrderBy(q => q.Id, StringComparer.Ordinal).ToList();
            var rng = new Random(seed);
            PracticeSession.Shuffle(uniq, rng);
            Func<TheorySetDef.Question, int> used = q => usage != null && usage.TryGetValue(q.Id, out var u) ? u : 0;
            uniq = uniq.OrderBy(used).ToList(); // stable: ties keep the seeded shuffle
            var byCat = uniq.GroupBy(q => q.PracticeCategory).ToDictionary(g => g.Key, g => new Queue<TheorySetDef.Question>(g));
            var picked = new List<TheorySetDef.Question>();
            int shortfall = 0;
            foreach (var kv in blueprint.Counts.OrderBy(k => k.Key, StringComparer.Ordinal))
            {
                byCat.TryGetValue(kv.Key, out var queue);
                int take = 0;
                while (take < kv.Value && queue != null && queue.Count > 0) { picked.Add(queue.Dequeue()); take++; }
                shortfall += kv.Value - take;
            }
            if (shortfall > 0)
            {
                var chosen = new HashSet<string>(picked.Select(q => q.Id));
                foreach (var q in uniq) { if (shortfall == 0) break; if (chosen.Add(q.Id)) { picked.Add(q); shortfall--; } }
            }
            PracticeSession.Shuffle(picked, rng);
            return picked.Select(q => q.Id).ToList();
        }

        /// <summary>Builds <paramref name="count"/> mocks (default 20), each preferring questions the earlier mocks did not use. Mock n uses seed baseSeed + n.</summary>
        public static List<List<string>> BuildSeries(IEnumerable<TheorySetDef.Question> pool, MockBlueprint blueprint, int count = 20, int baseSeed = 0)
        {
            var poolList = pool.ToList();
            var usage = new Dictionary<string, int>();
            var res = new List<List<string>>();
            for (int n = 1; n <= count; n++)
            {
                var ids = Build(poolList, blueprint, baseSeed + n, usage);
                foreach (var id in ids) usage[id] = usage.TryGetValue(id, out var u) ? u + 1 : 1;
                res.Add(ids);
            }
            return res;
        }
    }
}
