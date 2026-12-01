using System;

namespace HungerCompanion;

/// <summary>
/// Extraction point from the community map reports.
/// </summary>
public class ExtractionPoint
{
    public string Name { get; set; } = string.Empty;

    public int RiskLevel { get; set; }

    public string Notes { get; set; } = string.Empty;

    public string RecommendedFor { get; set; } = string.Empty;
}

/// <summary>
/// One merchant price observation.
/// </summary>
public class PriceEntry
{
    public string Merchant { get; set; } = string.Empty;

    public string Item { get; set; } = string.Empty;

    public int BuyPrice { get; set; }

    public int SellPrice { get; set; }

    public DateTime Timestamp { get; set; }
}

/// <summary>
/// One co-op role for the team.
/// </summary>
public class CoopRole
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string GearNeeds { get; set; } = string.Empty;

    public string Responsibilities { get; set; } = string.Empty;
}
