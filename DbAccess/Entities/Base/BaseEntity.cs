namespace DbAccess.Entities.Base
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public int GetBy { get; set; }
    }
}
