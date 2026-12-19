using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Selection;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Utilities;
using Avalonia.VisualTree;
using Synthora.Utils;

namespace Synthora.Controls
{
    /// <summary>
    /// Represents a combo-box style list that supports multiple selected items.
    /// </summary>
    [PseudoClasses(pcDropDownOpen, pcPressed)]
    public class MultiComboBox : ListBox, IWeakEventSubscriber<NotifyCollectionChangedEventArgs>
    {
        private const string pcDropDownOpen = ":dropdownopen";
        private const string pcPressed = ":pressed";

        private Popup? _popup;
        private TextBox? _textBox;
        private Dictionary<object, BindingEvaluator>? _evaluators;
        private INotifyCollectionChanged? _selectedItems;
        private string? _selectedText;

        /// <summary>
        /// Defines the <see cref="IsDropDownOpen"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsDropDownOpenProperty =
            ComboBox.IsDropDownOpenProperty.AddOwner<MultiComboBox>();

        /// <summary>
        /// Defines the <see cref="MaxDropDownHeight"/> property.
        /// </summary>
        public static readonly StyledProperty<double> MaxDropDownHeightProperty =
            ComboBox.MaxDropDownHeightProperty.AddOwner<MultiComboBox>();

        /// <summary>
        /// Defines the <see cref="PlaceholderText"/> property.
        /// </summary>
        public static readonly StyledProperty<string?> PlaceholderTextProperty =
            TextBox.PlaceholderTextProperty.AddOwner<MultiComboBox>();

        /// <summary>
        /// Defines the <see cref="PlaceholderForeground"/> property.
        /// </summary>
        public static readonly StyledProperty<IBrush?> PlaceholderForegroundProperty =
            TextBox.PlaceholderForegroundProperty.AddOwner<MultiComboBox>();

        /// <summary>
        /// Defines the <see cref="HorizontalContentAlignment"/> property.
        /// </summary>
        public static readonly StyledProperty<HorizontalAlignment> HorizontalContentAlignmentProperty =
            ContentControl.HorizontalContentAlignmentProperty.AddOwner<MultiComboBox>();

        /// <summary>
        /// Defines the <see cref="VerticalContentAlignment"/> property.
        /// </summary>
        public static readonly StyledProperty<VerticalAlignment> VerticalContentAlignmentProperty =
            ContentControl.VerticalContentAlignmentProperty.AddOwner<MultiComboBox>();

        /// <summary>
        /// Defines the <see cref="TextWrapping"/> property.
        /// </summary>
        public static readonly StyledProperty<TextWrapping> TextWrappingProperty =
            TextBox.TextWrappingProperty.AddOwner<MultiComboBox>();

        /// <summary>
        /// Defines the <see cref="AllowTextSelection"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> AllowTextSelectionProperty =
            AvaloniaProperty.Register<MultiComboBox, bool>(nameof(AllowTextSelection));

        /// <summary>
        /// Defines the <see cref="SelectedText"/> property.
        /// </summary>
        public static readonly DirectProperty<MultiComboBox, string?> SelectedTextProperty =
            AvaloniaProperty.RegisterDirect<MultiComboBox, string?>(nameof(SelectedText), o => o.SelectedText);

        /// <summary>
        /// Defines the <see cref="SelectionSeparator"/> property.
        /// </summary>
        public static readonly StyledProperty<string?> SelectionSeparatorProperty =
            AvaloniaProperty.Register<MultiComboBox, string?>(nameof(SelectionSeparator), ", ");

        /// <summary>
        /// Defines the <see cref="ShowClearButton"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> ShowClearButtonProperty =
            AvaloniaProperty.Register<MultiComboBox, bool>(nameof(ShowClearButton));

        /// <summary>
        /// Defines the <see cref="PopupTopContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object?> PopupTopContentProperty =
            AvaloniaProperty.Register<MultiComboBox, object?>(nameof(PopupTopContent));

        /// <summary>
        /// Defines the <see cref="PopupBottomContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object?> PopupBottomContentProperty =
            AvaloniaProperty.Register<MultiComboBox, object?>(nameof(PopupBottomContent));

        /// <summary>
        /// Defines the <see cref="AllSelectedText"/> property.
        /// </summary>
        public static readonly StyledProperty<string?> AllSelectedTextProperty =
            AvaloniaProperty.Register<MultiComboBox, string?>(nameof(AllSelectedText));

