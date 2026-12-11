# PharmacyLogistics

Sistema de gestión logística y ruteo dinámico de envíos para una cadena de farmacias: pedidos de medicamentos,
inventario de almacén con lotes FEFO, despacho priorizado, entregas y rutas óptimas en la red
Fábrica → Almacén → Farmacia.

Proyecto integrador del TecNM (Ingeniería Informática, 3er semestre) para las materias
**Estructura de Datos (AED-1026)** e **Ingeniería de Software (IFE-1015)**.

## Funcionalidad

La ventana principal tiene una pestaña por módulo. Al abrirla se genera un escenario de ejemplo determinista
(semilla 2026): una red de 37 nodos en Monterrey (2 fábricas, 10 almacenes y 25 farmacias en 5 zonas, códigos
postales 64000–64999), 55 medicamentos, uno por nombre genérico (35 a temperatura ambiente, 15 refrigerados y 5
controlados) con lotes, algunos ya caducados, 80 pedidos de farmacias con su paquete y 8 vehículos. La cola de despacho arranca vacía: los 80 paquetes de ejemplo solo se usan en la pestaña de
Ordenamiento, y los pedidos que se registran continúan la numeración (PED-0081, guía PL-000081).

| Pestaña | Qué permite hacer | Estructuras y algoritmos propios |
|---|---|---|
| Pedidos y Despacho | Registrar pedidos de una farmacia (surtidos por FEFO: primero el lote que caduca antes, nunca uno caducado) o importarlos desde JSON, clasificarlos, despacharlos por prioridad al primer vehículo disponible y compatible, marcarlos como entregados, exportar los despachados a JSON, ver el estado y la ubicación de la flota, deshacer cualquier operación y rastrear un envío por número de guía | Buffer de recepción (estático circular o dinámico enlazado), cola de prioridad con heap binario, pila enlazada de auditoría, tabla hash de guías |
| Catálogo y Búsqueda | Buscar medicamentos por código, listarlos en orden alfabético con su estado (Disponible/Agotado) y el de cada lote (Vigente/Caducado), dar de alta y de baja | Tabla hash con encadenamiento y función hash polinomial propia; árbol binario de búsqueda (ABB) con recorrido in-order |
| Rutas | Calcular la ruta más corta entre dos nodos, ver la hoja de ruta, el costo y la traza paso a paso animada; cerrar y reabrir tramos | Grafo ponderado no dirigido con lista de adyacencia; Dijkstra con min-heap propio y reconstrucción recursiva del camino |
| Ordenamiento y Benchmarks | Ordenar los paquetes por peso, código postal o urgencia; medir QuickSort y comparar búsquedas con 10,000, 50,000 y 100,000 elementos, con gráficas de curva teórica contra empírica y botón "Cancelar" | QuickSort con mediana de tres y partición de Hoare; motor de benchmark en segundo plano |

## Estructuras de datos y complejidad

