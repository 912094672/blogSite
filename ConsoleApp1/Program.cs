// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Cache c = Cache.Instance;

interface ICache
{

}

class Cache : ICache
{
    public static Cache Instance = new Cache();

    private Cache() {

        Console.WriteLine("cache A");
    }
}

