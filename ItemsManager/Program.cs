using ItemsManager;
using Models;

//EntityManager<Person> manager = new PeopleManager();

//EntityManager<ShoppingItem> manager = new ShoppingItemsManager();
//manager.Run();

/*DelegateManager<ShoppingItem> manager = new DelegateManager<ShoppingItem>(
    entity => entity.Quantity = EntityManager<ShoppingItem>.ReadInt("Quantity"),
    (current, edited) => edited.Quantity = EntityManager<ShoppingItem>.ReadInt($"Quantity ({current.Quantity})", current.Quantity),
    " - Quantity"
);

manager.Run();*/

/*DelegateManager<Pet> manager = new DelegateManager<Pet>(
    entity => entity.Age = EntityManager<Pet>.ReadInt("Age"),
    (current, edited) => edited.Age = EntityManager<Pet>.ReadInt($"Age ({current.Age})", current.Age),
    " - Age"
);

manager.Run();*/


new ProductManager(@"C:\Users\Student\Desktop").Run();