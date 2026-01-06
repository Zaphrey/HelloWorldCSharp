string header = "---- OS.NET 8.0.21 ----------------------------------";
string leftStart = "| ";

string message1 = "Hello, World!";

// Quote from the F.A.X. machine in the game Pacific Drive
string message2 = "I hope you find a moment to enjoy the sunshine.";
string message3 = "It'll stop raining eventually.";

Console.WriteLine($"\n{header}");

// Processed messages that fit inside a smaller box in the terminal
Console.WriteLine(leftStart + message1 + new string(' ', header.Length - message1.Length - leftStart.Length - 1) + "|");
Console.WriteLine(leftStart + message2 + new string(' ', header.Length - message2.Length - leftStart.Length - 1) + "|");
Console.WriteLine(leftStart + message3 + new string(' ', header.Length - message3.Length - leftStart.Length - 1) + "|");

Console.WriteLine($"{ new string('-', header.Length) }\n");