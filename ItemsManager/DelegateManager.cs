using Models;

namespace ItemsManager
{
    internal class DelegateManager<T> : EntityManager<T> where T : Entity, new()
    {
        private readonly Action<T> _extraCreate;
        private readonly Action<T, T> _extraEdit;
        private string HeaderOverride { get; set; }

        public DelegateManager(Action<T> extraCreate, Action<T, T> extraEdit, string? filePath) : base(filePath)
        {
            _extraCreate = extraCreate;
            _extraEdit = extraEdit;
        }

        public DelegateManager(Action<T> extraCreate, Action<T, T> extraEdit, string headerOverride, string? filePath) : this(extraCreate, extraEdit, filePath)
        {
            HeaderOverride = headerOverride;
        }


        protected override void ExtraCreate(T entity)
        {
            _extraCreate(entity);
        }

        protected override void ExtraEdit(T current, T edited)
        {
            _extraEdit(current, edited);
        }

        protected override string GetHeader()
        {
            if(string.IsNullOrWhiteSpace(HeaderOverride))
            {
                return base.GetHeader();
            }
            return base.GetHeader() + HeaderOverride;
        }
    }
}
