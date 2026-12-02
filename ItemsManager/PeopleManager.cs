using Models;

namespace ItemsManager
{
    internal class PeopleManager : EntityManager<Person>    
    {
        public PeopleManager(string? filePath) : base(filePath)
        {
        }

        protected override void ExtraCreate(Person entity)
        {
            entity.BirthDate = ReadDate("Birth date");
        }

        protected override void ExtraEdit(Person current, Person edited)
        {
            edited.BirthDate = ReadDate($"Birth date ({current.BirthDate})", current.BirthDate);
        }

        protected override string GetHeader()
        {
            return base.GetHeader() + " - Birth Date";
        }
    }
}
