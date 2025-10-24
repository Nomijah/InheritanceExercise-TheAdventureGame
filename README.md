# 🏰 Inheritance Exercise – *The Adventure Game*

This repository is for students learning **Object-Oriented Programming (OOP)** with a focus on **inheritance**.

## 🎮 Overview

The Adventure Game is a simple console-based RPG.  
You’ll **choose a hero**, **name them**, and **battle three random enemies**.  
With some luck and solid code, you’ll emerge victorious!

The goal is to **implement character classes** that make the game work. Once you have the basics running, you’re encouraged to **expand and experiment** — add new heroes, enemies, items, or features. Make it your own adventure!

---

## 🧩 Class Structure

### 🧙‍♂️ Base Class: `Character`

**Properties**
- `HP`
- `MaxHp`
- `Strength`
- `MinAttack`
- `Name`
- `Weapon`

**Methods**
- `Attack()`
- `TakeDamage(int)`

---

### 💀 Subclass: `Enemy` *(inherits from `Character`)*

**Methods**
- `GetRandomEnemy()`

---

### 🦸 Subclass: `Hero` *(inherits from `Character`)*

**Properties**
- `BackStory`
- `Defense`

**Methods**
- `TakeDamage()` *(override to include defense)*
- `Heal()`
- `Introduce()` *(introduces the hero using the backstory)*

---

## 🛡️ Hero Classes *(inherit from `Hero`)*

- `Knight`
- `Hunter`
- `Mage`

---

## 👹 Enemy Classes *(inherit from `Enemy`)*

Create your own!  
In my version, I used:
- `Goblin`
- `Skeleton`
- `Giant`
- `Wolf`
- `Slime`

---

## 💡 Suggested Extensions

Once your base game works, try adding:
- Leveling and experience points  
- New weapons or spells  
- Boss enemies with special attacks  
- Inventory or loot system  
- A turn-based battle log or color-coded UI

---

## 🧠 Learning Objectives

By completing this exercise, you’ll:
- Understand **class inheritance** and **method overriding**
- Practice **encapsulation** and **composition**
- Gain experience designing **modular code**
- Get comfortable with **C# console interaction**
