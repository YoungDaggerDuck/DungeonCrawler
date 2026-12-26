# Milestone 21: the tavern of the Sleepy Mole

The owner, 24 December 2026: "Next up I want a Tavern mini-biome. Tavern, Tavernkeeper, guests and regulars. Actual
lively NPCs that come and go, stay random time from 1-4 days! Can chat, some want to trade, some can be paid to follow
you and help you in battle for a few days! Super engaging, nice, amazing and cozy place! Social and alive with NPCs also
talking to each other and doing stuff! Also a smaller outside area! We go all in on this! This will make the game
extremely engaging and feel alive with REAL people almost!! Ultrathink, plan, draw, iterate, improve and perfect!"

Branch `m21-tavern`, its pull request into `m20-wonders`. Generation versions 160 to 179. Decision records from 0140.

## The place

**Amberhollow**, a hollow in the rock where it is always autumn: the owner's trees in amber, gold and russet, leaves that
come down. In it **the Sleepy Mole**, a house of oak and field stone, open from above, and a smaller yard before it. One
to a world, near enough to the start to be the place one comes back to.

- The house (37 by 16 tiles): the hall with the bar, a great hearth and the mole; the kitchen and the snug to the west;
  a passage and three rooms with beds to the east. The door is in the south wall.
- The yard: a square before the door, the road to the way in at the south, a long table under strings of lights, a fire
  with logs to sit on, the stall of whoever trades just now, a stable with a donkey, hens, a well, pumpkins, a target.
- **The mole**: as big as an ox, asleep by the hearth in a nightcap under a blanket. He was found when the cellar was dug and
  nobody had the heart to wake him. Patted once a day he brings a little luck.

## The people (tools/mockups/folk.py)

- The house: **Holger** (keeper), **Berit** (his sister, cooks), **Liv** (serves), **Ebbe** (plays), **Nils** (the stable).
- Regulars, who live near and come of an evening: **Knud**, **Gudrun** and **Frode**, **Agnete**, **Villads**.
- Travellers, who take a bed for one to four days, leave, and come again another time: **Signe**, **Rune**, **Dagny**, **Ulf**,
  **Freja** (these and Villads can be hired); **Pernille**, **Mikkel**, **Yrsa**, **Bo**, **Torben**, **Odd** (these trade); **Jonas**,
  **Ida** and **Emil**, **Lone**, **the Stranger** (these have tales).

## How they live (Game.Sim, one saved and hashed state)

- **A calendar**: a day is 20 minutes of play; morning, day, evening, night. The hollow's own light goes by it.
- **Visits** are drawn day by day from the seed: who comes, for how long (1 to 4 days), and never more than there are beds.
  Nothing runs while the player is away; the days that went by are made up when they come back.
- **A round of the day** for each: up, breakfast, the day's doings, supper, the evening, bed. What a person does next is drawn
  from what there is to do at this hour (a stool, a bench, the dice, the fire, the board, the donkey ...), by what they like.
- **They walk** by fields of distance over the hollow's tiles, one for each place to go to, worked out when first asked.
- **They talk with one another**: two or three who sit or stand together, in short lines, turn by turn, each turning to who
  speaks; what they say is by who they are, who the others are, the hour, and what the player has done.
- **Evenings have something in them**: a song and dancing, a tale by the hearth, arm-wrestling, a magic trick gone wrong.

## With the player

- E or a click on a person: a window with their face, what they say, and choices: Chat, Trade, Hire, Give, Goodbye.
  They remember meetings, gifts and deeds; a tale points to a place that is really in this world.
- **Coins** (new): from selling, from notes on the board, from chests. Traders have goods of their own for each visit.
- Food and drink over the bar, a round for the house, a bed for the night (it is morning; hearts full).
- **Companions**: hired for one to three days. They follow, light the way or guard it, fight each in their own way, speak along
  the way, kneel when beaten and get up again, and go home when their days are over. One at a time.

## Rules of the place

- Nothing happens by itself: E or a click on the thing or the person.
- No window covers the player. Text is short enough for a glance.
- Everything flat on the ground; no stairs. No outlines near black. Quiet floors, detail where one looks.

## Steps

1. Draw: the people, the house, the yard (mock-ups); the owner looks. 2. Faces and the window for talk. 3. The place in the
game (generation, art, light, leaves, sound). 4. The life. 5. Talk, trade, coins. 6. Companions. 7. Films, tests, notes.
