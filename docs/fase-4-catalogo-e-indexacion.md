# Fase 4 — Catálogo e indexación

**Proyecto:** PharmacyLogistics · **Materias:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)
**Casos de uso cubiertos:** CU-04 Buscar envío por número de guía, CU-05 Consultar inventario y catálogo de
medicamentos, CU-06 Administrar catálogo de medicamentos · **Requerimientos:** RF-09 a RF-14.

> **Nota (ajustes posteriores al cierre):** las cifras del escenario de ejemplo de este documento corresponden a la fase en que se escribió. El escenario actual tiene 17 nodos (almacén, 4 distribuidoras y 12 domicilios), 55 medicamentos y 15 clientes, y la cola de despacho arranca vacía. Ver [Fase 7, §14](fase-7-pruebas-y-cierre.md).

---

## 1. Objetivo

Indexar el catálogo de medicamentos y los envíos para buscarlos sin recorrer todos los datos, con dos estructuras
construidas desde cero:

| Estructura | Clase | Uso en el sistema | Búsqueda |
|---|---|---|---|
| Tabla hash con encadenamiento | `ChainedHashTable<TKey,TValue>` + `PolynomialStringHash` | Envíos por número de guía (RF-10), paquetes por pedido, medicamentos por clave (RF-12) | O(1) promedio |
| Árbol binario de búsqueda (ABB) | `BinarySearchTree<TKey,TValue>` | Catálogo por nombre genérico: listado alfabético (RF-11) | O(log n) promedio |

Además se mide su eficiencia contra la búsqueda secuencial con 10,000, 50,000 y 100,000 claves (sección 8).

## 2. Decisiones aprobadas

| Tema | Decisión |
|---|---|
| Clave del ABB | Nombre genérico (único). El recorrido in-order da el orden alfabético que pide RF-11. |
| Orden de inserción | Barajado con Fisher–Yates y semilla fija 2026, porque los nombres y códigos del escenario llegan ordenados y el ABB degeneraría en una lista (sección 5). |
| Búsqueda por clave | Tabla hash clave → medicamento, sincronizada con el ABB. |
| Guías | Una tabla hash guía → paquete **compartida con el despacho**: los pedidos nuevos se pueden buscar en cuanto se registran y dejan de existir si el registro se revierte. |
| Alta / baja | Clave automática `MED-0301…`; baja libre (los pedidos que ya tienen el medicamento lo conservan como dato histórico); no entran a la bitácora. |
| Comparación de nombres | Cultura es-MX sin distinguir mayúsculas: "acetato" < "Ácido fólico" < "Amoxicilina" < "Zinc". |

## 3. Tabla hash con encadenamiento

### 3.1 Función hash polinomial (`PolynomialStringHash`)

Para una clave de k caracteres c₀ c₁ … c₍k−1₎:

  h = c₀·31^(k−1) + c₁·31^(k−2) + … + c₍k−1₎   (aritmética de 32 bits, con desbordamiento)

Se calcula con el **método de Horner** (`h = h·31 + c` por cada carácter), que evita calcular potencias, y al final
se apaga el bit de signo (`h & int.MaxValue`) para obtener un índice no negativo. Índice de la cubeta:
`h % Capacity`.

- **Sensible a la posición:** cada carácter se multiplica por una potencia distinta, así "PL-12" y "PL-21" dan
  valores distintos.
- **31** es primo e impar: los productos reparten bien los bits.
- **Determinista** entre ejecuciones (a diferencia de la función integrada de .NET, que cambia en cada proceso y
  además está prohibida en el proyecto).

**Prueba de escritorio: hash de "PL-000001"** (código Unicode de cada carácter; valores en int de 32 bits):

| Paso | Carácter (código) | h·31 + c (exacto) | h tras desbordar a 32 bits |
|---|---|---|---|
| 1 | `P` (80) | 80 | 80 |
| 2 | `L` (76) | 2,556 | 2,556 |
| 3 | `-` (45) | 79,281 | 79,281 |
| 4 | `0` (48) | 2,457,759 | 2,457,759 |
| 5 | `0` (48) | 76,190,577 | 76,190,577 |
| 6 | `0` (48) | 2,361,907,935 | **−1,933,059,361** (desborda) |
| 7 | `0` (48) | — | 204,702,001 |
| 8 | `0` (48) | — | 2,050,794,783 |
| 9 | `1` (49) | — | −849,871,118 |
| final | `h & int.MaxValue` | | **1,297,612,530** |

Índice con capacidad 4: 1,297,612,530 % 4 = **2**. Los valores se obtuvieron ejecutando la misma fórmula con un
script y coinciden con la prueba `ComputeHash_KnownValues_FollowHornerFormula` (que verifica `"ab"` = 97·31 + 98).

### 3.2 Estructura en memoria

```
 buckets (arreglo de m referencias)
 [0] ──► null
 [1] ──► null
 [2] ──► [PL-000001 | valor | Next] ──► null
 [3] ──► [PL-000002 | valor | Next] ──► null
          └── HashEntry: clave, valor y referencia a la siguiente entrada de la misma cubeta
```

