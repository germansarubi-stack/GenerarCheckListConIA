using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using CrearCheckListConIA1.Models;

namespace CrearCheckListConIA1.Services;


public class PdfService
{
    private readonly IWebHostEnvironment _env;
    public PdfService(IWebHostEnvironment env) => _env = env;

    // ── PALETA ──────────────────────────────────────────────
    private const string Azul     = "#095D73";
    private const string AzulMed  = "#0E8FA8";
    private const string AzulClr  = "#C2EAF5";
    private const string AzulUlt  = "#E8F7FD";
    private const string Amar     = "#FFD166";
    private const string AmarFnd  = "#FFF5CC";
    private const string AmarTxt  = "#9A6B00";
    private const string Txt      = "#0D3040";
    private const string TxtSuave = "#3D6878";
    private const string Blanco   = "#FFFFFF";
    private const string FilaGris = "#F4FBFD";
    private const string Sep      = "#84D4E8";
    private const string Rojo     = "#B91C1C";
    private const string RojoFnd  = "#FEF2F2";
    private const string Naranja  = "#C2410C";
    private const string NaranFnd = "#FFF4EC";
    private const string Verde    = "#15803D";

    private static void Columnas(TableDescriptor t) =>
        t.ColumnsDefinition(cd =>
        {
            cd.ConstantColumn(4);     // acento
            cd.ConstantColumn(26);    // N°
            cd.RelativeColumn(4.5f);  // Requisito
            cd.RelativeColumn(2.2f);  // Referencia
            cd.ConstantColumn(58);    // Prioridad
            cd.ConstantColumn(54);    // Cumple
            cd.RelativeColumn(2.5f);  // Observaciones
        });

    // ────────────────────────────────────────────────────────
    //  HELPERS DE COLOR POR PRIORIDAD
    // ────────────────────────────────────────────────────────
    private static string BarColor(string prio) =>
        prio.StartsWith("cr", StringComparison.OrdinalIgnoreCase) ? Rojo
        : prio.StartsWith("ma", StringComparison.OrdinalIgnoreCase) ? Naranja
        : AzulMed;

    private static string BgPrio(string prio) =>
        prio.StartsWith("cr", StringComparison.OrdinalIgnoreCase) ? RojoFnd
        : prio.StartsWith("ma", StringComparison.OrdinalIgnoreCase) ? NaranFnd
        : AzulUlt;

    // ════════════════════════════════════════════════════════
    //  ENCABEZADO COMÚN (páginas internas)
    // ════════════════════════════════════════════════════════
    private static Action<IContainer> Header(byte[]? logo, string nro, string fecha, string seccion) =>
        c => c.Column(col =>
        {
            // Banda celeste
            col.Item().Background(Azul).PaddingHorizontal(40).PaddingVertical(11).Row(row =>
            {
                // Logo / nombre
                if (logo != null)
                    row.AutoItem().Height(28).AlignMiddle().Image(logo);
                else
                    row.AutoItem().AlignMiddle()
                        .Text("UBICUO®").FontSize(13).Bold().FontColor(Blanco);

                // Info derecha
                row.RelativeItem().AlignRight().AlignMiddle().Column(r =>
                {
                    r.Item().AlignRight().Text(seccion)
                        .FontSize(8).Bold().FontColor(Amar);
                    r.Item().AlignRight().Text($"{nro}  ·  {fecha}")
                        .FontSize(7).FontColor(AzulClr);
                });
            });
            // Línea amarilla de 3 pt
            col.Item().Height(3).Background(Amar);
        });

    // ════════════════════════════════════════════════════════
    //  PIE COMÚN
    // ════════════════════════════════════════════════════════
    private static Action<IContainer> Footer =>
        c => c.BorderTop(0.5f).BorderColor(AzulClr)
              .PaddingHorizontal(40).PaddingVertical(7).Row(row =>
        {
            row.RelativeItem().AlignMiddle()
                .Text("UBICUO — Auditoría Edificio Seguro")
                .FontSize(7).FontColor(TxtSuave);

            row.AutoItem().AlignRight().AlignMiddle().Text(t =>
            {
                t.Span("Página ").FontSize(7).FontColor(TxtSuave);
                t.CurrentPageNumber().FontSize(7.5f).Bold().FontColor(AzulMed);
                t.Span(" / ").FontSize(7).FontColor(TxtSuave);
                t.TotalPages().FontSize(7).FontColor(TxtSuave);
            });
        });

