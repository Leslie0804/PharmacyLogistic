# Fase 5 — Red logística y ruteo

**Proyecto:** PharmacyLogistics · **Materias:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)
**Casos de uso cubiertos:** CU-07 Calcular ruta óptima y CU-08 Ver traza de Dijkstra · **Requerimientos:** RF-15 a
RF-19.

> **Nota (ajustes posteriores al cierre):** las cifras del escenario de ejemplo de este documento corresponden a la fase en que se escribió. El escenario actual tiene 17 nodos (almacén, 4 distribuidoras y 12 domicilios), 55 medicamentos y 15 clientes, y la cola de despacho arranca vacía. Ver [Fase 7, §14](fase-7-pruebas-y-cierre.md).

---

## 1. Objetivo

Modelar la red de distribución (almacén central, centros de acopio y domicilios) como un **grafo ponderado no
dirigido** con **lista de adyacencia**, calcular rutas mínimas con **Dijkstra usando el min-heap propio**,
reconstruir el camino de forma **recursiva** y mostrar en la pestaña "Rutas" el dibujo de la red, la ruta, su costo,
la hoja de ruta del transportista y la traza paso a paso del algoritmo, incluidos los destinos inalcanzables.

| Pieza | Clase | Capa |
|---|---|---|
| Grafo ponderado no dirigido | `AdjacencyListGraph<TVertex>` (implementa `IWeightedGraph<TVertex>`) | DataStructures |
| Dijkstra + camino recursivo + traza | `DijkstraShortestPathFinder<TVertex>` (implementa `IShortestPathFinder<TVertex>`) | Algorithms |
| Renglón de la traza | `ShortestPathTraceStep<TVertex>`, `ShortestPathTraceAction` | Algorithms |
| Rutas, hoja de ruta y cierre de tramos | `RoutingService`, `RoutePlan`, `RouteLeg`, `RouteException` | Services |
| Dibujo GDI+ de la red | `NetworkMapPanel`, `NodeClickedEventArgs`, `RoadClickedEventArgs` | UI |
| Textos en español | `DisplayText` (aquí se movieron los `Describe` de `MainForm`) | UI |

## 2. Decisiones aprobadas

| Tema | Decisión |
|---|---|
| Hoja de ruta | Un renglón por tramo: número, desde, hasta, tipo de destino, km del tramo, km acumulados y minutos acumulados. |
| Tiempo estimado | **[SUPUESTO]** Velocidad promedio de reparto en ciudad de **30 km/h** (constante `RoutingService.AverageSpeedKmPerHour`). No proviene de datos reales: no considera tráfico, semáforos, paradas ni el tiempo de entrega. Con ella, 1 km = 2 minutos. En la interfaz la columna se marca "Min. acum.*" y el resumen dice "(*[SUPUESTO] 30 km/h)". |
| Destino inalcanzable en la interfaz | La red de ejemplo es conexa, así que se pueden **cerrar tramos** (por ejemplo, por obras). Al cerrar todos los tramos de un domicilio, este queda inalcanzable y se muestra "Sin ruta disponible hacia el destino". |
| Traza | Tabla con cada extracción del heap y cada relajación, más una **animación** con `async`/`await`, velocidad ajustable y botón "Cancelar". |
| Interfaz `IShortestPathFinder` | Se agregó `GetTrace()`. |
| Textos | Los `Describe` de `MainForm` se movieron a `UI/DisplayText.cs`. |

## 3. El grafo es NO DIRIGIDO

Un tramo vial se recorre en ambos sentidos con la misma distancia. El sistema lo garantiza en tres lugares:

1. **Al construir el grafo.** `AdjacencyListGraph.AddEdge(u, v, w)` inserta la arista **en las dos listas**: un nodo
   `v (w)` en la lista de `u` y un nodo `u (w)` en la lista de `v`. `EdgeCount` la cuenta **una sola vez**. Una arista
   repetida se rechaza en cualquiera de los dos sentidos (`AddEdge(A,B)` y después `AddEdge(B,A)` lanza
   `DuplicateKeyException`).
2. **Al cerrar un tramo.** `RoutingService` guarda los tramos cerrados en una tabla hash con una **clave sin
   sentido**: el identificador menor siempre va primero (`"ACO-03|DOM-25"`). Por eso `CloseRoad("DOM-25","ACO-03")` y
   `CloseRoad("ACO-03","DOM-25")` son la misma operación, y cerrar un tramo **lo cierra en los dos sentidos**.