**Invariantes:** cada entrada está en la cubeta `hash(clave) % Capacity`; no hay claves repetidas; el factor de
carga α = n / m nunca supera 0.75.

- **Add:** se verifica que la clave no exista; si con la nueva entrada α superaría 0.75, primero se redimensiona; la
  entrada se inserta **al inicio** de su cadena (O(1), no hay que recorrerla).
- **Get / TryGet / ContainsKey:** se calcula la cubeta y se recorre solo su cadena.
- **Remove:** se busca la entrada recordando la anterior; la anterior pasa a apuntar a la siguiente (o la cubeta, si
  era la primera) y la entrada eliminada se libera (`Release()` pone clave, valor y `Next` en nulo).
- **Resize:** nuevo arreglo de **2m + 1** cubetas (impar) y cada entrada se mueve a `hash % nuevaCapacidad`. Se
  reutilizan los mismos nodos: O(n + m). Ocurre cada vez menos, por eso `Add` es O(1) amortizado.

### 3.3 Prueba de escritorio: inserción y redimensionado (valores de verificación)

Capacidad inicial 4, claves `PL-000001` … `PL-000020` (valores obtenidos con un script que reproduce el algoritmo).
Las guías consecutivas tienen hashes consecutivos (1,297,612,530, …531, …532, …) porque solo cambia el último
carácter.

| Paso | Operación | Comprobación | Índice | Estado de las cubetas ocupadas |
|---|---|---|---|---|
| 1 | Add PL-000001 | 1 ≤ 0.75·4 = 3 | 1,297,612,530 % 4 = 2 | [2] PL-000001 |
| 2 | Add PL-000002 | 2 ≤ 3 | …531 % 4 = 3 | [2] 01 · [3] 02 |
| 3 | Add PL-000003 | 3 ≤ 3 | …532 % 4 = 0 | [0] 03 · [2] 01 · [3] 02 |
| 4 | Add PL-000004 | **4 > 3 → redimensiona 4 → 9** | se reubican: 01→0, 02→1, 03→2; luego …533 % 9 = 3 | [0] 01 · [1] 02 · [2] 03 · [3] 04 |
| 5 | Add PL-000005 | 5 ≤ 6.75 | …534 % 9 = 4 | … · [4] 05 |
| 6 | Add PL-000006 | 6 ≤ 6.75 | …535 % 9 = 5 | … · [5] 06 |
| 7 | Add PL-000007 | **7 > 6.75 → redimensiona 9 → 19** | se reubican 01..06 en [6]..[11]; …536 % 19 = 12 | [6] 01 … [11] 06 · [12] 07 |
| 8–14 | Add PL-000008 … 014 | ≤ 14.25 | 13, 14, 17, 18, 0, 1, 2 | 14 entradas, sin colisiones |
| 15 | Add PL-000015 | **15 > 14.25 → redimensiona 19 → 39** | se reubican las 14; …565 % 39 = 2 | 15 entradas |
| 16–20 | Add PL-000016 … 020 | ≤ 29.25 | 3, 4, 5, **6**, 28 | 20 entradas |

Resultado: `Count = 20`, **3 redimensionamientos (4 → 9 → 19 → 39)**, α = 20/39 = 0.51, todas las claves
recuperables (prueba `VerificationValues_Capacity4_Insert20_AllRetrievableAndResized`).

### 3.4 Prueba de escritorio: colisiones

En el paso 19, `PL-000019` (hash 1,297,612,569) cae en la cubeta 1,297,612,569 % 39 = **6**, donde ya estaba
`PL-000001` (1,297,612,530 % 39 = 6). Es una **colisión**: dos claves distintas, misma cubeta.

| Operación | Cadena de la cubeta [6] | Comparaciones de clave |
|---|---|---|
| Add PL-000019 (inserción al inicio) | `PL-000019 → PL-000001 → null` | 1 (verificar que no exista: compara con PL-000001) |
| Get PL-000019 | se encuentra en la 1.ª entrada | 1 |
| Get PL-000001 | se recorre PL-000019 y luego PL-000001 | 2 |
| Get PL-999999 si cayera en [6] | se recorre toda la cadena sin éxito | 2 |
| Remove PL-000019 (cabeza) | `[6] ──► PL-000001` (la cubeta apunta a la siguiente) | 1 |

Caso extremo probado: con una función hash constante todas las claves caen en la misma cubeta (cadena de 4); las
eliminaciones de cabeza, medio y cola funcionan (`Collisions_AllKeysInOneBucket_HeadMiddleAndTailRemovalsWork`).
Es el peor caso O(n) de la tabla hash; con la función polinomial y α ≤ 0.75 la cadena más larga medida con
100,000 guías aleatorias fue de **7** entradas (sección 8).

## 4. Árbol binario de búsqueda

### 4.1 Representación e invariante

Cada `TreeNode` guarda clave, valor y referencias `Left` y `Right`; el árbol guarda `root`.
**Invariante:** para todo nodo, las claves del subárbol izquierdo son menores y las del derecho mayores. Por eso:

- **Buscar** baja por un solo lado en cada nodo y descarta el otro subárbol completo: O(h).
- **El recorrido in-order** (izquierdo → nodo → derecho) entrega las claves ordenadas.

