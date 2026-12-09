# Fase 2 — Arquitectura y TDAs

**Proyecto:** PharmacyLogistics · **Materias:** Estructura de Datos (AED-1026) · Ingeniería de Software (IFE-1015)

> **Nota (ajustes posteriores al cierre):** las cifras del escenario de ejemplo de este documento corresponden a la fase en que se escribió. El escenario actual tiene 17 nodos (almacén, 4 distribuidoras y 12 domicilios), 55 medicamentos y 15 clientes, y la cola de despacho arranca vacía. Ver [Fase 7, §14](fase-7-pruebas-y-cierre.md).

## Índice

1. [Objetivo](#1-objetivo)
2. [Arquitectura por capas](#2-arquitectura-por-capas)
3. [Estructura original del proyecto](#3-estructura-original-del-proyecto)
4. [Especificación de los TDA](#4-especificación-de-los-tda)
5. [Modelo de dominio con memoria dinámica](#5-modelo-de-dominio-con-memoria-dinámica)
6. [Criterio de prioridades de despacho](#6-criterio-de-prioridades-de-despacho)
7. [Reglas de negocio](#7-reglas-de-negocio)
8. [Buffers de recepción: estático vs dinámico](#8-buffers-de-recepción-estático-vs-dinámico)
9. [Generador del escenario de ejemplo](#9-generador-del-escenario-de-ejemplo)
10. [Formulario principal](#10-formulario-principal)
11. [Pruebas unitarias](#11-pruebas-unitarias)
12. [Decisiones de diseño y Clean Code](#12-decisiones-de-diseño-y-clean-code)

---

## 1. Objetivo

Definir la arquitectura del sistema y los Tipos de Dato Abstracto (TDA) que se implementarán en las fases 3 a 6;
construir las entidades del dominio con memoria dinámica, los buffers de recepción estático y dinámico, el generador
determinista del escenario de ejemplo y el formulario principal con sus cuatro pestañas.

## 2. Arquitectura por capas

| Capa | Carpeta / namespace | Responsabilidad | Puede depender de |
|---|---|---|---|
| Interfaz | raíz (`MainForm`) y `UI/` (desde la Fase 5) | Mostrar información y recibir acciones; los manejadores solo invocan servicios | Services |
| Servicios | `Services/` · `PharmacyLogistics.Services` | Casos de uso, generador del escenario y, después, despacho, búsqueda, ruteo y benchmarks | Domain, DataStructures, Algorithms |
| Dominio | `Domain/` · `PharmacyLogistics.Domain` | Entidades y reglas de negocio | DataStructures |
| Estructuras de datos | `DataStructures/` · `PharmacyLogistics.DataStructures` | TDA genéricos implementados desde cero | — (independiente) |
| Algoritmos | `Algorithms/` · `PharmacyLogistics.Algorithms` | Ordenamiento y caminos mínimos genéricos | DataStructures |

**Regla de dependencias:** las dependencias apuntan siempre hacia las capas genéricas:
UI → Services → Domain → DataStructures, y Services → Algorithms → DataStructures. **DataStructures y Algorithms
son genéricas e independientes de Domain**: no conocen medicamentos, pedidos ni nodos, solo tipos `T`.
El dominio usa `LinkedSequence<T>` para guardar sus colecciones (memoria dinámica).

**Verificación:** una búsqueda de `Domain` y `Services` dentro de `DataStructures/` y `Algorithms/` da
**0 coincidencias**.

Diagrama (fuente: [`diagramas/fase-2-arquitectura.puml`](diagramas/fase-2-arquitectura.puml)):

```plantuml
@startuml
skinparam componentStyle rectangle
[UI (MainForm)] as UI
[Services] as Services
[Domain] as Domain
[DataStructures (genérico)] as DataStructures
[Algorithms (genérico)] as Algorithms
UI --> Services
Services --> Domain
Services --> DataStructures
Services ..> Algorithms : fases 5 y 6
Domain --> DataStructures : LinkedSequence
Algorithms --> DataStructures : IWeightedGraph
@enduml
```

El diagrama de clases completo, con los nombres exactos del código, está en
[`diagramas/fase-2-clases.puml`](diagramas/fase-2-clases.puml).

## 3. Estructura original del proyecto

Al cerrar esta fase, la siguiente estructura queda aprobada como **estructura original** (CLAUDE.md §4). Las fases
posteriores agregan archivos dentro de estas carpetas; la carpeta `UI/` se crea en la Fase 5 con el primer control
GDI+, sin archivos de relleno.

```
PharmacyLogistics/                          (repositorio)
├─ PharmacyLogistics.slnx
├─ README.md, CLAUDE.md, .gitignore, .gitattributes
├─ docs/
│  ├─ fase-0-preparacion.md
│  ├─ fase-1-ingenieria-informatica.md
│  ├─ fase-2-arquitectura-y-tdas.md
│  └─ diagramas/  fase-2-arquitectura.puml, fase-2-clases.puml
├─ PharmacyLogistics/                       (WinForms, net10.0-windows)
│  ├─ Program.cs
│  ├─ MainForm.cs / MainForm.Designer.cs / MainForm.resx
│  ├─ Domain/          Batch, Medicine, Customer, DistributionNode, RoadEdge, OrderLine, Order, Package,
│  │                   Vehicle, StorageType, ServiceLevel, DispatchPriority, NodeType, DomainRules,
│  │                   DomainValidationException, CapacityExceededException
│  ├─ DataStructures/  ISequence, LinkedSequence, IReceptionBuffer, StaticReceptionBuffer,
│  │                   DynamicReceptionBuffer, IPriorityQueue, IStack, IHashFunction, IHashTable,
│  │                   ISearchTree, IWeightedGraph, WeightedNeighbor, ItemNotFoundException,
│  │                   EmptyStructureException, DuplicateKeyException, BufferFullException
│  ├─ Algorithms/      ISorter, SortStatistics, IShortestPathFinder
│  └─ Services/        SampleScenarioGenerator, SampleScenario, LogisticsNetworkGenerator,
│                      MedicineCatalogGenerator, CustomerOrderGenerator, FleetGenerator
└─ PharmacyLogistics.Tests/                 (xUnit)
   ├─ BenchmarkFactAttribute.cs
   ├─ DataStructures/  LinkedSequenceTests, ReceptionBufferContractTests, StaticReceptionBufferTests,
   │                   DynamicReceptionBufferTests, ReceptionBufferMemoryTests
   ├─ Domain/          TestEntities, OrderTests, MedicineTests, VehicleTests, DomainValidationTests
   └─ Services/        SampleScenarioGeneratorTests, ConnectedComponents
```

## 4. Especificación de los TDA

Cada TDA se define por su **contrato** (interfaz C# en `DataStructures/` o `Algorithms/`), independiente de su
implementación. Ninguno admite elementos o claves nulos (`ArgumentNullException` con mensaje en español).

### 4.1 Secuencia — `ISequence<T>` (implementada: `LinkedSequence<T>`)

- **Dominio:** sucesión finita ⟨e₁, …, eₙ⟩ de elementos de `T`, con n ≥ 0, que conserva el orden de inserción.
- **Operaciones:**

| Operación | Precondición | Postcondición | Tiempo | Espacio |
|---|---|---|---|---|
| `Add(x)` | x ≠ nulo | ⟨e₁, …, eₙ, x⟩ | O(1) | O(1) |
| `Remove(x)` / `TryRemove(x)` | x ≠ nulo | se quita la primera aparición; si no existe, `ItemNotFoundException` / `false` | O(n) | O(1) |
| `Contains(x)` | x ≠ nulo | verdadero si alguna eᵢ = x | O(n) | O(1) |
| `Find(p)` / `TryFind(p, out x)` | p ≠ nulo | primera eᵢ que cumple p; si no hay, `ItemNotFoundException` / `false` | O(n) | O(1) |
| `ToArray()` | — | arreglo nuevo con ⟨e₁, …, eₙ⟩ | O(n) | O(n) |
| `Clear()` | — | ⟨⟩, referencias liberadas | O(n) | O(1) |

- **Axiomas:** `Count(Add(s, x)) = Count(s) + 1`; `ToArray(Add(s, x))` termina en x; `Contains(Add(s, x), x) = true`;
  `Remove(⟨⟩, x)` lanza `ItemNotFoundException`.
- **Invariantes de `LinkedSequence`:** vacía ⇔ `head = tail = null` ⇔ `Count = 0`; si no está vacía, recorrer desde
  `head` visita exactamente `Count` nodos y termina en `tail`, con `tail.Next = null`.
- **Memoria:** un nodo por elemento creado en el heap; al eliminarlo se anulan sus referencias (`Release`).

### 4.2 Buffer de recepción — `IReceptionBuffer<T>` (implementados: estático y dinámico)

- **Dominio:** fila FIFO ⟨e₁, …, eₙ⟩; e₁ es el más antiguo.
- **Operaciones:** `Receive(x)` agrega al final (O(1); el estático lanza `BufferFullException` si está lleno);
  `TakeNext()` / `TryTakeNext` retira e₁ (O(1); `EmptyStructureException` / `false` si está vacío); `Count`,
  `IsEmpty`, `IsFull`.
- **Axiomas:** `TakeNext(Receive(⟨⟩, x)) = x`; si s no está vacía, `TakeNext(Receive(s, x)) = TakeNext(s)` (FIFO).
- Detalle de memoria en el apartado 8.

### 4.3 Cola de prioridad — `IPriorityQueue<T>` (Fase 3: heap binario)

- **Dominio:** multiconjunto de elementos ordenado por un `IComparer<T>`.
- **Operaciones:** `Enqueue` O(log n); `Dequeue` / `TryDequeue` O(log n), entrega el de mayor prioridad;
  `Peek` O(1); `EmptyStructureException` si está vacía.
- **Axioma:** `Dequeue` devuelve un elemento x tal que ningún otro elemento tiene mayor prioridad que x.
- **Uso:** despacho por `DispatchPriority` y desempate por `ArrivalSequence` (apartado 6).

### 4.4 Pila — `IStack<T>` (Fase 3: pila enlazada)

- **Dominio:** sucesión LIFO.
- **Operaciones:** `Push`, `Pop` / `TryPop`, `Peek`, todas O(1); `EmptyStructureException` si está vacía.
- **Axiomas:** `Pop(Push(s, x)) = x` y la pila resultante es s; `Pop(⟨⟩)` lanza `EmptyStructureException`.
- **Uso:** bitácora de auditoría y reversión de operaciones.

### 4.5 Tabla hash — `IHashTable<TKey, TValue>` con `IHashFunction<TKey>` (Fase 4)

- **Dominio:** función parcial de claves únicas a valores.
- **Operaciones:** `Add` (`DuplicateKeyException` si la clave existe), `Get` (`ItemNotFoundException`), `TryGet`,
  `ContainsKey`, `Remove`: O(1) promedio, O(n) peor caso; `Add` es O(n) cuando redimensiona (O(1) amortizado).
- **Función hash:** se inyecta por interfaz (DIP); debe ser determinista y no negativa, y no usa la función hash
  integrada de .NET.
- **Uso:** búsqueda de envíos por número de guía.

### 4.6 Árbol de búsqueda — `ISearchTree<TKey, TValue>` (Fase 4: árbol binario de búsqueda)

- **Dominio:** conjunto de pares con claves únicas y totalmente ordenadas.
- **Invariante:** para todo nodo, las claves del subárbol izquierdo son menores y las del derecho mayores.
- **Operaciones:** `Insert`, `Find` / `TryFind`, `Remove` (hoja, un hijo, dos hijos con sucesor in-order): O(h);
  `ToInOrderArray` O(n). h = O(log n) promedio y O(n) en el peor caso (árbol degenerado).
- **Uso:** catálogo de medicamentos ordenado.

### 4.7 Grafo ponderado — `IWeightedGraph<TVertex>` y `WeightedNeighbor<TVertex>` (Fase 5)

- **Dominio:** G = (V, E) no dirigido, con pesos positivos.
- **Operaciones:** `AddVertex` (`DuplicateKeyException`), `AddEdge` (`ItemNotFoundException` si falta un vértice;
  peso > 0), `ContainsVertex`, `GetNeighbors` O(grado), `GetVertices` O(V). Espacio O(V + E) con lista de adyacencia.

### 4.8 Contratos de algoritmos

| Contrato | Operación | Complejidad | Fase |
|---|---|---|---|
| `ISorter<T>` | `Sort(T[], IComparer<T>)` devuelve `SortStatistics` (comparaciones e intercambios), sin estado interno | QuickSort: O(n log n) promedio, O(n²) peor; espacio O(log n) | 6 |
| `IShortestPathFinder<TVertex>` | `Compute(grafo, origen)`; luego `IsReachable`, `GetDistance`, `GetPath`, `TryGetPath` | Dijkstra con heap: O((V + E) log V); espacio O(V) | 5 |

Un destino inalcanzable se reporta de forma explícita (`IsReachable = false`, `TryGetPath = false`), sin excepciones
no controladas.

## 5. Modelo de dominio con memoria dinámica

| Entidad | Datos principales | Colección dinámica |
|---|---|---|
| `Medicine` | clave, nombre genérico, tipo de almacenamiento, peso, precio | lotes: `LinkedSequence<Batch>` (alta y baja) |
| `Batch` | número de lote, caducidad, cantidad | — |
| `Order` | id, cliente, nivel de servicio, orden de llegada | renglones: `LinkedSequence<OrderLine>` |
| `OrderLine` | medicamento, cantidad | — |
| `Package` | guía, pedido, peso, urgencia, cadena de frío (fijados al crearlo) | — |
| `Vehicle` | placa, capacidad, refrigerado, carga actual | carga: `LinkedSequence<Package>` |
| `Customer` | id, nombre, domicilio de entrega | — |
| `DistributionNode` | id, nombre, tipo, código postal, coordenadas X/Y | — |
| `RoadEdge` | origen, destino, distancia en km | — |

- **Memoria dinámica:** cada alta de lote, renglón o paquete crea un nodo en el heap; cada baja desenlaza el nodo y
  anula sus referencias. Las colecciones nunca se exponen: se entregan copias en arreglo (`GetBatches`, `GetLines`,
  `GetLoad`).
- **Validación:** `DomainRules` (texto no vacío, números positivos y finitos, código postal de 5 dígitos, enumeraciones
  válidas). Toda violación lanza `DomainValidationException` con el dato y el motivo en español.

## 6. Criterio de prioridades de despacho

**Orden confirmado (de mayor a menor): Express → Controlado → Refrigerado → Estándar.** A igual prioridad se despacha
primero el pedido más antiguo (menor `ArrivalSequence`).

| Nivel | `DispatchPriority` | Cuándo aplica | Justificación |
|---|---|---|---|
| 1 | `Express` (3) | El cliente contrató servicio Express | Compromiso de tiempo con el cliente; suele responder a una necesidad urgente del paciente. Domina sobre el contenido. |
| 2 | `Controlled` (2) | Pedido Estándar con al menos un medicamento controlado | Mayor riesgo regulatorio y de seguridad (robo o desvío): despacharlo pronto reduce el tiempo de permanencia en almacén y la exposición, y facilita la trazabilidad. |
| 3 | `Refrigerated` (1) | Pedido Estándar con al menos un refrigerado y ningún controlado | La cadena de frío limita el tiempo de espera; viaja en vehículos refrigerados que conservan la temperatura. |
| 4 | `Standard` (0) | Pedido Estándar solo con medicamentos de ambiente | Sin restricciones de tiempo ni de manejo especial. |

**Regla de cálculo** (`Order.DispatchPriority`): la prioridad no se captura; se calcula a partir del nivel de servicio
(`ServiceLevel`) y del contenido del pedido:

1. Si `ServiceLevel = Express` → `Express`.
2. Si no, si algún renglón es `Controlled` → `Controlled`.
3. Si no, si algún renglón es `Refrigerated` → `Refrigerated`.
4. En otro caso → `Standard`.

**Alternativa descartada:** colocar *Refrigerado* por encima de *Controlado*, priorizando la pérdida del producto por
ruptura de la cadena de frío. Se descartó porque la cadena de frío se protege con vehículos refrigerados (ver regla
RN-01), mientras que el riesgo de seguridad y regulatorio de un controlado aumenta con cada minuto que el pedido
permanece en el almacén.

**Compatibilidad con los valores de verificación (CLAUDE.md §7):** los pedidos P1 a P4 de la prueba contienen solo
medicamentos de ambiente; su prioridad depende únicamente de Express/Estándar, por lo que el orden esperado
P2, P4, P1, P3 se conserva.

## 7. Reglas de negocio

| ID | Regla | Dónde se aplica | Excepción |
|---|---|---|---|
| **RN-01** | **Cadena de frío:** un paquete que contiene al menos un medicamento refrigerado (`Package.RequiresColdChain`) solo puede cargarse en un vehículo refrigerado. | `Vehicle.Load` | `DomainValidationException` |
| RN-02 | La carga de un vehículo nunca supera su capacidad en kg. | `Vehicle.Load` | `CapacityExceededException` |
| RN-03 | Un paquete no se carga dos veces en el mismo vehículo. | `Vehicle.Load` | `DomainValidationException` |
| RN-04 | No se crea un paquete de un pedido sin medicamentos. | `Package` | `DomainValidationException` |
| RN-05 | Un cliente recibe en un nodo de tipo domicilio de entrega. | `Customer` | `DomainValidationException` |
| RN-06 | Un tramo vial no une un nodo consigo mismo y su distancia es positiva. | `RoadEdge` | `DomainValidationException` |
| RN-07 | Un medicamento no tiene dos lotes con el mismo número. | `Medicine.AddBatch` | `DomainValidationException` |
| RN-08 | La prioridad de despacho se calcula según el apartado 6. | `Order.DispatchPriority` | — |

**RN-01 (justificación):** la cadena de frío exige mantener los medicamentos refrigerados dentro de su rango de
temperatura durante todo el transporte. Validarla al cargar el vehículo impide, por diseño, que un refrigerado viaje
en una unidad sin refrigeración. Si el pedido también contiene medicamentos de ambiente, el paquete completo viaja
refrigerado.

## 8. Buffers de recepción: estático vs dinámico

Los buffers son la zona de espera FIFO donde se reciben los pedidos antes de pasar a la cola de despacho. Ambos
cumplen el mismo contrato (`IReceptionBuffer<T>`) y la regla de cero colecciones prohibidas.

| Aspecto | `StaticReceptionBuffer<T>` | `DynamicReceptionBuffer<T>` |
|---|---|---|
| Estructura | Arreglo circular `T[]` de capacidad fija | Cola de nodos enlazados (`head` / `tail`) |
| Reserva de memoria | Todo el arreglo al crearse | Un nodo por elemento recibido |
| Límite | `Capacity`; si está lleno lanza `BufferFullException` | Sin límite (hasta agotar la memoria) |
| `Receive` / `TakeNext` | O(1), sin reservar memoria | O(1), reserva/libera un nodo |
| Espacio | O(capacidad), constante | O(n), proporcional a los elementos |
| Liberación | `slots[front] = default` al retirar | `Release()` anula `Item` y `Next` del nodo |

### 8.1 Cálculo teórico

> **Supuestos del cálculo:** proceso de **64 bits** (referencias de 8 bytes) y **`T` de tipo referencia** (el buffer
> guarda referencias a los objetos, no los objetos). Con `T` de tipo valor, cada casilla mide `sizeof(T)` y cada
> nodo cambia de tamaño en consecuencia.

- **Estático:** objeto buffer (≈ 32 B) + arreglo (24 B de encabezado + **8 B por casilla**). Con capacidad C:
  ≈ 56 + 8·C bytes, **ocupadas o no**.
- **Dinámico:** objeto buffer (≈ 40 B) + **32 B por nodo** (16 B de encabezado del objeto + 8 B de `Item` +
  8 B de `Next`). Con n elementos: ≈ 40 + 32·n bytes.
- **Punto de equilibrio:** 40 + 32·n = 56 + 8·C ⇒ n ≈ C / 4, es decir, **25 % de ocupación**.

### 8.2 Medición real

Medición con `GC.GetAllocatedBytesForCurrentThread()` en la prueba `ReceptionBufferMemoryTests`
(`Trait("Category","Benchmark")`). Los elementos se crean antes de medir, así que solo se cuenta la memoria del
buffer. Comando:
`PHARMACYLOGISTICS_BENCHMARKS=1 dotnet test -c Release --filter "Category=Benchmark"`.

**Entorno:** Windows 11 x64 · configuración **Release** · .NET SDK **10.0.401** (runtime Microsoft.NETCore.App
10.0.12) · `T = object` (tipo referencia) · capacidad del estático C = 10,000.

| Elementos (n) | Estático (bytes) | Dinámico (bytes) | Dinámico por elemento |
|---|---|---|---|
| 0 | 80,056 | 40 | — |
| 1,000 | 80,056 | 32,040 | 32.04 |
| 2,500 | 80,056 | 80,040 | 32.02 |
| 5,000 | 80,056 | 160,040 | 32.01 |
| 10,000 | 80,056 | 320,040 | 32.00 |

Los valores medidos coinciden exactamente con el cálculo teórico: el estático cuesta 56 + 8 × 10,000 = 80,056 bytes
sin importar n, y el dinámico, 40 + 32·n bytes. El equilibrio está en n = 2,500 (25 % de la capacidad).

### 8.3 Conclusión

- **Buffer dinámico:** conviene cuando la ocupación esperada es baja o impredecible (menor al 25 % de la capacidad
  que habría que reservar), o cuando no se puede fijar un máximo. Es el caso de la recepción de pedidos, cuyo volumen
  varía a lo largo del día.
- **Buffer estático:** conviene cuando la ocupación es alta y estable y el máximo es conocido: cuesta hasta 4 veces
  menos memoria por elemento y nunca reserva memoria durante la operación, a cambio de rechazar elementos al llenarse.

## 9. Generador del escenario de ejemplo

`SampleScenarioGenerator.Generate()` crea un `SampleScenario` con un único `Random(2026)` compartido por todos los
generadores, llamados siempre en el mismo orden. Las caducidades se calculan desde una **fecha de referencia fija,
20-11-2026** (`SampleScenarioGenerator.ReferenceDate`), nunca con la fecha actual, de modo que cada ejecución produce
exactamente los mismos datos.

| Generador | Qué produce | Parámetros |
|---|---|---|
| `LogisticsNetworkGenerator` | 60 nodos: `ALM-00`, `ACO-01..09`, `DOM-01..50`; tramos viales | Centros en círculo alrededor del almacén; cada domicilio cerca de un centro elegido al azar; códigos postales por zona (580xx–589xx, ficticios); distancia euclidiana × 0.04 km por unidad del plano, redondeada a 0.1 km |
| `MedicineCatalogGenerator` | 300 medicamentos `MED-0001..0300` con 1 a 3 lotes | Nombres genéricos sin marcas × presentaciones "caja con N"; caducidad entre 60 y 1,095 días después de la fecha de referencia; 10 a 500 unidades por lote |
| `CustomerOrderGenerator` | 50 clientes ficticios (uno por domicilio), 80 pedidos `PED-0001..0080` y 80 paquetes `PL-000001..000080` | 1 a 4 medicamentos distintos por pedido, 1 a 5 unidades; **[SUPUESTO]** probabilidad Express de 30 % |
| `FleetGenerator` | 8 vehículos `PHL-101..108` | **[SUPUESTO]** 5 estándar de 500–1,500 kg y 3 refrigerados de 300–800 kg (múltiplos de 50) |

**Conexidad por construcción:** el almacén se une a los 9 centros y cada domicilio a su centro más cercano, lo que
ya forma un árbol que abarca los 60 nodos. Después se agregan el anillo entre centros y un tramo de cada domicilio a
su domicilio más cercano (sin repetir pares).

**Escenario resultante (valores reales del generador con semilla 2026):**

| Concepto | Valor |
|---|---|
| Nodos | 60 (1 almacén, 9 centros, 50 domicilios) |
| Tramos viales | 101 (9 almacén–centro, 9 de anillo, 50 domicilio–centro, 33 domicilio–domicilio) |
| Distancia de los tramos | mínima 0.5 km, máxima 12.0 km, promedio 3.36 km |
| Medicamentos | 300: 210 ambiente (70 %), 75 refrigerados (25 %), 15 controlados (5 %) |
| Lotes | 604 |
| Clientes | 50 |
| Pedidos / paquetes | 80 / 80; 20 Express (25 %) |
| Prioridad de despacho calculada | 20 Express, 12 Controlado, 25 Refrigerado, 23 Estándar |
| Paquete más pesado | 6.92 kg |
| Flota | 8 vehículos: 5 estándar (500, 750, 1,050, 1,100 y 1,450 kg) y 3 refrigerados (350, 600 y 700 kg) |

## 10. Formulario principal

| Control | Tipo | Contenedor | Propiedades |
|---|---|---|---|
| `tabMain` | `TabControl` | `MainForm` | `Dock = Fill` |
| `tabOrdersDispatch` | `TabPage` | `tabMain` | "Pedidos y Despacho" |
| `tabCatalogSearch` | `TabPage` | `tabMain` | "Catálogo y Búsqueda" |
| `tabRoutes` | `TabPage` | `tabMain` | "Rutas" |
| `tabSortingBenchmarks` | `TabPage` | `tabMain` | "Ordenamiento y Benchmarks" |
| `lblScenarioSummary` | `Label` | `MainForm` | `Dock = Bottom`, alto 28, resumen del escenario |

- **Orden de `Controls.Add`:** en `InitializeComponent` se agrega primero `tabMain` y después `lblScenarioSummary`.
  WinForms acomoda los controles acoplados del último agregado al primero: la etiqueta toma primero la franja
  inferior y `tabMain` (`Fill`) ocupa el espacio restante, sin solaparse.
- **Escenario:** `MainForm` genera el escenario una sola vez, en su constructor, y lo guarda en el campo de solo
  lectura `scenario`; las pestañas de las fases 3 a 5 lo reutilizan sin regenerarlo.
- La ventana conserva su tamaño inicial de 1200 × 750, su mínimo de 1000 × 650 y se abre centrada.

## 11. Pruebas unitarias

| Clase de prueba | Qué verifica |
|---|---|
| `LinkedSequenceTests` | Orden de inserción; eliminar cabeza, intermedio y cola; único elemento; cola actualizada; nulos; búsqueda; copia independiente |
| `ReceptionBufferContractTests` (heredada por `StaticReceptionBufferTests` y `DynamicReceptionBufferTests`) | FIFO, intercalado, vacío con excepción en español, vaciar y volver a recibir, nulos |
| `StaticReceptionBufferTests` | Capacidad inválida, lleno con `BufferFullException`, vuelta del arreglo circular |
| `DynamicReceptionBufferTests` | 10,000 elementos sin llenarse y en orden |
| `ReceptionBufferMemoryTests` | Medición de memoria (benchmark, excluida de la corrida normal) |
| `OrderTests` | Orden de `DispatchPriority`, regla de cálculo, peso y cadena de frío, paquete |
| `MedicineTests` | Alta y baja de lotes, duplicados, existencia total, caducidad |
| `VehicleTests` | Capacidad, RN-01 cadena de frío, descarga, duplicados |
| `DomainValidationTests` | Datos inválidos de todas las entidades y mensajes en español |
| `SampleScenarioGeneratorTests` | Determinismo, conteos 1/9/50 y 210/75/15, conexidad (unión-búsqueda propia de la prueba), tramos sin repetir, códigos únicos, caducidades desde la fecha fija, guías únicas, flota |

**Resultado:** `dotnet test` → 85 pruebas correctas, 1 omitida (el benchmark de memoria), 0 con error.

## 12. Decisiones de diseño y Clean Code

| Decisión | Justificación |
|---|---|
| `SampleScenario` / `SampleScenarioGenerator` / `lblScenarioSummary` en lugar de `SampleDataSet` / `SampleDataGenerator` / `lblDataSummary` | CLAUDE.md §10 prohíbe la palabra vacía "Data" en los nombres; "Scenario" revela la intención: un escenario logístico completo. |
| Propiedades `required init` con la palabra clave `field` (C# 14) en `Medicine`, `DistributionNode` y `Order` | Evita constructores de más de 3 argumentos y valida cada dato al asignarlo. |
| `Vehicle.CreateStandard` / `CreateRefrigerated` | Evita un argumento booleano en el constructor. |
| `DomainRules` separado de `DomainValidationException` | SRP: las reglas de validación en una clase y la excepción solo como excepción. |
| `ISorter.Sort` devuelve `SortStatistics` | El ordenador no guarda estado entre llamadas. |
| `BenchmarkFactAttribute` | Excluye los benchmarks de la corrida normal sin modificar el `.csproj`. |
| Paquete con peso, urgencia y cadena de frío fijados al crearse | Un paquete ya armado no cambia aunque después se modifique su pedido. |
