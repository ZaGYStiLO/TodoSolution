using System.Text.Json;

namespace Todo.Core
{
    public class TodoList
    {
        private readonly List<TodoItem> _items = new();

        public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

        public TodoItem Add(string title)
        {
            var item = new TodoItem(title);
            _items.Add(item);
            return item;
        }

        public bool Remove(Guid id)
        {
            return _items.RemoveAll(i => i.Id == id) > 0;
        }

        public IEnumerable<TodoItem> Find(string substring)
        {
            return _items.Where(i => i.Title.Contains(
                substring ?? string.Empty,
                StringComparison.OrdinalIgnoreCase));
        }

        public int Count => _items.Count;

        public void Save(string path)
        {
            string json = JsonSerializer.Serialize(Items);
            File.WriteAllText(path, json);
        }

        public void Load(string path)
        {
            string json = File.ReadAllText(path);

            var items = JsonSerializer.Deserialize<List<TodoItem>>(json);

            _items.Clear();

            if (items != null)
                _items.AddRange(items);
        }
    }
}