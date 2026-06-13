# GenerarCheckListConIA
# Generador de CheckList con IA

**Ubicuo - Edificio Seguro** es una plataforma web profesional desarrollada en **Blazor (.NET)** que interactúa con un Asistente de IA (UBIA) para generar auditorías técnicas de Seguridad e Higiene. Está estructurado rigurosamente sobre los 9 Protocolos del manual del CPIC.

## 🏗️ Arquitectura y Tecnologías
* **Frontend / Framework:** Blazor Server (InteractiveServer), C#, HTML5, CSS3.
* **Estilizado UI/UX:** CSS Isolation, Bootstrap, y diseño Glassmorphism corporativo (Paleta: Celestes y Amarillos).
* **IA Backend:** Integración con **Google Gemini (gemini-3-flash-preview)** para generar JSON estructurados respondiendo como un Ingeniero Civil / Licenciado en H&S.
* **Generación de Reportes:** **QuestPDF** para exportar auditorías en formato PDF de alta fidelidad, con integración de logotipo corporativo e inputs de check manuales (C/NC/NA).
* **Persistencia:** Repositorio en memoria (`ChecklistRepository`) para gestionar un historial interactivo con barras de progreso de inspección.

## 🌟 Funcionalidades Clave
1. **Asesor Técnico Online (UBIA):** Un chatbot inteligente que recaba información clave del edificio (rubro, superficie, empleados, perfil del auditor).
2. **Plantilla de Auditoría Interactiva:** Tras la evaluación de la IA, se despliega una grilla con los requisitos, normativas y tips educativos. Los ítems son checkeables digitalmente para calcular un porcentaje de cumplimiento en tiempo real.
3. **Historial de Inspecciones:** Capacidad para guardar auditorías en curso, revisar el porcentaje de progreso y retomarlas más tarde.
4. **Reportes PDF Nivel Senior:** Exportación de auditorías individuales o consolidadas (todo el historial en un solo PDF). El diseño incluye jerarquía visual, control de lineamientos técnicos, e inclusión del logo corporativo.

## 🚀 Despliegue Local
1. Abre la solución `.sln` en Visual Studio o VS Code.
2. Restaura los paquetes NuGet (incluyendo `QuestPDF`).
3. Configura tu `GeminiApiKey` en el archivo `appsettings.json`.
4. Compila y ejecuta el proyecto `CrearCheckListConIA1`.
5. Accede a `https://localhost:port/` en tu navegador.

*Diseñado para convertir normativas complejas en herramientas de campo ejecutables.*
