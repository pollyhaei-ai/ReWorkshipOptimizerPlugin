namespace ReWorkshipOptimizerPlugin.Data;


internal enum When
{
    Never = 0,
    Weak = 1,
    Strong = 2,
    Either = 3,
    Always = 4,
    Required = 5,
}

internal static class WhenUtils
{
    public static string ToDisplayString(When w) => w switch
    {
        When.Never => "永不",
        When.Weak => "弱",
        When.Strong => "強",
        When.Either => "皆可",
        When.Always => "總是",
        When.Required => "必須",
        _ => "未知",
    };

    public static readonly string[] WhenAsStrings = new string[]
    {
        ToDisplayString(When.Never), ToDisplayString(When.Weak), ToDisplayString(When.Strong),
        ToDisplayString(When.Either), ToDisplayString(When.Always), ToDisplayString(When.Required),
    };
}
