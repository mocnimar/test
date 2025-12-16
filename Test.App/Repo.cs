using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Test.Test")]
namespace Test.App
{
    public class Repo
    {
        private static readonly ConcurrentDictionary<int, Item> items = new();
        private int idCounter;

        internal Item? AddItem(string name, string description)
        {
            var id = Interlocked.Increment(ref idCounter);
            var item = new Item(id, name, description);
            items[id] = item;
            return item;
        }

        internal bool DeleteItem(int id)
        {
            return items.TryRemove(id, out _);
        }

        internal Item GetItem(int id)
        {
            items.TryGetValue(id, out var item);
            return item;
        }

        internal IEnumerable<Item> GetItems()
        {
            return items.Values;
        }

        internal Item UpdateItem(int id, string name, string description)
        {
            if (!items.ContainsKey(id))
                return null;

            var updated = new Item(id, name, description);
            items[id] = updated;
            return updated;
        }
    }
}
