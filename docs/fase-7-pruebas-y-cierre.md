# Fase 7 — Pruebas, auditoría y cierre

**Proyecto:** PharmacyLogistics · **Materias:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)
**Fecha de la corrida documentada:** 6 de diciembre de 2026

## 1. Objetivo

Esta fase cierra el proyecto. Comprende tres actividades:

1. Auditar todo el código contra las reglas duras de estructura de datos y contra Clean Code, corrigiendo solo lo
   necesario (etapa 7.1).
2. Completar el plan de pruebas con pruebas de integración sobre el escenario real y documentar la matriz de casos
   de prueba con resultados medidos (etapa 7.2, este documento).
3. Verificar que los diagramas UML coincidan con el código final y entregar el README, la estructura del reporte
   técnico y el guion del video (etapa 7.3).

## 2. Plan de pruebas

### 2.1 Niveles de prueba

| Nivel | Qué verifica | Datos que usa | Dónde está | Cuándo se ejecuta |
|---|---|---|---|---|
| Unitaria | Una clase aislada: estructura, algoritmo, regla de dominio o servicio | Datos pequeños construidos en la prueba (los de la sección 7 de las instrucciones) | `PharmacyLogistics.Tests/{DataStructures,Algorithms,Domain,Services,UI}` | En cada `dotnet test` |
| Integración | Varios servicios colaborando en un mismo flujo, como lo hace la interfaz | Escenario real generado con semilla 2026 (60 nodos, 300 medicamentos, 80 pedidos, 8 vehículos) | `PharmacyLogistics.Tests/Integration/EndToEndScenarioTests.cs` (`Trait("Category","Integration")`) | En cada `dotnet test` |
| Benchmark | Tiempos y conteos con 10,000 / 50,000 / 100,000 elementos | Arreglos aleatorios con `new Random(12345)` | `*ReleaseTests.cs` y `ReceptionBufferMemoryTests.cs` (`[BenchmarkFact]`, `Trait("Category","Benchmark")`) | Solo bajo demanda y en Release |
| Manual | Interfaz: diseñador de Visual Studio, pestañas, animación, cancelación, cierre de la ventana | Escenario real | Lista de la sección 8 | Antes de cada entrega |

### 2.2 Herramientas y entorno

- xUnit 2.9.3, xunit.runner.visualstudio 3.1.4 y Microsoft.NET.Test.Sdk 17.14.1 (únicos paquetes autorizados).
- Entorno de la corrida: .NET 10.0.12, x64, Windows 11 (10.0.26300), 16 procesadores lógicos.
- Resultados obtenidos con el registrador TRX de `dotnet test` y resumidos con un script; ningún número de este
  documento se escribió a mano.

### 2.3 Criterios de entrada y de salida

- **Entrada:** la solución compila con `dotnet build` sin errores ni advertencias.
- **Salida:** 0 pruebas con error en la corrida normal; las 3 pruebas de benchmark pasan en Release; los valores de
  la sección 7 de las instrucciones están cubiertos por pruebas con nombre `VerificationValues_*`.
- Si alguna prueba falla, no se hace commit (regla del flujo de trabajo).

### 2.4 Cómo ejecutarlas

```powershell
dotnet build PharmacyLogistics.slnx
dotnet test PharmacyLogistics.slnx                                   # unitarias + integración
dotnet test PharmacyLogistics.Tests --filter "Category=Integration"  # solo integración

# Benchmarks (Release, solos, sin otras compilaciones al mismo tiempo)
$env:PHARMACYLOGISTICS_BENCHMARKS = "1"
dotnet test PharmacyLogistics.Tests -c Release --filter "Category=Benchmark" --logger "console;verbosity=detailed"
```

## 3. Resultados de la corrida

| Corrida | Configuración | Pruebas | Correctas | Con error | Omitidas | Duración |
|---|---|---|---|---|---|---|
| Normal (unitarias + integración) | Debug | 284 | **281** | **0** | 3 (benchmarks, por diseño) | 4 s |
| Benchmarks, corrida preliminar (modo "Mejor eficiencia energética") | Release | 3 | **3** | **0** | 0 | 1 min 27 s |
| Benchmarks, corrida final (5 corridas, modo "Mejor rendimiento") | Release | 15 | **15** | **0** | 0 | 15–19 s por corrida |

`dotnet build`: **0 advertencias, 0 errores**.

## 4. Matriz consolidada de casos de prueba

La fase indica en qué commit se creó la clase de prueba. La duración es la suma de sus pruebas en la corrida.