Todas están implementadas desde cero, con nodos y referencias propias. En el código de producción no se usan
`List<T>`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue`, `SortedSet`, `LinkedList`, `Array.Sort` ni LINQ.

| Estructura o algoritmo | Clase | Operaciones principales | Complejidad temporal |
|---|---|---|---|
| Cola de prioridad | `BinaryHeapPriorityQueue<T>` | Encolar, extraer el mayor | O(log n); consultar O(1) |
| Pila | `LinkedStack<T>` | Push, Pop, Peek | O(1) |
| Tabla hash | `ChainedHashTable<TKey,TValue>` + `PolynomialStringHash` | Insertar, buscar, eliminar | O(1) promedio; redimensionado O(n) amortizado |
| Árbol binario de búsqueda | `BinarySearchTree<TKey,TValue>` | Insertar, buscar, eliminar (3 casos), in-order | O(log n) promedio, O(n) peor caso; in-order O(n) |
| Grafo | `AdjacencyListGraph<TVertex>` | Agregar vértice y arista, vecinos | O(1) amortizado; arista O(grado) |
| Camino mínimo | `DijkstraShortestPathFinder<TVertex>` | Calcular desde un origen, reconstruir el camino | O((V + E) log V); camino O(longitud) |
| Ordenamiento | `QuickSorter<T>` | Ordenar con cualquier `IComparer<T>` | O(n log n) promedio; pila de recursión O(log n) |

## Tecnologías

| Elemento | Versión |
|---|---|
| Lenguaje | C# 14 |
| Plataforma | .NET 10 (`net10.0-windows`) |
| Interfaz | Windows Forms (controles propios dibujados con GDI+) |
| Pruebas | xUnit 2.9.3 (proyecto `PharmacyLogistics.Tests`) |
| IDE | Visual Studio 2026 |

Restricciones: sin paquetes NuGet en el proyecto principal, datos en memoria (la única entrada/salida de archivos es
el JSON de pedidos con `System.Text.Json`, incluido en .NET), interfaz que nunca se congela
(`async`/`await` con `CancellationToken`).

## Estructura de la solución

```
PharmacyLogistics/                    (raíz del repositorio)
├─ PharmacyLogistics.slnx             Solución
├─ README.md
├─ datos/pedidos.json                Archivo de ejemplo para el botón "Importar pedidos (JSON)"
├─ docs/                              Documentación técnica por fase, reporte técnico y guion del video
│  ├─ diagramas/                      Diagramas PlantUML (.puml), su exportación (.png) y capturas de la interfaz
│  └─ benchmarks/                     Salidas de los benchmarks en Release
├─ PharmacyLogistics/                 Aplicación Windows Forms
│  ├─ Program.cs
│  ├─ MainForm.cs                     Clase parcial: campos, constructor y cierre de la ventana
│  ├─ MainForm.Dispatch.cs            Pestaña "Pedidos y Despacho"
│  ├─ MainForm.Catalog.cs             Pestaña "Catálogo y Búsqueda"
│  ├─ MainForm.Routing.cs             Pestaña "Rutas"
│  ├─ MainForm.Benchmarks.cs          Pestaña "Ordenamiento y Benchmarks"
│  ├─ MainForm.Designer.cs / .resx    Controles (formato del diseñador de Visual Studio)
│  ├─ Domain/                         Entidades y reglas del negocio
│  ├─ DataStructures/                 Estructuras genéricas propias
│  ├─ Algorithms/                     Dijkstra y QuickSort
│  ├─ Services/                       Lógica de la aplicación, generador del escenario y benchmarks
│  └─ UI/                             Controles propios (mapa de la red, gráficas) y textos de la interfaz
└─ PharmacyLogistics.Tests/           Pruebas unitarias, de integración y de benchmark
```

Regla de dependencias: `UI → Services → Domain → DataStructures`, y `Algorithms → DataStructures`.
`DataStructures` no depende de ninguna otra capa. Ver
[docs/diagramas/fase-7-arquitectura-final.png](docs/diagramas/fase-7-arquitectura-final.png).

## Compilar, probar y ejecutar

```powershell
dotnet build PharmacyLogistics.slnx
dotnet test PharmacyLogistics.slnx                                   # 329 correctas, 3 benchmarks omitidos
dotnet test PharmacyLogistics.Tests --filter "Category=Integration"  # solo las 11 pruebas de integración
dotnet run --project PharmacyLogistics
```

También puede abrirse `PharmacyLogistics.slnx` en Visual Studio 2026 y ejecutar con F5.

### Benchmarks

Los benchmarks se omiten en la corrida normal. Se ejecutan en Release, sin otras compilaciones al mismo tiempo:

```powershell
$env:PHARMACYLOGISTICS_BENCHMARKS = "1"
dotnet test PharmacyLogistics.Tests -c Release --filter "Category=Benchmark" --logger "console;verbosity=detailed"
```

Para medir con el menor ruido posible: equipo conectado al cargador, plan de energía de máximo rendimiento y sin
otras aplicaciones abiertas. El procesador del equipo de desarrollo es híbrido, así que los tiempos varían entre
corridas. Por eso la evidencia principal de complejidad son los conteos de comparaciones, que no dependen del equipo.

| Conteo determinista (semilla 12345) | n = 10,000 | n = 50,000 | n = 100,000 |
|---|---|---|---|
| QuickSort, datos aleatorios: comparaciones / (n log₂ n) | 1.284 | 1.286 | 1.259 |
| Búsqueda en tabla hash: comparaciones promedio | 0.92 | 1.03 | 1.04 |
| Búsqueda en ABB: comparaciones promedio | 16.52 | 19.04 | 19.83 |
| Búsqueda secuencial: comparaciones promedio | 7,494 | 37,455 | 75,074 |

Tiempos medidos (mediana de 5 corridas completas en Release, modo de energía "Mejor rendimiento", 6 de diciembre de
2026; detalle en [docs/fase-7-pruebas-y-cierre.md](docs/fase-7-pruebas-y-cierre.md) §9):

| Tiempo medido | n = 10,000 | n = 50,000 | n = 100,000 |
|---|---|---|---|
| QuickSort, datos aleatorios (ms) | 0.694 | 3.765 | 8.236 |
| Búsqueda en tabla hash (µs por búsqueda) | 0.016 | 0.028 | 0.029 |
| Búsqueda en ABB (µs por búsqueda) | 0.075 | 0.128 | 0.160 |
| Búsqueda secuencial (µs por búsqueda) | 13.238 | 66.434 | 135.904 |

![QuickSort: tiempo medido contra c·n·log₂ n](docs/diagramas/fase-7-grafica-quicksort.png)

## Pruebas

330 pruebas: 316 unitarias, 11 de integración sobre el escenario real y 3 de benchmark en Release. Los valores de
verificación exigidos (cola de prioridad P2, P4, P1, P3; pila 3, 2, 1; tabla hash con 20 claves; ABB con raíz 60
después de las tres eliminaciones; Dijkstra A=0, B=3, C=2, D=8, E=10 con F inalcanzable; QuickSort [1, 2, 3, 4, 5])
tienen cada uno una prueba `VerificationValues_*`. La matriz completa está en
[docs/fase-7-pruebas-y-cierre.md](docs/fase-7-pruebas-y-cierre.md); la sección 12 cubre las pruebas de los cambios
pedidos por el profesor (importación JSON, FEFO, estados, entregas y flota).

## Documentación

| Fase | Contenido | Estado | Documento |
|---|---|---|---|
| 0 | Preparación de la solución, proyecto de pruebas y documentación | ✅ | [docs/fase-0-preparacion.md](docs/fase-0-preparacion.md) |
| 1 | Ingeniería Informática (viabilidad, costo/beneficio, riesgos, Gantt, requerimientos y casos de uso) | ✅ | [docs/fase-1-ingenieria-informatica.md](docs/fase-1-ingenieria-informatica.md) |
| 2 | Arquitectura y TDAs | ✅ | [docs/fase-2-arquitectura-y-tdas.md](docs/fase-2-arquitectura-y-tdas.md) |
| 3 | Despacho priorizado y auditoría | ✅ | [docs/fase-3-despacho-y-auditoria.md](docs/fase-3-despacho-y-auditoria.md) |
| 4 | Catálogo e indexación | ✅ | [docs/fase-4-catalogo-e-indexacion.md](docs/fase-4-catalogo-e-indexacion.md) |
| 5 | Red logística y ruteo | ✅ | [docs/fase-5-red-logistica-y-ruteo.md](docs/fase-5-red-logistica-y-ruteo.md) |
| 6 | Ordenamiento masivo y benchmarks | ✅ | [docs/fase-6-ordenamiento-y-benchmarks.md](docs/fase-6-ordenamiento-y-benchmarks.md) |
| 7 | Pruebas, auditoría y cierre | ✅ | [docs/fase-7-pruebas-y-cierre.md](docs/fase-7-pruebas-y-cierre.md) |

Entregables finales: [reporte técnico](docs/reporte-tecnico.md) (estructura para el PDF) y
[guion del video](docs/guion-video.md).

Cada fase cerrada se marca en el repositorio con el tag `fase-N`.

## Importar pedidos desde JSON

El botón **Importar pedidos (JSON)** lee un archivo como [datos/pedidos.json](datos/pedidos.json):

```json
{ "pedidos": [ { "farmacia": "FAR-01", "nivelServicio": "Express", "guia": "PL-900001",
                 "renglones": [ { "medicamento": "MED-0001", "cantidad": 5 } ] } ] }
```

Los pedidos válidos entran al buffer de recepción. Si el archivo trae más pedidos de los que caben en el buffer, se
rechaza completo. Una guía repetida (en el archivo o ya registrada), una farmacia o medicamento inexistente o una
existencia vigente insuficiente rechazan solo esa línea, y la ventana muestra el motivo de cada rechazo. El archivo
de ejemplo contiene 10 pedidos válidos, incluido uno refrigerado que se promueve automáticamente a Express. Toda
la importación se revierte con un solo "Revertir última operación".
