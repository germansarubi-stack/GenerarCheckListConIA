using System.Linq; // VITAL para OrderByDescending y ToList
using System.Collections.Generic; // Para el manejo de List
using CrearCheckListConIA1.Models;

namespace CrearCheckListConIA1.Services;

public class ChecklistRepository
{
    private readonly List<SavedChecklist> _db = new();

    public void Guardar(SavedChecklist auditoria) => _db.Add(auditoria);
    
    public List<SavedChecklist> ObtenerTodos() => _db.OrderByDescending(x => x.FechaCreacion).ToList();

    // Nuevo: Buscar auditoría específica
    public SavedChecklist? ObtenerPorId(Guid id) => _db.FirstOrDefault(x => x.Id == id);
}
