# Developer Notes

## Scope

HUNGER Survival Companion is a read-only desktop companion for HUNGER, a PvPvE
extraction horror game set in Napoleonic Europe. The tool covers three areas:

- an extraction route planner with the community map notes,
- a merchant price tracker with a local JSON history,
- a co-op role reference for a squad of four.

The companion never reads game memory, never injects into the game process and
never connects to a game service. Everything shown in the window comes from the
data files in this repository plus the price entries the user types in.

## Where the data comes from

All extraction points, route notes, prices and role descriptions are based on
community reports: forum threads, squad recordings and the notes players share
after a run. They are a reference, not an official source.

The shipped values are reasonable defaults collected during the first weeks of
release. They are not live game values and they are not read from the game.

## Updating extraction routes

1. `RoutePlanner.GetExtractionPoints()` holds the extraction point list.
   Each entry stores the name, the risk level from 1 to 5, a short note and the
   recommended mode (Solo, Co-op or a mix).
2. Add or edit an entry when a community report confirms a new point or a change
   in the patrol pattern.
3. `RoutePlanner.GetRouteSuggestions(bool isCoop)` holds the advice text for the
   solo run and for the squad run. Keep the two lists separate so the planner can
   switch between them from the checkbox.
4. Record the change in `CHANGELOG.md`.

## Updating merchant prices

The tracker stores one `PriceEntry` per observation: merchant name, item name,
buy price, sell price and a timestamp. Entries are kept in memory and saved as
JSON.

- `LogPrice(merchant, item, buyPrice, sellPrice)` adds one entry and saves the
  file right away.
- `GetPriceHistory(item)` returns the entries for one item, newest first.
- `GetBestSellPrice(item)` returns the entry with the highest sell price.

The file lives in `%AppData%\HungerCompanion\prices.json`. The window shows the
full path in the Merchant Tracker tab, so a user can back up or remove the file
without reading the source.

A missing or broken file is not an error. The tracker starts with an empty list
and the user keeps logging prices. The save path is created on the first write.

## Co-op roles

`CoopRoles.GetRoles()` returns the four squad roles: Scout, Carrier, Negotiator
and Guard. Each role has a short description, the gear it needs and the duties
it covers. The role list is a reference for a new squad, not a rule set.

## Limitations

- The map can change with a patch. An extraction point can move, a patrol route
  can change and a merchant can be removed. Treat the shipped data as a starting
  reference and update it from fresh community reports.
- Prices are user input. The tracker does not query a market, so a price is only
  as fresh as the last logged entry.
- The role notes assume a squad of four. Smaller groups share duties.
- There are no damage calculators, no loot tables and no account features.

## Data policy

The repository ships no API keys, no account names and no personal data. Price
files stay on the local machine. Nothing is uploaded anywhere.
