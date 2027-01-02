# Marble nations

A simple "simulation" of a kind? Or maybe better said a game of life in its way? Well I am not all that sure what exactly you can specify this as, though I'd lean towards the simulation. </p>
This project is a remake of my old attempt to try and practice List, instances and collisions in Unity, since I tend to mess up often there. </p>
Inspired by [Lost marbles](https://www.youtube.com/@lostmarbles2d)'s Marble kingdoms series, shoutout for the inspo!
You can **download it and try it out [here](https://github.com/Catmaster543/Marble-nations/releases/tag/v0.1) (for windows)**. </p>
It's likely that you just opened the simulation and you're like: *what the hell am I looking at??* </p>
Well for you to understand better, I highly reccomend to read through the features, it starts to make sense afterwards (I hope)

<img width="1512" height="851" alt="Snímek obrazovky 2027-01-01 181403" src="https://github.com/user-attachments/assets/9d4da60e-4326-4aa2-8a47-d01087840cbe" />

# Features
You can't interact with the simulation in any way for now, but with a simple GUI that I'll add (if I decide to update it) in the future it is very well possible.
Although the simulation still has and needs many features for it to work:
### Armies
Armies are what you see on the screen and are represented by the colored circles. They also have a number in a black circle above them, which just shows how many soldiers that army has. The armies are kinda simple, here's what they do:
- **Move around** the map
- **Check for collisions with other armies**
- **Launches a battle if it collides with another army, or rival town**
- **Claims a town as it's own** - if the town is too weak to withstand (aka. has 3 marbles or less)
- **Collects new marbles (soldiers) from its teams towns** - if it collides with one

### Marbles (aka. soldiers that armies contain)
Marbles are the base here and they might seem silly and simple at first, but trust me, they're not. Because they:
- **Move around**
- **Swing their swords**
- **Deal and receive damage** - whilst also checking what they're hitting so that they don't kill their own teammate on accident!
- **Regenerate health** - very slowly, but they do, trust
- **Gather xp**
- **Level up** with that xp - pretty much all of the marbles stats increase, excluding the regeneration rate which only upgrades every 3 levels. </p>

And on top of that there are **2 marble types**, each having their unique weapon I drew myself ^_^

### Towns
The last important part to the "gameplay", they are represented by the static squares on the map and the number in the black circle also shows the marbles count in that town.
- **Spawns its own marbles every 5s** - the marbles then "live" in that town and are ready to fight!
- **Can be conquered by any color team** - which will then give marbles to that teams army when it collides again and also changes the color of the town to match the team it just joined
- **Defend the town when under attack** - happens when (for example) the town is owned by the blue team and green army arrives at the town

## Game flow
The features before this were pretty much object-specific, but then there's the whole GameManager code. So here's how the game flows with the features hiding within this:
- **Armies all start to move in random direction** - self explanatory, towns start spawning marbles
- **First armies clash**
  - Every single army on the map comes to a halt
  - All towns pause their marble production
  - The two colliding armies enter a "battle"
- **Battle**
  - A random arena is selected (two are present, they are for now only differentied by the color of their frame; one is yellow the other orange)
  - Marbles from both teams are spawned on one of the sides of the arena
  - Marbles fight against the opposing team till one team loses all its marbles
  - Once a team wins, the defeated army is destroyed, while the winning one returns to the map and everything returns to the start of this flow, without the defeated army

*This is just an example flow to show how it mostly looks technical-side, yours is probably gonna go a little differently, as it's all driven by rng.

## AI Usage declaration
No generative AI output has been directly used in the project itself, the only exception that being asking about a scripts functionality to figure out why the hell was one bug happening, once I understood what was the reason I went ahead and fixed the code to avoid the issue with my own head. </p>
This readme also wasn't done by AI, check my lapse, as I have a timelapse of me literary writing these very words.
