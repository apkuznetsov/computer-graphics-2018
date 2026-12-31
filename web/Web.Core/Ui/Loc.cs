namespace Web.Core.Ui;

/// <summary>Two-locale picker for demo UI strings (EN/RU).</summary>
public static class Loc
{
    public static string Pick(bool isRussian, string en, string ru) => isRussian ? ru : en;
}
