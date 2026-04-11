using System;
using System.Collections.Generic;
using System.Linq;


// Exercise 1: Student Grade Manager

Console.WriteLine("===== Exercise 1: Student Grade Manager =====\n");


var grades = new SortedSet<int> { 85, 92, 78, 95, 88, 70, 100, 65 };


Console.WriteLine($"Grades     : {string.Join(", ", grades)}");
Console.WriteLine($"Count      : {grades.Count}");
Console.WriteLine($"First      : {grades.Min}");
Console.WriteLine($"Last       : {grades.Max}");


Console.WriteLine($"\nSorted     : {string.Join(", ", grades)}");

int firstAbove90 = grades.First(g => g > 90);
Console.WriteLine($"First > 90 : {firstAbove90}");

var failing = grades.Where(g => g < 75).ToList();
Console.WriteLine($"Failing    : {string.Join(", ", failing)}");

foreach (var g in failing) grades.Remove(g);
Console.WriteLine($"After remove failing: {string.Join(", ", grades)}");

bool hasHundred = grades.Contains(100);
Console.WriteLine($"Has 100    : {hasHundred}");

var gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
Console.WriteLine($"As strings : {string.Join(", ", gradeStrings)}");


// Exercise 2: Leaderboard (SortedDictionary - auto sorted by key)
Console.WriteLine("\n===== Exercise 2: Leaderboard =====\n");

var leaderboard = new SortedDictionary<int, string>
{
    { 500, "Ahmed" },
    { 200, "Sara"  },
    { 800, "Ali"   },
    { 350, "Mona"  }
};

Console.WriteLine("All players (sorted by score):");
foreach (var entry in leaderboard)
    Console.WriteLine($"  Score: {entry.Key} → {entry.Value}");

Console.WriteLine($"\nFirst Key   : {leaderboard.Keys.First()}");
Console.WriteLine($"First Value : {leaderboard.Values.First()}");

Console.WriteLine($"\nScore 500 exists: {leaderboard.ContainsKey(500)}");

leaderboard.TryGetValue(999, out string player999);
Console.WriteLine($"Score 999   : {player999 ?? "Not Found"}");

leaderboard.Remove(200);
Console.WriteLine("\nAfter removing Sara (200):");
foreach (var entry in leaderboard)
    Console.WriteLine($"  Score: {entry.Key} → {entry.Value}");


// Exercise 3: Phone Book (Dictionary)
Console.WriteLine("\n===== Exercise 3: Phone Book =====\n");

var phoneBook = new Dictionary<string, string>
{
    { "Ahmed", "010-1111" },
    { "Sara",  "010-2222" },
    { "Ali",   "010-3333" },
    { "Mona",  "010-4444" }
};

phoneBook["Khaled"] = "010-5555";
Console.WriteLine("Added Khaled via []");

try
{
    phoneBook.Add("Ahmed", "010-9999");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Add() error : {ex.Message}");
}

bool added = phoneBook.TryAdd("Ahmed", "010-9999");
Console.WriteLine($"TryAdd Ahmed: {(added ? "Succeeded" : "Failed — key already exists")}");

bool found = phoneBook.ContainsKey("Omar");
Console.WriteLine($"Omar exists : {found}");

phoneBook.TryGetValue("Omar", out string omarPhone);
Console.WriteLine($"Omar's phone: {omarPhone ?? "Not Found"}");

Console.WriteLine($"\nKeys   : {string.Join(", ", phoneBook.Keys)}");
Console.WriteLine($"Values : {string.Join(", ", phoneBook.Values)}");


// Exercise 4: Unique Email Validator (HashSet)
Console.WriteLine("\n===== Exercise 4: Unique Email Validator =====\n");

var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "ahmed@test.com",
    "AHMED@test.com",   
    "sara@test.com",
    "Sara@Test.Com"     
};

Console.WriteLine($"Count: {emails.Count}");
Console.WriteLine("Why? Because OrdinalIgnoreCase treats ahmed@test.com == AHMED@test.com");
Console.WriteLine($"Stored emails: {string.Join(", ", emails)}");

var setA = new HashSet<int> { 1, 2, 3, 4, 5 };
var setB = new HashSet<int> { 4, 5, 6, 7, 8 };

var union = new HashSet<int>(setA);
union.UnionWith(setB);
Console.WriteLine($"\nUnion        : {string.Join(", ", union)}");

var intersect = new HashSet<int>(setA);
intersect.IntersectWith(setB);
Console.WriteLine($"Intersection : {string.Join(", ", intersect)}");

var except = new HashSet<int>(setA);
except.ExceptWith(setB);
Console.WriteLine($"Except (A-B) : {string.Join(", ", except)}");

var subset = new HashSet<int> { 1, 2 };
Console.WriteLine($"\n{{1,2}} is subset of A: {subset.IsSubsetOf(setA)}");


// Exercise 5: Print Queue Simulator (Queue)
Console.WriteLine("\n===== Exercise 5: Print Queue Simulator =====\n");

var printQueue = new Queue<string>();
printQueue.Enqueue("Report.pdf");
printQueue.Enqueue("Invoice.pdf");
printQueue.Enqueue("Letter.docx");
printQueue.Enqueue("Resume.pdf");
printQueue.Enqueue("Photo.jpg");

Console.WriteLine($"Queue  : {string.Join(", ", printQueue)}");
Console.WriteLine($"Count  : {printQueue.Count}");

Console.WriteLine($"\nNext to print (Peek): {printQueue.Peek()}");

Console.WriteLine("\nProcessing queue:");
while (printQueue.Count > 0)
    Console.WriteLine($"  Printing: {printQueue.Dequeue()}");

bool dequeued = printQueue.TryDequeue(out string? doc);
Console.WriteLine($"\nTryDequeue on empty: {(dequeued ? doc : "Failed — queue is empty")}");


// Exercise 6: Browser History (Stack)
Console.WriteLine("\n===== Exercise 6: Browser History =====\n");

var history = new Stack<string>();
history.Push("google.com");
history.Push("github.com");
history.Push("stackoverflow.com");
history.Push("youtube.com");
history.Push("claude.ai");

Console.WriteLine($"History (top first): {string.Join(", ", history)}");

Console.WriteLine($"\nCurrent page (Peek): {history.Peek()}");

Console.WriteLine("\nGoing back 3 times:");
for (int i = 0; i < 3; i++)
    Console.WriteLine($"  Left: {history.Pop()}");

Console.WriteLine($"\nCurrent page now: {history.Peek()}");

var emptyStack = new Stack<string>();
bool popped = emptyStack.TryPop(out string? url);
Console.WriteLine($"\nTryPop on empty: {(popped ? url : "Failed — stack is empty")}");