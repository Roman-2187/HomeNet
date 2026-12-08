using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace HomeNetUI.Shared.Behaviors 
{
    public static class TabRouterBehavior
    {
        // Текущий активный стейт (вешается на родительский Panel: Grid, StackPanel и т.д.)
        public static readonly AttachedProperty<object?> ActiveProperty =
            AvaloniaProperty.RegisterAttached<Panel, object?>("Active", typeof(TabRouterBehavior));

        // Имя или список вкладок через запятую для дочернего элемента (например: "Chat" или "Messenger, Chat")
        public static readonly AttachedProperty<string?> TabProperty =
            AvaloniaProperty.RegisterAttached<Control, string?>("Tab", typeof(TabRouterBehavior));

        static TabRouterBehavior()
        {
            ActiveProperty.Changed.AddClassHandler<Panel>(OnActiveChanged);
            TabProperty.Changed.AddClassHandler<Control>(OnTabChanged);
        }

        public static void SetActive(Panel element, object? value) => element.SetValue(ActiveProperty, value);
        public static object? GetActive(Panel element) => element.GetValue(ActiveProperty);

        public static void SetTab(Control element, string? value) => element.SetValue(TabProperty, value);
        public static string? GetTab(Control element) => element.GetValue(TabProperty);

        private static void OnActiveChanged(Panel panel, AvaloniaPropertyChangedEventArgs e)
        {
            // Гарантируем обновление после полной загрузки детей в XAML
            panel.Loaded -= OnPanelLoaded;
            panel.Loaded += OnPanelLoaded;

            UpdatePanelChildren(panel, e.NewValue?.ToString());
        }

        private static void OnPanelLoaded(object? sender, RoutedEventArgs e)
        {
            if (sender is Panel panel)
            {
                UpdatePanelChildren(panel, GetActive(panel)?.ToString());
            }
        }

        private static void OnTabChanged(Control child, AvaloniaPropertyChangedEventArgs e)
        {
            if (child.Parent is Panel panel)
            {
                UpdateVisibility(child, GetActive(panel)?.ToString());
            }
        }

        private static void UpdatePanelChildren(Panel panel, string? current)
        {
            foreach (var child in panel.Children)
            {
                UpdateVisibility(child, current);
            }
        }

        private static void UpdateVisibility(Control child, string? current)
        {
            var tabs = GetTab(child);
            if (tabs is null) return;

            var allowedTabs = tabs.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            child.IsVisible = current is not null && allowedTabs.Contains(current);
        }
    }
}
