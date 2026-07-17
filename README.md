# 🪓 Lumber Camp

<p align="center">
  <img src="Media/LumberCampLogo.png" alt="Lumber Camp" width="800"/>
</p>

<p align="center">
  A 3D low-poly mobile resource management game developed with Unity and C#.
</p>

<p align="center">
  <b>Platform:</b> Android &nbsp; | &nbsp;
  <b>Engine:</b> Unity &nbsp; | &nbsp;
  <b>Language:</b> C#
</p>

---

## 🎮 About the Game

**Lumber Camp** is a 3D low-poly mobile game prototype built around a simple resource collection and progression loop.

Players explore the environment, automatically chop nearby trees, collect the dropped logs, manage their carrying capacity, and sell collected resources to earn coins.

The earned coins can be used to improve different character attributes, allowing the player to gather resources more efficiently as they progress.

The project was developed as a personal portfolio project to gain hands-on experience with gameplay programming, mobile controls, character animation, UI systems, economy mechanics, progression systems, and Android deployment using Unity and C#.

---

## 🎥 Gameplay

<p align="center">
  <a href="https://youtube.com/shorts/9imKVxvhQV4">
    ▶️ Watch Gameplay Video
  </a>
</p>

The core gameplay loop is:

**Chop Trees → Collect Logs → Sell Resources → Earn Coins → Upgrade → Repeat**

---

## 📸 Screenshots

<p align="center">
  <img src="Media/Main.png" width="45%"/>
  <img src="Media/Tree.png" width="45%"/>
</p>

<p align="center">
  <img src="Media/UpgradeMarket.png" width="45%"/>
  <img src="Media/ShopMarket.png" width="45%"/>
</p>

---

## ✨ Features

- Mobile joystick-based character movement
- Automatic tree chopping mechanics
- Tree health and damage system
- Tree regeneration system
- Log spawning and collection
- Inventory and carrying capacity system
- Resource selling mechanics
- Coin-based economy system
- Character progression and upgrades
- Axe power upgrades
- Movement speed upgrades
- Carrying capacity upgrades
- Upgrade level and progress indicators
- Shop and Upgrade interfaces
- PlayerPrefs-based save system
- Character animation system
- Idle, Walk, Run, and Chop animations
- Axe attachment to the character skeleton
- Animation and damage timing synchronization
- Gameplay sound effects
- Mobile-friendly UI
- Android build support

---

## 🧩 Gameplay Systems

### 🪓 Tree Chopping

When the player enters the interaction range of a tree, the character automatically turns toward the tree and begins the chopping animation.

Tree damage is synchronized with the axe swing to provide more natural gameplay feedback.

When the tree's health reaches zero, it is chopped down and collectible logs are spawned.

---

### 🌲 Tree Regeneration

Chopped trees regenerate after a certain amount of time, allowing the resource gathering gameplay loop to continue without restarting the game.

The regeneration system can represent different growth stages before the full tree becomes available again.

---

### 🪵 Inventory & Log Collection

Logs dropped from trees can automatically be collected when the player approaches them.

The player has a limited carrying capacity, preventing additional logs from being collected when the inventory is full.

Carrying capacity can be improved through the upgrade system.

---

### 💰 Economy & Selling

Collected logs can be sold by entering the designated selling area.

The system calculates the number of collected logs and converts them into coins based on the current log value.

Coins are then used to purchase gameplay upgrades.

---

### ⬆️ Upgrade System

Players can improve three main attributes:

- **Axe Power** — increases damage dealt to trees.
- **Movement Speed** — increases character movement speed.
- **Carrying Capacity** — increases the maximum number of logs the player can carry.

Each upgrade includes multiple levels, increasing costs, and visual progress indicators.

Upgrade progress is saved using PlayerPrefs.

---

### 🏃 Character & Animation

The player character uses Unity's Animator system for different gameplay states:

- Idle
- Walk
- Run
- Chop

The axe is attached directly to the character's hand bone, allowing it to follow the character's skeletal animations.

The chopping animation and tree damage timing are synchronized to improve the overall game feel.

---

### 🔊 Audio

Sound effects provide gameplay feedback for:

- Chopping trees
- Collecting logs
- Selling resources

---

## 🛠️ Technologies

| Technology | Usage |
|---|---|
| Unity | Game Engine |
| C# | Gameplay Programming |
| Unity Animator | Character Animation |
| Unity UI | Mobile User Interface |
| TextMeshPro | UI Text |
| PlayerPrefs | Local Save System |
| Coroutines | Timed Gameplay Events |
| Android Build Pipeline | Mobile Deployment |

---

## 🧠 What I Learned

Developing Lumber Camp gave me practical experience with:

- Designing a complete mobile gameplay loop
- Writing gameplay systems with C#
- Working with Unity's component-based architecture
- Implementing mobile joystick controls
- Managing character animations with Animator Controllers
- Synchronizing animations with gameplay events
- Developing inventory and economy systems
- Creating upgrade and progression mechanics
- Designing mobile-friendly user interfaces
- Implementing local save systems
- Debugging gameplay and UI interactions
- Building and testing Unity projects on Android devices

---

## 🚧 Project Status

**Playable Prototype / Portfolio Project**

The main gameplay loop and core gameplay systems are functional.

The project is currently focused on final polishing, gameplay feedback, visual improvements, and portfolio presentation.

---

## 📱 Platform

**Android / Mobile**

The game was designed and tested with mobile controls and a touch-friendly user interface.

---

## 👩‍💻 Developer

**İrem Öztürk**

Computer Engineering Graduate  
Junior Game Developer

This project was developed as part of my personal game development portfolio.