    // ════════════════════════════════════════════════════════
    //  MÉTODO PRINCIPAL: agrega grupos de ítems a la página
    //  Una sola Table por grupo → alineación perfecta
    // ════════════════════════════════════════════════════════
    private static void AgregarGrupos(
        ColumnDescriptor col,
        IEnumerable<IGrouping<string, ChecklistItem>> grupos,
        ref int nroGlobal)
    {
        int nro = nroGlobal;

        foreach (var grupo in grupos)
        {
            var lista = grupo.ToList();

            // ── Cabecera de sección ────────────────────────
            col.Item().PaddingTop(16)
               .Background(Azul)
               .PaddingHorizontal(12).PaddingVertical(9).Row(r =>
            {
                r.AutoItem().AlignMiddle().Column(s =>
                {
                    s.Item().Text($"PROTOCOLO: {grupo.Key.ToUpper()}")
                        .FontSize(8.5f).Bold().FontColor(Amar);
                    s.Item().Text($"{lista.Count} requisito(s) aplicable(s)")
                        .FontSize(7.5f).FontColor(AzulClr);
                });
            });

            // ── Una sola Table por grupo ───────────────────
            col.Item().Table(t =>
            {
                Columnas(t);

                // ─ Encabezado de columnas ─
                void TH(string txt, int span = 1) =>
                    t.Cell().ColumnSpan((uint)span)
                     .Background(AzulMed)
                     .PaddingHorizontal(7).PaddingVertical(8)
                     .Text(txt).FontSize(7.5f).Bold().FontColor(Blanco);

                t.Cell().Background(AzulMed);          // acento (vacío)
                TH("N°");
                TH("REQUISITO / DESCRIPCIÓN");
                TH("REFERENCIA LEGAL");
                TH("PRIORIDAD");
                TH("CUMPLE");
                TH("OBSERVACIONES");

                // ─ Filas de datos ─
                bool alt = false;
                foreach (var item in lista)
                {
                    var bg   = alt ? FilaGris : Blanco;
                    alt      = !alt;
                    var prio = (item.Prioridad ?? "").Trim();
                    var bar  = BarColor(prio);
                    var bgP  = BgPrio(prio);

                    // COL 0: barra de acento de prioridad
                    t.Cell().Background(bar).BorderBottom(0.5f).BorderColor(AzulClr);

                    // COL 1: N°
                    t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                     .PaddingHorizontal(4).PaddingVertical(10)
                     .AlignCenter().AlignMiddle()
                     .Text((++nro).ToString()).FontSize(8).Bold().FontColor(AzulMed);

                    // COL 2: Requisito + Tip
                    t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                     .PaddingHorizontal(7).PaddingVertical(9).Column(req =>
                    {
                        req.Item().Text(item.Requisito)
                            .FontSize(9).SemiBold().FontColor(Txt).LineHeight(1.42f);

                        if (!string.IsNullOrWhiteSpace(item.TipEducativo))
                            req.Item().PaddingTop(5)
                               .Background(AmarFnd)
                               .BorderLeft(2.5f).BorderColor(Amar)
                               .PaddingLeft(7).PaddingVertical(4)
                               .Text($"Tip: {item.TipEducativo}")
                               .FontSize(7.5f).FontColor(Txt).Italic().LineHeight(1.35f);
                    });

                    // COL 3: Referencia legal
                    t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                     .PaddingHorizontal(7).PaddingVertical(9)
                     .Text(item.ReferenciaLegal ?? "—")
                     .FontSize(7.5f).FontColor(TxtSuave).Italic().LineHeight(1.35f);

                    // COL 4: Prioridad (pastilla centrada)
                    t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                     .PaddingHorizontal(5).PaddingVertical(9).AlignMiddle().Column(pr =>
                    {
                        pr.Item().AlignCenter()
                          .Background(bgP).CornerRadius(8)
                          .PaddingHorizontal(6).PaddingVertical(4)
                          .Text(prio.ToUpper())
                          .FontSize(7).Bold().FontColor(bar);
                    });

                    // COL 5: Cumple — casillas Sí / No / N/A con estado dinámico
                    t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                     .PaddingHorizontal(4).PaddingVertical(8).AlignMiddle().Column(chk =>
                    {
                        void Cas(string lbl, bool checked_) =>
                            chk.Item().AlignCenter().PaddingVertical(2).Row(r =>
                            {
                                var bgBox = checked_ ? AzulMed : Blanco;
                                var borderCol = checked_ ? AzulMed : TxtSuave;
                                r.AutoItem().Border(1.5f).BorderColor(borderCol).Width(11).Height(11)
                                    .Background(bgBox);
                                if (checked_)
                                    r.AutoItem().PaddingLeft(2).AlignCenter()
                                        .Text("✓").FontSize(6.5f).Bold().FontColor(Blanco);
                                else
                                    r.AutoItem().PaddingLeft(3);
                                r.AutoItem()
                                    .Text(lbl).FontSize(7).FontColor(TxtSuave);
                            });
                        
                        // Marcar según el estado guardado
                        Cas("Sí", item.Estado == "Cumple");
                        Cas("No", item.Estado == "NoCumple");
                        Cas("N/A", item.Estado == "NA");
                    });

                    // COL 6: Observaciones — líneas vacías
                    t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                     .PaddingHorizontal(7).PaddingVertical(9).Column(obs =>
                    {
                        for (int i = 0; i < 3; i++)
                            obs.Item().PaddingTop(i == 0 ? 0 : 7)
                               .BorderBottom(0.5f).BorderColor(Sep)
                               .PaddingBottom(12);
                    });
                }
            });

            // Separador entre protocolos
            col.Item().Height(1.5f).Background(AzulClr);
        }
    }

