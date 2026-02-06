// See https://aka.ms/new-console-template for more information

using NetworkingDemo;

Console.WriteLine("--- Demo Threading & Networking C# ---");

// 1. Creare Noduri
var n1 = new Node(1);
var n2 = new Node(2);
var n3 = new Node(3);

// 2. Conectare (Topologie Inel: 1->2->3->1)
n1.NextNode = n2;
n2.NextNode = n3;
n3.NextNode = n1;

// 3. Pornire Task-uri (Thread-uri)
// In Java: new Thread(n1).start();
var t1 = n1.Start();
var t2 = n2.Start();
var t3 = n3.Start();

Console.WriteLine("Reteaua este activa. Apasati Enter pentru a injecta un pachet...");
Console.ReadLine();

// 4. Injectare manuala a unui pachet in retea (in Nodul 1, destinat Nodului 3)
var pachetTest = new Frame("Salut din C#!", 100, 3);
            
n1.ReceiveFrame(pachetTest);

// Lasam sa ruleze putin
Console.ReadLine();

// Oprire (Graceful shutdown)
n1.Stop(); n2.Stop(); n3.Stop();
            
// Asteptam ca toate task-urile sa se termine
await Task.WhenAll(t1, t2, t3);
Console.WriteLine("Simulare terminata.");