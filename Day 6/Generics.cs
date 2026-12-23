#:property PublishAot=false
using System.Data;
namespace Generics
{
    public class Program
    {
        static void Main()
        {
            // Usage
            var intStore = new DataStore<int>();
            intStore.Save(42); // Compile-time type safety!

        }
    }

    // Generic Class Example
    public class DataStore<T> where T: new()
    {
        private T _data;

        public void Save(T item) => _data = item;
        public T Load() => _data;
    }

    public class GenericsTest : DataStore<string>
    {
        public GenericsTest()
        {
            
        }
        
    }
}

