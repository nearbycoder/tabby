# Playing a shift

Gizmo is a house cat with a night job. The lanterns are on, the shop signs are glowing, and a crowd of dumplings has climbed onto the roof. Gizmo needs to make it through the district to reach the night market.

## What a player decides

**Before the shift**, choose your cat, one of 50 toys and the district where you want to begin. Gizmo starts orange. Smoke, cream and cocoa keep Gizmo’s extra reroll. Eight other named outfits have their own bonuses. You can see every outfit and perk before buying one with the bells you earned.

**On the roof**, steer while the toys attack on their own. A pounce travels in the current direction, briefly protects the cat and hits each spirit it crosses once. A red ring marks an imminent hazard. A shrinking glint on a ranged spirit shows where a shot is coming from. Watch for the distinct moving motifs during boss waves.

**Between dodges**, decide whether to chase the nearest gems or keep a safer route open. Nine bells start a rush that pulls in all the loose loot, raises toy speed and power, and briefly protects Gizmo. Those same bells count toward permanent wardrobe purchases.

**On leveling up**, choose a card. You can add a toy, rank up a toy you already own or take a passive perk. Once you have six toys, the draft offers ranks and perks. The market opens after each boss. Tickets buy upgrades there, and leftover tickets carry to the next district in the current shift.

## How the toy box works

Each of ten attack patterns comes in five variations. Knockback pushes smaller targets away. Chill slows them. Burn keeps dealing damage after contact. Chain spark jumps to a nearby target. Life steal heals on contact with a short cooldown.

Each toy gets two changes at rank four. Its whole family gains a new pattern and the particular toy gains its own trick.

| Toy | Family evolution | Individual trick |
| --- | --- | --- |
| Clover Coin | Split volley | Picks up gems along its path |
| Yarn Ball | Counter-rotating outer orbit | Adds an extra ball |
| Snow Globe | Second splash | Leaves a delayed icy echo |
| Paw Mitt | Sweeps behind you | Swats up to two incoming orbs per sweep |
| Fire Kite | Throws a twin on return | Bursts as it changes direction |

Power continues to increase past rank four. Each effect has a bounded time or radius. Population limits, gem coalescing and a minimum firing interval keep late shifts playable. See the [toy catalog](../Game/Assets/Resources/Toys.txt), [simulation](../Game/Assets/Scripts/Toys.cs) and [50 independent trick checks](../Tests/Tricks.cs).

## Ten districts

The first two waves in each district are timed. The third lasts until its boss falls. The bosses change phase at 62% and 28% health. Crowds and cross-district visitors grow more dangerous as the shift continues. Wave 31 begins the second trip around the city.

| District | Boss | Watch for |
| --- | --- | --- |
| Lantern Row | Lord Ramen | A noodle fan alternating with broth pools |
| Sugar Wharf | Queen Sundae | Frost rings and a syrup mark |
| Koi Canal | Admiral Blue | Tidal fans and a slower echo |
| Moss Garden | Bloomzilla | A circle of petals centered around the cat |
| Coin Arcade | High Score | Staggered lanes that fill with warning circles |
| Toy Parade | Captain Cork | Wind-up helpers and fast volleys |
| Moon Temple | Lantern Oni | Two rings rotating out of phase |
| Cinder Works | Iron Furnace | A large warning circle around the furnace |
| Gloam Grove | Count Plum | A frost shot in the middle of the fan |
| Starfall Station | Star Eater | A spiral of delayed marks |

All 120 names, movement patterns, special abilities and tips are in the [field guide data](../Game/Assets/Resources/Spirits.txt). The 110 ordinary spirits use distinct pairings of eleven movement patterns and ten abilities. Each boss has its own pattern. The city order wraps around from whichever district you pick.

## Gameplay research

We reviewed the [Brotato Steam description](https://store.steampowered.com/app/1942280/Brotato/) and sampled two gameplay videos to study how players read a busy arena.

- [First video, opening play at 0:27](https://www.youtube.com/watch?v=2t7tsPm-XqQ&t=27s) and [a later segment at 13:15](https://www.youtube.com/watch?v=2t7tsPm-XqQ&t=795s). We looked at pickup timing, movement through a crowd and how the run pauses for choices.
- [Second video, 5:33](https://www.youtube.com/watch?v=zZMDXPlgNq8&t=333s) and [37:14](https://www.youtube.com/watch?v=zZMDXPlgNq8&t=2234s). We studied how enemy density and attack warnings change later in play.

The design draws on familiar automatic attacks, survival waves and level-up choices. The rooftop settings, spirit cast, bell rush, pounce, toy interactions, menus, score and artwork were made for Gizmo. The videos are references only. The footage on the website comes from this Unity project.