| Fase | Capa | Clase de prueba | Nivel | Pruebas | Resultado | Duración (ms) |
|---|---|---|---|---|---|---|
| 2 | DataStructures | `DynamicReceptionBufferTests` | Unitaria | 11 | ✅ 11/11 | 48 |
| 2 | DataStructures | `LinkedSequenceTests` | Unitaria | 16 | ✅ 16/16 | 23 |
| 2 | DataStructures | `StaticReceptionBufferTests` | Unitaria | 16 | ✅ 16/16 | 22 |
| 2 | DataStructures | `ReceptionBufferMemoryTests` | Benchmark (Release) | 1 | ✅ 1/1 | 23 |
| 2 | Domain | `DomainValidationTests` | Unitaria | 18 | ✅ 18/18 | 40 |
| 2 | Domain | `MedicineTests` | Unitaria | 5 | ✅ 5/5 | 21 |
| 2 | Domain | `OrderTests` | Unitaria | 9 | ✅ 9/9 | 8 |
| 2 | Domain | `VehicleTests` | Unitaria | 9 | ✅ 9/9 | 31 |
| 2 | Services | `SampleScenarioGeneratorTests` | Unitaria | 11 | ✅ 11/11 | 2,522 |
| 3 | DataStructures | `BinaryHeapPriorityQueueTests` | Unitaria | 12 | ✅ 12/12 | 148 |
| 3 | DataStructures | `LinkedStackTests` | Unitaria | 7 | ✅ 7/7 | 17 |
| 3 | Domain | `OrderDispatchComparerTests` | Unitaria | 4 | ✅ 4/4 | 30 |
| 3 | Services | `DispatchServiceTests` | Unitaria | 18 | ✅ 18/18 | 478 |
| 3 | Services | `OrderDraftTests` | Unitaria | 4 | ✅ 4/4 | 87 |
| 4 | DataStructures | `BinarySearchTreeTests` | Unitaria | 9 | ✅ 9/9 | 4,459 |
| 4 | DataStructures | `ChainedHashTableTests` | Unitaria | 8 | ✅ 8/8 | 36 |
| 4 | DataStructures | `PolynomialStringHashTests` | Unitaria | 4 | ✅ 4/4 | 2 |
| 4 | Services | `MedicineCatalogTests` | Unitaria | 12 | ✅ 12/12 | 1,060 |
| 4 | Services | `SearchBenchmarkTests` | Unitaria | 5 | ✅ 5/5 | 1,228 |
| 4 | Services | `ShipmentTrackingTests` | Unitaria | 8 | ✅ 8/8 | 425 |
| 4 | Services | `SearchBenchmarkReleaseTests` | Benchmark (Release) | 1 | ✅ 1/1 | 87,811 |
| 5 | Algorithms | `DijkstraShortestPathFinderTests` | Unitaria | 15 | ✅ 15/15 | 1,363 |
| 5 | DataStructures | `AdjacencyListGraphTests` | Unitaria | 13 | ✅ 13/13 | 437 |
| 5 | Services | `RoutingServiceTests` | Unitaria | 12 | ✅ 12/12 | 2,433 |
| 6 | Algorithms | `ProportionalFitTests` | Unitaria | 4 | ✅ 4/4 | 110 |
| 6 | Algorithms | `QuickSorterTests` | Unitaria | 14 | ✅ 14/14 | 4,831 |
| 6 | Domain | `PackageComparerTests` | Unitaria | 9 | ✅ 9/9 | 99 |
| 6 | Services | `PackageSortingServiceTests` | Unitaria | 5 | ✅ 5/5 | 243 |
| 6 | Services | `SortBenchmarkTests` | Unitaria | 9 | ✅ 9/9 | 2,543 |
| 6 | UI | `BenchmarkChartsTests` | Unitaria | 5 | ✅ 5/5 | 87 |
| 6 | Services | `SortBenchmarkReleaseTests` | Benchmark (Release) | 1 | ✅ 1/1 | 3,315 |
| 7 | Integration | `EndToEndScenarioTests` | Integración | 9 | ✅ 9/9 | 3,245 |
| | | **Total** | | **284** | **✅ 284/284** | |

Las duraciones de las tres filas de benchmark son las de la corrida preliminar; los tiempos válidos son los de la
corrida final (§9).

Pruebas por fase: Fase 2 = 96, Fase 3 = 45, Fase 4 = 47, Fase 5 = 40, Fase 6 = 47, Fase 7 = 9.

> `ReceptionBufferContractTests` es la clase base abstracta con las pruebas comunes a los dos buffers de recepción;
> sus pruebas se cuentan dentro de `StaticReceptionBufferTests` y `DynamicReceptionBufferTests`.

## 5. Valores de verificación (sección 7 de las instrucciones)

| Estructura | Valor exigido | Prueba que lo verifica | Resultado |
|---|---|---|---|
| Cola de prioridad | (P1 Est. 1), (P2 Exp. 2), (P3 Est. 3), (P4 Exp. 4) → P2, P4, P1, P3 | `BinaryHeapPriorityQueueTests.VerificationValues_EnqueueP1ToP4_DequeuesP2P4P1P3` y `VerificationValues_FloydHeapify_DequeuesP2P4P1P3` | ✅ |
| Cola de prioridad | Extraer de cola vacía lanza excepción | `Dequeue_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage` | ✅ |
| Pila | push 1, 2, 3 → pop 3, 2, 1 | `LinkedStackTests.VerificationValues_Push1_2_3_PopsIn3_2_1` | ✅ |
| Pila | Pop con pila vacía lanza excepción | `Pop_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage` | ✅ |
| Tabla hash | Capacidad 4, 20 claves: Count = 20, todas recuperables, hubo redimensionado | `ChainedHashTableTests.VerificationValues_Capacity4_Insert20_AllRetrievableAndResized` | ✅ |
| Tabla hash | Clave duplicada lanza excepción | `VerificationValues_DuplicateKey_ThrowsDuplicateKeyException` | ✅ |
| Tabla hash | TryGet de clave inexistente devuelve false | `VerificationValues_TryGetMissingKey_ReturnsFalse` | ✅ |
| ABB | 50, 30, 70, 20, 40, 60, 80 → in-order 20…80 | `BinarySearchTreeTests.VerificationValues_Insert_InOrderIsSorted` | ✅ |
| ABB | Eliminar 20, 30, 50 → 40, 60, 70, 80 y raíz 60 | `VerificationValues_RemoveLeafOneChildTwoChildren_RootBecomes60` | ✅ |
| Dijkstra | Desde A: A=0, B=3, C=2, D=8, E=10 | `DijkstraShortestPathFinderTests.VerificationValues_DistancesFromA` | ✅ |
| Dijkstra | B = A→C→B; D = A→C→B→D; E = A→C→B→D→E (reconstrucción recursiva) | `VerificationValues_PathsReconstructedRecursively` | ✅ |
| Dijkstra | F sin aristas: "sin ruta" explícito, sin excepción | `VerificationValues_IsolatedF_IsUnreachableWithExplicitResult` | ✅ |
| QuickSort | [5, 1, 4, 2, 3] → [1, 2, 3, 4, 5] | `QuickSorterTests.VerificationValues_FiveElements_AreSorted` | ✅ |
| QuickSort | Ordenado, inverso, todos iguales y 100,000 elementos sin desbordar la pila | `LargeAlreadySorted_IsNotQuadratic`, `LargeReversed_IsNotQuadratic`, `LargeAllEqual_IsNotQuadratic`, `LargeRandomDistinct_IsSortedQuicklyWithNLogNComparisons` | ✅ |

Ningún valor de la sección 7 se ajustó: todos se verifican tal como están escritos en las instrucciones.

## 6. Pruebas de integración (`EndToEndScenarioTests`)

A diferencia de las unitarias, estas pruebas usan el escenario real (semilla 2026) y combinan varios servicios en
el mismo flujo, igual que la interfaz.

