using System;
using System.Collections.Generic;

namespace GenericsSolutions
{

    #region Q1 - What is a Generic Class? Why use generics?
    /*
     * A generic class is a class that is defined with a type parameter (<T>),
     * allowing it to work with any data type without rewriting the class.
     *
     * Why use generics?
     * 1. Type Safety  : Errors are caught at compile-time, not runtime.
     * 2. Reusability  : Write once, use with any type.
     * 3. Performance  : No boxing/unboxing for value types.
     * 4. Clean Code   : Avoids duplicate classes for each type.
     */
    #endregion

    #region Q2 - Generic Class Container<T>
    public class Container<T>
    {
        public T Value { get; set; }
        public void Add(T value)
        {
            Value = value;
        }
        public T Get()
        {
            return Value;
        }
    }
    #endregion

    #region Q3 - Multiple Type Parameters: Pair<TKey, TValue>
    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            this.Key = key;
            this.Value = value;
        }

        public override string ToString()
        {
            return $"Key: {Key}, Value: {Value}";
        }
    }
    #endregion

    #region Q4 - Generic Method: Swap<T>
    public class SwapHelper
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
    #endregion

    #region Q5 - Generic Method: FindMax<T>
    public class MaxFinder
    {
        public static T FindMax<T>(T a, T b, T c) where T : IComparable<T>
        {
            T max = a;
            if (b.CompareTo(max) > 0) max = b;
            if (c.CompareTo(max) > 0) max = c;
            return max;
        }
    }
    #endregion

    #region Q6 - Generic Interface: IRepository<T>
    public interface IRepository<T>
    {
        void Add(T item);
        void Delete(int id);
        T GetById(int id);
        IEnumerable<T> GetAll();
    }

    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class ProductRepository : IRepository<Product>
    {
        private List<Product> _products = new List<Product>();

        public void Add(Product item) => _products.Add(item);
        public void Delete(int id) => _products.RemoveAll(p => p.Id == id);
        public Product GetById(int id) => _products.Find(p => p.Id == id);
        public IEnumerable<Product> GetAll() => _products;
    }
    #endregion

    #region Q7 - 'struct' Constraint
    public class ValueWrapper<T> where T : struct
    {
        public T Value { get; set; }

        public ValueWrapper(T value)
        {
            Value = value;
        }

        public bool IsDefault()
        {
            return Value.Equals(default(T));
        }
    }
    #endregion

    #region Q8 - 'class' Constraint
    public class NullableChecker<T> where T : class
    {
        public bool IsNull(T item)
        {
            return item == null;
        }
    }
    #endregion

    #region Q9 - 'new()' Constraint
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
    public class SampleClass
    {
        public string Name { get; set; } = "Default";
    }
    #endregion

    #region Q10 - Interface Constraint
    public interface IPrintable
    {
        void Print();
    }

    public class Document : IPrintable
    {
        public string Content { get; set; }
        public void Print() => Console.WriteLine($"Printing: {Content}");
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }
    #endregion

    #region Q11 - Base Class Constraint
    public class Animal
    {
        public string Name { get; set; }
        public virtual void Speak() => Console.WriteLine($"{Name} makes a sound.");
    }

    public class Dog : Animal
    {
        public override void Speak() => Console.WriteLine($"{Name} says: Woof!");
    }

    public class AnimalTrainer<T> where T : Animal
    {
        public void Train(T animal)
        {
            Console.WriteLine($"Training {animal.Name}...");
            animal.Speak();
        }
    }

    #endregion

    #region Q12 - Multiple Constraints
    public interface ISerializable
    {
        string Serialize();
    }

    public class DataEntity : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Serialize() => $"{{Id:{Id}, Name:{Name}}}";
    }

    public class DataProcessor<T> where T : class, ISerializable, new()
    {

        public string Process(T item)
        {
            return item.Serialize();
        }

        public T CreateNew()
        {
            return new T();
        }
    }
    #endregion

    #region Q13 - 'default' Keyword in Generics
    /*
     * default(T) returns the default value for type T:
     *   - 0       for numeric types
     *   - false   for bool
     *   - null    for reference types and nullable types
     * Used when you don't know if T is a value type or reference type at compile time.
     */
    #endregion

    #region Q14 - SafeList<T>
    public class SafeList<T>
    {
        private List<T> _list = new List<T>();

        public void Add(T item) => _list.Add(item);

        public T GetAt(int index)
        {
            if (index < 0 || index >= _list.Count)
                return default(T);
            return _list[index];
        }
    }
    #endregion

    #region Q15 - Covariance: 'out' Keyword
    /*
     * Covariance (out): allows using a more derived type than specified.
     * Direction: Producer / Output only — interface can return T but NOT accept T as input.
     * Example: IEnumerable<Dog> can be assigned to IEnumerable<Animal>
     */
    public interface IProducer<out T>
    {
        T Produce();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Produce() => new Dog { Name = "Rex" };
    }
    #endregion

    #region Q16 - Contravariance: 'in' Keyword
    /*
     * Contravariance (in): allows using a less derived (more general) type than specified.
     * Direction: Consumer / Input only — interface can accept T but NOT return T.
     * Example: IComparer<Animal> can be assigned to IComparer<Dog>
     */
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal animal) => Console.WriteLine($"Consuming: {animal.Name}");
    }
    #endregion

    #region Q17 - Covariance vs Contravariance
    /*
     * ┌─────────────────┬──────────────────────────────┬────────────────────────────────┐
     * │                 │       COVARIANCE (out)       │     CONTRAVARIANCE (in)        │
     * ├─────────────────┼──────────────────────────────┼────────────────────────────────┤
     * │ Keyword         │ out                          │ in                             │
     * │ Direction       │ Producer (returns T)         │ Consumer (accepts T)           │
     * │ Assignment      │ Derived → Base               │ Base → Derived                 │
     * │ Real Example    │ IEnumerable<Dog> → <Animal>  │ IComparer<Animal> → <Dog>      │
     * │ Built-in        │ IEnumerable<T>, IReadOnly<T> │ IComparer<T>, Action<T>        │
     * └─────────────────┴──────────────────────────────┴────────────────────────────────┘
     */
    #endregion

    #region Q18 - Static Members in Generic Types
    /*
     * Each closed generic type ( Counter<int>, Counter<string>) gets
     * its OWN separate static member — they do NOT share static state.
     */
    public class Counter<T>
    {
        public static int Count { get; private set; } = 0;

        public Counter()
        {
            Count++;
        }
    }
    #endregion

    #region Q19 - Inheriting from a Generic Class

    public class IntContainer : Container<int>
    {
        public bool IsPositive() => Get() > 0;
    }

    public class ExtendedContainer<T> : Container<T>
    {
        public void Print() => Console.WriteLine($"Value: {Get()}");
    }

    public class KeyedContainer<T, TKey> : Container<T>
    {
        public TKey Key { get; set; }
    }
    #endregion

    #region Q20 - Generic Cache<TKey, TValue> with Expiration
    public class CacheEntry<TValue>
    {
        public TValue Value { get; set; }
        public DateTime ExpiresAt { get; set; }

        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }

    public class Cache<TKey, TValue>
    {
        private readonly Dictionary<TKey, CacheEntry<TValue>> _store
            = new Dictionary<TKey, CacheEntry<TValue>>();

        private readonly TimeSpan _defaultExpiration;

        public Cache(TimeSpan? defaultExpiration = null)
        {
            _defaultExpiration = defaultExpiration ?? TimeSpan.FromMinutes(5);
        }

        public void Add(TKey key, TValue value, TimeSpan? expiration = null)
        {
            var entry = new CacheEntry<TValue>
            {
                Value = value,
                ExpiresAt = DateTime.UtcNow + (expiration ?? _defaultExpiration)
            };
            _store[key] = entry;
        }

        public bool TryGet(TKey key, out TValue value)
        {
            if (_store.TryGetValue(key, out var entry) && !entry.IsExpired)
            {
                value = entry.Value;
                return true;
            }


            if (_store.ContainsKey(key))
                _store.Remove(key);

            value = default(TValue);
            return false;
        }

        public TValue Get(TKey key)
        {
            if (TryGet(key, out TValue value))
                return value;

            throw new KeyNotFoundException($"Key '{key}' not found or expired.");
        }

        public void Remove(TKey key)
        {
            _store.Remove(key);
        }

        public bool Contains(TKey key)
        {
            return _store.TryGetValue(key, out var entry) && !entry.IsExpired;
        }

        public void Cleanup()
        {
            var expiredKeys = new List<TKey>();
            foreach (var kv in _store)
                if (kv.Value.IsExpired)
                    expiredKeys.Add(kv.Key);

            foreach (var key in expiredKeys)
                _store.Remove(key);
        }

        public int Count
        {
            get
            {
                Cleanup();
                return _store.Count;
            }
        }
    }
    #endregion

    #region Program - Main Method
    class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("=== Q2: Container<T> ===");
            Container<string> name = new Container<string>();
            name.Add("Mohammed");
            Console.WriteLine(name.Get());



            Console.WriteLine("\n=== Q3: Pair<TKey, TValue> ===");
            var pair = new Pair<int, string>(1, "Ahmed");
            Console.WriteLine(pair);



            Console.WriteLine("\n=== Q4: Swap<T> ===");
            int x = 10, y = 20;
            SwapHelper.Swap(ref x, ref y);
            Console.WriteLine($"x={x}, y={y}");



            Console.WriteLine("\n=== Q5: FindMax<T> ===");
            double num1 = 2.5, num2 = 3.7, num3 = 1.9;
            double maxDouble = MaxFinder.FindMax<double>(num1, num2, num3);
            Console.WriteLine($"Max double: {maxDouble}");



            Console.WriteLine("\n=== Q14: SafeList<T> ===");
            var safe = new SafeList<int>();
            safe.Add(42);
            Console.WriteLine($"Index 0: {safe.GetAt(0)}");
            Console.WriteLine($"Index 5: {safe.GetAt(5)}");



            Console.WriteLine("\n=== Q18: Static in Generics ===");
            new Counter<int>(); new Counter<int>();
            new Counter<string>();
            Console.WriteLine($"Counter<int>.Count = {Counter<int>.Count}");
            Console.WriteLine($"Counter<string>.Count = {Counter<string>.Count}");



            Console.WriteLine("\n=== Q20: Cache<TKey, TValue> ===");
            var cache = new Cache<string, string>(TimeSpan.FromSeconds(10));
            cache.Add("user:1", "Ahmed");
            cache.Add("user:2", "Mohamed", TimeSpan.FromSeconds(2));
            Console.WriteLine($"Contains user:1 = {cache.Contains("user:1")}");
            Console.WriteLine($"Get user:1 = {cache.Get("user:1")}");
            cache.Remove("user:1");
            Console.WriteLine($"After Remove, Contains user:1 = {cache.Contains("user:1")}");
        }
    }
    #endregion
}