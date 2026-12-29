# 0214: The old mine, rails and a cart

Date: 29 December 2026. Status: the owner's choice (picture 113, number 4), built; beams across the tunnels at his word of 20:21.

## Decision

**A form of its own** (`StructureForm.Mined`, `Gen/Forms/Mined.cs`, `Content/MineRule.cs`): crossings on a grid, joined into one line that never closes, with rooms where it widens. A wide line is what makes a ride.

**Rails are a layer over the floor, as boards are, and join by themselves** (`Sim/Riding/Rails.cs`): a rail's shape is its neighbours'. **The cart is a tile while it stands and a thing that moves while somebody rides** (`Sim/Riding`): one steps in with E, it runs to the end of the line, gathers speed, takes corners, runs over whatever stands there, wakes the jars of dust along the way. Both can be taken up with a pick and laid again at home.

**A click with a pick on something a pick breaks is the pick's**, not a use of it: else nobody could take the cart up.

**Props stand against the back wall in the rooms; in a tunnel that runs across, a beam lies over the rails from the rock behind to the rock before** (the owner: "The mine cart wooden beams should also be vertical some places (to match tunnel)").

## Consequences

- A rail costs a chunk nothing where there is none (the floor layer). A ride is saved and hashed.