| ID | Prueba | Servicios que combina | Resultado esperado | Resultado |
|---|---|---|---|---|
| IT-01 | `AllServices_ShareTheSameScenarioOfTheRequiredSize` | Generador, catálogo, rutas, despacho | 37 nodos conexos (2 fábricas, 10 almacenes y 25 farmacias); 55 medicamentos (35 ambiente, 15 refrigerados, 5 controlados); 80 paquetes de ejemplo y 8 vehículos. Este test construye un servicio con pedidos de ejemplo; al iniciar la interfaz, la cola queda vacía (§15). | ✅ |
| IT-02 | `NewOrder_WithCatalogMedicine_IsTrackedThroughEveryStage` | Catálogo (tabla hash) → despacho → seguimiento | La guía PL-000081 se rastrea como "en recepción", "en cola" y "despachado"; el vehículo lleva al menos el peso del paquete; la búsqueda ignora mayúsculas | ✅ |
| IT-03 | `DispatchOrder_FollowsPriority_AndMatchesTheUrgencySort` | Cola de prioridad + QuickSort por urgencia | Los 20 primeros despachos salen en orden estricto de prioridad y con la misma urgencia que los 20 primeros paquetes ordenados | ✅ |
| IT-04 | `UndoingEveryOperation_RestoresTheInitialState` | Despacho + pila de auditoría | Registrar, clasificar y despachar 20 (22 operaciones); deshacer todo deja 0 en recepción, 80 en cola, vehículos vacíos y la guía nueva inexistente; deshacer con la pila vacía lanza excepción | ✅ |
| IT-05 | `RegisteredMedicine_CanBeOrdered_AndRemovingItKeepsTheOrder` | Catálogo (ABB + tabla hash) + despacho | Un medicamento nuevo aparece en el in-order y por código; se puede pedir; darlo de baja no altera el pedido ya registrado | ✅ |
| IT-06 | `DispatchedPackage_HasARoute_AndClosingItsRoadsLeavesItUnreachable` | Despacho + rutas (Dijkstra) | Hay ruta del almacén al destino del primer paquete despachado; al cerrar todos sus tramos el resultado es "sin ruta" (sin excepción); al reabrir vuelve la misma distancia | ✅ |
| IT-07 | `EveryNode_IsReachableFromTheWarehouse` | Rutas | Los 37 nodos tienen ruta desde FAB-01 | ✅ |
| IT-08 | `SortBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway` | Motor de benchmark + QuickSort | Todos los resultados verificados; al cancelar tras el 2.º resultado se lanza `OperationCanceledException` y se conservan los 2 ya medidos | ✅ |
| IT-09 | `SearchBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway` | Motor de benchmark + tabla hash + ABB + secuencial | Igual que IT-08, cancelando tras el 4.º resultado | ✅ |
| IT-10 | `ProgramStart_EmptyQueue_PharmacyOrderIsDispatchedAndDelivered` | Registro de pedido de farmacia + despacho + entrega (como arranca la interfaz) | Cola y buffer vacíos con 25 farmacias; un pedido de FAR-25 recibe PED-0081 y PL-000081, se despacha y se entrega (§15.4) | ✅ |

La cancelación se prueba con un `IProgress<T>` de prueba que cancela el token al recibir el reporte indicado, que es
lo mismo que ocurre cuando el usuario pulsa "Cancelar" a mitad del benchmark.

## 7. Casos límite cubiertos

| Caso límite | Prueba | Resultado |
|---|---|---|
| Estructura vacía: pila, cola, buffer | `Pop_Empty_…`, `Dequeue_Empty_…`, `TakeNext_Empty_…`, `TryDequeueAndPeek_Empty_ReportWithoutCorruptingState` | ✅ |
| Buffer estático lleno y vuelta circular | `Receive_WhenFull_ThrowsBufferFullExceptionAndKeepsItems`, `Receive_AfterWrapAround_KeepsFifoOrder` | ✅ |
| Capacidad no positiva | `Constructor_NonPositiveCapacity_ThrowsArgumentOutOfRangeException` (0 y −5) | ✅ |
| Clave duplicada en hash, ABB y grafo | `VerificationValues_DuplicateKey_…`, `Insert_DuplicateKey_ThrowsAndKeepsTree`, `AddVertex_Duplicate_…` | ✅ |
| Todas las claves en una misma cubeta | `Collisions_AllKeysInOneBucket_HeadMiddleAndTailRemovalsWork` | ✅ |
| ABB degenerado (inserción ordenada) sin desbordar la pila | `SortedInsertion_DegeneratesIntoListWithoutStackOverflow` | ✅ |
| Eliminar la raíz hasta vaciar el ABB | `Remove_RootUntilEmpty_LeavesValidEmptyTree` | ✅ |
| Arista inválida: peso 0, −1, ∞, NaN; lazo; duplicada en sentido inverso | `AddEdge_InvalidWeight_…` (4 casos), `AddEdge_SelfLoop_…`, `AddEdge_DuplicateInEitherDirection_…` | ✅ |
| Grafo no conexo y destino fuera del grafo | `DisconnectedGraph_OnlyTheSourceComponentIsReachable`, `TargetNotInGraph_IsReportedAsUnreachable` | ✅ |
| Camino de 5,000 vértices con reconstrucción recursiva | `LongChain_FiveThousandVertices_RecursivePathDoesNotOverflow` | ✅ |
| Origen igual al destino | `PlanRoute_SameOriginAndDestination_IsSingleNodeWithZeroKm` | ✅ |
| Todos los tramos de un domicilio cerrados | `CloseAllRoadsOfAddress_GivesExplicitUnreachablePlan_ThenReopenRestoresIt`, IT-06 | ✅ |
| QuickSort: vacío, un elemento, todos iguales, pocos valores distintos, "órgano de tubos" | `EmptyAndSingleElement_…`, `LargeAllEqual_…`, `LargeFewDistinctValues_…`, `LargeOrganPipe_…` | ✅ |
| Benchmark con un ordenador que pierde o no ordena elementos | `Run_SorterThatLosesElements_IsMarkedAsNotVerified`, `Run_SorterThatDoesNothing_IsMarkedAsNotVerified` | ✅ |
| Vehículo: capacidad excedida, cadena de frío en vehículo estándar, paquete repetido | `Load_OverCapacity_…`, `Load_ColdChainPackageOnStandardVehicle_…`, `Load_SamePackageTwice_…` | ✅ |
| Despacho sin vehículo compatible: el pedido sigue en la cola | `DispatchNext_NoCompatibleVehicle_OrderStaysInQueue`, `DispatchNext_ExceedsCapacity_OrderStaysInQueue` | ✅ |
| Revertir clasificación sin espacio en el buffer (atómico) | `Overflow_UndoClassifyWithoutSpaceInBuffer_ThrowsAndChangesNothing` | ✅ |
| Fecha de caducidad no posterior a la de referencia | `Register_ExpirationNotAfterReferenceDate_ThrowsCatalogException` | ✅ |
| Argumentos nulos en todos los métodos públicos | `NullArguments_ThrowArgumentNullException` (8 clases), `RoutePlanFactories_RejectNullOrEmptyData`, `ShipmentReportFactories_RejectNulls`, `Generators_NullArrays_ThrowArgumentNullException` | ✅ |

