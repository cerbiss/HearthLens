# Hearthlens 0.13.1

### Fixes
- Season 15 guide comps no longer show an average placement that nobody has measured.
- Golden minions now count when a final board is matched to a comp, and boards holding only shared cards are no longer assigned to one.
- Season guides appear only when all their core cards are in the tavern pool.
- Updates now come from github.com/cerbiss/HearthLens. Update to this version to stop relying on the old address.
- Card art follows your language setting.
- Windows and cross-platform apps: the status bar sits under the page instead of covering it.
- Cross-platform app: sharper hero portraits, placement bars that fit narrow windows, and a wrapped rating note.
- Cards load much faster: small card tiles download a third of the data, and the card database is fetched in parallel at start. Card art is downloaded again once after this update.

### Changes
- The game plan shows a hint while the Timewarped Tavern is open.

### Notes
- Combat odds remain estimates when effects are not fully modeled; many new Season 15 minions are not simulated yet.
