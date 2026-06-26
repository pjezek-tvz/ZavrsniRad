using System.Collections.Generic;

namespace ZavrsniRad.Models.Interfaces
{
    public interface ITransakcijaRepository
    {
        IEnumerable<Transakcija> SveTransakcije { get; }
        void DodajTransakciju(Transakcija transakcija);
    }
}