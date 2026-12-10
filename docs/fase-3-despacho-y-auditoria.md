# Fase 3 — Despacho priorizado y auditoría

**Proyecto:** PharmacyLogistics · **Materias:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)
**Casos de uso cubiertos:** CU-01 Registrar pedido, CU-02 Despachar pedido priorizado, CU-03 Revertir última
operación, CU-12 Registrar operación en bitácora · **Requerimientos:** RF-02 a RF-09.

> **Nota (ajustes posteriores al cierre):** las cifras del escenario de ejemplo de este documento corresponden a la fase en que se escribió. El escenario actual tiene 17 nodos (almacén, 4 distribuidoras y 12 domicilios), 55 medicamentos y 15 clientes, y la cola de despacho arranca vacía. Ver [Fase 7, §14](fase-7-pruebas-y-cierre.md).

---

## 1. Objetivo

Implementar el despacho de pedidos de medicamentos respetando la prioridad del negocio (RN-08) y una bitácora de
auditoría que permite revertir operaciones. Para ello se construyen desde cero dos estructuras de datos:

| Estructura | Clase | Uso en el sistema |
|---|---|---|
| Cola de prioridad (heap binario) | `BinaryHeapPriorityQueue<T>` | Cola de despacho: siempre sale el pedido más urgente y, a igual urgencia, el más antiguo. |
| Pila enlazada | `LinkedStack<T>` | Bitácora de auditoría: la operación más reciente es la primera que se revierte. |

Ambas implementan los TDA definidos en la Fase 2 (`IPriorityQueue<T>` e `IStack<T>`). Los nombres se eligieron
distintos de `PriorityQueue<T>` y `Stack<T>` de .NET para evitar ambigüedad de compilación (CS0104) y falsos
positivos en la búsqueda de colecciones prohibidas; se agregaron al glosario del proyecto.

## 2. Flujo funcional

```
Registrar pedido ──► Buffer de recepción (FIFO) ──[Clasificar recibidos]──► Cola de prioridad (heap)
                                                                              │
                                                          [Despachar siguiente]▼
                                         primer vehículo compatible (RN-01 frío, RN-02 capacidad)
Cada operación se apila en la bitácora (pila) ──[Revertir última operación]──► deshace la más reciente
```

- **Al iniciar**, los 80 pedidos del escenario de ejemplo entran directamente a la cola mediante el *heapify* de
  Floyd (sección 4.4). No pasan por el buffer ni se registran en la bitácora: se consideran recibidos antes del turno.
- **Registrar** (CU-01) crea el pedido con id `PED-0081…`, orden de llegada consecutivo y paquete con guía
  `PL-000081…`, y lo deja en el buffer de recepción.
- **Clasificar recibidos** mueve todos los pedidos del buffer a la cola de prioridad, en orden de llegada.
- **Despachar siguiente** (CU-02) consulta (`Peek`) el pedido de mayor prioridad, busca el primer vehículo
  compatible y solo entonces lo extrae (`Dequeue`) y lo carga. Si ningún vehículo sirve, la cola no cambia y se
  muestra un aviso.
- **Revertir última operación** (CU-03) deshace la operación de la cima de la pila.

### 2.1 Regla de prioridad (RN-08) y comparador

`OrderDispatchComparer` implementa `IComparer<Order>`: primero la mayor `DispatchPriority`
(Express > Controlado > Refrigerado > Estándar, criterio aprobado en la Fase 2) y, a igual prioridad, el menor
`ArrivalSequence`. Convención: `Compare(a, b) > 0` significa que **a sale antes que b**. Así el heap es genérico:
no conoce farmacias, solo compara.

## 3. Arquitectura de la fase

| Capa | Archivos nuevos o modificados |
|---|---|
| DataStructures | `BinaryHeapPriorityQueue.cs`, `LinkedStack.cs` (nuevos); `IPriorityQueue.cs` (+`TryRemove`, `ToArray`), `IStack.cs` (+`ToArray`), `IReceptionBuffer.cs` (+`CanReceive`, `ToArray`), `StaticReceptionBuffer.cs`, `DynamicReceptionBuffer.cs` |
| Domain | `OrderDispatchComparer.cs` (nuevo); `Vehicle.cs` (+`CanLoad`) |
| Services | `DispatchService.cs`, `DispatchException.cs`, `OrderDraft.cs`, `DispatchRecord.cs`, `IReversibleOperation.cs`, `RegisterOrderOperation.cs`, `ClassifyOrdersOperation.cs`, `DispatchOrderOperation.cs` |
| UI | `MainForm.cs`, `MainForm.Designer.cs` (pestaña "Pedidos y Despacho") |

Diagrama de clases: [`diagramas/fase-3-clases.puml`](diagramas/fase-3-clases.puml)
([PNG](diagramas/fase-3-clases.png)).
Diagrama de secuencia de despacho y reversión: [`diagramas/fase-3-secuencia-despacho.puml`](diagramas/fase-3-secuencia-despacho.puml)
([PNG](diagramas/fase-3-secuencia-despacho.png)).

