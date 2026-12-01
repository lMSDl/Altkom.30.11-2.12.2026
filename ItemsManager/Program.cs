using ItemsManager;
using Models;

//EntityManager<Person> manager = new PeopleManager();

EntityManager<ShoppingItem> manager = new ShoppingItemsManager();
manager.Run();