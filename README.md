# Networking Simulation Demo (C#)

This project serves as a practical demonstration of **multi-threading** and **network simulation** using C# and .NET. It is designed as a starting point (skeleton) for the **Token Ring** laboratory assignment.

The application simulates a logical network where **Nodes** run in parallel and communicate by passing **Frames** through thread-safe buffers.

## 🎯 Objectives

*   Demonstrate **Task Parallel Library (TPL)** in C# (the modern alternative to raw Threads).
*   Illustrate **Thread-Safe Data Structures** (`ConcurrentQueue`) to simulate network cables/buffers.
*   Show how to implement **Asynchronous Programming** (`async`/`await`) for non-blocking delays.

## ☕ Java vs. C# Cheat Sheet

Since you are already familiar with Java threading, here is a quick mapping to C# concepts used in this project:

| Concept | Java (Classic) | C# (.NET Modern) | Note |
| :--- | :--- | :--- | :--- |
| **Threading** | `Thread t = new Thread(r);` | `Task t = Task.Run(a);` | `Task` is higher-level and more efficient than raw `Thread`. |
| **Entry Point** | `public void run()` | `public async Task Start()` | C# uses `async` methods for logic that involves waiting. |
| **Delay** | `Thread.sleep(1000);` | `await Task.Delay(1000);` | `await` yields control, allowing the thread to do other work (non-blocking). |
| **Collections** | `ArrayList<T>` | `List<T>` | Standard dynamic array. |
| **Thread-Safety** | `BlockingQueue` / `synchronized` | `ConcurrentQueue<T>` | No manual `lock` needed for enqueue/dequeue operations. |
| **Interfaces** | `implements Runnable` | *(Not required)* | You can pass methods (Delegates/Actions) directly to Tasks. |
| **Output** | `System.out.println()` | `Console.WriteLine()` | |

## 📂 Project Structure

### 1. `Frame` Class
Represents a network packet (Layer 2 Frame).
*   **Properties:** `SourceId`, `DestinationId`, `Data`.
*   *Note:* For the assignment, you will need to expand this to support Token Ring fields (like `IsToken`, `CRC`, `FrameStatus`).

### 2. `Node` Class
Represents a network station (PC/NIC).
*   **`_inboundBuffer`:** A `ConcurrentQueue<Frame>` that acts as the network card's buffer. It receives data from other nodes safely.
*   **`NextNode`:** A reference to the next node in the topology (simulating the physical cable).
*   **`Start()`:** The main loop. It continuously checks the buffer for new messages.

### 3. `Program` Class
The entry point of the application.
*   Initializes the nodes.
*   Connects them in a topology (e.g., Ring: 1 -> 2 -> 3 -> 1).
*   Starts the background tasks.
*   Injects a test packet to trigger the simulation.

## 🚀 How to Run

1.  **Prerequisites:** Ensure you have the **.NET SDK** installed (version 6.0, 7.0, or 8.0).
2.  **IDE:** Open the solution in **JetBrains Rider**, **Visual Studio**, or **VS Code**.
3.  **Build & Run:**
    *   Press the **Run** button in your IDE.
    *   *Or* run via terminal:
        ```bash
        dotnet run
        ```
4.  **Interaction:** The program will start the nodes. Press **Enter** in the console to inject a test frame and observe how it travels through the nodes.

## 📝 Notes for Assignment 1 (Token Ring)

This demo implements a simple **Forwarding** logic:
*   *Current Logic:* If the packet is for me $\rightarrow$ Read it. If not $\rightarrow$ Send to NextNode.

**To convert this into a Token Ring simulation, you must:**
1.  Add a `bool IsToken` property to the `Frame` class.
2.  Modify the `Start()` loop to handle the **Token Passing** logic:
    *   Wait for a **Free Token**.
    *   If you have data to send $\rightarrow$ Mark Token as Busy $\rightarrow$ Attach Data $\rightarrow$ Calculate CRC $\rightarrow$ Send.
    *   If you receive your own frame back $\rightarrow$ Release a new Free Token.

## ⚠️ Important

*   **Do not use `Thread.Sleep()`**: It blocks the thread entirely. Always use `await Task.Delay()`.
*   **Do not use `lock` manually**: unless absolutely necessary. The `ConcurrentQueue` handles concurrency for you.
