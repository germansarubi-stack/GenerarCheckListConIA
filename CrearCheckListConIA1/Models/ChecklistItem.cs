namespace CrearCheckListConIA1.Models;

public class ChecklistResponse
{
    public string Titulo { get; set; } = string.Empty;
    public List<ChecklistItem> Items { get; set; } = new();
    public ChecklistSignature? Firma { get; set; }
    public string Perfil { get; set; } = "Senior"; // Perfil del auditor: Senior, Junior, Emprendedor
}

public class ChecklistItem
{
    public string Requisito { get; set; } = string.Empty;
    
    // Severidad según CPIC: Crítica (Inminente), Mayor (Acotado), Menor (Mínimo)
    public string Prioridad { get; set; } = "Menor";
    
    public string ReferenciaLegal { get; set; } = string.Empty;
    public string TipEducativo { get; set; } = string.Empty;
    public string AccionSencilla { get; set; } = string.Empty;

    // Protocolo del 1 al 9 según el Manual de Edificio Seguro
    public string Protocolo { get; set; } = string.Empty;
    
    public bool Aplica { get; set; } = true;
    public string MotivoNoAplica { get; set; } = string.Empty;
    
    // Estado del ítem: "Cumple", "NoCumple", "NA", o vacío (sin marcar)
    public string Estado { get; set; } = string.Empty;
    
    // Retrocompatibilidad: si Cumple es true, mapearlo a "Cumple"
    public bool Cumple { get; set; } = false;
}

public class ChecklistSignature
{
    public string FirmadoPor { get; set; } = string.Empty;
    public DateTime FechaFirma { get; set; } = DateTime.Now;
    public string Rol { get; set; } = string.Empty; // "Autoridad del establecimiento" o "Auditor responsable"
    public string FirmaBase64 { get; set; } = string.Empty;
}

// Movido aquí para consistencia de Modelos
public class SavedChecklist
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public string Rubro { get; set; } = string.Empty;
    public string Localizacion { get; set; } = string.Empty;
    public ChecklistResponse Data { get; set; } = new();
}