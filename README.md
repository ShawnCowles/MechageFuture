# MechageFuture
LLM developed simulation of a culture colonizing a solar system

## Job priorities

Lower priority values are filled first. Jobs are ordered as follows:

| Priority | Job |
| --- | --- |
| 0 | Miner |
| 1 | Farmer |
| 2 | Artisan |
| 3 | Trader |
| 4 | Orbital Trader |
| 5 | Space Trader |
| 6 | Smith |
| 7 | Guard |
| 8 | Shopkeeper |
| 9 | Soldier |
| 10 | Researcher |

Unemployed pops fill available jobs first. Otherwise, a pop in a higher-numbered job moves to an available lower-numbered job; equal-priority jobs do not cause a switch. Jobs under construction are unavailable until construction completes. Assignments are updated during world initialization, each simulated day, and after population changes.
