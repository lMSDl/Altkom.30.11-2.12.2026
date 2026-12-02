using Models;

namespace ItemsManager
{
    internal class ShoppingItemsManager : EntityManager<ShoppingItem>
    {
        public ShoppingItemsManager(string? filePath) : base(filePath)
        {
        }

        protected override void ExtraCreate(ShoppingItem entity)
        {
            entity.Quantity = ReadInt("Quantity");
        }

        protected override void ExtraEdit(ShoppingItem current, ShoppingItem edited)
        {
            edited.Quantity = ReadInt($"Quantity ({current.Quantity})", current.Quantity);
        }

        protected override string GetHeader()
        {
            return base.GetHeader() + " - Quantity";
        }
    }
}
