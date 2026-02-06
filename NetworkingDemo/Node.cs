using System.Collections.Concurrent;

namespace NetworkingDemo;

internal class Node(int id)
{
    private int Id { get; set; } = id;

    // "Cablul" de intrare - o coada thread-safe
    // In Java ati fi folosit probabil synchronized sau BlockingQueue
    private readonly ConcurrentQueue<Frame> _inboundBuffer = new();

    // Referinta catre nodul urmator (pentru a simula inelul)
    internal Node NextNode { get; set; } = null!;

    private bool _isRunning = true;

    // Metoda pe care o pot apela altii ca sa imi trimita date (fizic: pun semnal pe cablu)
    internal void ReceiveFrame(Frame frame)
    {
        _inboundBuffer.Enqueue(frame);
    }

    // Logica principala a nodului (ruleaza pe thread separat)
    internal async Task Start()
    {
        Console.WriteLine($"[Node {Id}] A pornit si asteapta date...");

        while (_isRunning)
        {
            // 1. Verificam daca avem ceva in "placa de retea"
            if (_inboundBuffer.TryDequeue(out var frame))
            {
                Console.WriteLine($"[Node {Id}] Am primit un pachet de la {frame.SourceId} pt {frame.DestinationId}.");

                // LOGICA DE PROCESARE (Aici vor implementa ei Token Ring)
                if (frame.DestinationId == this.Id)
                {
                    Console.WriteLine($"[Node {Id}] YAY! Pachetul este pentru mine: {frame.Data}");
                    // In Token Ring real, aici ar marca pachetul ca "Received" si l-ar trimite mai departe
                }
                else
                {
                    Console.WriteLine($"[Node {Id}] Nu e pt mine. Forwarding catre Node {NextNode.Id}...");
                    // Simulam intarzierea de procesare/transmisie
                    await Task.Delay(500);
                    NextNode.ReceiveFrame(frame);
                }
            }
            else
            {
                // Nu avem date, facem o mică pauza sa nu "ardem" procesorul (Busy Wait prevention)
                await Task.Delay(100);
            }
        }
    }

    internal void Stop()
    {
        _isRunning = false;
    }
}