## 8. Pruebas manuales de la interfaz

| ID | Prueba | Resultado | Evidencia |
|---|---|---|---|
| PM-01 | `MainForm` abre en el diseñador de Visual Studio después de dividirlo en clases parciales | ✅ | Confirmado por el alumno (6 de diciembre de 2026) |
| PM-02 | Las 4 pestañas funcionan igual que antes de la división | ✅ | Confirmado por el alumno (6 de diciembre de 2026) |
| PM-03 | El programa abre con el escenario cargado, responde y cierra con código 0 | ✅ | Prueba automática de arranque: título "PharmacyLogistics — Logística de farmacias", `Responding = True`, código de salida 0 |
| PM-04 | Cerrar la ventana durante la animación de Dijkstra o durante un benchmark no produce errores | ✅ | Verificado en las fases 5 y 6 (`OnFormClosing` cancela los procesos); el código no cambió en la división |
| PM-05 | Los archivos parciales aparecen agrupados bajo `MainForm.cs` en el Explorador de soluciones | ⚠️ Pendiente de confirmar | No se modificó el `.csproj`; si no aparecen agrupados, se agrega `DependentUpon` con autorización |

## 9. Benchmarks en Release (corrida final)

### 9.1 Condiciones de la medición

Fueron 5 corridas completas y consecutivas de las 3 pruebas de benchmark, compiladas una sola vez en Release, el
6 de diciembre de 2026. Se aseguraron estas condiciones:

- equipo conectado al cargador;
- modo de energía **"Mejor rendimiento"**, verificado con la API de Windows antes y después de cada corrida;
- programa cerrado y sin otras compilaciones.

Cada valor de las tablas es la **mediana de las 5 corridas** (y cada corrida ya reporta la mediana de sus 5
repeticiones). Junto a la mediana se dan el mínimo y el máximo entre corridas. Las 15 ejecuciones de prueba pasaron y
todos los resultados quedaron verificados. Los conteos de comparaciones fueron idénticos en las 5 corridas.

Salida completa: `docs/benchmarks/fase-7-release-5-corridas.txt`.

> **Corrida preliminar descartada como referencia de tiempos.** La corrida del §3 (etapa 7.2) se hizo con Windows
> en el modo de energía "Mejor eficiencia energética". En ese modo, QuickSort aleatorio con n = 100,000 tardó
> 142.8 ms; en la corrida final tardó 8.2 ms, unas 17 veces menos. Además, en aquella corrida algunos tiempos
> *bajaban* al crecer n. Esto muestra cuánto afecta el modo de energía de un procesador híbrido. Los conteos de
> comparaciones de ambas corridas son idénticos, porque no dependen del equipo.

### 9.2 QuickSort (mediana de tres)

| n | Datos | Mediana (ms) | Mín.–máx. entre corridas (ms) | Comparaciones | Comp. / (n log₂ n) | Verificado |
|---|---|---|---|---|---|---|
| 10,000 | Aleatorio | 0.694 | 0.683–0.714 | 170,616 | 1.284 | ✅ |
| 50,000 | Aleatorio | 3.765 | 3.748–3.904 | 1,004,024 | 1.286 | ✅ |
| 100,000 | Aleatorio | 8.236 | 7.988–8.535 | 2,091,039 | 1.259 | ✅ |
| 10,000 | Ordenado | 0.176 | 0.175–0.178 | 148,745 | 1.119 | ✅ |
| 50,000 | Ordenado | 0.877 | 0.864–0.891 | 825,507 | 1.058 | ✅ |
| 100,000 | Ordenado | 1.814 | 1.734–1.838 | 1,751,152 | 1.054 | ✅ |
| 10,000 | Inverso | 0.176 | 0.141–0.183 | 148,746 | 1.119 | ✅ |
| 50,000 | Inverso | 0.899 | 0.894–0.911 | 825,508 | 1.058 | ✅ |
| 100,000 | Inverso | 1.845 | 1.638–1.892 | 1,751,153 | 1.054 | ✅ |

**Crecimiento teórico contra empírico** (cociente entre tamaños consecutivos):

| Datos | 10,000 → 50,000: tiempo | n log n teórico | 50,000 → 100,000: tiempo | n log n teórico |
|---|---|---|---|---|
| Aleatorio | ×5.42 | ×5.87 | ×2.19 | ×2.13 |
| Ordenado | ×4.98 | ×5.87 | ×2.07 | ×2.13 |
| Inverso | ×5.11 | ×5.87 | ×2.05 | ×2.13 |

Ajuste por mínimos cuadrados de t = c·n·log₂ n:
- aleatorio: c = 4.94 ms por millón de n·log₂ n;
- ordenado: c = 1.10;
- inverso: c = 1.12.

La curva ajustada pasa prácticamente por los tres puntos medidos ([Figura: `docs/diagramas/fase-7-grafica-quicksort.png`]).

Con datos aleatorios, QuickSort tarda unas 4.5 veces más que con datos ordenados, aunque solo hace 1.19 veces más
comparaciones. La diferencia está en los intercambios: 423,791 contra 666 con n = 100,000. La complejidad es la
misma O(n log n); cambia la constante.

