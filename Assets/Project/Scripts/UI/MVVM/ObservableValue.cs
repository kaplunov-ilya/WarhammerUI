using System;

namespace UI.MVVM
{
    public sealed class ObservableValue<T>
    {
        private T _value;

        public ObservableValue()
        {
        }

        public ObservableValue(T initialValue)
        {
            _value = initialValue;
        }

        public event Action<T> Changed;

        public T Value
        {
            get => _value;
            set
            {
                if (Equals(_value, value))
                    return;

                _value = value;
                Changed?.Invoke(_value);
            }
        }
    }
}
