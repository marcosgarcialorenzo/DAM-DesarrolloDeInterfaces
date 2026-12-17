using WpfApp1.Models;
using WpfApp1.Repositories;

namespace WpfApp1.Services;

public class CosaService : IDataService<Cosa>
{
    private CosaRepository _cosaRepository = new CosaRepository();
    public List<Cosa> GetAll() => _cosaRepository.GetAll();
    public Cosa? GetById(int id) => _cosaRepository.GetById(id);
    public void Add(Cosa entity) => _cosaRepository.Add(entity);
    public void Update(Cosa entity) => _cosaRepository.Update(entity);
    public void Delete(int id) => _cosaRepository.Delete(id);
}