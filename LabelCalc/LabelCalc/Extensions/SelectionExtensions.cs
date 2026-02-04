using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace LabelCalc.Extensions;

public static class SelectionExtensions
{
    public static readonly AttachedProperty<bool> SelectAllOnFocusProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("SelectAllOnFocus", typeof(SelectionExtensions));
    
    public static bool GetSelectAllOnFocus(Control element) => element.GetValue(SelectAllOnFocusProperty);
    public static void SetSelectAllOnFocus(Control element, bool value) => element.SetValue(SelectAllOnFocusProperty, value);

    static SelectionExtensions()
    {
        SelectAllOnFocusProperty.Changed.AddClassHandler<Control>((control, e) =>
        {
            if (e.NewValue is bool selectAll && selectAll)
                control.GotFocus += OnGotFocus;
            else
                control.GotFocus -= OnGotFocus;
        });
    }

    private static void OnGotFocus(object? sender, GotFocusEventArgs e)
    {
        Dispatcher.UIThread.Post(() =>
        {
            switch (sender)
            {
                case NumericUpDown nud:
                    TextBox? textBox = nud.FindDescendantOfType<TextBox>();
                    textBox?.SelectAll();
                    break;
                case TextBox tb:
                    tb.SelectAll();
                    break;
            }
        });
    }
}