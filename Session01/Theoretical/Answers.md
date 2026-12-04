# Theoretical Questions

This section contains the theoretical questions and their answers related to C# fundamentals and Object-Oriented Programming.

---

<details>
<summary><strong>Q01 - Value Types vs Reference Types</strong></summary>

### Given Code

```csharp
public struct DeliveryAddressئ
{
    public string City;
    public string Street;
}

public class Customer
{
    public string Name;
}
```

### a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

**Answer:**

Since `DeliveryAddress` is a struct, it is a value type in C#. When a variable of this type is assigned to another variable, a copy of its values is created rather than copying a reference.

Therefore, modifying the copied variable will not affect the original variable, because each variable holds its own independent copy of the data.

### b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

**Answer:**

Since `Customer` is a class, it is a reference type in C#. When a variable of this type is assigned to another variable, both variables refer to the same object in memory.

Therefore, if one variable modifies the object, the changes will be reflected in the other variable as well, because they both point to the same instance of the `Customer` class.

</details>

---

<details>
<summary><strong>Q02 - Encapsulation</strong></summary>

### Given Code

```csharp
public class Shipment
{
    public string Description;
    public double Weight;
    public decimal DeliveryFee;
}
```

### a) Identify at least three problems with this design from an encapsulation perspective.

**Answer:**

1. **Public Fields:** All fields are public, allowing external code to access and modify the object's data directly, violating encapsulation.

2. **Lack of Properties:** The class does not use properties with controlled getters and setters, preventing proper control over data access and modification.

3. **No Data Validation:** There is no validation to prevent invalid values, such as negative weight or delivery fees, or an empty description.

4. **No Controlled Initialization:** The class does not provide a custom constructor to ensure that objects are initialized with valid data.

### b) How can private fields and public properties improve this design?

**Answer:**

Private fields hide the internal data of the class and prevent direct external access. Public properties provide controlled access through getters and setters, allowing validation rules to be applied before modifying values.

This improves encapsulation, protects the object's data from invalid modifications, and makes the class easier to maintain.

</details>

---