    // ════════════════════════════════════════════════════════
    //  PORTADA (reutilizable para individual y todas)
    // ════════════════════════════════════════════════════════
    private static void PaginaPortada(
        IDocumentContainer doc,
        byte[]? logo,
        string titulo1,
        string titulo2,
        string subtitulo,
        TableDescriptor? fichaTable,
        Action<TableDescriptor>? fichaBuilder)
    {
        doc.Page(p =>
        {
            p.Size(PageSizes.A4);
            p.Margin(0);
            p.DefaultTextStyle(ts => ts.FontFamily("Arial"));

            p.Content().Column(col =>
            {
                // Banda superior celeste
                col.Item().Height(460).Background(Azul).Column(band =>
                {
                    // Logo
                    band.Item().PaddingTop(50).PaddingHorizontal(50).Column(top =>
                    {
                        if (logo != null)
                            top.Item().Width(180).Image(logo);
                        else
                        {
                            top.Item().Text("UBICUO®")
                                .FontSize(28).Bold().FontColor(Blanco);
                            top.Item().PaddingTop(2).Text("INSPECTOR DIGITAL")
                                .FontSize(10).FontColor(Amar);
                        }
                    });

                    // Título con acento amarillo
                    band.Item().PaddingTop(48).PaddingHorizontal(50).Column(tit =>
                    {
                        tit.Item().BorderLeft(5).BorderColor(Amar).PaddingLeft(18).Column(inner =>
                        {
                            inner.Item().Text(titulo1)
                                .FontSize(24).Bold().FontColor(Blanco).LineHeight(1.12f);
                            inner.Item().PaddingTop(5).Text(titulo2)
                                .FontSize(12).FontColor(AzulClr);
                            inner.Item().PaddingTop(3).Text(subtitulo)
                                .FontSize(9.5f).FontColor(Sep).Italic();
                        });
                    });

                    // Línea amarilla
                    band.Item().PaddingTop(32).Height(3).Background(Amar);
                });

                // Zona blanca con ficha de datos
                col.Item().Background(Blanco).PaddingHorizontal(50).PaddingVertical(32).Column(ficha =>
                {
                    ficha.Item().PaddingBottom(12).Text("DATOS DEL DOCUMENTO")
                        .FontSize(7.5f).Bold().FontColor(AzulMed);

                    ficha.Item().Table(t =>
                    {
                        t.ColumnsDefinition(cd =>
                        {
                            cd.ConstantColumn(110);  // etiqueta
                            cd.RelativeColumn();      // valor
                            cd.ConstantColumn(110);   // etiqueta
                            cd.RelativeColumn();       // valor
                        });

                        fichaBuilder?.Invoke(t);
                    });

                    ficha.Item().PaddingTop(24).AlignCenter()
                        .Text("Documento generado por UBIA · Sistema de Auditoría Inteligente de UBICUO")
                        .FontSize(7).Italic().FontColor(TxtSuave);
                });
            });
        });
    }

