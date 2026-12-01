# C# / Unity — Training Notes

## Topic: Constructors, object creation and MonoBehaviour lifecycle

### 1. Constructors and object initialization

Implemented a constructor in the `Player` class:

```csharp
public Player()
{
    maxHealth = 100;
    currentHealth = maxHealth;
}
```

Key points:
- A constructor has the same name as its class.
- A constructor has no return type.
- It is called automatically when an object is created using `new`.
- The constructor initializes the object's fields.
- `currentHealth` is initialized to the value of `maxHealth`.

### 2. Creating ordinary C# objects in Unity

An ordinary C# class can be instantiated using the `new` operator, including from inside a class derived from `MonoBehaviour`.

Example:

```csharp
public class CharacterHealth : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = new Player();
    }
}
```

Important distinction:

- Ordinary C# objects can be created using `new`.
- Classes derived from `MonoBehaviour` must be created and managed through Unity's component system, for example with `AddComponent<T>()`.

### 3. Unity lifecycle methods

Methods such as `Awake()` and `Start()` are Unity lifecycle callbacks.

Unity automatically invokes these callbacks for appropriate Unity components derived from `MonoBehaviour`.

The current `CharacterHealth` class does not inherit from `MonoBehaviour`:

```csharp
public class CharacterHealth
```

Therefore, Unity will not automatically invoke its `Awake()` and `Start()` methods.

### 4. Key conclusion

The `new Player()` expression is valid inside a `MonoBehaviour` class.

The actual problem in the current implementation is that `CharacterHealth` does not inherit from `MonoBehaviour`, so Unity does not automatically invoke its lifecycle methods.

**Topics practiced:** C# constructors, object instantiation, fields, properties, encapsulation, Unity `MonoBehaviour`, Unity lifecycle callbacks.

---

## Practical Task 2 — Unity MonoBehaviour and Player Health System

### 1. Separating classes into files

Created separate C# files:
- `Player.cs` — manages player health and character state.
- `CharacterHealth.cs` — Unity component responsible for interacting with the Player object.

### 2. MonoBehaviour and object instantiation

Implemented `CharacterHealth : MonoBehaviour`.

Created an ordinary C# object inside Unity's `Awake()` callback:

```csharp
private void Awake()
{
    player = new Player();
}
```

Learned that:
- Unity automatically invokes `Awake()` and `Start()` on appropriate MonoBehaviour components.
- Ordinary C# objects can be instantiated using `new` inside MonoBehaviour classes.
- The `Player` constructor initializes the object's fields.

### 3. Player health management

Implemented:
- Maximum health initialization (100 HP).
- Current health initialization through the constructor.
- Damage handling with `TakeDamage(int damage)`.
- Health restoration with `Heal(int amount)`.
- Health boundaries: minimum 0 and maximum `maxHealth`.

### 4. Properties and encapsulation

Implemented a controlled `CurrentHealth` property using `get` and `set`.

The setter prevents health from exceeding maximum health or dropping below zero.

Implemented a concise expression-bodied property:

```csharp
public bool IsDead => currentHealth == 0;
```

### 5. Conditional logic and logical operators

Used `if / else` to check the player's death state.

Used the logical OR operator (`||`) to prevent invalid healing:

```csharp
public void Heal(int amount)
{
    if (amount <= 0 || IsDead) return;
    CurrentHealth += amount;
}
```

A dead player cannot be healed in the current game logic.

### 6. Testing and debugging

Used `Debug.Log()` to verify health changes in Unity Console.

Tested the following scenarios:
- Initial health: 100 HP.
- After receiving 30 damage: 70 HP.
- After restoring 20 health: 90 HP.
- After receiving lethal damage: 0 HP.
- Attempting to heal a dead player: health remains 0.

### Skills practiced
C#, OOP, constructors, object instantiation, encapsulation, properties, expression-bodied properties, 
methods, parameters, conditional statements, logical operators, Unity MonoBehaviour, 
Unity lifecycle callbacks, debugging and basic gameplay logic.