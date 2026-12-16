namespace LruCacheDemo.Services;

public class LruCacheService<TKey, TValue> where TKey : notnull
{
    private sealed class Node(TKey key, TValue value)
    {
        public TKey Key { get; } = key;
        public TValue Value { get; set; } = value;
        public Node? Previous { get; set; }
        public Node? Next { get; set; }
    }

    private readonly int _capacity;
    private readonly Dictionary<TKey, Node> _items;
    private readonly object _lock = new();

    private Node? _head;
    private Node? _tail;

    public LruCacheService(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
        }

        _capacity = capacity;
        _items = new Dictionary<TKey, Node>(capacity);
    }

    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _items.Count;
            }
        }
    }

    public int Capacity => _capacity;

    public bool TryGet(TKey key, out TValue? value)
    {
        lock (_lock)
        {
            if (!_items.TryGetValue(key, out var node))
            {
                value = default;
                return false;
            }

            MoveToHead(node);
            value = node.Value;
            return true;
        }
    }

    public void Put(TKey key, TValue value)
    {
        lock (_lock)
        {
            if (_items.TryGetValue(key, out var existingNode))
            {
                existingNode.Value = value;
                MoveToHead(existingNode);
                return;
            }

            if (_items.Count == _capacity)
            {
                RemoveTail();
            }

            var newNode = new Node(key, value);

            AddToHead(newNode);
            _items.Add(key, newNode);
        }
    }

    public bool Remove(TKey key)
    {
        lock (_lock)
        {
            if (!_items.TryGetValue(key, out var node))
            {
                return false;
            }

            RemoveNode(node);
            _items.Remove(key);
            return true;
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _items.Clear();
            _head = null;
            _tail = null;
        }
    }

    public IReadOnlyList<KeyValuePair<TKey, TValue>> GetItems()
    {
        lock (_lock)
        {
            var result = new List<KeyValuePair<TKey, TValue>>();
            var current = _head;

            while (current is not null)
            {
                result.Add(
                    new KeyValuePair<TKey, TValue>(
                        current.Key,
                        current.Value));

                current = current.Next;
            }

            return result;
        }
    }

    private void AddToHead(Node node)
    {
        node.Previous = null;
        node.Next = _head;

        if (_head is not null)
        {
            _head.Previous = node;
        }

        _head = node;

        if (_tail is null)
        {
            _tail = node;
        }
    }

    private void RemoveNode(Node node)
    {
        if (node.Previous is not null)
        {
            node.Previous.Next = node.Next;
        }
        else
        {
            _head = node.Next;
        }

        if (node.Next is not null)
        {
            node.Next.Previous = node.Previous;
        }
        else
        {
            _tail = node.Previous;
        }

        node.Previous = null;
        node.Next = null;
    }

    private void MoveToHead(Node node)
    {
        if (node == _head)
        {
            return;
        }

        RemoveNode(node);
        AddToHead(node);
    }

    private void RemoveTail()
    {
        if (_tail is null)
        {
            return;
        }

        var leastRecentlyUsed = _tail;

        RemoveNode(leastRecentlyUsed);
        _items.Remove(leastRecentlyUsed.Key);
    }
}