        /// <summary>
        /// Gets or sets whether the drop-down is open.
        /// </summary>
        public bool IsDropDownOpen
        {
            get => GetValue(IsDropDownOpenProperty);
            set => SetValue(IsDropDownOpenProperty, value);
        }

        /// <summary>
        /// Gets or sets the maximum height of the drop-down.
        /// </summary>
        public double MaxDropDownHeight
        {
            get => GetValue(MaxDropDownHeightProperty);
            set => SetValue(MaxDropDownHeightProperty, value);
        }

        /// <summary>
        /// Gets or sets the placeholder text shown when there is no selection.
        /// </summary>
        public string? PlaceholderText
        {
            get => GetValue(PlaceholderTextProperty);
            set => SetValue(PlaceholderTextProperty, value);
        }

        /// <summary>
        /// Gets or sets the placeholder foreground brush.
        /// </summary>
        public IBrush? PlaceholderForeground
        {
            get => GetValue(PlaceholderForegroundProperty);
            set => SetValue(PlaceholderForegroundProperty, value);
        }

        /// <summary>
        /// Gets or sets the horizontal alignment of the displayed text.
        /// </summary>
        public HorizontalAlignment HorizontalContentAlignment
        {
            get => GetValue(HorizontalContentAlignmentProperty);
            set => SetValue(HorizontalContentAlignmentProperty, value);
        }

        /// <summary>
        /// Gets or sets the vertical alignment of the displayed text.
        /// </summary>
        public VerticalAlignment VerticalContentAlignment
        {
            get => GetValue(VerticalContentAlignmentProperty);
            set => SetValue(VerticalContentAlignmentProperty, value);
        }

