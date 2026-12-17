using SWD6._2B___HashTables;

HashTable<int, string> hashtable1 =
        new HashTable<int, string>(new MurmurHash<int>());

Random r = new Random();
var randomSeq = Enumerable.Repeat(0, 10).Select(i => r.Next(0, 200)).ToList();


//Test Insert with a set of valid Unique Keys
foreach(int key in randomSeq)
{
    hashtable1.Insert(key, $"Value {key}");
}

Console.WriteLine($"Total Number of Items in Hash Table with Murmur Hash : " +
                            $"{hashtable1.ItemCounter}");


//Test Insert with duplicate keys
hashtable1.Insert(201, $"Value {201}"); //expected to work as key : 201 was inserted previously
hashtable1.Insert(201, $"Value {201}"); //expected to throw an exception as key : 201 is duplicate


//Test Get with a set of valid Unique Keys that have been Inserted
foreach (int key in randomSeq)
{
    Console.WriteLine($"Successful Retrieval of Key : {key} with Value : {hashtable1.Get(key)}");
}

//Test Get with an Invalid Key that was never inserted in the hash table
try
{
    hashtable1.Get( 250 );
    Console.WriteLine("Error - Retrieved a Value for an Invalid Key!");
}
catch
{
    Console.WriteLine("Working as expected - a Value could not be retrieved for an Invalid Key ");
}

Console.ReadLine();