3. **Al calcular una ruta.** Cada cálculo arma un grafo nuevo con todos los nodos y **solo los tramos abiertos**: un
   tramo cerrado no existe para Dijkstra en ninguno de los dos sentidos.

Pruebas que lo demuestran: `AddEdge_IsUndirected_StoredInBothListsAndCountedOnce`,
`AddEdge_DuplicateInEitherDirection_ThrowsAndKeepsCount`, `PlanRoute_IsUndirected_SameDistanceInBothDirections`,
`CloseRoad_IsClosedInBothDirections` y `CloseRoadOnRoute_NewRouteAvoidsItInBothDirectionsAndIsNotShorter`.

## 4. Lista de adyacencia

### 4.1 Representación en memoria

`AdjacencyListGraph` guarda:

- `vertices[i]`: el vértice número i, en orden de alta (arreglo `T[]` que crece al doble de forma manual).
- `indexByVertex`: tabla hash (Fase 4) vértice → número i, para encontrar la lista en O(1) promedio.
- `adjacency[i]`: lista enlazada propia de los vecinos de i. Cada `AdjacencyNode` guarda el **número** del vecino, el
  peso y la referencia `Next`. Se inserta por la **cola** (referencia `tail`) para conservar el orden de alta en O(1).

Grafo de verificación (aristas en el orden A–B 4, A–C 2, B–C 1, B–D 5, C–D 8, C–E 10, D–E 2, más F sin aristas):

```
 indexByVertex: A→0  B→1  C→2  D→3  E→4  F→5

 adjacency[0] A: [B|4] → [C|2] → null
 adjacency[1] B: [A|4] → [C|1] → [D|5] → null
 adjacency[2] C: [A|2] → [B|1] → [D|8] → [E|10] → null
 adjacency[3] D: [B|5] → [C|8] → [E|2] → null
 adjacency[4] E: [C|10] → [D|2] → null
 adjacency[5] F: null                      ← vértice aislado: lista vacía
```

Hay 14 nodos de lista para 7 aristas: **2E**, porque cada arista aparece en las dos listas. Espacio total O(V + E).

**Por qué lista y no matriz de adyacencia:** la matriz ocupa V² casillas (3,600 para 60 nodos) aunque la red solo
tiene 101 tramos, y recorrer los vecinos de un nodo cuesta O(V). Con la lista, recorrerlos cuesta O(grado), y la red
vial es dispersa (grado promedio ≈ 3.4).

### 4.2 Casos de borde del grafo

| Caso | Comportamiento |
|---|---|
| Vértice repetido | `DuplicateKeyException` ("…ya existe en el grafo") |
| Arista hacia un vértice inexistente | `ItemNotFoundException` con el vértice faltante |
| Lazo (u = v) | `ArgumentException` ("…consigo mismo") |
| Arista repetida (en cualquier sentido) | `DuplicateKeyException`; `EdgeCount` no cambia |
| Peso 0, negativo, NaN o infinito | `ArgumentOutOfRangeException` (Dijkstra exige pesos positivos) |
| Vértice sin aristas | `GetNeighbors` devuelve un arreglo vacío |
| Argumentos nulos | `ArgumentNullException` con mensaje en español |

## 5. Dijkstra con min-heap propio

### 5.1 Idea y estado por vértice

Para cada vértice alcanzado, `DijkstraShortestPathFinder` guarda un `VertexState`: la **mejor distancia conocida**
(empieza en ∞), su **predecesor** en ese camino y si la distancia ya es **definitiva** (`IsSettled`).

1. El origen entra al heap con distancia 0.
2. Se extrae la entrada de **menor distancia**. Como no hay pesos negativos, ningún camino posterior puede ser más
   corto: su distancia queda **definitiva** (acción `Settle`).
3. Se **relaja** cada arista hacia sus vecinos: si `distancia(actual) + peso < distancia(vecino)`, se actualizan la
   distancia y el predecesor y el vecino entra al heap (acción `Improve`). Si no mejora: `KeepCurrent`. Si el vecino ya
   es definitivo: `SkipSettled`.
4. Se repite hasta vaciar el heap. Los vértices que nunca se fijan son **inalcanzables**.

**Min-heap propio.** Se usa la `BinaryHeapPriorityQueue<T>` de la Fase 3, que entrega primero lo de **mayor**
prioridad. El comparador `NearestFirstComparer` invierte el orden (menor distancia = mayor prioridad) y, en empate,
favorece la entrada más antigua (número de secuencia menor), para que el resultado sea **determinista**.

