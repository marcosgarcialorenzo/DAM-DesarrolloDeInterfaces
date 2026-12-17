using WpfApp1.Models;
using WpfApp1.Repositories;

namespace WpfApp1.Services;

public class CosaService(CosaRepository cosaRepository) : IDataService<Cosa>
{
    
    public List<Cosa> GetAll() => cosaRepository.GetAll();
    public Cosa? GetById(int id) => cosaRepository.GetById(id);
    public void Add(Cosa entity) => cosaRepository.Add(entity);
    public void Update(Cosa entity) => cosaRepository.Update(entity);
    public void Delete(int id) => cosaRepository.Delete(id);
}