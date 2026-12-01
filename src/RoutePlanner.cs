using System.Collections.Generic;

namespace HungerCompanion;

/// <summary>
/// Route planner for the companion.
/// Holds the community extraction points and builds route suggestions.
/// </summary>
public class RoutePlanner
{
    /// <summary>
    /// Returns the extraction points reported by the community.
    /// </summary>
    public List<ExtractionPoint> GetExtractionPoints()
    {
        return new List<ExtractionPoint>
        {
            new ExtractionPoint
            {
                Name = "Old Mill Bridge",
                RiskLevel = 2,
                Notes = "Short run from the west spawn. The bridge is open and the mill yard offers cover.",
                RecommendedFor = "Solo"
            },
            new ExtractionPoint
            {
                Name = "Church Crypt",
                RiskLevel = 3,
                Notes = "Underground passage with tight corridors. A scout ahead of the group keeps the route clear.",
                RecommendedFor = "Solo / Co-op"
            },
            new ExtractionPoint
            {
                Name = "River Barge",
                RiskLevel = 4,
                Notes = "Extraction only while the barge is docked. Two guards on the pier are advised.",
                RecommendedFor = "Co-op"
            },
            new ExtractionPoint
            {
                Name = "Forest Shrine",
                RiskLevel = 1,
                Notes = "Quiet route for a light load. Long walk and few landmarks on the way.",
                RecommendedFor = "Solo"
            },
            new ExtractionPoint
            {
                Name = "Fortress Gate",
                RiskLevel = 5,
                Notes = "Main road extraction with high player traffic. A full squad is advised.",
                RecommendedFor = "Co-op"
            },
            new ExtractionPoint
            {
                Name = "Salt Mine Shaft",
                RiskLevel = 3,
                Notes = "Two exits and one lift. The lift is slow and loud, so clear the shaft first.",
                RecommendedFor = "Solo / Co-op"
            }
            // TODO: expand extraction point list from new community reports.
        };
    }

    /// <summary>
    /// Returns route suggestions for a solo run or a co-op squad.
    /// </summary>
    public List<string> GetRouteSuggestions(bool isCoop)
    {
        List<string> suggestions = new List<string>();

        if (isCoop)
        {
            suggestions.Add("River Barge: put two guards on the pier and keep the carrier between them.");
            suggestions.Add("Fortress Gate: only with a full squad and an agreed fallback point.");
            suggestions.Add("Church Crypt: use it as a secondary exit when the main road is contested.");
            suggestions.Add("Split the squad: scout ahead, guard the rear, carrier keeps the crate.");
        }
        else
        {
            suggestions.Add("Forest Shrine: safest first run for a light load.");
            suggestions.Add("Old Mill Bridge: keeps the run short, cross before the patrol loop.");
            suggestions.Add("Avoid Fortress Gate and River Barge without a team.");
            suggestions.Add("Salt Mine Shaft: take it only when the lift area is clear.");
        }

        return suggestions;
    }

    // TODO: expand route suggestions with community reports for each map.
}