    // ════════════════════════════════════════════════════════
    //  HELPERS PARA FICHA DE DATOS DE PORTADA
    // ════════════════════════════════════════════════════════
    private static void FichaLbl(TableDescriptor t, string v) =>
        t.Cell().BorderBottom(0.5f).BorderColor(AzulClr)
         .PaddingVertical(9).PaddingHorizontal(4)
         .Text(v).FontSize(7.5f).Bold().FontColor(TxtSuave);

    private static void FichaVal(TableDescriptor t, string v) =>
        t.Cell().BorderBottom(0.5f).BorderColor(AzulClr)
         .PaddingVertical(9).PaddingHorizontal(4)
         .Text(v).FontSize(9).SemiBold().FontColor(Txt);

    // ════════════════════════════════════════════════════════
    //  1. PDF DE UNA AUDITORÍA INDIVIDUAL
    // ════════════════════════════════════════════════════════
    public byte[] GenerarPdfProfesional(ChecklistResponse checklist)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var logoPath  = Path.Combine(_env.WebRootPath, "2.png");
        var logo      = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;
        var fecha     = DateTime.Now.ToString("dd/MM/yyyy");
        var nroDoc    = $"AUD-{DateTime.Now:yyyyMMdd-HHmm}";
        var items     = checklist.Items.Where(i => i.Aplica).ToList();
        var grupos    = items
            .GroupBy(x => string.IsNullOrWhiteSpace(x.Protocolo) ? "General" : x.Protocolo)
            .ToList();

