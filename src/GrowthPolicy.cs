namespace RanchingAddon;

internal enum GrowthSpecies
{
    None,
    Chicken,
    Asksvin,
    Moose,
    Lox,
    Boar,
    Wolf
}

internal static class GrowthPolicy
{
    // Check both ends of maturation, so other livestock and custom creatures
    // aren't accelerated merely because they have a Growup component.
    internal static GrowthSpecies Classify(string juvenile, string adult)
    {
        if (juvenile == "Chicken" && adult == "Hen") return GrowthSpecies.Chicken;
        if (juvenile == "Asksvin_hatchling" && adult == "Asksvin") return GrowthSpecies.Asksvin;
        if (juvenile == "Moose_calf" && adult == "Moose") return GrowthSpecies.Moose;
        if (juvenile == "Lox_Calf" && adult == "Lox") return GrowthSpecies.Lox;
        if (juvenile == "Boar_piggy" && adult == "Boar") return GrowthSpecies.Boar;
        if (juvenile == "Wolf_cub" && adult == "Wolf") return GrowthSpecies.Wolf;
        return GrowthSpecies.None;
    }

    internal static bool ShowInfo(float skill, int requiredLevel) =>
        requiredLevel > 0 && !float.IsNaN(skill) && !float.IsInfinity(skill) && skill >= requiredLevel / 100f;

    internal static GrowthSpecies ClassifyEgg(string egg, string hatchling)
    {
        if (egg == "ChickenEgg" && hatchling == "Chicken") return GrowthSpecies.Chicken;
        if (egg == "AsksvinEgg" && hatchling == "Asksvin_hatchling") return GrowthSpecies.Asksvin;
        return GrowthSpecies.None;
    }
}
