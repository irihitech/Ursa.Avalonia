using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace Ursa.Controls;

[PseudoClasses(PC_Loading)]
public partial class LoadingContainer: ContentControl
{
    public const string PC_Loading = ":loading";

    static LoadingContainer()
    {
        IsLoadingProperty.Changed.AddClassHandler<LoadingContainer>((x, e) => x.OnIsLoadingChanged(e));
    }

    private void OnIsLoadingChanged(AvaloniaPropertyChangedEventArgs args)
    {
        bool newValue = args.GetNewValue<bool>();
        PseudoClasses.Set(PC_Loading, newValue);
    }
}