![Diagrama de clases de la Fase 3](diagramas/fase-3-clases.png)

![Secuencia de despacho y reversión](diagramas/fase-3-secuencia-despacho.png)

La regla de dependencias de la Fase 2 se mantiene: `DataStructures` sigue siendo genérica e independiente de
`Domain`; el comparador vive en `Domain` y el servicio lo inyecta al heap.

## 4. Cola de prioridad: heap binario

### 4.1 Representación en memoria

El heap es un **árbol binario completo guardado por niveles en un arreglo** `T[] items`. No hay nodos ni
referencias: las relaciones padre-hijo se calculan con aritmética de índices.

| Relación | Fórmula |
|---|---|
| Padre de `i` | `(i − 1) / 2` |
| Hijo izquierdo de `i` | `2i + 1` |
| Hijo derecho de `i` | `2i + 2` |

```
 Árbol lógico                   Arreglo físico (items)
         P2                     índice:  0    1    2    3    4 … (capacidad)
        /  \                    valor :  P2   P4   P3   P1   ∅ …
      P4    P3                           └ raíz  └ Count = 4; casillas ≥ Count vacías (default)
     /
   P1
```

**Invariante del heap:** ningún hijo tiene más prioridad que su padre. Consecuencia: la raíz `items[0]` es siempre
el elemento de mayor prioridad, por eso `Peek` es O(1).

**Redimensionado manual (`Grow`):** cuando `Count == items.Length` se crea un arreglo del doble de tamaño y se copia
casilla por casilla. Esto cuesta O(n) pero ocurre cada vez menos (tras 16, 32, 64… inserciones), por lo que
`Enqueue` es O(log n) **amortizado**.

**Sin fugas de memoria:** al extraer, la casilla que queda libre se limpia (`items[last] = default`) para que el
recolector de basura pueda liberar el objeto.

### 4.2 Operaciones

- **Enqueue (SiftUp):** el elemento entra en la primera casilla libre (la última hoja) y sube intercambiándose con su
  padre mientras tenga más prioridad. Recorre a lo más la altura del árbol, ⌊log₂ n⌋.
- **Dequeue (SiftDown):** se guarda la raíz, el último elemento ocupa su lugar y baja intercambiándose con el hijo de
  mayor prioridad mientras alguno lo supere.
- **TryRemove(item):** búsqueda lineal O(n) del elemento; el último ocupa el hueco y se reacomoda hacia arriba o
  hacia abajo (`Restore`). Se usa para revertir una clasificación.
- **ToArray():** construye una **copia del propio heap** (constructor privado que copia `Count` casillas) y la vacía
  con `Dequeue`, de modo que el resultado sale en orden de prioridad y la cola original no se modifica. No usa
  `List<T>`, LINQ ni `Array.Sort`.

### 4.3 Prueba de escritorio con los valores de verificación

Comparador: Express antes que Estándar; a igual nivel, menor llegada primero.
P1 = (Estándar, 1), P2 = (Express, 2), P3 = (Estándar, 3), P4 = (Express, 4).

**Inserción uno por uno (`Enqueue` + `SiftUp`):**

| Paso | Operación | Arreglo antes de reacomodar | Comparaciones de SiftUp | Arreglo resultante |
|---|---|---|---|---|
| 1 | Enqueue(P1) | `[P1]` | índice 0 = raíz, no sube | `[P1]` |
| 2 | Enqueue(P2) | `[P1, P2]` | P2 (i=1) vs padre P1 (i=0): Express > Estándar → intercambio | `[P2, P1]` |
| 3 | Enqueue(P3) | `[P2, P1, P3]` | P3 (i=2) vs padre P2 (i=0): Estándar < Express → se queda | `[P2, P1, P3]` |
| 4 | Enqueue(P4) | `[P2, P1, P3, P4]` | P4 (i=3) vs padre P1 (i=1): Express > Estándar → intercambio; P4 (i=1) vs padre P2 (i=0): ambos Express, llegada 4 > 2 → se queda | `[P2, P4, P3, P1]` |

**Extracción (`Dequeue` + `SiftDown`):**

| Paso | Sale | Último a la raíz | Comparaciones de SiftDown | Arreglo resultante |
|---|---|---|---|---|
| 1 | **P2** | `[P1, P4, P3]` | P1 (i=0) vs hijos P4 (i=1) y P3 (i=2): el mayor es P4 → intercambio; P1 (i=1) sin hijos | `[P4, P1, P3]` |
| 2 | **P4** | `[P3, P1]` | P3 (i=0) vs hijo P1 (i=1): ambos Estándar, llegada 1 < 3 → P1 gana → intercambio | `[P1, P3]` |
| 3 | **P1** | `[P3]` | sin hijos | `[P3]` |
| 4 | **P3** | `[]` | — | `[]` |