Inserción, búsqueda y eliminación son **iterativas**. El in-order y la altura usan la pila propia `LinkedStack`
en lugar de recursión: un árbol degenerado de 10,000 nodos (altura 10,000) se recorre sin desbordar la pila de
llamadas (`SortedInsertion_DegeneratesIntoListWithoutStackOverflow`).

### 4.2 Prueba de escritorio: inserción de 50, 30, 70, 20, 40, 60, 80

| Paso | Inserta | Recorrido desde la raíz | Queda como |
|---|---|---|---|
| 1 | 50 | árbol vacío | raíz |
| 2 | 30 | 30 < 50 → izquierda (vacía) | hijo izquierdo de 50 |
| 3 | 70 | 70 > 50 → derecha (vacía) | hijo derecho de 50 |
| 4 | 20 | 20 < 50 → 30; 20 < 30 → izquierda (vacía) | hijo izquierdo de 30 |
| 5 | 40 | 40 < 50 → 30; 40 > 30 → derecha (vacía) | hijo derecho de 30 |
| 6 | 60 | 60 > 50 → 70; 60 < 70 → izquierda (vacía) | hijo izquierdo de 70 |
| 7 | 80 | 80 > 50 → 70; 80 > 70 → derecha (vacía) | hijo derecho de 70 |

```
            50
          /    \
        30      70
       /  \    /  \
     20   40  60   80        altura 3 · in-order: 20, 30, 40, 50, 60, 70, 80
```

### 4.3 Prueba de escritorio: los tres casos de eliminación

| Paso | Elimina | Caso | Qué hace el algoritmo | Árbol resultante | In-order |
|---|---|---|---|---|---|
| 1 | 20 | **Hoja** (sin hijos) | `Locate`: 20 < 50 → 30 → 20 (padre 30). El hijo que sube es nulo: `30.Left = null`; se libera el nodo. | 50(30(·,40), 70(60,80)) | 30, 40, 50, 60, 70, 80 |
| 2 | 30 | **Un hijo** (derecho: 40) | `Locate`: 30 (padre 50). Sube su único hijo: `50.Left = 40`; se libera 30. | 50(40, 70(60,80)) | 40, 50, 60, 70, 80 |
| 3 | 50 | **Dos hijos** (40 y 70) | Sucesor in-order = mínimo del subárbol derecho: 70 → izquierda 60 → 60 no tiene izquierdo, es el sucesor (padre 70). Se **copia** 60 en la raíz y se elimina el nodo 60 original, que es hoja: `70.Left = null`. | 60(40, 70(·,80)) | **40, 60, 70, 80** |

```
 Después del paso 3:      60          ← raíz 60 (valor de verificación)
                         /  \
                       40    70
                               \
                                80
```

**Por qué el sucesor funciona:** es la clave más pequeña mayor que la eliminada; al ocupar su lugar, todo lo de la
izquierda sigue siendo menor y todo lo de la derecha mayor. El sucesor nunca tiene hijo izquierdo (si lo tuviera,
ese hijo sería menor y él no sería el mínimo), así que eliminarlo siempre cae en el caso 1 o 2.

### 4.4 Recorrido in-order iterativo (árbol final)

| Paso | Acción | Pila (cima → fondo) | Salida |
|---|---|---|---|
| 1 | Apilar la rama izquierda desde 60 | 40, 60 | — |
| 2 | Pop 40; su derecho es nulo | 60 | 40 |
| 3 | Pop 60; continuar en su derecho (70) y apilar su rama izquierda | 70 | 40, 60 |
| 4 | Pop 70; continuar en 80 y apilarlo | 80 | 40, 60, 70 |
| 5 | Pop 80; pila vacía y nodo nulo → fin | (vacía) | 40, 60, 70, 80 |

## 5. Catálogo: dos índices y barajado de Fisher–Yates

`MedicineCatalog` mantiene **dos índices sobre los mismos objetos** `Medicine` (sin copias):

```
              ┌─ BinarySearchTree<string, Medicine>  (clave: nombre)  → listado alfabético, altura h
 Medicine ◄───┤
              └─ ChainedHashTable<string, Medicine>  (clave: código)  → búsqueda O(1) promedio
```

Invariante: un medicamento está en el ABB si y solo si está en la tabla hash. El **alta** valida todo (nombre
repetido, caducidad posterior al 20/11/2026 y las reglas del dominio al crear el objeto) antes de tocar cualquier
índice, así que un error no deja los índices desfasados ni consume la clave `MED-…`. La **baja** quita de ambos.

**Por qué barajar:** el generador produce los medicamentos ordenados por código y, dentro de cada perfil, por
nombre. Insertar en orden creciente en un ABB pone cada clave a la derecha de la anterior: el árbol degenera en
una lista de altura n y la búsqueda pasa a O(n).

**Fisher–Yates:** se recorre una copia del arreglo de atrás hacia adelante; en cada posición `last` se elige al
azar una posición entre 0 y `last` y se intercambian. Todas las permutaciones son igual de probables; cuesta O(n).
Con semilla fija (2026) el árbol es el mismo en cada ejecución.