**Eliminación perezosa (en lugar de decrease-key).** Bajar la prioridad de una entrada que ya está en el heap exigiría
encontrarla primero, O(n) con nuestro heap. En su lugar se inserta una **entrada nueva** con la distancia mejorada y la
vieja se queda. Cuando la vieja sale, su vértice ya es definitivo y se **descarta** (acción `DiscardStale`). Hay como
máximo una entrada por relajación que mejora (≤ 2E), así que el heap mide O(E) y cada operación cuesta
O(log E) = O(log V), porque E ≤ V².

### 5.2 Prueba de escritorio: Dijkstra desde A (valores de verificación)

Notación del heap: `vértice distancia #secuencia`, ordenado de mayor a menor prioridad. La secuencia desempata
distancias iguales. Esta tabla coincide paso por paso con la prueba `VerificationTrace_ActionsAndHeapSizesInOrder`
(acciones y tamaños del heap).

| Paso | Acción | Vértice (dist.) | Vecino: antes → candidata | Heap después del paso | Tam. |
|---|---|---|---|---|---|
| 1 | Extraer y fijar | **A (0)** | — | ∅ | 0 |
| 2 | Mejora | A | B: ∞ → 0+4 = **4** | B4#1 | 1 |
| 3 | Mejora | A | C: ∞ → 0+2 = **2** | C2#2, B4#1 | 2 |
| 4 | Extraer y fijar | **C (2)** | — | B4#1 | 1 |
| 5 | Vecino ya fijo | C | A (fijo en 0) | B4#1 | 1 |
| 6 | Mejora | C | B: 4 → 2+1 = **3** | B3#3, B4#1 | 2 |
| 7 | Mejora | C | D: ∞ → 2+8 = **10** | B3#3, B4#1, D10#4 | 3 |
| 8 | Mejora | C | E: ∞ → 2+10 = **12** | B3#3, B4#1, D10#4, E12#5 | 4 |
| 9 | Extraer y fijar | **B (3)** | — | B4#1, D10#4, E12#5 | 3 |
| 10 | Vecino ya fijo | B | A | (igual) | 3 |
| 11 | Vecino ya fijo | B | C | (igual) | 3 |
| 12 | Mejora | B | D: 10 → 3+5 = **8** | B4#1, D8#6, D10#4, E12#5 | 4 |
| 13 | **Descartar vieja** | B (4) | — (B ya es definitivo con 3) | D8#6, D10#4, E12#5 | 3 |
| 14 | Extraer y fijar | **D (8)** | — | D10#4, E12#5 | 2 |
| 15 | Vecino ya fijo | D | B | (igual) | 2 |
| 16 | Vecino ya fijo | D | C | (igual) | 2 |
| 17 | Mejora | D | E: 12 → 8+2 = **10** | D10#4, E10#7, E12#5 | 3 |
| 18 | **Descartar vieja** | D (10) | — (empata con E10, pero #4 < #7) | E10#7, E12#5 | 2 |
| 19 | Extraer y fijar | **E (10)** | — | E12#5 | 1 |
| 20 | Vecino ya fijo | E | C | (igual) | 1 |
| 21 | Vecino ya fijo | E | D | (igual) | 1 |
| 22 | **Descartar vieja** | E (12) | — | ∅ | 0 |

**Resultado:** A = 0, B = 3, C = 2, D = 8, E = 10 (valores de verificación ✅). Orden en que quedan definitivos: A, C,
B, D, E. **F** nunca entra al heap porque no tiene aristas: queda **inalcanzable**.

Predecesores finales: C ← A, B ← C, D ← B, E ← D.

### 5.3 Prueba de escritorio: reconstrucción recursiva del camino a E

`BuildPath(estado, verticesDespués)`: para escribir el camino hasta un vértice, primero se construye el camino hasta
su predecesor. **Caso base:** el origen (no tiene predecesor). Ahí ya se sabe cuántos vértices tiene el camino
(`verticesDespués + 1`), así que se crea el arreglo del tamaño exacto, sin listas. Al **regresar** de cada llamada,
el vértice se escribe en la casilla `Length − 1 − verticesDespués`.

| Llamada (bajando) | ¿Caso base? | Al regresar escribe | Arreglo |
|---|---|---|---|
| `BuildPath(E, 0)` | no → llama con D | `path[5−1−0] = path[4] = E` | A C B D **E** |
| `BuildPath(D, 1)` | no → llama con B | `path[3] = D` | A C B **D** _ |
| `BuildPath(B, 2)` | no → llama con C | `path[2] = B` | A C **B** _ _ |
| `BuildPath(C, 3)` | no → llama con A | `path[1] = C` | A **C** _ _ _ |
| `BuildPath(A, 4)` | **sí**: crea `new T[4+1]`, `path[0] = A` | — | **A** _ _ _ _ |

Caminos verificados: B = A→C→B, D = A→C→B→D, E = A→C→B→D→E ✅. La recursión usa una llamada por vértice del camino
(O(L) en la pila). La prueba `LongChain_FiveThousandVertices_RecursivePathDoesNotOverflow` reconstruye un camino de
5,000 vértices sin desbordar la pila; en la red real el camino más largo tiene unos cuantos nodos.

### 5.4 Grafos no conexos y destinos inalcanzables

- Un vértice que nunca se alcanza no queda definitivo. Las consultas lo informan **sin excepciones no controladas**:
  `IsReachable` → `false`, `TryGetPath` → `false`. `GetDistance` y `GetPath` lanzan `ItemNotFoundException` con un
  mensaje explícito ("…porque no hay ruta desde 'A' (destino inalcanzable)"), para quien llama sin verificar antes.
- Con dos componentes {A, B} y {X, Y}, desde A solo B es alcanzable, y desde X solo Y
  (`DisconnectedGraph_OnlyTheSourceComponentIsReachable`).
- `RoutingService.PlanRoute` nunca lanza una excepción por inalcanzable: devuelve `RoutePlan.Unreachable(...)` con
  `IsReachable = false`, sin nodos ni tramos y **con la traza completa**, para poder mostrar hasta dónde llegó el
  algoritmo.

## 6. Servicio de rutas

`RoutingService.PlanRoute(origen, destino)`:

1. Busca ambos nodos en la tabla hash por Id (sin distinguir mayúsculas ni espacios). Si no existen, lanza
   `RouteException` ("No se pudo buscar el nodo: no existe el nodo 'DOM-99' en la red.").
2. Construye el grafo con los 60 nodos y los tramos **abiertos**.
3. Ejecuta Dijkstra desde el origen y obtiene la traza.
4. Si hay camino, convierte los Id en nodos y arma la **hoja de ruta** (`RouteLeg`): km de cada tramo (de la tabla
   hash de tramos), km acumulados y minutos acumulados con el **[SUPUESTO]** de 30 km/h.

Ejemplo real (red de ejemplo, semilla 2026): **ALM-00 → DOM-25 = 12.4 km en 2 tramos, ≈ 25 min**.

| N.º | Desde | Hasta | Tipo de destino | Km tramo | Km acum. | Min. acum.* |
|---|---|---|---|---|---|---|
| 1 | ALM-00 | ACO-03 | Centro de acopio | 9.0 | 9.0 | 18 |
| 2 | ACO-03 | DOM-25 | Domicilio | 3.4 | 12.4 | 25 |

\* [SUPUESTO] 30 km/h.

La traza desde ALM-00 tiene **262 pasos**: 60 extracciones y fijaciones + 202 relajaciones (cada nodo fijado relaja
todos sus tramos, y la suma de los grados es 2 × 101 = 202). En esta red, desde ALM-00, **no hay entradas viejas que
descartar**: ninguna distancia mejoró después de que su entrada anterior quedara sin salir. Si se cierran los dos
tramos de DOM-25 (DOM-07–DOM-25 de 2.5 km y DOM-25–ACO-03 de 3.4 km), el plan queda **inalcanzable** y la traza
tiene 257 pasos: 59 fijaciones + 2 × 99 = 198 relajaciones. DOM-25 nunca entra al heap.

## 7. Interfaz: pestaña "Rutas"

![Pestaña Rutas con la ruta ALM-00 → DOM-25](diagramas/fase-5-ui-ruta.png)

| Contenedor (Dock) | Controles | Función |
|---|---|---|
| `pnlRouteControls` (Top, 76) | `lblOrigin`/`cmbOrigin`, `lblDestination`/`cmbDestination`, `btnCalculateRoute`, `btnAnimateTrace`, `btnCancelAnimation`, `lblAnimationSpeed`/`trkAnimationSpeed`, `btnCloseRoad`, `lblSelectedRoad`, `lblRouteSummary` | Selección (RF-15), costo total y minutos (RF-16), "Sin ruta disponible" (RF-18), animación y cierre de tramos |
| `tabRouteDetails` (Right, 460) → `tabRouteSheet` | `dgvRouteSheet` (N.º, Desde, Hasta, Tipo de destino, Km tramo, Km acum., Min. acum.*) | Hoja de ruta del transportista (RF-16) |
| `tabRouteDetails` → `tabDijkstraTrace` | `dgvDijkstraTrace` (#, Acción, Nodo, Dist., Vecino, Peso, Antes, Nueva, Heap) | Traza paso a paso (RF-17); "∞" = aún no alcanzado, "—" = no aplica |
| `tabRouteDetails` → `tabRoadClosures` | `dgvClosedRoads`, `pnlRoadClosureActions` (`btnReopenRoad`, `btnReopenAllRoads`) | Tramos cerrados y reapertura |
| `pnlNetworkMap` (`NetworkMapPanel`, Fill) | Control propio GDI+ | Dibujo de la red y resaltado de la ruta (RF-19) |

**Interacción con el mapa:** clic izquierdo en un nodo = origen; clic derecho = destino; clic sobre un tramo = lo
selecciona (magenta) para "Cerrar tramo seleccionado". Al cerrar o reabrir tramos, la ruta en pantalla **se
recalcula sola** para ver el efecto de inmediato.

**`NetworkMapPanel` (GDI+):** hereda de `Panel` con `DoubleBuffered = true` y `ResizeRedraw = true` (sin parpadeo,
se redibuja al cambiar de tamaño). Escala las coordenadas X/Y de los nodos al área disponible. Colores: almacén
(rojo oscuro), centros (naranja), domicilios (verde), ruta (azul, con los km de cada tramo), tramo cerrado (rojo
punteado), distancia fija durante la animación (morado), nodo actual (anillo dorado) y tramo en relajación (dorado).
La leyenda ocupa una franja reservada abajo para no tapar nodos. Las fuentes se liberan en `Dispose`, y los
`Pen`/`Brush` se crean con `using` en cada dibujo. Si no hay red cargada (por ejemplo, en el diseñador de Visual
Studio), muestra "Sin red cargada".

![Animación de la traza](diagramas/fase-5-ui-animacion.png)

![Destino inalcanzable por tramos cerrados](diagramas/fase-5-ui-inalcanzable.png)

**Animación sin congelar la interfaz:** `AnimateTraceAsync` recorre la traza con `await Task.Delay(retardo, token)`
(de 1,000 ms a 100 ms por paso según `trkAnimationSpeed`) y selecciona la fila del paso en la tabla. **No usa**
`Thread.Sleep` ni `Application.DoEvents`. Durante la animación se desactivan los botones que cambiarían la ruta.
"Cancelar" cancela el `CancellationTokenSource`. `OnFormClosing` también lo cancela, y después de la espera se
revisa `IsDisposed` antes de tocar controles. La captura de `OperationCanceledException` está en su propia función
(`TryPlayTraceAsync`). Se verificó, con la ventana abierta fuera de la pantalla, que al cerrar la ventana a mitad de
la animación no hay excepciones.

## 8. Complejidad temporal y espacial

Notación: V = vértices, E = aristas, L = vértices del camino, c = tramos cerrados.

| Clase | Operación | Tiempo | Espacio adicional |
|---|---|---|---|
| `AdjacencyListGraph` | `AddVertex` | O(1) amortizado (crecimiento al doble) | O(1) amortizado |
| | `AddEdge` | O(grado) por la verificación de arista repetida | O(1): dos nodos de lista |
| | `ContainsVertex` | O(1) promedio | O(1) |
| | `GetNeighbors` | O(grado) | O(grado) |
| | `GetVertices` | O(V) | O(V) |
| | Estructura completa | — | **O(V + E)** |
| `DijkstraShortestPathFinder` | `Compute` | **O((V + E) log V)** | O(V + E): estados, heap de hasta 2E + 1 entradas y traza |
| | `IsReachable`, `GetDistance` | O(1) promedio | O(1) |
| | `GetPath` / `TryGetPath` (recursivo) | O(L) | O(L) de pila y arreglo |
| | `GetTrace` | O(V + E) | O(V + E) |
| `RoutingService` | `PlanRoute` | O((V + E) log V) (incluye construir el grafo, O(V + E)) | O(V + E) |
| | `CloseRoad`, `ReopenRoad`, `IsRoadClosed`, `GetNode` | O(1) promedio | O(1) |
| | `ReopenAllRoads`, `GetClosedRoads` | O(E) | O(c) |
| `NetworkMapPanel` | Dibujar | O(V + E) | O(1) |
| | `ShowNetwork` | O(V·E) (búsqueda lineal de índices; ~12,000 comparaciones) | O(V + E) |

## 9. Matriz de casos de prueba

Resultados de `dotnet test` del 2026-12-03: **221 correctas, 2 omitidas** (los benchmarks de la Fase 4, que se
ejecutan a demanda en Release), **0 con error**. Esta fase agrega 38 casos.

### 9.1 Grafo (`AdjacencyListGraphTests`)

| ID | Prueba | Entrada | Esperado | Obtenido |
|---|---|---|---|---|
| CP-5-01 | `AddEdge_IsUndirected_StoredInBothListsAndCountedOnce` | A–B 4 | B en la lista de A y A en la de B, ambos con peso 4; `EdgeCount` 1 | ✅ Igual al esperado |
| CP-5-02 | `VerificationGraph_CountsAndNeighborsInInsertionOrder` | Grafo de verificación | 6 vértices, 7 aristas; vecinos de C: A 2, B 1, D 8, E 10; F sin vecinos | ✅ Igual al esperado |
| CP-5-03 | `GetVertices_ReturnsCopyInInsertionOrder` | A, B, C; modificar la copia | El grafo no cambia | ✅ Igual al esperado |
| CP-5-04 | `AddVertex_Duplicate_ThrowsDuplicateKeyException` | A dos veces | Excepción "…grafo"; 1 vértice | ✅ Igual al esperado |
| CP-5-05 | `AddEdge_DuplicateInEitherDirection_ThrowsAndKeepsCount` | A–B y luego A–B y B–A | `DuplicateKeyException` en ambos; 1 arista | ✅ Igual al esperado |
| CP-5-06 | `AddEdge_SelfLoop_ThrowsArgumentException` | A–A | "…consigo mismo" | ✅ Igual al esperado |
| CP-5-07..10 | `AddEdge_InvalidWeight_ThrowsArgumentOutOfRange` | Peso 0, −1, NaN, +∞ | `ArgumentOutOfRangeException`; 0 aristas | ✅ Igual al esperado (4 casos) |
| CP-5-11 | `MissingVertex_ThrowsItemNotFoundExceptionNamingIt` | Arista a X; vecinos de Y | `ItemNotFoundException` con 'X' y 'Y' | ✅ Igual al esperado |
| CP-5-12 | `NullArguments_ThrowArgumentNullException` (grafo) | Nulos | `ArgumentNullException` | ✅ Igual al esperado |
| CP-5-13 | `ThousandVertices_GrowsAndKeepsEveryList` | Cadena de 1,000 | 999 aristas; vecinos de V500 = V499, V501 | ✅ Igual al esperado |

### 9.2 Dijkstra (`DijkstraShortestPathFinderTests`)

| ID | Prueba | Entrada | Esperado | Obtenido |
|---|---|---|---|---|
| CP-5-14 | `VerificationValues_DistancesFromA` | Origen A | A=0, B=3, C=2, D=8, E=10 | ✅ Igual al esperado |
| CP-5-15 | `VerificationValues_PathsReconstructedRecursively` | Destinos A, B, D, E | [A]; A→C→B; A→C→B→D; A→C→B→D→E | ✅ Igual al esperado |
| CP-5-16 | `VerificationValues_IsolatedF_IsUnreachableWithExplicitResult` | Destino F | `IsReachable` y `TryGetPath` false; `GetDistance`/`GetPath` lanzan "…'F'…inalcanzable" | ✅ Igual al esperado |
| CP-5-17 | `DisconnectedGraph_OnlyTheSourceComponentIsReachable` | {A,B} y {X,Y} | Desde A: B sí, X e Y no; desde X: X→Y | ✅ Igual al esperado |
| CP-5-18 | `TargetNotInGraph_IsReportedAsUnreachable` | Destino Z | false, sin excepción | ✅ Igual al esperado |
| CP-5-19 | `VerificationTrace_ActionsAndHeapSizesInOrder` | Traza desde A | Las 22 acciones y tamaños del heap de la sección 5.2; orden de fijación A, C, B, D, E | ✅ Igual al esperado |
| CP-5-20 | `VerificationTrace_RelaxationDetails` | Pasos 2, 6 y 13 | A→B ∞→4; C→B 4→3; descarte de B con 4; pasos numerados 1..22 | ✅ Igual al esperado |
| CP-5-21 | `SettleStep_HasNoNeighbor` | Paso 1 | Sin vecino; `Neighbor` lanza `InvalidOperationException`; peso NaN | ✅ Igual al esperado |
| CP-5-22 | `Queries_BeforeCompute_ThrowInvalidOperationException` | Consultas sin `Compute` | `InvalidOperationException` en las 5 consultas | ✅ Igual al esperado |
| CP-5-23 | `Compute_SourceNotInGraph_ThrowsAndKeepsPreviousResult` | Origen Z tras calcular desde A | `ItemNotFoundException` 'Z'; E sigue en 10 | ✅ Igual al esperado |
| CP-5-24 | `NullArguments_ThrowArgumentNullException` (Dijkstra) | Nulos | `ArgumentNullException` | ✅ Igual al esperado |
| CP-5-25 | `Recompute_FromAnotherSource_ReplacesResultAndTrace` | Origen E | A = 10, camino E→D→B→C→A; la traza empieza en E | ✅ Igual al esperado |
| CP-5-26 | `LongChain_FiveThousandVertices_RecursivePathDoesNotOverflow` | Cadena de 5,000 | Camino de 5,000 vértices, distancia 4,999 | ✅ Igual al esperado |
| CP-5-27 | `RandomGraph_MatchesReferenceAndEveryPathIsConsistent` | 200 vértices, ~600 aristas aleatorias (semilla 2026) | Distancias iguales a un Dijkstra O(V²) de referencia; cada camino usa aristas reales y suma su distancia | ✅ Igual al esperado |

### 9.3 Servicio de rutas (`RoutingServiceTests`)

| ID | Prueba | Entrada | Esperado | Obtenido |
|---|---|---|---|---|
| CP-5-28 | `Constructor_IndexesWholeNetworkWithNoClosures` | Escenario | 60 nodos, 101 tramos, 0 cerrados; "  aco-03 " encuentra ACO-03 | ✅ Igual al esperado |
| CP-5-29 | `PlanRoute_FromWarehouse_MatchesIndependentReferenceForEveryNode` | ALM-00 → los 60 nodos | Todos alcanzables; distancia igual a la referencia O(V²) | ✅ Igual al esperado |
| CP-5-30 | `PlanRoute_RouteSheetIsConsistent` | ALM-00 → DOM-25 | Tramos consecutivos; km iguales a los del escenario; acumulados; minutos = km × 2 | ✅ Igual al esperado |
| CP-5-31 | `PlanRoute_SameOriginAndDestination_IsSingleNodeWithZeroKm` | DOM-25 → DOM-25 | 1 nodo, 0 tramos, 0 km, 0 min | ✅ Igual al esperado |
| CP-5-32 | `PlanRoute_IsUndirected_SameDistanceInBothDirections` | Ida y vuelta | Misma distancia | ✅ Igual al esperado |
| CP-5-33 | `CloseAllRoadsOfAddress_GivesExplicitUnreachablePlan_ThenReopenRestoresIt` | Cerrar los tramos de DOM-25 | Plan inalcanzable (sin nodos ni tramos, con traza); `TotalKm` lanza "no hay ruta disponible"; reabrir restaura la ruta | ✅ Igual al esperado |
| CP-5-34 | `CloseRoad_IsClosedInBothDirections` | Cerrar u–v | Cerrado como u–v y v–u; cerrar v–u lanza "ya está cerrado"; reabrir v–u lo abre | ✅ Igual al esperado |
| CP-5-35 | `CloseRoadOnRoute_NewRouteAvoidsItInBothDirectionsAndIsNotShorter` | Cerrar el primer tramo de la ruta | Nueva ruta ≥ la original; ni la ida ni la vuelta usan el tramo | ✅ Igual al esperado |
| CP-5-36 | `UnknownNodesAndRoads_ThrowRouteExceptionWithContext` | DOM-99; ALM-00–DOM-25; reabrir uno abierto | `RouteException` con contexto; 0 cerrados | ✅ Igual al esperado |
| CP-5-37 | `NullArguments_ThrowArgumentNullException` (servicio) | Nulos | `ArgumentNullException` | ✅ Igual al esperado |
| CP-5-38 | `Trace_StartsAtOriginAndSettlesEveryReachableNode` | ALM-00 | Paso 1 = fijar ALM-00 con 0; 60 fijaciones | ✅ Igual al esperado |

### 9.4 Pruebas manuales de la interfaz

| ID | Pasos | Resultado esperado | Obtenido |
|---|---|---|---|
| CP-5-M1 | Abrir la pestaña "Rutas" | Red de 60 nodos dibujada; origen ALM-00 y destino DOM-50 preseleccionados | ✅ (captura de la sección 7) |
| CP-5-M2 | Origen ALM-00, destino DOM-25, "Calcular ruta" | 12.4 km en 2 tramos, ≈ 25 min; ruta azul; hoja de ruta con 2 renglones | ✅ |
| CP-5-M3 | Pestaña "Traza de Dijkstra" | 262 pasos; ∞ en las distancias aún no alcanzadas | ✅ |
| CP-5-M4 | "Animar traza" con velocidad 10 | Avanza fila por fila sin congelar la ventana; "Cancelar" habilitado | ✅ (paso 13 tras 1.5 s) |
| CP-5-M5 | Cerrar la ventana durante la animación | Se cierra sin errores | ✅ (sin excepciones en el hilo de la interfaz) |
| CP-5-M6 | Clic en los tramos DOM-07–DOM-25 y DOM-25–ACO-03, "Cerrar tramo" en cada uno | Tramos rojos punteados; "Sin ruta disponible hacia el destino DOM-25…" | ✅ (captura de la sección 7) |
| CP-5-M7 | "Reabrir todos" | La ruta de 12.4 km vuelve a aparecer | Pendiente de que lo verifiques tú |
| CP-5-M8 | Clic izquierdo y derecho sobre nodos | Cambian el origen y el destino de los combos | Pendiente de que lo verifiques tú |
| CP-5-M9 | Abrir `MainForm.cs` en el diseñador de Visual Studio | Se abre sin errores; el mapa muestra "Sin red cargada" | Pendiente de que lo verifiques tú |

Las capturas M1–M6 se tomaron con una prueba temporal que abrió `MainForm` fuera de la pantalla (después se
eliminó; no forma parte del repositorio).

## 10. Diagramas

- Clases: [`diagramas/fase-5-clases.puml`](diagramas/fase-5-clases.puml) ([PNG](diagramas/fase-5-clases.png))
- Secuencia CU-07/CU-08: [`diagramas/fase-5-secuencia-ruta.puml`](diagramas/fase-5-secuencia-ruta.puml)
  ([PNG](diagramas/fase-5-secuencia-ruta.png))

![Diagrama de clases de la Fase 5](diagramas/fase-5-clases.png)

![Diagrama de secuencia: calcular ruta](diagramas/fase-5-secuencia-ruta.png)

## 11. Decisiones de diseño

1. **Lista de adyacencia con nodos propios y números de vértice:** cada nodo de lista guarda un `int` en lugar del
   vértice, y la tabla hash traduce vértice → número una sola vez.
2. **Eliminación perezosa en el heap:** mantiene O((V + E) log V) sin agregarle decrease-key al heap de la Fase 3, y
   deja visibles en la traza las entradas viejas (paso "Descartar vieja"), lo cual ayuda a explicar el algoritmo.
3. **Desempate por número de secuencia:** misma ruta y misma traza en cada ejecución.
4. **Reconstrucción recursiva que crea el arreglo en el caso base:** sin listas ni inversión del camino.
5. **Inalcanzable = resultado, no error:** `RoutePlan.Unreachable` y `TryGetPath`. Las variantes que lanzan excepción
   existen para quien prefiera ese estilo (excepción preaprobada TryGet).
6. **Grafo reconstruido por cálculo con solo los tramos abiertos:** el cierre en ambos sentidos queda garantizado
   sin agregar `RemoveEdge` y sin estado compartido entre cálculos.
7. **El mapa solo dibuja y avisa clics:** las decisiones (qué ruta, qué tramo cerrar) están en `RoutingService`.

## 12. Trazabilidad

| Requerimiento | Implementación | Pruebas |
|---|---|---|
| RF-15 Ruta más corta | `DijkstraShortestPathFinder.Compute`, `RoutingService.PlanRoute` | CP-5-14, 15, 27, 29 |
| RF-16 Costo total y secuencia | `RoutePlan.TotalKm`, `GetLegs`, `dgvRouteSheet`, `lblRouteSummary` | CP-5-30, 31 |
| RF-17 Traza paso a paso | `GetTrace`, `dgvDijkstraTrace`, animación | CP-5-19, 20, 21, 38, M3, M4 |
| RF-18 Destino inalcanzable | `IsReachable`, `RoutePlan.Unreachable`, cierre de tramos | CP-5-16, 17, 18, 33, M6 |
| RF-19 Dibujo y resaltado | `NetworkMapPanel` | CP-5-M1, M2, M6 |
| Rúbrica: grafo y Dijkstra con min-heap | `AdjacencyListGraph`, `BinaryHeapPriorityQueue` + `NearestFirstComparer` | Sección 9 |
