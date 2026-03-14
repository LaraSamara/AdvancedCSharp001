namespace AdvancedCSharp001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q2 - Container<T>
            Container<int> intContainer = new Container<int>();
            intContainer.Add(100);
            Console.WriteLine($"Container<int>: {intContainer.Get()}");

            Container<string> stringContainer = new Container<string>();
            stringContainer.Add("Hello");
            Console.WriteLine($"Container<string>: {stringContainer.Get()}");
            #endregion

            #region Q3 - Pair<TKey, TValue>
            Pair<int, string> pair1 = new Pair<int, string>(1, "One");
            Pair<string, double> pair2 = new Pair<string, double>("Price", 99.5);

            Console.WriteLine($"Pair1 => Key: {pair1.Key}, Value: {pair1.Value}");
            Console.WriteLine($"Pair2 => Key: {pair2.Key}, Value: {pair2.Value}");
            #endregion

            #region Q4 - Swap<T>
            int x = 5, y = 10;
            Helper.Swap(ref x, ref y);
            Console.WriteLine($"After Swap<int>: x = {x}, y = {y}");

            string s1 = "A", s2 = "B";
            Helper.Swap(ref s1, ref s2);
            Console.WriteLine($"After Swap<string>: s1 = {s1}, s2 = {s2}");
            #endregion

            #region Q5 - FindMax<T>
            Console.WriteLine($"Max of 10 and 20: {Helper.FindMax(10, 20)}");
            Console.WriteLine($"Max of cat and apple: {Helper.FindMax("cat", "apple")}");
            #endregion

            #region Q6 - IRepository<T>
            ProductRepository repo = new ProductRepository();
            repo.Add(new Product { Id = 1, Name = "Laptop" });
            repo.Add(new Product { Id = 2, Name = "Mouse" });

            Console.WriteLine($"Product with Id=1: {repo.GetById(1)?.Name}");
            Console.WriteLine($"All Products Count: {repo.GetAll().Count}");
            #endregion

            #region Q7 - struct constraint
            ValueHolder<int> valueHolder1 = new ValueHolder<int>(10);
            ValueHolder<double> valueHolder2 = new ValueHolder<double>(3.14);

            Console.WriteLine($"ValueHolder<int>: {valueHolder1.Value}");
            Console.WriteLine($"ValueHolder<double>: {valueHolder2.Value}");
            #endregion

            #region Q8 - class constraint
            ReferenceHolder<string> refHolder = new ReferenceHolder<string>("Hello World");
            Console.WriteLine($"ReferenceHolder<string>: {refHolder.Value}");
            #endregion

            #region Q9 - new() constraint
            Factory<Person> factory = new Factory<Person>();
            Person p = factory.Create();
            Console.WriteLine($"Factory<Person>: {p.Name}");
            #endregion

            #region Q10 - interface constraint
            PrintableManager<Report> printableManager = new PrintableManager<Report>();
            printableManager.PrintItem(new Report());
            #endregion

            #region Q11 - base class constraint
            AnimalManager<Dog> animalManager = new AnimalManager<Dog>();
            animalManager.Feed(new Dog());
            #endregion

            #region Q12 - multiple constraints
            WorkerFactory<Employee> workerFactory = new WorkerFactory<Employee>();
            workerFactory.CreateAndRun();
            #endregion

            #region Q13 - default keyword
            Console.WriteLine($"Default int: {Helper.GetDefaultValue<int>()}");
            Console.WriteLine($"Default string: {Helper.GetDefaultValue<string>() ?? "null"}");
            #endregion

            #region Q14 - SafeList<T>
            SafeList<int> numbers = new SafeList<int>();
            numbers.Add(10);
            numbers.Add(20);

            Console.WriteLine($"SafeList valid index: {numbers.Get(1)}");
            Console.WriteLine($"SafeList invalid index: {numbers.Get(5)}");
            #endregion

            #region Q15 - Covariance
            IProducer<Dog2> dogProducer = new DogProducer();
            IProducer<Animal2> animalProducer = dogProducer;
            Console.WriteLine($"Covariance works: {animalProducer.Produce().GetType().Name}");
            #endregion

            #region Q16 - Contravariance
            IConsumer<Animal3> animalConsumer = new AnimalConsumer();
            IConsumer<Dog3> dogConsumer = animalConsumer;
            dogConsumer.Consume(new Dog3());
            #endregion

            #region Q18 - Static members in generic types
            new Counter<int>();
            new Counter<int>();
            new Counter<string>();

            Console.WriteLine($"Counter<int>.Count = {Counter<int>.Count}");
            Console.WriteLine($"Counter<string>.Count = {Counter<string>.Count}");
            #endregion

            #region Q19 - Inheriting from generic class
            DerivedClass<int> derived = new DerivedClass<int>();
            derived.Data = 50;
            derived.Show();

            StringBase stringBase = new StringBase();
            stringBase.Data = "hello";
            stringBase.PrintUpper();
            #endregion

            #region Q20 - Cache<TKey, TValue>
            Cache<int, string> cache = new Cache<int, string>();

            cache.Add(1, "Apple", TimeSpan.FromSeconds(5));
            cache.Add(2, "Banana", TimeSpan.FromSeconds(10));

            Console.WriteLine($"Cache Get(1): {cache.Get(1)}");
            Console.WriteLine($"Cache Contains(2): {cache.Contains(2)}");

            cache.Remove(2);
            Console.WriteLine($"Cache Contains(2) after remove: {cache.Contains(2)}");
            #endregion
        }
    }

    #region Q1 - Generic class explanation
    /*
     A generic class is a class that uses a type parameter instead of a fixed type.
     Example: Box<T>
     Why use generics?
     1. Code reusability
     2. Type safety
     3. Better performance
    */
    public class Box<T>
    {
        public T Value { get; set; }
    }
    #endregion

    #region Q2 - Container<T>
    public class Container<T>
    {
        private T _item;

        public void Add(T item)
        {
            _item = item;
        }

        public T Get()
        {
            return _item;
        }
    }
    #endregion

    #region Q3 - Pair<TKey, TValue>
    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
    #endregion

    #region Q4 + Q5 + Q13 - Generic methods and default
    public static class Helper
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }

        public static T GetDefaultValue<T>()
        {
            return default;
        }
    }
    #endregion

    #region Q6 - IRepository<T>
    public interface IRepository<T>
    {
        void Add(T item);
        T GetById(int id);
        List<T> GetAll();
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ProductRepository : IRepository<Product>
    {
        private List<Product> _products = new List<Product>();

        public void Add(Product item)
        {
            _products.Add(item);
        }

        public Product GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetAll()
        {
            return _products;
        }
    }
    #endregion

    #region Q7 - struct constraint
    public class ValueHolder<T> where T : struct
    {
        public T Value { get; set; }

        public ValueHolder(T value)
        {
            Value = value;
        }
    }
    #endregion

    #region Q8 - class constraint
    public class ReferenceHolder<T> where T : class
    {
        public T Value { get; set; }

        public ReferenceHolder(T value)
        {
            Value = value;
        }
    }
    #endregion

    #region Q9 - new() constraint
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }

    public class Person
    {
        public string Name { get; set; }

        public Person()
        {
            Name = "Unknown";
        }
    }
    #endregion

    #region Q10 - interface constraint
    public interface IPrintable
    {
        void Print();
    }

    public class PrintableManager<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }

    public class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing report...");
        }
    }
    #endregion

    #region Q11 - base class constraint
    public class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Eating...");
        }
    }

    public class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Barking...");
        }
    }

    public class AnimalManager<T> where T : Animal
    {
        public void Feed(T animal)
        {
            animal.Eat();
        }
    }
    #endregion

    #region Q12 - multiple constraints
    public interface IWorker
    {
        void Work();
    }

    public class Employee : IWorker
    {
        public Employee()
        {
        }

        public void Work()
        {
            Console.WriteLine("Employee is working...");
        }
    }

    public class WorkerFactory<T> where T : Employee, IWorker, new()
    {
        public T CreateAndRun()
        {
            T obj = new T();
            obj.Work();
            return obj;
        }
    }
    #endregion

    #region Q14 - SafeList<T>
    public class SafeList<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default;

            return _items[index];
        }
    }
    #endregion

    #region Q15 - Covariance
    public class Animal2 { }
    public class Dog2 : Animal2 { }

    public interface IProducer<out T>
    {
        T Produce();
    }

    public class DogProducer : IProducer<Dog2>
    {
        public Dog2 Produce()
        {
            return new Dog2();
        }
    }
    #endregion

    #region Q16 - Contravariance
    public class Animal3 { }
    public class Dog3 : Animal3 { }

    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal3>
    {
        public void Consume(Animal3 item)
        {
            Console.WriteLine("Consumed animal");
        }
    }
    #endregion

    #region Q17 - Difference between covariance and contravariance
    /*
     Covariance (out):
     - Used for output/return types
     - Allows derived-to-base conversion

     Contravariance (in):
     - Used for input/parameter types
     - Allows base-to-derived conversion
    */
    #endregion

    #region Q18 - Static members in generic types
    public class Counter<T>
    {
        public static int Count;

        public Counter()
        {
            Count++;
        }
    }
    #endregion

    #region Q19 - Inheriting from generic class
    public class BaseClass<T>
    {
        public T Data { get; set; }
    }

    public class DerivedClass<T> : BaseClass<T>
    {
        public void Show()
        {
            Console.WriteLine(Data);
        }
    }

    public class StringBase : BaseClass<string>
    {
        public void PrintUpper()
        {
            Console.WriteLine(Data.ToUpper());
        }
    }
    #endregion

    #region Q20 - Cache<TKey, TValue>
    public class CacheItem<TValue>
    {
        public TValue Value { get; set; }
        public DateTime ExpirationTime { get; set; }

        public bool IsExpired()
        {
            return DateTime.Now > ExpirationTime;
        }
    }

    public class Cache<TKey, TValue>
    {
        private readonly Dictionary<TKey, CacheItem<TValue>> _storage =
            new Dictionary<TKey, CacheItem<TValue>>();

        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            _storage[key] = new CacheItem<TValue>
            {
                Value = value,
                ExpirationTime = DateTime.Now.Add(duration)
            };
        }

        public TValue Get(TKey key)
        {
            if (!_storage.ContainsKey(key))
                return default;

            CacheItem<TValue> item = _storage[key];

            if (item.IsExpired())
            {
                _storage.Remove(key);
                return default;
            }

            return item.Value;
        }

        public bool Remove(TKey key)
        {
            return _storage.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!_storage.ContainsKey(key))
                return false;

            if (_storage[key].IsExpired())
            {
                _storage.Remove(key);
                return false;
            }

            return true;
        }
    }
    #endregion
}
