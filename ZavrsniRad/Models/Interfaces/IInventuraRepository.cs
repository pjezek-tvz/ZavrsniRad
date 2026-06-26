namespace ZavrsniRad.Models.Interfaces
{
    public interface IInventuraRepository
    {
        void SpremiInventuru(Inventura inventura);
        IEnumerable<Inventura> SveInventure { get; }
    }
}
