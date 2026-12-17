using WpfApp1.Models;

namespace WpfApp1.Repositories;

public class CosaRepository : IRepository<Cosa>
{
    private List<Cosa> _cosas = [
        new Cosa() { Id = 1, Nombre = "Cosa 1", Descripcion = "Descripción de la Cosa 1", ImagenUri = "https://example.com/imagen1.jpg" },
        new Cosa() { Id = 2, Nombre = "Cosa 2", Descripcion = "Descripción de la Cosa 2", ImagenUri = "https://example.com/imagen2.jpg" }
    ];
    
    public List<Cosa> GetAll()
    {
       return _cosas;
    }

    public Cosa? GetById(int id)
    {
        return _cosas.FirstOrDefault(c => c.Id == id);
    }

    public void Add(Cosa entity)
    {
        _cosas.Add(entity);
    }

    public void Update(Cosa entity)
    {
        _cosas = _cosas.Select(c => c.Id == entity.Id ? entity : c).ToList();
    }

    public void Delete(int id)
    { 
        _cosas.RemoveAll(c => c.Id == id);
    }
}