        /// <summary>
        /// Gets or sets how the selected text wraps in the display box.
        /// </summary>
        public TextWrapping TextWrapping
        {
            get => GetValue(TextWrappingProperty);
            set => SetValue(TextWrappingProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the displayed selected text can receive focus and be selected.
        /// </summary>
        public bool AllowTextSelection
        {
            get => GetValue(AllowTextSelectionProperty);
            set => SetValue(AllowTextSelectionProperty, value);
        }

        /// <summary>
        /// Gets the text generated from the currently selected items.
        /// </summary>
        public string? SelectedText
        {
            get => _selectedText;
            private set => SetAndRaise(SelectedTextProperty, ref _selectedText, value);
        }

        /// <summary>
        /// Gets or sets the separator used between selected item texts.
        /// </summary>
        public string? SelectionSeparator
        {
            get => GetValue(SelectionSeparatorProperty);
            set => SetValue(SelectionSeparatorProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the clear-selection button is shown.
        /// </summary>
        public bool ShowClearButton
        {
            get => GetValue(ShowClearButtonProperty);
            set => SetValue(ShowClearButtonProperty, value);
        }

        /// <summary>
        /// Gets or sets the content displayed above the popup item list.
        /// </summary>
        public object? PopupTopContent
        {
            get => GetValue(PopupTopContentProperty);
            set => SetValue(PopupTopContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the content displayed below the popup item list.
        /// </summary>
        public object? PopupBottomContent
        {
            get => GetValue(PopupBottomContentProperty);
            set => SetValue(PopupBottomContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the text shown when all items are selected.
        /// </summary>
        public string? AllSelectedText
        {
            get => GetValue(AllSelectedTextProperty);
            set => SetValue(AllSelectedTextProperty, value);
        }

        static MultiComboBox()
        {
            SelectionModeProperty.OverrideDefaultValue<MultiComboBox>(SelectionMode.Multiple | SelectionMode.Toggle);
        }

        /// <summary>
        /// Occurs after the drop-down (popup) list of the <see cref="MultiComboBox"/> closes.
        /// </summary>
        public event EventHandler? DropDownClosed;

        /// <summary>
        /// Occurs after the drop-down (popup) list of the <see cref="MultiComboBox"/> opens.
        /// </summary>
        public event EventHandler? DropDownOpened;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiComboBox"/> class.
        /// </summary>
        public MultiComboBox()
        {
            SelectionChanged += OnSelectionChanged;
            UpdateDropDownPseudoClass();
        }

        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            if (_popup != null)
            {
                _popup.Opened -= OnPopupOpened;
                _popup.Closed -= OnPopupClosed;
            }

            base.OnApplyTemplate(e);

            _popup = e.NameScope.Find<Popup>("PART_Popup");
            _textBox = e.NameScope.Find<TextBox>("PART_TextBox");

            if (_popup != null)
            {
                _popup.Opened += OnPopupOpened;
                _popup.Closed += OnPopupClosed;
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            UpdateSelectedText();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            ClearEvaluators();
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            PseudoClasses.Set(pcPressed, true);
            base.OnPointerPressed(e);
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            if (!IsDropDownOpen && (!AllowTextSelection || e.Source is not StyledElement { TemplatedParent: var parent } || parent != _textBox))
            {
                SetCurrentValue(IsDropDownOpenProperty, true);
            }

            PseudoClasses.Set(pcPressed, false);
            base.OnPointerReleased(e);
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);

            if (!e.Handled && IsDropDownOpen)
            {
                e.Handled = true;
            }
        }

        protected override void OnGotFocus(FocusChangedEventArgs e)
        {
            if (!e.Handled && _textBox != null)
            {
                if (Equals(e.Source, this) && AllowTextSelection)
                {
                    _textBox.Focus();
                    _textBox.SelectAll();
                }
            }

            base.OnGotFocus(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (!e.Handled)
            {
                if ((e.Key == Key.F4 && e.KeyModifiers.HasFlag(KeyModifiers.Alt) == false) ||
                    ((e.Key == Key.Down || e.Key == Key.Up) && e.KeyModifiers.HasFlag(KeyModifiers.Alt)))
                {
                    SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
                    e.Handled = true;
                }
                else if (IsDropDownOpen && e.Key == Key.Escape)
                {
                    SetCurrentValue(IsDropDownOpenProperty, false);
                    e.Handled = true;
                }
                else if (!IsDropDownOpen && !AllowTextSelection && (e.Key == Key.Enter || e.Key == Key.Space))
                {
                    SetCurrentValue(IsDropDownOpenProperty, true);
                    e.Handled = true;
                }
                else if (IsDropDownOpen && e.Key == Key.Tab)
                {
                    SetCurrentValue(IsDropDownOpenProperty, false);
                }
                if (e.Handled)
                {
                    return;
                }
            }

            base.OnKeyDown(e);
        }

        protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
        {
            return new MultiComboBoxItem();
        }

        protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
        {
            return NeedsContainer<MultiComboBoxItem>(item, out recycleKey);
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == IsDropDownOpenProperty)
            {
                UpdateDropDownPseudoClass();
            }
            else if (change.Property == DisplayMemberBindingProperty)
            {
                RefreshSelectedText();
            }
            else if (change.Property == SelectedItemsProperty || change.Property == SelectionSeparatorProperty ||
                     change.Property == AllSelectedTextProperty || change.Property == ItemCountProperty ||
                     change.Property == ItemsSourceProperty)
            {
                UpdateSelectedText();
            }
        }

        /// <summary>
        /// Re-evaluates <see cref="SelectedText"/> after changes to selected items that did not raise notifications.
        /// </summary>
        public void RefreshSelectedText()
        {
            ClearEvaluators();
            UpdateSelectedText();
        }

        /// <summary>
        /// Inverts the current selection.
        /// </summary>
        public void InvertSelection()
        {
            var selection = Selection;
            if (selection.Count == 0)
            {
                SelectAll();
                return;
            }

            if (selection.Count == ItemCount)
            {
                UnselectAll();
                return;
            }

            var selectedIndexes = selection.SelectedIndexes.ToHashSet();
            using (selection.BatchUpdate())
            {
                selection.Clear();
                for (var i = 0; i < ItemCount; i++)
                {
                    if (!selectedIndexes.Contains(i))
                    {
                        selection.Select(i);
                    }
                }
            }
        }

        internal void ItemFocused(MultiComboBoxItem dropDownItem)
        {
            if (IsDropDownOpen && dropDownItem.IsFocused && dropDownItem.IsArrangeValid)
            {
                var margin = Presenter?.Margin ?? default;
                var left = Math.Max(0, margin.Left);
                var top = Math.Max(0, margin.Top);
                var right = Math.Max(0, margin.Right);
                var bottom = Math.Max(0, margin.Bottom);

                dropDownItem.BringIntoView(new Rect(
                    -left,
                    -top,
                    dropDownItem.Bounds.Width + left + right,
                    dropDownItem.Bounds.Height + top + bottom));
            }
        }

        private void OnPopupOpened(object? sender, EventArgs e)
        {
            TryFocusSelectedItem();
            DropDownOpened?.Invoke(this, EventArgs.Empty);
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            if (AllowTextSelection && CanFocus(this))
            {
                Focus();
            }

            DropDownClosed?.Invoke(this, EventArgs.Empty);
        }

        private void TryFocusSelectedItem()
        {
            var selectedIndex = SelectedIndex;
            if (IsDropDownOpen && selectedIndex != -1)
            {
                ScrollIntoView(selectedIndex);
                var container = ContainerFromIndex(selectedIndex);

                if (container != null && CanFocus(container))
                {
                    container.Focus();
                }
            }
        }

        private static bool CanFocus(Control control) => control.Focusable && control.IsEffectivelyEnabled && control.IsVisible;

        private void ObserveSelectedItems(INotifyCollectionChanged? items)
        {
            if (ReferenceEquals(_selectedItems, items))
            {
                return;
            }

            if (_selectedItems != null)
            {
                WeakEvents.CollectionChanged.Unsubscribe(_selectedItems, this);
            }

            _selectedItems = items;
            if (items != null)
            {
                WeakEvents.CollectionChanged.Subscribe(items, this);
            }
        }

        void IWeakEventSubscriber<NotifyCollectionChangedEventArgs>.OnEvent(object? sender, WeakEvent ev, NotifyCollectionChangedEventArgs e)
        {
            // Reordering or replacing equal items can leave the selected indexes unchanged.
            if (e.Action is NotifyCollectionChangedAction.Move or NotifyCollectionChangedAction.Replace or NotifyCollectionChangedAction.Reset)
            {
                UpdateSelectedText();
            }
        }

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (ReferenceEquals(e.Source, this))
            {
                UpdateSelectedText();
            }
        }

        private void ClearEvaluators()
        {
            if (_evaluators == null)
            {
                return;
            }

            foreach (var evaluator in _evaluators.Values)
            {
                evaluator.Dispose();
            }

            _evaluators = null;
        }

        private void UpdateSelectedText()
        {
            var selectedItems = SelectedItems;
            ObserveSelectedItems(selectedItems as INotifyCollectionChanged);
            var count = selectedItems?.Count ?? Selection.Count;
            var allSelectedText = AllSelectedText;
            if (count == 0 || (count == ItemCount && !string.IsNullOrEmpty(allSelectedText)))
            {
                ClearEvaluators();
                SelectedText = count == 0 ? string.Empty : allSelectedText;
                return;
            }

            // A custom selection model exposes its items only through Selection.
            var items = (IEnumerable?)selectedItems ?? Selection.SelectedItems;
            var binding = DisplayMemberBinding;
            var attached = this.IsAttachedToVisualTree();
            var separator = SelectionSeparator;
            var text = new StringBuilder();
            BindingEvaluator? temporary = null;
            try
            {
                var first = true;
                foreach (var item in items)
                {
                    if (!first)
                    {
                        text.Append(separator);
                    }

                    first = false;
                    if (attached && (item is ContentControl || (binding != null && item is not null and not ValueType)))
                    {
                        _evaluators ??= new(ReferenceEqualityComparer.Instance);
                        if (!_evaluators.TryGetValue(item, out var evaluator) ||
                            (item is ContentControl content && !ReferenceEquals(evaluator.DataContext, content.Content)))
                        {
                            evaluator?.Dispose();
                            evaluator = new BindingEvaluator(binding, item, UpdateSelectedText);
                            _evaluators[item] = evaluator;
                        }

                        evaluator.InUse = true;
                        text.Append(evaluator.Value);
                    }
                    else
                    {
                        var value = item is ContentControl control ? control.Content : item;
                        if (binding != null)
                        {
                            temporary ??= new BindingEvaluator(binding);
                            value = temporary.Evaluate(value);
                        }

                        text.Append(value);
                    }
                }
            }
            finally
            {
                temporary?.Dispose();
            }

            if (_evaluators != null)
            {
                foreach (var (item, evaluator) in _evaluators)
                {
                    if (!evaluator.InUse)
                    {
                        evaluator.Dispose();
                        _evaluators.Remove(item);
                    }

                    evaluator.InUse = false;
                }
            }

            SelectedText = text.ToString();
        }

        private void UpdateDropDownPseudoClass()
        {
            PseudoClasses.Set(pcDropDownOpen, IsDropDownOpen);
        }
    }
}