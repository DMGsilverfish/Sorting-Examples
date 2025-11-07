# 🔢 Sorting Algorithms Comparison (C#)
<p align="center">
  <a href="https://learn.microsoft.com/en-us/dotnet/csharp/">
    <img src="https://upload.wikimedia.org/wikipedia/commons/4/4f/Csharp_Logo.png" alt="C# Logo" width="150"/>
  </a>
</p>

---

This project demonstrates how different **sorting algorithms** (Bubble, Merge, and Quick Sort) can be applied to the same dataset using a **strategy-like design** in C#.  
The user selects which algorithm to use, and the system sorts a predefined list of numbers accordingly.

---

## ⚙️ How It Works

1. **ISortStrategy** – Defines a common interface with a `Sort()` method.  
2. **BubbleSort**, **MergeSort**, and **QuickSort** – Implement the sorting logic differently.  
3. **SortContext** – Allows switching sorting strategies dynamically.  
4. **Program (Client)** – Lets the user choose a sorting algorithm and displays the results before and after sorting.

---

## 📊 Sorting Algorithm Differences

| Algorithm     | Type              | Speed (Average) | Space Complexity | Best Use Case |
|----------------|-------------------|-----------------|------------------|----------------|
| **Bubble Sort** | Simple comparison | O(n²)           | O(1)             | Small datasets or educational demos |
| **Merge Sort**  | Divide & Conquer  | O(n log n)      | O(n)             | Large datasets needing stable sorting |
| **Quick Sort**  | Divide & Conquer  | O(n log n)      | O(log n)         | Fastest in most real-world cases |

---

## 🧠 Key Concepts

- **Encapsulation of behavior**: Each sorting algorithm is its own class.  
- **Flexibility**: The sorting method can be changed at runtime.  
- **Extensibility**: Adding new algorithms only requires implementing the interface.

---

## 🧱 Pattern Type
**Behavioral (Strategy Pattern Concept)**
