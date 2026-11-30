using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

namespace StockMasterControls;

// Adaptador de presentación; no ejecuta ninguna operación de negocio.
public static class WorkspaceMessageBox
{
    public static MessageBoxResult Show(string message, string title, MessageBoxButton buttons,
        MessageBoxImage image, MessageBoxResult defaultResult = MessageBoxResult.None)
        => ShowCore(null, message, title, buttons, image, defaultResult);

    public static MessageBoxResult Show(Window owner, string message, string title,
        MessageBoxButton buttons, MessageBoxImage image, MessageBoxResult defaultResult = MessageBoxResult.None)
        => ShowCore(owner, message, title, buttons, image, defaultResult);

    private static MessageBoxResult ShowCore(Window? owner, string message, string title,
        MessageBoxButton buttons, MessageBoxImage image, MessageBoxResult defaultResult)
    {
        // Las variantes no migradas conservan el comportamiento nativo.
        var app = Application.Current;
        if (app is null || !app.Dispatcher.CheckAccess() ||
            (buttons != MessageBoxButton.YesNo && buttons != MessageBoxButton.OK))
            return Native(owner, message, title, buttons, image, defaultResult);

        owner ??= app.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive && w.IsVisible);
        if (owner is null || !owner.IsVisible)
            return Native(null, message, title, buttons, image, defaultResult);

        bool question = buttons == MessageBoxButton.YesNo;
        // Un cierre de la ventana, Escape o una cancelación jamás confirma una operación.
        MessageBoxResult result = question ? MessageBoxResult.No : MessageBoxResult.OK;
        // Se conserva el valor predeterminado explícito (No para restauración).
        bool defaultYes = question && defaultResult != MessageBoxResult.No;
        bool danger = image == MessageBoxImage.Error || image == MessageBoxImage.Warning;
        string semantic = image == MessageBoxImage.Error ? "Danger" :
            image == MessageBoxImage.Warning ? "Warning" : "Info";
        var iconKind = image == MessageBoxImage.Error ? PackIconKind.CloseCircle :
            image == MessageBoxImage.Warning ? PackIconKind.Alert : PackIconKind.Information;

        var window = new Window
        {
            Title = title, Owner = owner, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false, ResizeMode = ResizeMode.NoResize, SizeToContent = SizeToContent.Height,
            Width = Math.Max(300, Math.Min(510, SystemParameters.WorkArea.Width - 32)),
            MaxHeight = Math.Max(240, SystemParameters.WorkArea.Height - 48),
            FontFamily = new FontFamily("Segoe UI")
        };
        window.SetResourceReference(Control.BackgroundProperty, "SM.Brush.Surface");
        var layout = new Grid { Margin = new Thickness(22) };
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var heading = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,0,0,14) };
        var iconSurface = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(8), Margin = new Thickness(0,0,10,0) };
        iconSurface.SetResourceReference(Border.BackgroundProperty, "SM.Brush." + semantic + "Surface");
        var icon = new PackIcon { Kind = iconKind, Width = 22, Height = 22, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        icon.SetResourceReference(Control.ForegroundProperty, "SM.Brush." + semantic + "Text");
        iconSurface.Child = icon;
        heading.Children.Add(iconSurface);
        var headingText = new TextBlock { Text = question ? "Confirmación" : image == MessageBoxImage.Error ? "Error" : image == MessageBoxImage.Warning ? "Advertencia" : "Información", VerticalAlignment = VerticalAlignment.Center };
        headingText.SetResourceReference(FrameworkElement.StyleProperty, "SM.Text.Section");
        heading.Children.Add(headingText); layout.Children.Add(heading);
        var body = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap };
        body.SetResourceReference(FrameworkElement.StyleProperty, "SM.Text.Body");
        var scroll = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, MaxHeight = Math.Max(90, Math.Min(330, window.MaxHeight - 185)) };
        Grid.SetRow(scroll, 1); layout.Children.Add(scroll);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,18,0,0) };
        Button MakeButton(string label, string style, MessageBoxResult answer)
        {
            var button = new Button { Content = label, MinWidth = 92, Margin = new Thickness(8,0,0,0) };
            button.SetResourceReference(FrameworkElement.StyleProperty, style);
            button.Click += (_, _) => { result = answer; window.Close(); };
            return button;
        }
        Button focus;
        if (question)
        {
            var no = MakeButton("No / Cancelar", "SM.Button.Secondary", MessageBoxResult.No);
            no.IsDefault = !defaultYes;
            var yes = MakeButton("Sí / Confirmar", danger ? "SM.Button.Danger" : "SM.Button.Primary", MessageBoxResult.Yes);
            yes.IsDefault = defaultYes;
            actions.Children.Add(no); actions.Children.Add(yes); focus = defaultYes ? yes : no;
        }
        else
        {
            var ok = MakeButton("Aceptar", "SM.Button.Primary", MessageBoxResult.OK); ok.IsDefault = true;
            actions.Children.Add(ok); focus = ok;
        }
        Grid.SetRow(actions, 2); layout.Children.Add(actions); window.Content = layout;
        window.PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) { e.Handled = true; window.Close(); } };
        window.Loaded += (_, _) => focus.Focus();
        window.ShowDialog();
        return result;
    }

    private static MessageBoxResult Native(Window? owner, string message, string title,
        MessageBoxButton buttons, MessageBoxImage image, MessageBoxResult defaultResult)
        => owner is null ? MessageBox.Show(message, title, buttons, image, defaultResult)
                         : MessageBox.Show(owner, message, title, buttons, image, defaultResult);
}