Orden de salida: **P2, P4, P1, P3**, igual al valor de verificación de la sección 7. Un quinto `Dequeue` lanza
`EmptyStructureException` ("No se pudo extraer el elemento de mayor prioridad porque la cola de prioridad no tiene
elementos.").

### 4.4 Construcción en O(n): heapify de Floyd

La cola inicial de 80 pedidos se construye con el constructor
`BinaryHeapPriorityQueue(IComparer<T> comparer, T[] initialItems)`, que aplica el algoritmo de Floyd:

1. Copiar los n elementos al arreglo tal como vienen.
2. Las hojas (posiciones `n/2` a `n − 1`) ya son heaps de un elemento: no se tocan.
3. Hundir (`SiftDown`) cada nodo interno, **desde el último padre (`n/2 − 1`) hacia la raíz**. Al procesar un
   nodo, sus dos subárboles ya son heaps, así que basta un `SiftDown` para unirlos.

**¿Por qué O(n) y no O(n log n)?** Insertar uno por uno cuesta hasta log n por elemento porque cada elemento puede
**subir** toda la altura. En Floyd, cada nodo **baja** a lo más su propia altura h, y casi todos los nodos están cerca
de las hojas: la mitad tiene h = 0, una cuarta parte h = 1, una octava h = 2, etc. El trabajo total es

  Σ (n / 2^(h+1)) · h ≤ n · Σ h / 2^(h+1) = n · 1 = **O(n)**.

Para los 80 pedidos: hay 40 nodos internos; con inserción uno por uno el peor caso sería 80 · ⌊log₂ 80⌋ = 480
intercambios, mientras que Floyd está acotado por la suma de alturas (< 80).

**Prueba de escritorio de Floyd con `[P1, P2, P3, P4]`** (n = 4, último padre = 4/2 − 1 = 1):

| Paso | Nodo hundido | Comparaciones | Arreglo |
|---|---|---|---|
| inicial | — | — | `[P1, P2, P3, P4]` |
| 1 | i = 1 (P2) | hijo P4 (i=3): ambos Express, llegada 4 > 2 → P2 se queda | `[P1, P2, P3, P4]` |
| 2 | i = 0 (P1) | hijos P2 (i=1) y P3 (i=2): el mayor es P2 → intercambio | `[P2, P1, P3, P4]` |
| 2 (cont.) | i = 1 (P1) | hijo P4 (i=3): Express > Estándar → intercambio | `[P2, P4, P3, P1]` |
| 2 (cont.) | i = 3 (P1) | sin hijos → fin | `[P2, P4, P3, P1]` |

El heap resultante es idéntico al de la inserción uno por uno y produce la misma salida P2, P4, P1, P3
(prueba `VerificationValues_FloydHeapify_DequeuesP2P4P1P3`). Con 500 valores aleatorios se verifica además que ambos
métodos producen el mismo orden de salida (`FloydHeapify_RandomValues_MatchesInsertionOneByOne`).

## 5. Pila enlazada

### 5.1 Representación en memoria

Cada elemento vive en un nodo (`StackNode`) con dos referencias: `Item` (el dato) y `Below` (el nodo de abajo).
La pila solo guarda `top`.

```
 top ──► [ 3 | Below ]──► [ 2 | Below ]──► [ 1 | null ]
          cima                               fondo
```

**Invariante:** si la pila está vacía, `top` es `null` y `Count = 0`; si no, recorrer desde `top` por `Below`
visita exactamente `Count` nodos, del más reciente al más antiguo.

- **Push:** `top = new StackNode(item, top)` — el nuevo nodo apunta a la cima anterior. O(1).
- **Pop:** se guarda el dato de `top`, `top` avanza a `Below` y el nodo retirado se **libera** (`Release()` pone
  `Item` y `Below` en `default`/`null`) para no retener objetos. O(1).
- No hay límite de capacidad ni redimensionado: cada `Push` reserva exactamente un nodo.

### 5.2 Prueba de escritorio: push / pop

| Paso | Operación | Resultado | Pila (cima → fondo) | Count |
|---|---|---|---|---|
| 1 | Push(1) | — | `1` | 1 |
| 2 | Push(2) | — | `2 → 1` | 2 |
| 3 | Push(3) | — | `3 → 2 → 1` | 3 |
| 4 | Pop() | **3** | `2 → 1` | 2 |
| 5 | Pop() | **2** | `1` | 1 |
| 6 | Pop() | **1** | (vacía, `top = null`) | 0 |
| 7 | Pop() | `EmptyStructureException`: "No se pudo retirar el elemento de la cima porque la pila no tiene elementos." | (vacía) | 0 |

### 5.3 Prueba de escritorio: bitácora y reversión

Escenario de la prueba `FullCycle_RegisterClassifyDispatch_UndoAllRestoresInitialState`: al iniciar hay un pedido
PED-0001 (Estándar) en la cola; la flota tiene PHL-101 (estándar) y PHL-102 (refrigerado).

| Paso | Acción | Buffer (FIFO) | Cola (por prioridad) | Vehículos | Bitácora (cima → fondo) |
|---|---|---|---|---|---|
| 0 | Inicio | — | PED-0001 | vacíos | (vacía) |
| 1 | Registrar PED-0002 (refrigerado) | PED-0002 | PED-0001 | vacíos | Registro PED-0002 |
| 2 | Clasificar recibidos | — | PED-0002, PED-0001 | vacíos | Clasificación (1) → Registro PED-0002 |
| 3 | Despachar siguiente | — | PED-0001 | PHL-102: PED-0002 | Despacho PED-0002 en PHL-102 → Clasificación → Registro |
| 4 | Revertir | — | PED-0002, PED-0001 | vacíos | Clasificación → Registro |
| 5 | Revertir | PED-0002 | PED-0001 | vacíos | Registro PED-0002 |
| 6 | Revertir | — | PED-0001 | vacíos | (vacía) |
| 7 | Revertir | — | PED-0001 | vacíos | aviso: "No se pudo revertir la última operación: la bitácora de auditoría está vacía." |

En el paso 3 el pedido refrigerado se salta PHL-101 (RN-01) y se carga en PHL-102. Tras el paso 6 el estado es
idéntico al inicial y el siguiente registro vuelve a recibir el id PED-0002.

## 6. Bitácora reversible: patrón *Command*

Cada operación realizada se guarda en la pila como un objeto que implementa `IReversibleOperation`
(`Description` y `Undo()`):

| Operación apilada | Clase | Qué hace `Undo()` |
|---|---|---|
| Registrar pedido | `RegisterOrderOperation` | Retira el pedido del buffer rotándolo una vuelta (los demás conservan su orden FIFO), elimina su paquete y regresa los contadores de id, llegada y guía. |
| Clasificar recibidos | `ClassifyOrdersOperation` | Verifica que quepan todos en el buffer (`CanReceive(k)`); si caben, los quita de la cola (`TryRemove`) y los devuelve al buffer en su orden original. Si no caben, no mueve ninguno. |
| Despachar | `DispatchOrderOperation` | Descarga el paquete del vehículo y devuelve el pedido a la cola, donde recupera su posición por prioridad. |

**Invariante LIFO:** al revertir una operación, todas las posteriores ya se revirtieron; por tanto el estado es
exactamente el que dejó esa operación. Por eso, por ejemplo, el pedido de un registro siempre sigue en el buffer y
los pedidos de una clasificación siempre siguen en la cola cuando se revierten.

**Atomicidad:** `UndoLast` ejecuta `Peek` → `Undo()` → `Pop`. Si `Undo()` lanza una excepción, la operación
permanece en la pila y el estado no cambia. De la misma forma, `DispatchNext` consulta con `Peek` y solo extrae
cuando ya encontró vehículo.

### 6.1 Caso defensivo: revertir una clasificación sin espacio en el buffer

Con el flujo de la interfaz **este caso no puede reproducirse**: la clasificación vacía el buffer y, por el
invariante LIFO, cuando se revierte, cualquier registro posterior ya se revirtió, así que el buffer está vacío y
siempre hay espacio. La verificación `CanReceive(k)` es **defensiva**: protege el caso en que el buffer inyectado
en `DispatchService` (inversión de dependencias) sea compartido con otro canal de recepción que lo haya llenado.
La prueba `Overflow_UndoClassifyWithoutSpaceInBuffer_ThrowsAndChangesNothing` simula ese otro canal con un
`Receive` externo sobre un `StaticReceptionBuffer` de capacidad 2 y comprueba que se lanza `DispatchException`
("no tiene espacio para 2 pedido(s)"), que la cola conserva los pedidos y que la operación sigue en la bitácora.

El desbordamiento al **registrar** sí es reproducible si el servicio se configura con un buffer estático lleno; se
rechaza con "el buffer de recepción está lleno" sin consumir el id del pedido
(`Overflow_RegisterWithStaticBufferFull_ThrowsAndChangesNothing`). La aplicación usa el buffer dinámico, que no
tiene límite.

## 7. Complejidad temporal y espacial

Notación: n = pedidos en la cola, k = pedidos en el buffer de recepción, b = operaciones en la bitácora,
v = vehículos, p = paquetes cargados en un vehículo, q = paquetes registrados, r = renglones de un pedido.

### 7.1 Estructuras

| Estructura | Operación | Tiempo | Espacio adicional |
|---|---|---|---|
| `BinaryHeapPriorityQueue<T>` | `Enqueue` | O(log n) amortizado (O(n) cuando redimensiona) | O(1) amortizado |
| | `Dequeue` / `TryDequeue` | O(log n) | O(1) |
| | `Peek`, `Count`, `IsEmpty` | O(1) | O(1) |
| | Construcción con Floyd (n elementos) | **O(n)** | O(n) |
| | `TryRemove` | O(n) búsqueda + O(log n) reacomodo | O(1) |
| | `ToArray` (copia + n extracciones) | O(n log n) | O(n) |
| | Estructura completa | — | O(n) (hasta 2n casillas por el redimensionado) |
| `LinkedStack<T>` | `Push`, `Pop`, `TryPop`, `Peek` | O(1) | O(1) por nodo |
| | `ToArray` | O(b) | O(b) |
| | Estructura completa | — | O(b), un nodo (dato + referencia) por elemento |
| `StaticReceptionBuffer<T>` | `Receive`, `TakeNext`, `CanReceive` | O(1) | O(1) |
| | `ToArray` | O(k) | O(k) |
| | Estructura completa | — | O(C) fija, C = capacidad |
| `DynamicReceptionBuffer<T>` | `Receive`, `TakeNext`, `CanReceive` | O(1) | O(1) por nodo |
| | `ToArray` | O(k) | O(k) |
| | Estructura completa | — | O(k) |

### 7.2 Servicio de despacho

| Operación | Tiempo | Espacio adicional | Explicación |
|---|---|---|---|
| Crear el servicio (cola inicial) | O(n + q) | O(n + q) | Floyd O(n) + copia de paquetes |
| `RegisterOrder` | O(r) | O(r) | Copia de renglones; `Receive` y `Push` son O(1) |
| `ClassifyReceived` | O(k log n) | O(k) | k inserciones en el heap |
| `DispatchNext` | O(log n + q + v·p) | O(1) | `Dequeue`, búsqueda del paquete, *first fit* sobre la flota |
| `UndoLast` → revertir **registro** | **O(k)** = O(n) del buffer | O(1) | **Rotación completa del buffer** (sacar y volver a recibir cada pedido) + quitar el paquete O(q) |
| `UndoLast` → revertir clasificación | O(k · n) | O(1) | k llamadas a `TryRemove`, cada una O(n) |
| `UndoLast` → revertir despacho | O(log n + p) | O(1) | `Unload` en el vehículo + `Enqueue` |
| `GetPending` | O(n log n) | O(n) | `ToArray` del heap |
| `GetReceived`, `GetAuditLog`, `GetDispatched` | O(k), O(b), O(d) | O(k), O(b), O(d) | Recorridos lineales |

## 8. Interfaz: pestaña "Pedidos y Despacho"

| Contenedor (Dock) | Controles | Función |
|---|---|---|
| `grpNewOrder` "Registrar pedido" (Left, 300 px) | `lblCustomer`, `cmbCustomer`, `lblServiceLevel`, `rdbStandard`, `rdbExpress`, `lblMedicine`, `cmbMedicine`, `lblQuantity`, `nudQuantity`, `btnAddLine`, `dgvOrderLines`, `btnRemoveLine`, `btnRegisterOrder` | Captura de un pedido (RF-02); si se agrega dos veces el mismo medicamento se suman las cantidades. |
| `pnlDispatchActions` (Top, 64 px) | `btnClassifyReceived`, `btnDispatchNext`, `btnUndoLast`, `lblDispatchStatus` | Acciones y resultado de la última acción. `btnUndoLast` se desactiva con la bitácora vacía. |
| `grpReceived` "Recibidos (FIFO)" (Top, 150 px) | `dgvReceived` | Contenido del buffer en orden de llegada. |
| `grpPending` "Cola de despacho (por prioridad)" (Fill) | `dgvPending` | La cola en el orden en que se despacharía. |
| `grpDispatched` "Despachados" (Bottom, 200 px) | `dgvDispatched` | Pedido, guía, prioridad, vehículo y peso. |
| `grpAuditLog` "Bitácora de auditoría" (Right, 260 px) | `dgvAuditLog` | Operaciones de la más reciente (arriba) a la más antigua (RF-06). |

Todas las tablas son de solo lectura y se llenan desde los `ToArray()` de las estructuras propias. Los
manejadores de eventos solo invocan a `DispatchService`; el único `try/catch` está en `RunDispatchAction`, que
muestra los rechazos de negocio (`DispatchException`, `DomainValidationException`) como aviso en español sin detener
el programa (RF-03, RF-05, RF-08).

## 9. Matriz de casos de prueba

Resultados obtenidos con `dotnet test` (Debug, .NET 10) el 2026-12-03. Total de la solución: 139 pruebas
correctas, 1 omitida (benchmark de memoria de la Fase 2, se ejecuta a demanda), 0 con error.

### 9.1 Estructuras de datos

| ID | Prueba | Entrada | Resultado esperado | Obtenido |
|---|---|---|---|---|
| CP-3-01 | `VerificationValues_EnqueueP1ToP4_DequeuesP2P4P1P3` | Enqueue P1(Est,1), P2(Exp,2), P3(Est,3), P4(Exp,4) | Salida P2, P4, P1, P3 | ✅ Igual al esperado |
| CP-3-02 | `VerificationValues_FloydHeapify_DequeuesP2P4P1P3` | Heapify de `[P1, P2, P3, P4]` | Salida P2, P4, P1, P3 | ✅ Igual al esperado |
| CP-3-03 | `Dequeue_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage` | Dequeue con cola vacía | `EmptyStructureException` con "cola de prioridad" | ✅ Igual al esperado |
| CP-3-04 | `TryDequeueAndPeek_Empty_ReportWithoutCorruptingState` | TryDequeue y Peek vacíos; luego Enqueue(5) | `false`, excepción en Peek; después sale 5 | ✅ Igual al esperado |
| CP-3-05 | `Peek_ReturnsHighestWithoutRemoving` | Heapify `[3, 9, 4]`, Peek | 9; Count sigue en 3 | ✅ Igual al esperado |
| CP-3-06 | `Enqueue_BeyondInitialCapacity_GrowsAndKeepsOrder` | Capacidad 1, insertar 1..100 | Count 100; salen 100, 99 | ✅ Igual al esperado |
| CP-3-07 | `TenThousandRandomValues_DequeueInDescendingOrder` | 10,000 aleatorios (semilla 12345) | Salida no creciente | ✅ Igual al esperado |
| CP-3-08 | `FloydHeapify_RandomValues_MatchesInsertionOneByOne` | 500 aleatorios (semilla 2026) | Mismo orden con Floyd y con inserción | ✅ Igual al esperado |
| CP-3-09 | `FloydHeapify_EmptyArray_CreatesEmptyQueueThatAcceptsItems` | Heapify de arreglo vacío | Cola vacía que acepta inserciones | ✅ Igual al esperado |
| CP-3-10 | `TryRemove_MiddleItem_KeepsPriorityOrder` | `[5, 9, 1, 7, 3]`, quitar 7 y 42 | `true`, `false`; orden 9, 5, 3, 1 | ✅ Igual al esperado |
| CP-3-11 | `ToArray_ReturnsPriorityOrderWithoutModifyingQueue` | Heapify P1..P4, ToArray | `[P2, P4, P1, P3]`; Count 4; Peek P2 | ✅ Igual al esperado |
| CP-3-12 | `NullArguments_ThrowArgumentNullException` | Elemento nulo, comparador nulo, arreglo con nulo | `ArgumentNullException` | ✅ Igual al esperado |
| CP-3-13 | `VerificationValues_Push1_2_3_PopsIn3_2_1` | Push 1, 2, 3; Pop ×3 | 3, 2, 1; pila vacía | ✅ Igual al esperado |
| CP-3-14 | `Pop_Empty_ThrowsEmptyStructureExceptionWithSpanishMessage` | Pop con pila vacía | `EmptyStructureException` con "la pila" | ✅ Igual al esperado |
| CP-3-15 | `TryPopAndPeek_Empty_ReportWithoutCorruptingState` | TryPop y Peek vacíos; Push(4) | `false`, excepción; Peek 4 | ✅ Igual al esperado |
| CP-3-16 | `Peek_ReturnsTopWithoutRemoving` | Push 1, 2; Peek | 2; Count 2 | ✅ Igual al esperado |
| CP-3-17 | `ToArray_ReturnsTopToBottomWithoutModifyingStack` | Push 1, 2, 3; ToArray | `[3, 2, 1]`; Count 3 | ✅ Igual al esperado |
| CP-3-18 | `PopAll_ThenPush_WorksAgain` | Push, Pop, Push(2) | `[2]` | ✅ Igual al esperado |
| CP-3-19 | `Push_Null_ThrowsArgumentNullException` | Push(null) | `ArgumentNullException` | ✅ Igual al esperado |
| CP-3-20 | `ToArray_ReturnsArrivalOrderWithoutModifyingBuffer` (estático y dinámico) | Receive 1, 2, 3; TakeNext | `[2, 3]`; Count 2 | ✅ Igual al esperado |
| CP-3-21 | `ToArray_AfterWrapAround_ReturnsArrivalOrder` | Capacidad 3: 1, 2, 3, TakeNext, 4 | `[2, 3, 4]` | ✅ Igual al esperado |
| CP-3-22 | `CanReceive_ReportsRemainingSpace` | Capacidad 4 con 1 elemento | 3 → `true`, 4 → `false`, 0 → `true` | ✅ Igual al esperado |
| CP-3-23 | `CanReceive_AnyCount_IsAlwaysTrue` | Buffer dinámico, 1,000,000 | `true` | ✅ Igual al esperado |
| CP-3-24 | `CanReceive_NegativeCount_ThrowsArgumentOutOfRangeException` (estático y dinámico) | `CanReceive(-1)` | `ArgumentOutOfRangeException` | ✅ Igual al esperado |

### 9.2 Dominio

| ID | Prueba | Entrada | Resultado esperado | Obtenido |
|---|---|---|---|---|
| CP-3-25 | `VerificationValues_RealOrdersP1ToP4_DispatchP2P4P1P3` | Pedidos reales PED-0001 Est, PED-0002 Exp, PED-0003 Est, PED-0004 Exp | PED-0002, PED-0004, PED-0001, PED-0003 | ✅ Igual al esperado |
| CP-3-26 | `Compare_ByContent_ExpressThenControlledThenRefrigeratedThenStandard` | Un pedido de cada prioridad | Express > Controlado > Refrigerado > Estándar | ✅ Igual al esperado |
| CP-3-27 | `Compare_SamePriority_OlderArrivalGoesFirst` | Estándar con llegada 1 y 2 | Gana la llegada 1; iguales → 0 | ✅ Igual al esperado |
| CP-3-28 | `Compare_Null_ThrowsArgumentNullException` | Comparar con nulo | `ArgumentNullException` | ✅ Igual al esperado |
| CP-3-29 | `CanLoad_AppliesColdChainCapacityAndDuplicateRules` | Vehículo estándar de 10 kg con paquetes de 4 kg, 1 kg refrigerado y 7 kg | Acepta 4 kg; rechaza frío, repetido y exceso; el refrigerado acepta frío | ✅ Igual al esperado |
| CP-3-30 | `CanLoad_NullPackage_ThrowsDomainValidationException` | `CanLoad(null)` | `DomainValidationException` | ✅ Igual al esperado |

### 9.3 Servicios (integración entre estructuras y dominio)

| ID | Prueba | Entrada | Resultado esperado | Obtenido |
|---|---|---|---|---|
| CP-3-31 | `AddLine_SameMedicineTwice_AddsQuantitiesInOneLine` | MED-0001 ×2, MED-0002 ×1, MED-0001 ×3 | 2 renglones; MED-0001 con 5 | ✅ Igual al esperado |
| CP-3-32 | `RemoveLine_ExistingAndMissing` | Quitar un renglón existente y luego el mismo | Se quita; la segunda vez `DispatchException` | ✅ Igual al esperado |
| CP-3-33 | `AddLine_InvalidQuantity_ThrowsAndKeepsDraft` | Cantidad 0 | `DomainValidationException`; el borrador no cambia | ✅ Igual al esperado |
| CP-3-34 | `Clear_RemovesAllLines` | Borrador con 1 renglón | 0 renglones | ✅ Igual al esperado |
| CP-3-35 | `Constructor_ScenarioOrdersStartInQueueByPriority_WithEmptyLog` | 3 pedidos (uno Express) | Cola 3, buffer 0, bitácora 0; primero el Express | ✅ Igual al esperado |
| CP-3-36 | `RegisterOrder_GoesToReceptionWithNextIdsAndIsLogged` | Registrar con 1 pedido previo | PED-0002, llegada 2, en el buffer; bitácora "Registro del pedido PED-0002 (Estándar)" | ✅ Igual al esperado |
| CP-3-37 | `RegisterOrder_EmptyDraft_ThrowsAndChangesNothing` | Borrador sin renglones | `DispatchException` "al menos un renglón"; nada cambia | ✅ Igual al esperado |
| CP-3-38 | `Overflow_RegisterWithStaticBufferFull_ThrowsAndChangesNothing` | Buffer estático de capacidad 2 lleno; tercer registro | `DispatchException` "lleno"; buffer 2, bitácora 2; el id PED-0003 no se consume | ✅ Igual al esperado |
| CP-3-39 | `ClassifyReceived_MovesAllToQueueByPriority` | 2 recibidos (uno refrigerado) + 1 en cola | 2 clasificados; buffer 0; cola 3 con el refrigerado primero | ✅ Igual al esperado |
| CP-3-40 | `ClassifyReceived_EmptyBuffer_Throws` | Clasificar con buffer vacío | `DispatchException`; bitácora 0 | ✅ Igual al esperado |
| CP-3-41 | `DispatchNext_LoadsHighestPriorityInFirstCompatibleVehicle` | Estándar + Express | Sale el Express en PHL-101 | ✅ Igual al esperado |
| CP-3-42 | `DispatchNext_ColdChain_SkipsStandardVehicle` | Pedido refrigerado | Se carga en PHL-102 (refrigerado) | ✅ Igual al esperado |
| CP-3-43 | `DispatchNext_NoCompatibleVehicle_OrderStaysInQueue` | Refrigerado con flota solo estándar | `DispatchException` "sigue en la cola"; cola 1, bitácora 0 | ✅ Igual al esperado |
| CP-3-44 | `DispatchNext_ExceedsCapacity_OrderStaysInQueue` | Pedido de 1 kg, vehículo de 0.5 kg | `DispatchException`; cola 1 | ✅ Igual al esperado |
| CP-3-45 | `DispatchNext_EmptyQueue_Throws` | Despachar con cola vacía | `DispatchException` "vacía" | ✅ Igual al esperado |
| CP-3-46 | `UndoLast_Register_RemovesFromBufferAndReusesId` | Registrar PED-0001 y PED-0002; revertir | Buffer solo con PED-0001; el siguiente registro es PED-0002 | ✅ Igual al esperado |
| CP-3-47 | `UndoLast_Classify_ReturnsOrdersToBufferInArrivalOrder` | Registrar 2, clasificar, revertir | Buffer PED-0002, PED-0003; cola 1 | ✅ Igual al esperado |
| CP-3-48 | `Overflow_UndoClassifyWithoutSpaceInBuffer_ThrowsAndChangesNothing` | Caso defensivo (sección 6.1) | `DispatchException` "no tiene espacio para 2"; cola 2, buffer 1, bitácora 3 | ✅ Igual al esperado |
| CP-3-49 | `UndoLast_Dispatch_UnloadsVehicleAndReturnsOrderToQueue` | Despachar Express y revertir | Vehículo vacío (0 kg); despachados 0; Express de nuevo al frente | ✅ Igual al esperado |
| CP-3-50 | `UndoLast_EmptyLog_Throws` | Revertir con bitácora vacía | `DispatchException` con "bitácora" | ✅ Igual al esperado |
| CP-3-51 | `FullCycle_RegisterClassifyDispatch_UndoAllRestoresInitialState` | Sección 5.3 | Estado final igual al inicial | ✅ Igual al esperado |
| CP-3-52 | `SampleScenario_All80OrdersDispatchInPriorityOrder` | Escenario real (semilla 2026) | Los 80 pedidos salen en orden estrictamente decreciente de prioridad | ✅ Igual al esperado |

### 9.4 Pruebas manuales de la interfaz

| ID | Pasos | Resultado esperado |
|---|---|---|
| CP-3-M1 | Abrir el programa | La pestaña muestra 80 pedidos en la cola, buffer y bitácora vacíos y "Revertir" desactivado. |
| CP-3-M2 | Registrar sin renglones | Aviso: "No se pudo registrar el pedido: el pedido debe tener al menos un renglón." |
| CP-3-M3 | Agregar 2 renglones, elegir Express, Registrar | Aparece PED-0081 en "Recibidos (FIFO)" y en la bitácora. |
| CP-3-M4 | Clasificar recibidos | PED-0081 pasa a la cola y se ubica entre los Express según su llegada. |
| CP-3-M5 | Despachar siguiente | Sale el primero de la cola; aparece en "Despachados" con guía y vehículo. |
| CP-3-M6 | Revertir tres veces | Se deshacen despacho, clasificación y registro en ese orden. |
| CP-3-M7 | Abrir `MainForm.cs` en el diseñador de Visual Studio | El formulario se abre sin errores y muestra los controles de la tabla de la sección 8. |

## 10. Decisiones de diseño

1. **Heap sobre arreglo y no con nodos:** el árbol completo no tiene huecos, así que el arreglo aprovecha la memoria
   (sin referencias por nodo) y la aritmética de índices sustituye a los apuntadores.
2. **Pila enlazada y no sobre arreglo:** la bitácora crece sin límite conocido; con nodos cada `Push` es O(1) real
   (sin redimensionados) y cada `Pop` libera exactamente un nodo.
3. **Comparador inyectado:** la misma clase de heap sirve para pedidos, enteros o cualquier tipo; la regla de negocio
   queda en `Domain` (`OrderDispatchComparer`).
4. **Heapify de Floyd para la carga inicial:** O(n) en lugar de O(n log n).
5. **Patrón *Command* para la bitácora:** cada operación sabe deshacerse; añadir un nuevo tipo de operación no obliga
   a modificar `UndoLast` (principio abierto/cerrado).
6. **"Consultar antes de modificar":** `DispatchNext` usa `Peek` antes de `Dequeue` y `UndoLast` usa `Peek` antes de
   `Pop`; un fallo nunca pierde el pedido ni la operación.
7. **`Vehicle.CanLoad`:** permite elegir vehículo sin usar excepciones como control de flujo; `Load` conserva sus
   validaciones (RN-01, RN-02, RN-03).
8. **`RegisterOrder(Customer, ServiceLevel, OrderDraft)`:** el borrador solo guarda renglones, por lo que no necesita
   propiedades que puedan quedar nulas durante la captura.
9. **Revertir un registro regresa los contadores:** por el invariante LIFO el pedido revertido es el último
   registrado, así que no quedan huecos en la numeración PED-/PL-.

## 11. Trazabilidad

| Requerimiento | Implementación | Pruebas |
|---|---|---|
| RF-02 Registrar pedido | `DispatchService.RegisterOrder`, `OrderDraft`, `grpNewOrder` | CP-3-31..38 |
| RF-03 Validación en español | `DispatchException`, `DomainValidationException`, `RunDispatchAction` | CP-3-33, 37, 38 |
| RF-04 Despacho por prioridad | `BinaryHeapPriorityQueue`, `OrderDispatchComparer`, `DispatchNext` | CP-3-01, 02, 25..27, 41, 52 |
| RF-05 Cola vacía | `DispatchNext` | CP-3-03, 45 |
| RF-06 Bitácora | `LinkedStack`, `IReversibleOperation`, `dgvAuditLog` | CP-3-13..19, 36 |
| RF-07 Revertir | `UndoLast` y operaciones reversibles | CP-3-46..49, 51 |
| RF-08 Nada que revertir | `UndoLast` | CP-3-14, 50 |
| RF-09 Guía única | Contador `PL-000081…` en `RegisterOrder` | CP-3-46 |
| RN-01 / RN-02 | `Vehicle.CanLoad`, `SelectVehicle` | CP-3-29, 42..44 |