| Medición (valores reales de las pruebas) | Altura |
|---|---|
| 300 nombres ordenados, insertados **sin** barajar | 300 (degenerado) |
| 300 nombres ordenados, barajados (`SortedNames_ShuffledInsertion_AvoidsDegenerateTree`) | **17** |
| Los 300 medicamentos del escenario, barajados (`SampleCatalog_Has300InAlphabeticalOrderAndShallowTree`) | **20** |
| Altura mínima posible con 300 nodos (⌈log₂ 301⌉) | 9 |

La tabla hash del catálogo termina con **543 cubetas** para 300 medicamentos (α = 0.55).

## 6. Seguimiento de envíos por guía

`DispatchService` guarda los paquetes en dos tablas hash: **guía → paquete** (búsqueda de envíos) y
**pedido → paquete** (para despachar). Registrar un pedido agrega su paquete a ambas; revertir el registro lo quita
de ambas. Esto además mejoró `DispatchNext` de O(log n + v·p + q) a O(log n + v·p), porque localizar el paquete del
pedido ya no recorre una lista.

`TrackShipment(guía)` normaliza la guía (sin espacios, en mayúsculas), la busca en O(1) promedio y deduce la etapa
según dónde está el paquete: en un registro de despacho → **despachado en el vehículo X**; en el buffer → **en
recepción**; si no → **en la cola de despacho**. No se guarda un estado aparte que pudiera desincronizarse al
revertir operaciones.

## 7. Complejidad temporal y espacial

Notación: n = elementos, m = cubetas, α = n/m ≤ 0.75, h = altura del ABB, k = longitud de la clave.

| Estructura | Operación | Tiempo promedio | Peor caso | Espacio adicional |
|---|---|---|---|---|
| `PolynomialStringHash` | `ComputeHash` | O(k) | O(k) | O(1) |
| `ChainedHashTable` | `Add` | O(1) amortizado (+O(k) del hash) | O(n) (todas en una cubeta, o al redimensionar) | O(1) por entrada |
| | `Get`, `TryGet`, `ContainsKey` | O(1 + α) = O(1) | O(n) | O(1) |
| | `Remove` | O(1) | O(n) | O(1) |
| | `Resize` | O(n + m) | O(n + m) | O(m) del nuevo arreglo |
| | Estructura completa | — | — | O(n + m) |
| `BinarySearchTree` | `Insert`, `Find`, `TryFind`, `Remove` | O(log n) con claves aleatorias | O(n) (degenerado) | O(1) (iterativos) |
| | `ToInOrderArray` | O(n) | O(n) | O(n) del resultado + O(h) de la pila |
| | `Height` | O(n) | O(n) | O(h) de la pila |
| | Estructura completa | — | — | O(n) |
| `MedicineCatalog` | Carga inicial (barajado + 2 índices) | O(n log n) | O(n²) si el árbol degenerara | O(n) |
| | `Register`, `Remove` | O(log n + k) | O(n) | O(1) |
| | `FindByCode` | O(k) | O(n) | O(1) |
| | `GetAlphabetical` | O(n) | O(n) | O(n) |
| `DispatchService` | `TrackShipment` | O(k) + O(d + r) para deducir la etapa | O(q) | O(r) |
| Búsqueda secuencial (referencia) | Buscar | O(n) | O(n) | O(1) |

d = despachos, r = pedidos en recepción, q = paquetes registrados.

## 8. Benchmark de búsqueda: tabla hash vs ABB vs secuencial

### 8.1 Metodología

| Elemento | Valor |
|---|---|
| Motor | `Services/SearchBenchmark` (reutilizable por la pestaña de benchmarks de la Fase 6) |
| Prueba | `SearchBenchmarkReleaseTests.Search_HashAndTreeBeatSequential_AtEverySize` (`[BenchmarkFact]`, `Trait("Category","Benchmark")`) |
| Comando | `$env:PHARMACYLOGISTICS_BENCHMARKS='1'; dotnet test -c Release --filter "FullyQualifiedName~SearchBenchmarkReleaseTests" --logger "console;verbosity=detailed"` |
| Datos | n guías aleatorias distintas `PL-#########` con `Random(12345)`; las **tres estructuras se cargan con el mismo arreglo** |
| Búsquedas | 10,000 por repetición: mitad guías existentes elegidas al azar, mitad inexistentes (`PX-…`) |
| Repeticiones | Calentamiento de JIT de 250 ms por estructura (conjunto de 1,000 claves) + 1 corrida de calentamiento por tamaño que no cuenta + 5 repeticiones medidas con `Stopwatch`; se reporta el promedio |
| Antes de medir | `GC.Collect()` para que la basura de construir las estructuras no interrumpa la medición |
| Verificación | Cada búsqueda se compara con el resultado esperado en todas las repeticiones; columna "Verificado" |
| Comparaciones | Un comparador ordinal que cuenta cada comparación de claves, usado por igual en las tres estructuras |
| Entorno | Release · .NET 10.0.12 · X64 · Windows 10.0.26300 · Intel Core i5-13450HX (16 procesadores lógicos) · 2026-12-03 |

