using System.Collections.Generic;

namespace HungerCompanion;

/// <summary>
/// Co-op role reference for the companion.
/// Describes the four roles used by a squad.
/// </summary>
public class CoopRoles
{
    /// <summary>
    /// Returns the co-op roles and their duties.
    /// </summary>
    public List<CoopRole> GetRoles()
    {
        return new List<CoopRole>
        {
            new CoopRole
            {
                Name = "Scout",
                Description = "Moves ahead of the group and calls the route.",
                GearNeeds = "Light armour, spyglass, smoke marker",
                Responsibilities = "Check crossings, mark safe paths, report patrol movement."
            },
            new CoopRole
            {
                Name = "Carrier",
                Description = "Carries the extraction crate and the team supplies.",
                GearNeeds = "Reinforced backpack, rope, bandages",
                Responsibilities = "Keep the load balanced and guard the crate at the extraction point."
            },
            new CoopRole
            {
                Name = "Negotiator",
                Description = "Handles merchant prices and team trades.",
                GearNeeds = "Ledger, coin pouch, spare trinkets",
                Responsibilities = "Track prices, buy the team kit, keep the ledger updated."
            },
            new CoopRole
            {
                Name = "Guard",
                Description = "Holds the line during a fight or at the extraction point.",
                GearNeeds = "Heavy armour, musket, bayonet",
                Responsibilities = "Cover the carrier, watch the rear, hold the pier until the boat leaves."
            }
            // TODO: expand role list with community role guides.
        };
    }
}
