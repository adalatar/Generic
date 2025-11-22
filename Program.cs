
    public class MyList<T>
    {
        private T[] _items;
        private int _count;
        private const int DefaultCapacity = 4;

        public MyList()
        {
            _items = new T[DefaultCapacity];
            _count = 0;
        }

        public int Count => _count;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                _items[index] = value;
            }
        }

        public void Add(T item)
        {
            if (_count == _items.Length)
            {
                Resize(2 * _items.Length); // Double capacity
            }
            _items[_count++] = item;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));

            _count--;
            for (int i = index; i < _count; i++)
            {
                _items[i] = _items[i + 1];
            }
            _items[_count] = default(T); // Clear the last element
        }

        private void Resize(int newCapacity)
        {
            T[] newItems = new T[newCapacity];
            Array.Copy(_items, newItems, _count);
            _items = newItems;
        }
    }


    