using System;
using System.Collections;
using System.Collections.Generic;

namespace UI.MVVM
{
    public sealed class ObservableList<T> : IReadOnlyList<T>
    {
        private readonly List<T> _items = new();

        public event Action Reset;

        public int Count => _items.Count;

        public T this[int index] => _items[index];

        public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void ReplaceWith(IEnumerable<T> items)
        {
            _items.Clear();
            _items.AddRange(items);
            Reset?.Invoke();
        }

        public void Clear()
        {
            if (_items.Count == 0)
                return;

            _items.Clear();
            Reset?.Invoke();
        }
    }
}
