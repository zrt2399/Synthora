using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace Synthora.Utils
{
    /// <summary>
    /// Evaluates display text using the same target type as TextBlock.Text.
    /// </summary>
    internal sealed class BindingEvaluator : StyledElement, IDisposable
    {
        public static readonly StyledProperty<string?> ValueProperty =
            AvaloniaProperty.Register<BindingEvaluator, string?>(nameof(Value));

        private readonly IDisposable? _contentBinding;
        private readonly BindingExpressionBase? _expression;
        private Action? _valueChanged;

        public BindingEvaluator(BindingBase? binding, object? item = null, Action? valueChanged = null)
        {
            if (item is ContentControl control)
            {
                _contentBinding = Bind(DataContextProperty, control.GetObservable(ContentControl.ContentProperty));
            }
            else
            {
                DataContext = item;
            }

            if (binding != null)
            {
                _expression = Bind(ValueProperty, binding);
            }

            _valueChanged = valueChanged;
        }

        public string? Value => _expression != null ? GetValue(ValueProperty) : DataContext?.ToString();

        public bool InUse { get; set; }

        public string? Evaluate(object? value)
        {
            var previous = DataContext;
            DataContext = value;
            if (!ReferenceEquals(previous, value) && Equals(previous, value))
            {
                // An equal DataContext replacement does not restart the binding.
                _expression?.UpdateTarget();
            }

            return Value;
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (_expression != null ? change.Property == ValueProperty : change.Property == DataContextProperty)
            {
                _valueChanged?.Invoke();
            }
        }

        public void Dispose()
        {
            _valueChanged = null;
            _expression?.Dispose();
            _contentBinding?.Dispose();
            DataContext = null;
        }
    }
}