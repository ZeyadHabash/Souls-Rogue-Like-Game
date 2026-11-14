namespace WSMGameStudio.Utilities.InputSystem
{
    public enum InputSystemEnum
    {
        NewInputSystem,
        OldInputSystem,
        Both
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames", Justification = "False positive: `Wins` is not a plural form.")]
    public enum WhichSideWins
    {
        Neither = 0,
        Positive = 1,
        Negative = 2,
    }
}
