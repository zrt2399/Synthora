namespace Synthora.Converters
{
    public static class SynthoraConverters
    {
        public static EqualsConverter Equal { get; } = new EqualsConverter();
        public static NotEqualsConverter NotEqual { get; } = new NotEqualsConverter();
        public static DoNothingForNullConverter DoNothingForNull { get; } = new DoNothingForNullConverter();
        public static NullOrEmptyToBoolConverter IsNullOrEmpty { get; } = new NullOrEmptyToBoolConverter();
        public static NotNullOrEmptyToBoolConverter IsNotNullOrEmpty { get; } = new NotNullOrEmptyToBoolConverter();
        public static HasFlagConverter HasFlag { get; } = new HasFlagConverter();
        public static IsZeroConverter IsZero { get; } = new IsZeroConverter();
        public static IsNotZeroConverter IsNotZero { get; } = new IsNotZeroConverter();
        public static TextBlockHasContentConverter TextBlockHasContent { get; } = new TextBlockHasContentConverter();
        public static BoxShadowConverter BoxShadow { get; } = new BoxShadowConverter();
        public static ContrastColorConverter ContrastColor { get; } = new ContrastColorConverter();
        public static EnumDescriptionConverter EnumDescription { get; } = new EnumDescriptionConverter();
        public static BorderCornerRadiusConverter BorderCornerRadius { get; } = new BorderCornerRadiusConverter();
        public static DoubleToGridLengthConverter DoubleToGridLength { get; } = new DoubleToGridLengthConverter();
        public static DoubleToCornerRadiusConverter DoubleToCornerRadius { get; } = new DoubleToCornerRadiusConverter();
        public static ThemeModeToPathDataConverter ThemeModeToPathData { get; } = new ThemeModeToPathDataConverter();
        public static ThemeDensityToPathDataConverter ThemeDensityToPathData { get; } = new ThemeDensityToPathDataConverter();
        public static SolidColorBrushToColorConverter SolidColorBrushToColor { get; } = new SolidColorBrushToColorConverter();
    }
}