        return Document.Create(doc =>
        {
            // ── PORTADA ──────────────────────────────────────
            PaginaPortada(doc, logo,
                "INFORME DE AUDITORÍA",
                "HIGIENE Y SEGURIDAD EDILICIA",
                "Edificio Seguro — Protocolos CPIC v2024",
                null,
                t =>
                {
                    FichaLbl(t, "N° INFORME");    FichaVal(t, nroDoc);
                    FichaLbl(t, "FECHA");         FichaVal(t, $"{fecha}  {DateTime.Now:HH:mm} hs");
                    FichaLbl(t, "OBJETO");        FichaVal(t, checklist.Titulo);
                    FichaLbl(t, "NORMA");         FichaVal(t, "Manual CPIC — Edificio Seguro v2024");
                    FichaLbl(t, "TOTAL ÍTEMS");   FichaVal(t, items.Count.ToString());
                    FichaLbl(t, "ESTADO");        FichaVal(t, "Generado por UBIA (IA)");
                });

            // ── CHECKLIST ─────────────────────────────────────
            doc.Page(p =>
            {
                p.Size(PageSizes.A4);
                p.MarginHorizontal(40);
                p.MarginTop(0);
                p.MarginBottom(28);
                p.DefaultTextStyle(ts => ts.FontFamily("Arial").FontSize(9));

                p.Header().Element(Header(logo, nroDoc, fecha, "CHECKLIST DE AUDITORÍA"));
                p.Footer().Element(Footer);

                p.Content().PaddingTop(16).Column(col =>
                {
                    int n = 0;
                    AgregarGrupos(col, grupos, ref n);

                    // ── Firmas ─────────────────────────────────
                    col.Item().PaddingTop(30).Table(t =>
                    {
                        t.ColumnsDefinition(cd =>
                        {
                            cd.RelativeColumn(); cd.ConstantColumn(24);
                            cd.RelativeColumn(); cd.ConstantColumn(24);
                            cd.RelativeColumn();
                        });

                        void Firma(string cargo, bool firmado = false, string? nombre = null, string? fecha = null) =>
                            t.Cell().Column(f =>
                            {
                                if (firmado && !string.IsNullOrEmpty(nombre))
                                {
                                    f.Item().AlignCenter().Column(firm =>
                                    {
                                        firm.Item().Text("✓ FIRMADO")
                                            .FontSize(6.5f).Bold().FontColor(Verde);
                                        firm.Item().PaddingTop(3).Text(nombre)
                                            .FontSize(7).Bold().FontColor(Txt);
                                        if (fecha != null)
                                            firm.Item().Text(fecha)
                                                .FontSize(6.5f).FontColor(TxtSuave);
                                    });
                                }
                                else
                                {
                                    f.Item().Height(42);
                                    f.Item().BorderTop(1).BorderColor(Txt)
                                        .PaddingTop(5).AlignCenter()
                                        .Text(cargo).FontSize(7).FontColor(TxtSuave);
                                }
                            });

                        // Mostrar firma si existe, o líneas vacías
                        bool esFirmado = checklist.Firma != null;
                        string? firmaRol = checklist.Firma?.Rol;
                        
                        // Auditor responsable (si es Senior/Junior) o Autoridad (si es Emprendedor)
                        bool mostrarAuditor = checklist.Perfil != "Emprendedor";
                        bool mostrarAutoridad = checklist.Perfil == "Emprendedor";
                        
                        Firma("AUDITOR RESPONSABLE", 
                            esFirmado && mostrarAuditor, 
                            esFirmado && mostrarAuditor ? checklist.Firma?.FirmadoPor : null,
                            esFirmado && mostrarAuditor ? checklist.Firma?.FechaFirma.ToString("dd/MM/yyyy") : null);
                        t.Cell();
                        Firma("RESP. HIGIENE Y SEGURIDAD");
                        t.Cell();
                        Firma("AUTORIDAD DEL ESTABLECIMIENTO",
                            esFirmado && mostrarAutoridad,
                            esFirmado && mostrarAutoridad ? checklist.Firma?.FirmadoPor : null,
                            esFirmado && mostrarAutoridad ? checklist.Firma?.FechaFirma.ToString("dd/MM/yyyy") : null);
                    });

                    // ── Nota legal ──────────────────────────────
                    col.Item().PaddingTop(18)
                       .Background(AmarFnd)
                       .BorderLeft(3.5f).BorderColor(Amar)
                       .PaddingHorizontal(13).PaddingVertical(9).Column(nota =>
                    {
                        nota.Item().Text("AVISO LEGAL")
                            .FontSize(7.5f).Bold().FontColor(AmarTxt);
                        nota.Item().PaddingTop(4).Text(
                            "Documento generado por UBIA (IA de UBICUO) basado en el Manual de Edificio " +
                            "Seguro del CPIC. Los ítems son orientativos y deben validarse por profesional habilitado.")
                            .FontSize(7.5f).FontColor(Txt).LineHeight(1.5f);
                    });
                });
            });

        }).GeneratePdf();
    }

    // ════════════════════════════════════════════════════════
    //  2. PDF DE TODAS LAS AUDITORÍAS (historial)
    // ════════════════════════════════════════════════════════
    public byte[] GenerarPdfTodas(List<SavedChecklist> auditorias)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var logoPath = Path.Combine(_env.WebRootPath, "2.png");
        var logo     = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;
        var fecha    = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        var nroDoc   = $"HIST-{DateTime.Now:yyyyMMdd-HHmm}";

        return Document.Create(doc =>
        {
            // ── PORTADA GENERAL ───────────────────────────────
            PaginaPortada(doc, logo,
                "HISTORIAL COMPLETO",
                "AUDITORÍAS DE EDIFICIO SEGURO",
                $"{auditorias.Count} auditoría(s)  ·  Protocolos CPIC v2024",
                null,
                t =>
                {
                    FichaLbl(t, "N° HISTORIAL");  FichaVal(t, nroDoc);
                    FichaLbl(t, "EXPORTADO");     FichaVal(t, fecha);
                    FichaLbl(t, "AUDITORÍAS");    FichaVal(t, auditorias.Count.ToString());
                    FichaLbl(t, "NORMA");         FichaVal(t, "Manual CPIC — Edificio Seguro v2024");
                    FichaLbl(t, "TOTAL ÍTEMS");
                    FichaVal(t, auditorias.Sum(a => a.Data.Items.Count(i => i.Aplica)).ToString());
                    FichaLbl(t, "ESTADO");        FichaVal(t, "Generado por UBIA (IA)");
                });

            // ── ÍNDICE ────────────────────────────────────────
            doc.Page(p =>
            {
                p.Size(PageSizes.A4);
                p.MarginHorizontal(40);
                p.MarginTop(0);
                p.MarginBottom(28);
                p.DefaultTextStyle(ts => ts.FontFamily("Arial").FontSize(9));

                p.Header().Element(Header(logo, nroDoc, fecha, "ÍNDICE DE AUDITORÍAS"));
                p.Footer().Element(Footer);

                p.Content().PaddingTop(18).Column(col =>
                {
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(cd =>
                        {
                            cd.ConstantColumn(30);   // #
                            cd.RelativeColumn(5);    // Objeto
                            cd.ConstantColumn(90);   // Fecha
                            cd.ConstantColumn(50);   // Ítems
                            cd.ConstantColumn(60);   // Cumple
                        });

                        // Encabezado
                        void TH(string txt) =>
                            t.Cell().Background(AzulMed)
                             .PaddingHorizontal(8).PaddingVertical(9)
                             .Text(txt).FontSize(7.5f).Bold().FontColor(Blanco);
                        TH("#"); TH("OBJETO DE AUDITORÍA"); TH("FECHA"); TH("ÍTEMS"); TH("CUMPLE");

                        // Filas
                        bool alt = false;
                        for (int i = 0; i < auditorias.Count; i++)
                        {
                            var a    = auditorias[i];
                            var bg   = alt ? FilaGris : Blanco;
                            alt      = !alt;
                            var tot  = a.Data.Items.Count(x => x.Aplica);
                            var cum  = a.Data.Items.Count(x => x.Aplica && x.Estado == "Cumple");
                            var na = a.Data.Items.Count(x => x.Aplica && x.Estado == "NA");
                            var evaluables = tot - na;

                            // # (en negrita, celeste)
                            t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                             .PaddingHorizontal(8).PaddingVertical(9).AlignCenter()
                             .Text((i + 1).ToString()).FontSize(9).Bold().FontColor(AzulMed);

                            // Título (en SemiBold)
                            t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                             .PaddingHorizontal(8).PaddingVertical(9)
                             .Text(a.Data.Titulo).FontSize(9).SemiBold().FontColor(Txt);

                            // Fecha
                            t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                             .PaddingHorizontal(8).PaddingVertical(9)
                             .Text(a.FechaCreacion.ToString("dd/MM/yyyy HH:mm"))
                             .FontSize(8.5f).FontColor(TxtSuave);

                            // Ítems
                            t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                             .PaddingHorizontal(8).PaddingVertical(9).AlignCenter()
                             .Text(tot.ToString()).FontSize(9).FontColor(Txt);

                            // Cumple
                            t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(AzulClr)
                             .PaddingHorizontal(8).PaddingVertical(9).AlignCenter()
                             .Text(cum.ToString()).FontSize(9).FontColor(Verde);
                        }
                    });
                });
            });

            // ── UNA SECCIÓN POR AUDITORÍA ─────────────────────
            for (int idx = 0; idx < auditorias.Count; idx++)
            {
                var audit  = auditorias[idx];
                var items  = audit.Data.Items.Where(i => i.Aplica).ToList();
                var grupos = items
                    .GroupBy(x => string.IsNullOrWhiteSpace(x.Protocolo) ? "General" : x.Protocolo)
                    .ToList();
                var nroAud = $"AUD-{idx + 1:D3}";
                var fechaAud = audit.FechaCreacion.ToString("dd/MM/yyyy");

                // Portadilla de cada auditoría
                doc.Page(p =>
                {
                    p.Size(PageSizes.A4);
                    p.Margin(0);
                    p.DefaultTextStyle(ts => ts.FontFamily("Arial"));

                    p.Content().Column(col =>
                    {
                        // Banda celeste compacta
                        col.Item().Height(200).Background(Azul)
                            .PaddingHorizontal(50).PaddingVertical(36).Column(band =>
                        {
                            band.Item().Text($"AUDITORÍA {idx + 1} / {auditorias.Count}")
                                .FontSize(8.5f).Bold().FontColor(Amar);
                            band.Item().PaddingTop(8).Text(audit.Data.Titulo)
                                .FontSize(20).Bold().FontColor(Blanco).LineHeight(1.18f);
                            band.Item().PaddingTop(5)
                                .Text($"Fecha: {audit.FechaCreacion:dd/MM/yyyy HH:mm}  ·  {items.Count} ítems aplicables")
                                .FontSize(9).FontColor(AzulClr);
                            band.Item().PaddingTop(16).Height(3).Background(Amar);
                        });

                        // KPIs de resumen
                        col.Item().Background(Blanco)
                            .PaddingHorizontal(50).PaddingVertical(22).Row(row =>
                        {
                            var criticos = items.Count(x => x.Prioridad.StartsWith("Cr", StringComparison.OrdinalIgnoreCase));
                            var mayores  = items.Count(x => x.Prioridad.StartsWith("Ma", StringComparison.OrdinalIgnoreCase));
                            var menores  = items.Count - criticos - mayores;
                            var cumple   = items.Count(x => x.Estado == "Cumple");
                            var na = items.Count(x => x.Estado == "NA");
                            var evaluables = items.Count - na;
                            var porcentajeCumple = evaluables == 0 ? 0 : (int)Math.Round((double)cumple / evaluables * 100);

                            void KPI(string num, string label, string color)
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().AlignCenter().Text(num)
                                        .FontSize(28).Bold().FontColor(color);
                                    c.Item().AlignCenter().Text(label)
                                        .FontSize(7).Bold().FontColor(TxtSuave);
                                });
                            }

                            KPI(items.Count.ToString(),  "TOTAL",    AzulMed);
                            KPI(criticos.ToString(),     "CRÍTICOS", Rojo);
                            KPI(mayores.ToString(),      "MAYORES",  Naranja);
                            KPI(menores.ToString(),      "MENORES",  Verde);
                            KPI(cumple.ToString(),       "CUMPLE",   "#22C55E");
                        });
                    });
                });

                // Checklist de esta auditoría
                doc.Page(p =>
                {
                    p.Size(PageSizes.A4);
                    p.MarginHorizontal(40);
                    p.MarginTop(0);
                    p.MarginBottom(28);
                    p.DefaultTextStyle(ts => ts.FontFamily("Arial").FontSize(9));

                    p.Header().Element(Header(logo, nroAud, fechaAud, audit.Data.Titulo));
                    p.Footer().Element(Footer);

                    p.Content().PaddingTop(16).Column(col =>
                    {
                        int n = 0;
                        AgregarGrupos(col, grupos, ref n);
                    });
                });
            }

        }).GeneratePdf();
    }
}
