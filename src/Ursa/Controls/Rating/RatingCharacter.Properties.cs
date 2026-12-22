using Avalonia;

namespace Ursa.Controls;

public partial class RatingCharacter
{
    public static readonly StyledProperty<bool> AllowHalfProperty =
        Rating.AllowHalfProperty.AddOwner<RatingCharacter>();

    public static readonly StyledProperty<object> CharacterProperty =
        Rating.CharacterProperty.AddOwner<RatingCharacter>();

    public static readonly StyledProperty<double> SizeProperty =
        Rating.SizeProperty.AddOwner<RatingCharacter>();

    public bool AllowHalf
    {
        get => GetValue(AllowHalfProperty);
        set => SetValue(AllowHalfProperty, value);
    }

    public object Character
    {
        get => GetValue(CharacterProperty);
        set => SetValue(CharacterProperty, value);
    }

    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }
}
