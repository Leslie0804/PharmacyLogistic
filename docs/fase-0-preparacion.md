# Fase 0 — Preparación de la solución

## 1. Objetivo

Dejar la solución con la organización base del proyecto integrador PharmacyLogistics: un proyecto Windows Forms con
un formulario principal identificable, un proyecto de pruebas xUnit dentro de la misma solución y la documentación
inicial del repositorio. Esta fase no incluye lógica del programa.

## 2. Diagnóstico inicial del repositorio

| Elemento | Estado encontrado |
|---|---|
| Solución | `PharmacyLogistics.slnx` (formato XML) con un solo proyecto |
| Proyecto | `PharmacyLogistics.csproj`: `WinExe`, `net10.0-windows`, `UseWindowsForms`, `Nullable` e `ImplicitUsings` activos, sin paquetes NuGet |
| Namespace | `PharmacyLogistics` (estilo con llaves) |
| Formulario | `Form1` vacío de 800×450 con título "Form1" (`.cs`, `.Designer.cs`, `.resx`) |
| SDK | .NET SDK 10.0.401 |
| Control de versiones | Rama `master` enlazada a `origin/master` (GitHub), 2 commits, sin tags |
| `.gitignore` | Plantilla de Visual Studio: excluye `bin/`, `obj/`, `.vs/` y `*.user` |
| Faltantes | Proyecto de pruebas, carpeta `docs/`, `README.md` |

## 3. Cambios realizados

1. **Renombrado del formulario principal** `Form1` → `MainForm` con `git mv` (se conserva el historial):
   `MainForm.cs`, `MainForm.Designer.cs` y `MainForm.resx`. El contenido del `.resx` no se modificó.
2. **`Program.cs`**: única línea modificada, `Application.Run(new MainForm());` (cambio autorizado).
3. **`MainForm.Designer.cs`**: título "PharmacyLogistics — Logística de farmacias", tamaño inicial 1200×750,
   tamaño mínimo 1000×650, ventana centrada y `Name = "MainForm"`. Todavía no tiene controles.
4. **Proyecto `PharmacyLogistics.Tests`**: `net10.0-windows`, `IsPackable=false`, referencia al proyecto principal y
   únicamente los paquetes autorizados: `Microsoft.NET.Test.Sdk` 17.14.1, `xunit` 2.9.3 y
   `xunit.runner.visualstudio` 3.1.4. Registrado en `PharmacyLogistics.slnx`.
5. **Documentación**: `README.md` en la raíz y este documento en `docs/`.

## 4. Decisiones de diseño

| Decisión | Justificación |
|---|---|
| Renombrar `Form1` a `MainForm` | El nombre revela la intención del formulario (Clean Code) y facilita explicarlo en el video. |
| `MainForm` permanece en la raíz del proyecto | Evita mover archivos protegidos; la carpeta `UI/` alojará los controles propios dibujados con GDI+. |
| Pruebas con `net10.0-windows` | Un proyecto de pruebas solo puede referenciar un proyecto WinForms si comparte el destino Windows. |
| Sin `coverlet.collector` | La plantilla de xUnit lo agrega, pero no está entre los paquetes autorizados. |
| Carpetas por capa creadas bajo demanda | Git no versiona carpetas vacías; cada carpeta nace con su primer archivo, sin archivos de relleno. |
| Git de Visual Studio por ruta completa | `git` no está en el PATH del sistema; se usa el que incluye Visual Studio 2026. |

## 5. Estructura resultante

```mermaid
flowchart TB
    SLN["PharmacyLogistics.slnx"]
    APP["PharmacyLogistics<br/>(WinExe, net10.0-windows)"]
    TESTS["PharmacyLogistics.Tests<br/>(xUnit, net10.0-windows)"]
    PROGRAM["Program.cs"]
    FORM["MainForm<br/>.cs / .Designer.cs / .resx"]
    PKGS["Microsoft.NET.Test.Sdk · xunit ·<br/>xunit.runner.visualstudio"]

    SLN --> APP
    SLN --> TESTS
    APP --> PROGRAM
    APP --> FORM
    PROGRAM -- "Application.Run(new MainForm())" --> FORM
    TESTS -- "ProjectReference" --> APP
    TESTS --> PKGS
```

```
PharmacyLogistics/
├─ PharmacyLogistics.slnx
├─ CLAUDE.md, README.md, .gitignore, .gitattributes
├─ docs/fase-0-preparacion.md
├─ PharmacyLogistics/         Program.cs, MainForm.cs/.Designer.cs/.resx, PharmacyLogistics.csproj
└─ PharmacyLogistics.Tests/   PharmacyLogistics.Tests.csproj
```

## 6. Verificación

| Prueba | Resultado real |
|---|---|
| `dotnet build PharmacyLogistics.slnx` | Compilación correcta: 0 advertencias, 0 errores |
| `dotnet test PharmacyLogistics.slnx` | Código de salida 0; "No hay ninguna prueba disponible" (esperado: las primeras pruebas llegan con las estructuras de datos) |
| Búsqueda de `Form1` en el código | 0 ocurrencias |
| Archivos versionados | Sin `bin/`, `obj/`, `.vs/` ni `*.user` |

Pasos manuales: abrir `PharmacyLogistics.slnx` en Visual Studio 2026, abrir `MainForm.cs` en el diseñador (debe
mostrarse sin errores) y ejecutar la aplicación (ventana centrada, redimensionable y con el título en español).