### 8.2 Resultados medidos (dos corridas completas, sin descartar ninguna)

Tiempo = promedio por repetición de 10,000 búsquedas, en milisegundos.

| Estructura | n | Corrida 1 (ms) | Corrida 2 (ms) | µs por búsqueda (corrida 2) | Comparaciones promedio por búsqueda | Teórica | Detalle de la estructura |
|---|---|---|---|---|---|---|---|
| Tabla hash | 10,000 | 1.271 | 0.424 | 0.042 | **0.92** | O(1) | 17,407 cubetas, α = 0.57, cadena máx. 5 |
| ABB | 10,000 | 11.351 | 1.580 | 0.158 | **16.52** | O(log n) | altura 33 (mínima 14) |
| Secuencial | 10,000 | 330.871 | 216.528 | 21.653 | **7,494.38** | O(n) | arreglo de 10,000 |
| Tabla hash | 50,000 | 1.701 | 0.805 | 0.080 | **1.03** | O(1) | 69,631 cubetas, α = 0.72, cadena máx. 7 |
| ABB | 50,000 | 9.883 | 2.107 | 0.211 | **19.04** | O(log n) | altura 38 (mínima 16) |
| Secuencial | 50,000 | 1,089.606 | 1,145.264 | 114.526 | **37,454.55** | O(n) | arreglo de 50,000 |
| Tabla hash | 100,000 | 0.882 | 0.459 | 0.046 | **1.04** | O(1) | 139,263 cubetas, α = 0.72, cadena máx. 7 |
| ABB | 100,000 | 4.825 | 2.613 | 0.261 | **19.83** | O(log n) | altura 41 (mínima 17) |
| Secuencial | 100,000 | 2,382.689 | 2,253.334 | 225.333 | **75,074.28** | O(n) | arreglo de 100,000 |

Todas las búsquedas fueron verificadas (`True`) en ambas corridas. Las comparaciones son idénticas en las dos
corridas porque los datos son deterministas.

**Eficiencia relativa** (tiempo secuencial ÷ tiempo de la estructura):

| n | Tabla hash (corrida 1 / 2) | ABB (corrida 1 / 2) |
|---|---|---|
| 10,000 | 260× / 510× | 29× / 137× |
| 50,000 | 641× / 1,423× | 110× / 544× |
| 100,000 | 2,700× / 4,911× | 494× / 863× |

### 8.3 Análisis: teoría contra medición

**Comparaciones (métrica exacta, sin ruido):**

- **Tabla hash:** la teoría del encadenamiento predice ≈ 1 + α/2 comparaciones para una búsqueda exitosa y ≈ α
  para una fallida. Con α = 0.72 y mitad de cada tipo: (1.36 + 0.72)/2 = **1.04**, exactamente lo medido con 50,000
  y 100,000; con α = 0.57: (1.285 + 0.57)/2 = 0.93 ≈ **0.92** medido. **No crece con n: O(1).**
- **ABB:** de 10,000 a 100,000 claves (×10) las comparaciones pasan de 16.5 a 19.8 (+3.3 ≈ log₂ 10). **Crecen como
  log n.** La altura real (33–41) es mayor que la mínima (14–17) pero del mismo orden logarítmico, como se espera en
  un ABB sin balanceo con inserción aleatoria.
- **Secuencial:** con mitad de aciertos (n/2 comparaciones en promedio) y mitad de fallos (n), se esperan 0.75 n:
  7,500 / 37,500 / 75,000; se midieron 7,494 / 37,455 / 75,074. **Crece linealmente: O(n).**

**Tiempos:**

- **Secuencial:** de 10,000 a 50,000 y a 100,000 el tiempo crece ×5.3 y ×10.4 (corrida 2), como predice O(n)
  (×5 y ×10).
- **Tabla hash y ABB:** sus tiempos son de 0.4 a 11 ms por repetición, del mismo orden que el ruido del sistema, y
  **no siempre crecen con n** (por ejemplo, la tabla hash midió menos con 100,000 que con 50,000 en ambas
  corridas, y el ABB con 10,000 varió de 11.4 a 1.6 ms entre corridas). Las causas probables son el estado de la
  caché y el planificador del sistema; el procesador es híbrido (núcleos de rendimiento y de eficiencia) y
  Windows puede mover el hilo entre ellos. **Esto es una hipótesis, no algo medido.** Por eso la conclusión sobre su
  crecimiento se apoya en las comparaciones, que son exactas.
- **Conclusión:** en todos los tamaños y en ambas corridas, la tabla hash y el ABB superan a la búsqueda secuencial
  por al menos 29× (y hasta 4,911×), y la ventaja crece con n, tal como predice comparar O(1) y O(log n) contra O(n).
  La tabla hash es la más rápida para buscar por clave exacta; el ABB es la única de las tres que además entrega
  los datos ordenados (recorrido in-order), por eso el catálogo usa ambas.

## 9. Interfaz: pestaña "Catálogo y Búsqueda"

