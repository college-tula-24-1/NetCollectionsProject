
using System.Collections;

List<int> array = new();
Random random = new Random();
for(int i = 0; i < 10; i++)
{
    array.Add(random.Next(0, 99));
    //Console.WriteLine($"count: {array.Count}, capacity: {array.Capacity}");
}
    

//foreach(var item in array)
//    Console.Write($"{item} ");
//Console.WriteLine();

//int key = Int32.Parse(Console.ReadLine());
//array.Remove(key);

//foreach (var item in array)
//    Console.Write($"{item} ");
//Console.WriteLine();

List<Person> persons = new()
{
    new(){ Name = "Bobby", Age = 27 },
    new(){ Name = "Jimmy", Age = 34 },
    new(){ Name = "Sammy", Age = 18 },
};

foreach(var p in persons)
    Console.WriteLine(p);

//Console.Write("Input name: ");
//string name = Console.ReadLine();

//Person person = persons.Find((p) => p.Name == name);
//persons.Remove(person);

Person persinFind = new() { Name = "Jimmy", Age = 34 };
Console.WriteLine(persons.Contains(persinFind));

foreach (var p in persons)
    Console.WriteLine(p);


LinkedList<int> list = new();
for (int i = 0; i < 10; i++)
    list.AddLast(random.Next(0, 99));
foreach(var node in list)
    Console.Write($"{node} ");
Console.WriteLine();

Console.Write("Input node: ");
int key = Int32.Parse(Console.ReadLine());
var nodeFind = list.Find(key);

if(nodeFind is not null)
{
    list.AddBefore(nodeFind, 100);
    list.AddAfter(nodeFind, 200);

}

foreach (var node in list)
    Console.Write($"{node} ");
Console.WriteLine();




Dictionary<int, string> dic = new();
dic.Add(10, "Ten");
dic.Add(5, "Five");
dic.Add(2, "Two");
dic.Add(7, "Seven");


foreach (var d in dic)
    Console.WriteLine($"[{d.Key}] => {d.Value}");

var keys = dic.Keys;
foreach(var k in keys)
    Console.Write($"{k} ");
Console.WriteLine();

var values = dic.Values;
foreach (var v in values)
    Console.Write($"{v} ");
Console.WriteLine();


Dictionary<string, string> books = new();
books.Add("Tolstoy", "War and Piece");
Console.WriteLine(books["Tolstoy"]);



ArrayList arrayList = new ArrayList();
arrayList.Add(123);
arrayList.Add("Hello");


class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public override string ToString()
        => $"Name: {Name}, Age: {Age}";

    public override bool Equals(object? obj)
    {
        if(obj is null) return false;
        if (obj is Person person)
            return this.Name == person.Name && this.Age == person.Age;
        else
            return false;
    }
}
