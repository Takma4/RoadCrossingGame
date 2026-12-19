# ROAD CROSSING GAME

## Introduction

This is a simple game made in Unity 6.6 where the player has one task; Cross the road without getting hit by oncoming traffic vehicles!

![Gameplay Footage GIF](Assets/Recordings/Gameplay_001.gif)

This game offers a _normal_ and a _hard_ mode. The only twist in _hard_ mode is that the player has to also manage their stamina (which is rather short).

While in the main menu, the player can also choose the animal they want to play as.

## Structure - Introduction

All of this project's code is heavily documented to give everyone inspecting the repository a better understanding of how the game functions.

The game assets are placed in appropriate folders based on their type. This assists in greater organization and faster workflow.

The source code is also split into namespaces named after the folder they are placed in. For example, all of the classes inside the folder "Player" are also inside the namespace "Player".

## Player Movement

The player's movement is based on Unity's built-in CharacterController component. It references a "plane" transform that it uses to move the player pararell to it. This game offers simple controls, so the player can only move sideways and sprint.

## Traffic Vehicles

All of the game's vehicles have a very simple movement mechanic. Since the time they spawn and until they are despawned by the GameManager, all they do is move where their "forward" vector is pointing. They also perform a Raycast to check if another vehicle is in front of them and slow down if needed.

## Vehicle Spawning

The vehicle spawning is handled by the GameManager, as mentioned before. The GameManager holds a list of lanes (see [TrafficLane](./Assets/Scripts/Helpers/TrafficLane.cs)) that it uses to spawn vehicles in. The lane in which a vehicle will spawn is not entirely random. The GameManager tracks how many vehicles are in each lane and does not allow more than a set number of vehicles to co-exist in the same lane at the same time (see overpopulationThreshold in [GameManager](./Assets/Scripts/Managers/GameManager.cs)). The way it does that is by rejecting a lane if there are more vehicles than the maximum allowed.

Additionally, the GameManager doesn't simply Instantiate vehicle prefabs every time it is about to spawn one. It uses pools (see [TrafficVehiclePool](./Assets/Scripts/Pools/TrafficVehiclePool.cs)) to more efficiently handle the lifetime of each spawned vehicle. Vehicles that reach a destruction zone (i.e. trigger that invokes an event when a TrafficVehicle enters it) are simply disabled (instead of destroyed) and reused later on demand.

## Scoring

The player can earn points by crossing lanes. A script called [PlayerLaneTracker](./Assets/Scripts/Player/PlayerLaneTracker.cs) keeps track of the right-most lane the player has crossed. This way, a player cannot simply just go back and forth and earn additional points.

The GameManager is also responsible for keeping track of the score. The PlayerLaneTracker just invokes an event every time the player crosses a lane they haven't crossed before.

The player can score streaks by crossing lanes in quick succession. The time limit before a streak is reset is stored in GameManager as well. The score per lane gets multiplied by the number of lanes the player has crossed before the streak reset. For example, if the score per lane is 10 and the player crosses 3 lanes before the streak reset, then this will happen in the following order:

1. First lane crossed: The player will get awarded 10 points (lanes crossed: 1)
2. Second lane crossed: The player will get awarded 20 points (lanes crossed: 2)
3. Third lane crossed: The player will get awarded 30 points (lanes crossed: 3)

So, after the streak, they would have earned 10 + 20 + 30 = 60 points.

## Events

This project uses a dedicated [EventBus](./Assets/Scripts/Events/EventBus.cs) to handle the communication between systems. The EventBus is a static class that holds all Delegates per event type. Each event is strongly typed and present in the Assets/Scripts/Events/ folder. Every script that wants to subscribe/unsubscribe from an event, can do so by accessing the static methods in EventBus. This does require the event listeners to be cleaned up manually, but for this project, that is an easy task.