| Contenedor (Dock) | Controles | Función |
|---|---|---|
| `grpTrackingSearch` "Buscar envío por número de guía (tabla hash)" (Top, 110) | `lblTrackingNumber`, `txtTrackingNumber`, `btnSearchTracking`, `lblTrackingResult` | RF-10: guía → pedido, cliente, destino, CP, peso, prioridad y etapa |
| `grpNewMedicine` "Alta de medicamento" (Right, 300) | `lblMedicineName`/`txtMedicineName`, `lblStorageType`/`cmbStorageType`, `lblWeight`/`nudWeightKg`, `lblPrice`/`nudPrice`, `lblBatchQuantity`/`nudBatchQuantity`, `lblExpiration`/`dtpExpiration`, `btnAddMedicine` | RF-13 (alta) |
| `grpMedicineDetail` "Lotes del medicamento" (Bottom, 170) | `dgvBatches`, `btnRemoveMedicine` | RF-12 (lotes y caducidades) y RF-13 (baja) |
| `grpCatalog` (Fill) | `pnlCatalogSearch` (`lblMedicineCode`, `txtMedicineCode`, `btnSearchMedicine`, `lblCatalogInfo`) y `dgvCatalog` | RF-11 (in-order del ABB), RF-12 (búsqueda por clave), RF-14 (almacenamiento) |

El título de `grpCatalog` muestra el número de medicamentos, la altura del ABB y las cubetas de la tabla hash. El
combo de medicamentos de la pestaña "Pedidos y Despacho" se alimenta del catálogo en orden alfabético y se
actualiza tras cada alta o baja. Todas las acciones pasan por `RunUserAction`, el único `try/catch` del formulario.

## 10. Matriz de casos de prueba

Resultados de `dotnet test` (Debug) del 2026-12-03: **183 correctas, 2 omitidas** (los dos benchmarks, que se
ejecutan a demanda en Release), **0 con error**.

### 10.1 Estructuras de datos

| ID | Prueba | Entrada | Esperado | Obtenido |
|---|---|---|---|---|
| CP-4-01 | `ComputeHash_KnownValues_FollowHornerFormula` | "", "a", "ab" | 0, 97, 97·31 + 98 | ✅ Igual al esperado |
| CP-4-02 | `ComputeHash_IsDeterministicAndPositionSensitive` | "PL-000123" dos veces; "PL-12" y "PL-21" | Mismo valor; valores distintos | ✅ Igual al esperado |
| CP-4-03 | `ComputeHash_LongKeysThatOverflow_AreNeverNegative` | 1,000 cadenas de 40 caracteres | Hash ≥ 0 | ✅ Igual al esperado |
| CP-4-04 | `ComputeHash_Null_ThrowsArgumentNullException` | null | `ArgumentNullException` | ✅ Igual al esperado |
| CP-4-05 | `VerificationValues_Capacity4_Insert20_AllRetrievableAndResized` | Capacidad 4, 20 guías | Count 20, todas recuperables, 3 redimensionamientos, capacidad 39, α ≤ 0.75 | ✅ Igual al esperado |
| CP-4-06 | `VerificationValues_DuplicateKey_ThrowsDuplicateKeyException` | Add PL-000001 dos veces | `DuplicateKeyException` con la clave; Count 1 | ✅ Igual al esperado |
| CP-4-07 | `VerificationValues_TryGetMissingKey_ReturnsFalse` | TryGet PL-999999 | `false` | ✅ Igual al esperado |
| CP-4-08 | `Get_MissingKey_ThrowsItemNotFoundExceptionWithSpanishMessage` | Get en tabla vacía | `ItemNotFoundException` con "tabla hash" | ✅ Igual al esperado |
| CP-4-09 | `Remove_ExistingKey_LeavesOthersRetrievable` | 10 guías, eliminar la 5 | Count 9; las demás se recuperan; eliminarla otra vez lanza excepción | ✅ Igual al esperado |
| CP-4-10 | `Collisions_AllKeysInOneBucket_HeadMiddleAndTailRemovalsWork` | Hash constante, A–D | Cadena de 4; eliminar D, B, A deja C | ✅ Igual al esperado |
| CP-4-11 | `TenThousandKeys_KeepShortChainsAndLoadFactor` | 10,000 guías | α ≤ 0.75 y cadena máx. < 20 | ✅ Igual al esperado |
| CP-4-12 | `NullArguments_ThrowArgumentNullException` (tabla) | Clave nula, función nula, capacidad 0 | Excepciones de argumento | ✅ Igual al esperado |
| CP-4-13 | `VerificationValues_Insert_InOrderIsSorted` | 50, 30, 70, 20, 40, 60, 80 | In-order 20…80; raíz 50; altura 3 | ✅ Igual al esperado |
| CP-4-14 | `VerificationValues_RemoveLeafOneChildTwoChildren_RootBecomes60` | Eliminar 20, 30, 50 | In-order 40, 60, 70, 80; raíz 60; Count 4 | ✅ Igual al esperado |
| CP-4-15 | `FindAndTryFind_ExistingAndMissingKeys` | Buscar 60 y 65 | 60; `false`; excepción en español | ✅ Igual al esperado |
| CP-4-16 | `Insert_DuplicateKey_ThrowsAndKeepsTree` | Insertar 40 otra vez | `DuplicateKeyException`; árbol igual | ✅ Igual al esperado |
| CP-4-17 | `Remove_MissingKey_ThrowsItemNotFoundException` | Eliminar 99 | Excepción; Count 7 | ✅ Igual al esperado |
| CP-4-18 | `Remove_RootUntilEmpty_LeavesValidEmptyTree` | Eliminar las 7 claves empezando por la raíz | Count 0, altura 0, in-order vacío, `RootKey` lanza excepción | ✅ Igual al esperado |
| CP-4-19 | `SortedInsertion_DegeneratesIntoListWithoutStackOverflow` | 1…10,000 en orden | Altura 10,000; in-order completo sin desbordar la pila | ✅ Igual al esperado |
| CP-4-20 | `RandomInsertion_ThousandKeys_StaysShallowAndSorted` | 1,000 claves aleatorias | In-order creciente; altura < 40 | ✅ Igual al esperado |
| CP-4-21 | `NullArguments_ThrowArgumentNullException` (ABB) | Clave o comparador nulos | `ArgumentNullException` | ✅ Igual al esperado |