### 9.3 Búsqueda: tabla hash, ABB y secuencial

Se hicieron 10,000 búsquedas por repetición; la mitad de las claves existen y la mitad no.

| n | Estructura | µs por búsqueda (mediana) | Mín.–máx. entre corridas | Comparaciones promedio | Teórica |
|---|---|---|---|---|---|
| 10,000 | Tabla hash | 0.016 | 0.016–0.019 | 0.92 | O(1) promedio |
| 50,000 | Tabla hash | 0.028 | 0.026–0.033 | 1.03 | O(1) promedio |
| 100,000 | Tabla hash | 0.029 | 0.028–0.032 | 1.04 | O(1) promedio |
| 10,000 | ABB | 0.075 | 0.073–0.078 | 16.52 | O(log n) promedio |
| 50,000 | ABB | 0.128 | 0.120–0.136 | 19.04 | O(log n) promedio |
| 100,000 | ABB | 0.160 | 0.155–0.171 | 19.83 | O(log n) promedio |
| 10,000 | Secuencial | 13.238 | 12.972–16.920 | 7,494.38 | O(n) |
| 50,000 | Secuencial | 66.434 | 65.506–84.268 | 37,454.55 | O(n) |
| 100,000 | Secuencial | 135.904 | 131.772–170.435 | 75,074.28 | O(n) |

Con n = 100,000, la tabla hash fue **4,736 veces** más rápida que la búsqueda secuencial y el ABB **852 veces**
(medianas de los cocientes de las 5 corridas).

**Búsqueda secuencial.** El tiempo creció ×5.02 y ×2.05, y lo teórico para O(n) es ×5 y ×2. El ajuste t = c·n pasa por
los tres puntos ([Figura: `docs/diagramas/fase-7-grafica-busqueda-secuencial.png`]).

**Tabla hash y ABB: los tiempos crecen más que la teoría.** Los conteos sí siguen la teoría:
- en la tabla hash, las comparaciones se mantienen cerca de 1;
- en el ABB crecen ×1.20 de 10,000 a 100,000, y log₂ n crece ×1.25.

Los tiempos, en cambio, crecen ×1.8 (hash) y ×2.1 (ABB). No es ruido de medición: el rango mínimo–máximo entre
corridas es estrecho y la tendencia se repite en las 5. La explicación más probable es la **memoria caché** del
procesador:
- con 10,000 elementos, la tabla y el árbol caben casi completos en la caché;
- con 100,000 ya no caben, y cada salto a un nodo (una referencia a otra parte de la memoria) obliga a leer la
  memoria principal, que es mucho más lenta.

El modelo O() cuenta operaciones, no el costo de cada acceso a memoria; por eso las comparaciones siguen la teoría y
el tiempo no del todo. No se midieron los fallos de caché directamente, así que esta explicación es una
interpretación ([Figura: `docs/diagramas/fase-7-grafica-busqueda-hash-abb.png`]). Aun con este efecto, a partir de
50,000 elementos el tiempo de la tabla hash casi no cambia (×1.04), y ambas estructuras quedan varios órdenes de
magnitud por debajo de la búsqueda secuencial.

### 9.4 Variación entre corridas

En 12 de los 18 puntos, todas las corridas quedaron a menos de 10 % de la mediana. Las excepciones:

- **Búsqueda secuencial:** en los tres tamaños, una corrida tardó entre 25 % y 28 % más que la mediana.
- **Tabla hash:** el máximo quedó 19 %, 18 % y 10 % por encima de la mediana (n = 10,000, 50,000 y 100,000). Con
  tiempos de unas 0.02 µs por búsqueda, cualquier interrupción del sistema pesa mucho en proporción.
- **QuickSort con datos inversos:** el mínimo quedó 20 % (n = 10,000) y 11 % (n = 100,000) por debajo de la mediana.

Por eso se usa la mediana: un valor extremo en una corrida no la mueve.

Ninguna mediana baja al crecer n. Esta corrida, a diferencia de la preliminar, no presenta tiempos anómalos atribuibles
al procesador híbrido.
## 10. Auditoría del código (etapa 7.1)

### 10.1 Reglas duras

| Revisión | Método | Resultado |
|---|---|---|
| Colecciones y métodos prohibidos: `List<`, `Dictionary<`, `HashSet<`, `Queue<`, `Stack<`, `PriorityQueue<`, `SortedSet`, `SortedDictionary`, `LinkedList<`, `Array.Sort`, `Array.BinarySearch`, LINQ, `Thread.Sleep`, `DoEvents` | Búsqueda con expresión regular en todo `PharmacyLogistics/` (excepto `bin/` y `obj/`) | ✅ 0 coincidencias. Los `ToArray()` encontrados son métodos de las estructuras propias y no hay `using System.Linq`. |
| `string.GetHashCode` como función hash | Búsqueda de `.GetHashCode(` | ✅ La única ocurrencia es un `IEqualityComparer` del benchmark que delega en `PolynomialStringHash` |
| Fugas de memoria | Revisión de `Pen`, `Brush`, `Font`, `CancellationTokenSource`, eventos y campos estáticos | ✅ Todos los recursos GDI+ usan `using`; los paneles liberan sus fuentes en `Dispose`; los `CancellationTokenSource` se crean con `using`; los eventos del mapa se conectan en el Designer y viven lo mismo que el formulario; no hay campos estáticos modificables |
| Liberación de nodos | Revisión de las eliminaciones en pila, cola, hash, ABB y secuencia enlazada | ✅ Al eliminar, las referencias del nodo retirado y la casilla del arreglo se ponen en `null`/`default` |

### 10.2 Clean Code

