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