### 10.2 Servicios

| ID | Prueba | Entrada | Esperado | Obtenido |
|---|---|---|---|---|
| CP-4-22 | `SampleCatalog_Has300InAlphabeticalOrderAndShallowTree` | Escenario (300) | 300 en orden alfabético español; altura ≤ 30 (real: 20) | ✅ Igual al esperado |
| CP-4-23 | `SortedNames_ShuffledInsertion_AvoidsDegenerateTree` | 300 nombres ordenados | Altura ≤ 30 (real: 17) | ✅ Igual al esperado |
| CP-4-24 | `GetAlphabetical_SpanishAccentsAndCase_SortLikeADictionary` | Zinc, Amoxicilina, Ácido fólico, acetato de calcio | acetato, Ácido, Amoxicilina, Zinc | ✅ Igual al esperado |
| CP-4-25 | `FindByCode_ExistingIgnoringCaseAndSpaces` | "MED-0150" y "  med-0150 " | MED-0150 | ✅ Igual al esperado |
| CP-4-26 | `FindByCode_Missing_ThrowsCatalogExceptionAndTryFindIsFalse` | MED-9999, "   " | `CatalogException` con la clave; `false` | ✅ Igual al esperado |
| CP-4-27 | `Register_AssignsNextCodeAndIndexesInBothStructures` | Alta sobre el escenario | MED-0301, lote L0301-1, Count 301, en ambos índices | ✅ Igual al esperado |
| CP-4-28 | `Register_DuplicateNameIgnoringCase_ThrowsAndDoesNotConsumeCode` | "PARACETAMOL" con "Paracetamol" existente | `CatalogException`; la siguiente alta es MED-0002 | ✅ Igual al esperado |
| CP-4-29 | `Register_ExpirationNotAfterReferenceDate_ThrowsCatalogException` | Caducidad 20/11/2026 | `CatalogException` "caducidad" | ✅ Igual al esperado |
| CP-4-30 | `Register_InvalidWeight_ThrowsDomainValidationAndLeavesCatalogIntact` | Peso 0 | `DomainValidationException`; Count 0; la siguiente alta es MED-0001 | ✅ Igual al esperado |
| CP-4-31 | `Remove_TakesMedicineOutOfBothIndexes` | Baja de "med-0010" | Count 299; no se encuentra; segunda baja lanza excepción | ✅ Igual al esperado |
| CP-4-32 | `Remove_ThenRegisterSameName_IsAllowed` | Baja y nueva alta de Paracetamol | Alta MED-0002 | ✅ Igual al esperado |
| CP-4-33 | `NullArguments_ThrowArgumentNullException` (catálogo) | Arreglo o registro nulos | `ArgumentNullException` | ✅ Igual al esperado |
| CP-4-34 | `TrackShipment_OrderInQueue_IsPendingIgnoringCaseAndSpaces` | "  pl-000001 " | En cola; pedido PED-0001; sin vehículo | ✅ Igual al esperado |
| CP-4-35 | `TrackShipment_AfterDispatch_IsDispatchedWithVehicle` | Despachar y buscar | Despachado en PHL-101 | ✅ Igual al esperado |
| CP-4-36 | `TrackShipment_NewOrder_IsSearchableFromReceptionToQueue` | Registrar y clasificar | En recepción → en cola | ✅ Igual al esperado |
| CP-4-37 | `TrackShipment_AfterUndoingRegistration_IsNoLongerFound` | Registrar y revertir | No se encuentra; excepción "no existe la guía"; la guía se reutiliza | ✅ Igual al esperado |
| CP-4-38 | `TryTrackShipment_EmptyOrUnknown_ReturnsFalse` | "", PL-999999 | `false` | ✅ Igual al esperado |
| CP-4-39 | `SampleScenario_All80TrackingNumbersAreSearchable` | PL-000001…080 | Todas se encuentran | ✅ Igual al esperado |
| CP-4-40 | `Constructor_DuplicateTrackingNumber_ThrowsDuplicateKeyException` | Dos paquetes con la misma guía | `DuplicateKeyException` | ✅ Igual al esperado |
| CP-4-41 | `Run_SmallSizes_ReturnsVerifiedResultsInStructureOrder` | n = 200 y 1,000 | 6 resultados verificados en orden hash, ABB, secuencial | ✅ Igual al esperado |
| CP-4-42 | `Run_Comparisons_HashBelowTreeBelowSequential` | n = 1,000 | hash < 5, ABB < 40, secuencial > 500 comparaciones | ✅ Igual al esperado |
| CP-4-43 | `Run_CancelledToken_ThrowsOperationCanceledException` | Token cancelado | `OperationCanceledException` | ✅ Igual al esperado |
| CP-4-44 | `Constructor_InvalidSettings_Throws` | Parámetros nulos, tamaño 0, 0 repeticiones | Excepciones de argumento | ✅ Igual al esperado |
| CP-4-45 | `Search_HashAndTreeBeatSequential_AtEverySize` (Release) | 10,000 / 50,000 / 100,000 | Todo verificado; hash y ABB más rápidos que secuencial | ✅ Igual al esperado (sección 8, dos corridas) |

