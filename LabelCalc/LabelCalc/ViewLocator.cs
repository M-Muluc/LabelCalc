using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using LabelCalc.ViewModels;
using LabelCalc.Views;

namespace LabelCalc
{
    /// <summary>
    /// Given a view model, returns the corresponding view if possible.
    /// </summary>
    [RequiresUnreferencedCode(
        "Default implementation of ViewLocator involves reflection which may be trimmed away.",
        Url = "https://docs.avaloniaui.net/docs/concepts/view-locator")]
    public class ViewLocator : IDataTemplate
    {
        private static readonly Dictionary<Type, Func<Control>> _map = new()
        {
            [typeof(MainViewModel)] = () => new MainView(),
        };
        
        public Control? Build(object? param)
        {
            if (param != null && _map.TryGetValue(param.GetType(), out var factory))
                return factory();
            return new TextBlock { Text = "Not Found" + param};
        }

        public bool Match(object? data)
        {
            return data is ViewModelBase;
        }
    }
}