| Regla | Antes de la auditoría | Corrección | Después |
|---|---|---|---|
| Funciones de máximo 20 líneas, 2 niveles de indentación y 3 argumentos | 5 funciones de producción y 10 de pruebas fuera de regla. La revisión de la fase 6 tenía un error en el script (filtraba la salida ya formateada) y no las detectó. | Se extrajeron funciones (`CreateChart`, `CollectConstructionGarbage`, `TryPlayTraceAsync`, funciones auxiliares de pruebas) y se agruparon datos en objetos (`ChartLabels`, `ReferenceCase`) | ✅ 0 fuera de regla en 461 miembros de producción y 325 de pruebas |
| Ningún método acepta `null` sin validar | 18 métodos públicos: 12 fallaban con `NullReferenceException` y 6 aceptaban el nulo sin avisar | `ArgumentNullException` con mensaje en español; 3 pruebas nuevas | ✅ |
| Palabra vacía "Data" | `DataExtent`, `Run_SortedData_…` | `ValueExtent`, `Run_SortedInput_…` | ✅ (`SortDataKind` se aprobó en la fase 6) |
| Líneas de máximo 120 caracteres | 7 líneas largas, creadas durante la propia auditoría | Se dividieron | ✅ |
| Documentación XML en español con O() | 32 miembros públicos sin `///` | Se agregaron | ✅ |

### 10.3 División de `MainForm` en clases parciales

`MainForm.cs` (504 líneas de código) se dividió en `MainForm.cs` (lo común: campos, constructor y cierre) y un
archivo por pestaña: `MainForm.Dispatch.cs`, `MainForm.Catalog.cs`, `MainForm.Routing.cs` y
`MainForm.Benchmarks.cs`. Solo se movió código; se comprobó línea por línea que no se perdió ni cambió ninguna.

**Alcance de este cambio (alerta de Clean Code).** Las clases parciales organizan el código por pestaña, pero
**siguen siendo una sola clase** repartida en varios archivos: el formulario conserva todas sus responsabilidades de
interfaz, así que este cambio no cumple por sí mismo el principio de responsabilidad única. Lo que mantiene al
formulario delgado es que la lógica vive en los servicios (`DispatchService`, `MedicineCatalog`, `RoutingService`,
`PackageSortingService`, `SortBenchmark`, `SearchBenchmark`) y los manejadores de eventos solo los invocan y muestran
el resultado. La alternativa que sí separaría responsabilidades es un `UserControl` por pestaña; no se usó para no
arriesgar regresiones en el diseñador y en las cuatro pestañas antes de la entrega.

## 11. Conclusión de las etapas 7.1 y 7.2

Las 284 pruebas pasan: 272 unitarias, 9 de integración y 3 de benchmark en Release. Los 14 valores de verificación
de las instrucciones están cubiertos por pruebas con nombre explícito. La auditoría encontró y corrigió problemas
reales (funciones largas, métodos que no validaban `null`, documentación faltante).

## 12. Verificación de los diagramas UML contra el código final (etapa 7.3)

Cada `.puml` de `docs/diagramas/` se comparó con el código mediante un script que revisa, para los diagramas de
clases, que exista cada tipo y cada miembro con el mismo número de parámetros y la misma visibilidad, y para los de
secuencia, que existan los participantes y cada método invocado. Las relaciones entre capas del diagrama de
arquitectura se obtuvieron de las directivas `using` reales de cada carpeta.

| Diagrama | Diferencia encontrada | Corrección |
|---|---|---|
| `fase-3-clases` | `DispatchService.packages : LinkedSequence<Package>` ya no existe: en la Fase 4 se sustituyó por dos tablas hash | `packagesByTracking` y `packagesByOrderId : IHashTable<string, Package>` |
| `fase-5-clases` | `TryPlayTraceAsync(trace, token) : Task<bool>` cambió en la etapa 7.1 | `TryPlayTraceAsync(plan : RoutePlan, token) : Task<string>` |
| `fase-6-clases` | `RunOnce(workload, dataKind, buffer)` tiene ahora 2 parámetros | `RunOnce(workload, dataKind)` |
| `fase-6-clases` | `SortWorkload.CopyTo(dataKind, buffer)` se sustituyó en la etapa 7.1 | `- buffer : int[]`, `+ PrepareCopy(dataKind) : int[]`, `MatchesSorted(result)`; `MainForm` marcado `<<partial>>` |
| `fase-6-secuencia-benchmark` | Mensaje `CopyTo(buffer)` | `buffer = workload.PrepareCopy(dataKind)` |

Después de corregir, el script solo reporta 7 avisos que no son diferencias: participantes de secuencia con nombre
de instancia (`"pending : BinaryHeapPriorityQueue<Order>" as Pending`) o con salto de línea en el título, y las
propiedades de `HeapEntry`, que es un `record struct` posicional (sus propiedades se declaran entre paréntesis).
Se exportaron de nuevo los PNG modificados y se agregó `fase-7-arquitectura-final.puml/.png`.

## 13. Lista de aceptación final (sección 14 de las instrucciones)

| # | Criterio | Estado | Evidencia |
|---|---|---|---|
| 1 | Compila sin errores ni advertencias relevantes y todas las pruebas pasan | ✅ | Tras los cambios del 10 de diciembre: `dotnet test`: 329 correctas, 0 errores y 3 benchmarks omitidos por diseño (§15.4) |
| 2 | Búsqueda global sin colecciones ni métodos prohibidos en producción | ✅ | §10.1: 0 coincidencias |
| 3 | Todos los valores de la sección 7 se cumplen | ✅ | §5: 14 de 14, cada uno con su prueba `VerificationValues_*` |
| 4 | Red de 37 nodos (2 fábricas, 10 almacenes y 25 farmacias), 55 medicamentos y cola de despacho vacía al abrir el programa | ✅ | Cambio del profesor del 9 de diciembre (§15.1); pruebas del generador y `EndToEndScenarioTests` (§15.4); el constructor genera el escenario |
| 5 | El despacho respeta prioridades; la pila permite revertir operaciones | ✅ | `VerificationValues_EnqueueP1ToP4_DequeuesP2P4P1P3`, `SampleScenario_All80OrdersDispatchInPriorityOrder`, IT-03, IT-04 |
| 6 | La búsqueda por guía/medicamento funciona y supera a la secuencial en el benchmark | ✅ | IT-02, `MedicineCatalogTests`; §9.3: con 100,000, la tabla hash fue 4,736 veces y el ABB 852 veces más rápidos que la búsqueda secuencial (1.04 y 19.83 comparaciones contra 75,074) |
| 7 | Dijkstra muestra ruta, costo y traza paso a paso; el destino inalcanzable se maneja sin errores | ✅ | `VerificationValues_*` de Dijkstra, IT-06, capturas `fase-5-ui-*.png` |
| 8 | QuickSort ordena por peso, código postal y urgencia; el benchmark corre con 10,000/50,000/100,000 y se cancela sin congelar la interfaz | ✅ | `PackageSortingServiceTests` (3 criterios), §9.2, IT-08, IT-09; prueba manual de la Fase 6 |
| 9 | Los formularios abren en el diseñador de Visual Studio | ✅ | PM-01, confirmado por el alumno después de dividir `MainForm` |
| 10 | Los UML coinciden con el código; /docs, README y tags `fase-1` a `fase-7` completos | ⚠️ | La auditoría UML de §12 antecede a los cambios del 9 de diciembre; §14.4 registra capturas y exportaciones pendientes. En la revisión actual no hay tags `fase-0` a `fase-7` publicados en el remoto. |