### 10.3 Pruebas manuales de la interfaz

| ID | Pasos | Resultado esperado |
|---|---|---|
| CP-4-M1 | Abrir la pestaña "Catálogo y Búsqueda" | 300 medicamentos en orden alfabético; el título muestra altura 20 y 543 cubetas. |
| CP-4-M2 | Buscar la guía `pl-000001` | Se muestra el pedido, cliente, destino, CP, peso, prioridad y "en la cola de despacho". |
| CP-4-M3 | Despachar en la otra pestaña y volver a buscar esa guía | "despachado en el vehículo PHL-…". |
| CP-4-M4 | Buscar la guía `PL-999999` | Aviso "No se pudo buscar el envío: no existe la guía…". |
| CP-4-M5 | Buscar la clave `MED-0150` | Se selecciona su fila y se muestran sus lotes. |
| CP-4-M6 | Dar de alta un medicamento con nombre nuevo | Aparece como MED-0301 en su posición alfabética y en el combo de la pestaña de pedidos. |
| CP-4-M7 | Dar de alta con un nombre existente o caducidad pasada | Aviso en español; el catálogo no cambia. |
| CP-4-M8 | Seleccionar un medicamento y "Dar de baja" | Desaparece del catálogo y del combo de pedidos. |
| CP-4-M9 | Abrir `MainForm.cs` en el diseñador de Visual Studio | Se abre sin errores con los controles de la sección 9. |

## 11. Diagramas

Diagrama de clases: [`diagramas/fase-4-clases.puml`](diagramas/fase-4-clases.puml)
([PNG](diagramas/fase-4-clases.png)).

![Diagrama de clases de la Fase 4](diagramas/fase-4-clases.png)

## 12. Decisiones de diseño

1. **Encadenamiento separado** en lugar de direccionamiento abierto: eliminar es simple (puentear un nodo) y el
   rendimiento se degrada suavemente si la carga sube.
2. **Capacidad 2m + 1 (impar) al redimensionar:** los residuos de hashes consecutivos se reparten mejor que con
   potencias de 2.
3. **Comparador de igualdad inyectable** en la tabla hash (`IEqualityComparer<TKey>`, por omisión el de .NET): permite
   contar comparaciones reales en el benchmark sin modificar la tabla.
4. **ABB iterativo con pila propia:** evita desbordar la pila de llamadas con árboles degenerados de 100,000 nodos
   (Fase 6).
5. **Eliminación con sucesor por copia:** se copia el par del sucesor y se elimina su nodo (caso 1 o 2), en vez de
   reenlazar cuatro referencias.
6. **Dos índices sobre los mismos objetos** en el catálogo y en el despacho: sin copias de datos; cada índice
   responde a una pregunta distinta (orden alfabético o búsqueda exacta).
7. **Etapa del envío deducida, no almacenada:** siempre es coherente con la bitácora de reversión.

## 13. Trazabilidad

| Requerimiento | Implementación | Pruebas |
|---|---|---|
| RF-09 Guía única | `DispatchService.AddPackage` (tabla hash por guía) | CP-4-37, CP-4-40 |
| RF-10 Buscar envío por guía | `DispatchService.TrackShipment`, `grpTrackingSearch` | CP-4-34..39 |
| RF-11 Catálogo alfabético | `MedicineCatalog.GetAlphabetical` (in-order del ABB) | CP-4-13, 22, 24 |
| RF-12 Buscar por clave | `MedicineCatalog.FindByCode` (tabla hash), `dgvBatches` | CP-4-25, 26 |
| RF-13 Alta y baja | `MedicineCatalog.Register` / `Remove` | CP-4-14, 27..32 |
| RF-14 Tipo de almacenamiento | Columna "Almacenamiento" de `dgvCatalog` | CP-4-M1 |
| Rúbrica: búsqueda O(1)/O(log n) y benchmark | `SearchBenchmark` | CP-4-41..45, sección 8 |