## 14. Ajustes posteriores al cierre (estado histórico al 6 de diciembre de 2026)

Después de cerrar la Fase 7 se pidieron cuatro cambios para que la demostración sea más clara. Esta sección conserva
el estado de ese ajuste histórico; los cambios posteriores del 9 de diciembre y el estado actual del escenario se
documentan en §15. El checklist vigente está en §13.

### 14.1 Cambios

| Pestaña | Antes | Ahora | Dónde está el cambio |
|---|---|---|---|
| Pedidos y Despacho | 50 clientes (uno por domicilio); la cola arrancaba con 80 pedidos | 15 clientes repartidos entre los 12 domicilios (varios pueden compartir domicilio); la cola arranca **vacía**; se pueden **agregar clientes** con nombre y domicilio | `CustomerOrderGenerator.CustomerCount`, `DispatchService.CreateWithEmptyQueue`, `CustomerRegistry` (nuevo), grupo `grpNewCustomer` en `MainForm.Designer.cs`, `MainForm.AddCustomer` |
| Catálogo y Búsqueda | 300 medicamentos: cada nombre genérico × varias presentaciones "caja con N" | 55 medicamentos, uno por nombre genérico: 35 ambiente, 15 refrigerados y 5 controlados | `MedicineCatalogGenerator` (se quitó `PackSizes`) |
| Rutas | 60 nodos: almacén, 9 centros de acopio (`ACO-01..09`) y 50 domicilios | 17 nodos: almacén, 4 **distribuidoras** (`DIS-01..04`) y 12 domicilios; 28 tramos | `LogisticsNetworkGenerator`, `DisplayText`, leyenda de `NetworkMapPanel` |

**Decisiones de diseño**

- **Los 80 pedidos de ejemplo se conservan en memoria**, pero solo alimentan la pestaña de Ordenamiento (ordenar
  paquetes por peso, código postal o urgencia). Se descartó guardarlos en un archivo porque las reglas del proyecto
  exigen datos solo en memoria. Los benchmarks no dependen de ellos: generan sus propios arreglos con semilla 12345.
- **La numeración continúa después del escenario**: el primer pedido registrado es PED-0081 con la guía PL-000081,
  para que ninguna guía del despacho coincida con las de la pestaña de Ordenamiento.
- **El alta de clientes no entra en la pila de auditoría**: la pila sigue registrando solo operaciones de despacho
  (registrar, clasificar, despachar).
- **"Distribuidora" es solo el texto visible**: en el código el tipo sigue siendo `NodeType.CollectionCenter`, para
  no renombrar en cascada clases, pruebas y diagramas.
- `DistributionNode.SelectByType` filtra nodos por tipo; lo usan el generador de clientes y `CustomerRegistry`, así
  la lógica no se duplica.

### 14.2 Valores nuevos medidos

| Dato | Valor |
|---|---|
| Nodos / tramos de la red | 17 / 28 |
| Distancia más larga desde ALM-00 | 15.7 km (DOM-05) |
| Altura del ABB con los 55 medicamentos barajados | 13 (`SampleCatalog_Has55InAlphabeticalOrderAndShallowTree`) |
| Cubetas de la tabla hash del catálogo | 135 |

### 14.3 Pruebas

Se agregaron 7 pruebas y se ajustaron las que dependían de las cifras anteriores (60 → 17 nodos, 300 → 55
medicamentos, 50 → 15 clientes, `ACO-03` → `DIS-03`, `DOM-25` → `DOM-07`, `MED-0301` → `MED-0056`).

| Prueba nueva | Qué comprueba |
|---|---|
| `CustomerRegistryTests` (4 pruebas) | Carga los clientes y solo los domicilios de entrega; ids consecutivos y domicilio compartido; rechaza nombre vacío, domicilio nulo, el almacén o un domicilio ajeno a la red sin gastar id; escenario nulo |
| `DispatchServiceTests.CreateWithEmptyQueue_StartsEmpty_AndContinuesNumberingAfterScenario` | Cola vacía, la guía del escenario no existe en el despacho y el primer pedido nuevo continúa la numeración |
| `SampleScenarioGeneratorTests.Network_DistributorsAreNamedDistribuidora` | Ids `DIS-` y nombres "Distribuidora N" |
| IT-10 `ProgramStart_EmptyQueue_NewCustomerOrderIsDispatched` | Flujo completo como arranca la interfaz |

Resultado (`dotnet build` y `dotnet test` en Release, porque el ejecutable de Debug estaba abierto): **0 advertencias,
0 errores; 288 correctas, 0 con error, 3 benchmarks omitidos por diseño (291 en total)**.

### 14.4 Pendiente

- Volver a exportar a PNG los diagramas modificados (`fase-2-clases`, `fase-3-clases` y `fase-7-arquitectura-final`).
  Los `.puml` ya están actualizados.
- Las capturas de la interfaz de las fases 5 y 6 (`fase-5-ui-*.png`, `fase-6-ui-*.png`) muestran la red y el
  catálogo anteriores.

## 15. Cambios solicitados por el profesor (9 de diciembre de 2026)

Los cambios se hicieron en una sola entrega, sin fases, y se registraron en un único commit
("Se modificaron errores y se agregaron funciones").

### 15.1 Resumen de los cambios

| # | Cambio | Clases principales |
|---|---|---|
| 1 | Importación de pedidos desde JSON al buffer de recepción, con rechazo total si no caben y rechazo por línea en guías repetidas o datos inválidos. Archivo de ejemplo `datos/pedidos.json` (10 pedidos válidos; una segunda importación los rechaza porque las guías ya existen). | `OrderImportService`, `OrderFileParser`, `ParsedOrderFile`, `OrderImportFile`, `OrderImportRecord`, `OrderLineImportRecord`, `OrderImportResult`, `ImportRejection`, `ImportOrdersOperation` |
| 2 | Métodos genéricos `Load<T>` ("Cargar") y `Save<T>` ("Guardar") con `System.Text.Json`; errores en español para archivo inexistente y JSON mal formado. Exportación de despachados. | `IJsonFileStore`, `JsonFileStore`, `JsonFileException`, `ShipmentExporter`, `DispatchedShipmentRecord` |
| 3 | Estados: medicamento Disponible/Agotado; paquete En almacén/En camino/Entregado; botón "Marcar como entregado" (reversible). | `MedicineStatus`, `ShipmentStatus`, `DispatchRecord`, `ShipmentReport`, `DeliverOrderOperation` |
| 4 | Estado y ubicación del vehículo (Disponible/En ruta; "En almacén" o "En camino a [farmacia]"); solo se asignan pedidos a vehículos disponibles; etiqueta "Vehículos disponibles: N de M". | `VehicleStatus`, `Vehicle.Status`, `Vehicle.TryGetDestination`, `dgvFleet`, `lblAvailableVehicles` |
| 5 | Red Fábrica → Almacén → Farmacia: 2 fábricas, 10 almacenes (5 por fábrica) y 25 farmacias en 5 zonas de Monterrey (C.P. 64000–64999). Se eliminó el concepto de cliente: los pedidos los hacen las farmacias. | `NodeType`, `LogisticsNetworkGenerator`, `PharmacyOrderGenerator`, `Order.Pharmacy` |
| 6 | Surtido FEFO: primero el lote que caduca antes, nunca uno caducado; sin existencia suficiente, el pedido manual se rechaza completo y en la importación solo esa línea. | `IStockAllocator`, `FefoStockAllocator`, `BatchWithdrawal`, `Batch.Withdraw/Restore`, `Medicine.GetBatchesInFefoOrder` |
| 7 | Reversiones: el registro y la importación devuelven la existencia a sus lotes; el despacho devuelve el vehículo a Disponible; la entrega vuelve a En camino/En ruta. | `RegisterOrderOperation`, `ImportOrdersOperation`, `DispatchOrderOperation`, `DeliverOrderOperation`, `NumberingState` |

Los valores de verificación de la sección 7 no cambiaron: sus pruebas usan grafos y datos pequeños propios.

### 15.2 Decisiones de diseño

- **El estado del vehículo se deduce de su carga** (un pedido por viaje, RN-09): vacío = Disponible, con un paquete
  = En ruta. No hay un campo que pueda quedar desincronizado al revertir operaciones.
- **El estado del paquete se deduce de dónde está**: buffer o cola = En almacén; despachado = En camino o Entregado
  según su `DispatchRecord`.
- **La importación es una sola operación de la pila**, con una copia de la numeración (`NumberingState`) para que
  revertirla devuelva los ids, las guías y la existencia exactamente como estaban.
- **Las guías duplicadas se detectan en dos lugares**: dentro del archivo, en `OrderFileParser` (tabla hash propia
  de guías vistas); contra las ya registradas, en `DispatchService`. El registro manual salta las guías que ya
  ocupó una importación.
- **Capacidad del buffer**: el programa usa el buffer dinámico (sin límite), como se decidió; la regla de rechazo
  total existe (`CanReceive`) y se demuestra en las pruebas con el buffer estático.
- **Fecha de surtido**: la fecha de referencia fija del escenario (20/11/2026), para que FEFO sea reproducible.

### 15.3 Ejecución del benchmark (sin paralelismo)

El benchmark corre en segundo plano con `Task.Run` para que la interfaz no se congele, pero las mediciones son
secuenciales: un solo hilo mide un algoritmo a la vez, con calentamiento previo, y reporta el avance con
`IProgress<T>`. El botón "Cancelar" usa un `CancellationToken` que se revisa entre mediciones.

### 15.4 Matriz de pruebas de los cambios

| Clase de prueba | Casos | Qué verifica |
|---|---|---|
| `OrderImportServiceTests` | 11 | Archivo válido al buffer; guía repetida en el archivo; guía ya registrada; más pedidos que la capacidad (rechazo total) y capacidad exacta; existencia insuficiente solo en esa línea; datos inválidos (farmacia, medicamento, nivel, guía vacía, cantidad 0) en orden de línea; revertir la importación; guía siguiente libre; archivo sin "pedidos"; colaboradores nulos |
| `JsonFileStoreTests` | 5 | Ida y vuelta de cualquier tipo; archivo inexistente; JSON mal formado con número de línea; contenido "null"; ruta vacía o contenido nulo |
| `FefoStockAllocatorTests` | 7 | Caducidad más próxima primero; lotes caducados nunca se usan; existencia insuficiente sin cambios; renglones repetidos se suman (atómico); devolución a los lotes; orden FEFO; nulos |
| `DeliveryAndVehicleStatusTests` | 11 | Despacho → En ruta hacia la farmacia; sin vehículos disponibles el pedido sigue en la cola; entrega → Entregado y vehículo Disponible; entrega repetida o no despachada; revertir entrega y despacho; ciclo completo LIFO; revertir registro devuelve existencia; pedido manual sin existencia rechazado completo; nodo que no es farmacia; exportación |
| `EndToEndScenarioTests` | 1 | `datos/pedidos.json`: 10 aceptados; el pedido refrigerado se convierte en Express; la segunda importación rechaza las 10 guías duplicadas |
| Actualizadas | — | Generador (37 nodos, 2/10/25, C.P. de Monterrey, zonas, jerarquía, lotes caducados), rutas, vehículo (un pedido por viaje), validaciones de dominio, seguimiento con los estados nuevos, integración con entregas |

Resultado: 329 pruebas correctas (3 de benchmark omitidas en la corrida normal), 0 errores, 0 advertencias.
