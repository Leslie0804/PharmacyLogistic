# Fase 6 — Ordenamiento masivo y benchmarks

## 1. Objetivo

Ordenar los paquetes de la cadena de farmacias por **peso**, **código postal** o **urgencia** con un QuickSort propio
que no degenere con datos ordenados, inversos, repetidos ni con 100,000 elementos, y medir su rendimiento real con un
motor de benchmark que compare la complejidad teórica O(n log n) contra la empírica. La pestaña "Ordenamiento y
Benchmarks" ejecuta los benchmarks (de ordenamiento y de búsqueda) en segundo plano, con barra de progreso, botón
"Cancelar", tabla de resultados de solo lectura y dos gráficas GDI+.

Requerimientos y casos de uso cubiertos (Fase 1): **RF-20** (ordenar paquetes), **RF-21** (benchmarks con 10,000,
50,000 y 100,000 elementos), **RF-22** (cancelar), **RF-23** (curva teórica contra empírica); **CU-09** Ordenar
paquetes, **CU-10** Ejecutar benchmark y **CU-11** Cancelar benchmark.

## 2. Decisiones aprobadas

| Tema | Decisión |
|---|---|
| Pivote | Mediana de tres (primero, central y último), sin aleatoriedad: el resultado y los conteos son deterministas. |
| Urgencia | Misma prioridad del despacho (RN-08): Express > Estándar; los pedidos refrigerados se promueven a Express. Desempate por peso de mayor a menor y al final por número de guía. |
| Comparadores | Clase base abstracta `PackageComparer` (validación de nulos y desempate por guía) con tres derivadas. |
| Medición de tiempo | `Stopwatch` (opción A): una corrida de calentamiento antes de medir, 5 repeticiones por tamaño y se reporta la **mediana**. |
| Tipos de datos | Enumeración `SortDataKind` (aleatorio, ordenado, inverso). |
| Gráfica de tiempo | Constante c de c·n·log₂ n ajustada por **mínimos cuadrados con los tres tamaños**, no solo con 100,000. |
| Segunda gráfica | Comparaciones medidas contra n·log₂ n **sin ajuste**. |
| Benchmark de búsqueda | Se ejecuta desde la misma pestaña con el selector "Ordenamiento / Búsqueda" (motor de la Fase 4). |
| Ejecución | En segundo plano (`Task.Run`) para que la interfaz nunca se congele. |

**Nota sobre la sección 9 de las instrucciones:** pide "tiempo promedio". Para el ordenamiento se reporta la mediana
(decisión aprobada en la Etapa 6.2) porque una sola repetición interrumpida por el sistema operativo arrastra el
promedio; el resultado conserva también el promedio, el mínimo y el máximo. El benchmark de búsqueda conserva el
promedio de la Fase 4.

## 3. QuickSort propio (`Algorithms/QuickSorter<T>`)

### 3.1 Idea

QuickSort elige un **pivote**, **particiona** el arreglo en dos partes (a la izquierda los menores o iguales, a la
derecha los mayores o iguales) y ordena cada parte de la misma forma. No necesita memoria extra para los datos: todo se
hace intercambiando elementos dentro del mismo arreglo (ordenamiento *in situ*).

`QuickSorter<T>` implementa `ISorter<T>` (Fase 2) y es **sin estado**: cada llamada a `Sort` crea un objeto interno
`SortRun` con el arreglo, el comparador y los contadores de comparaciones e intercambios, que se devuelven en un
`SortStatistics`. Así el mismo objeto puede usarse desde varios hilos o varias veces sin mezclar conteos.

### 3.2 Las tres decisiones que lo hacen robusto

1. **Pivote por mediana de tres** (`OrderMedianOfThree`). Ordena entre sí las posiciones `low`, `middle` y `high` y
   toma como pivote la del centro. Con datos ya ordenados o inversos, la mediana de tres es exactamente el elemento
   central y cada partición divide a la mitad. Con un pivote fijo en un extremo, esos mismos datos producirían
   particiones de tamaño 0 y n−1, es decir, O(n²). Además deja en `items[low]` un valor ≤ pivote y en `items[high]`
   uno ≥ pivote, que sirven de **centinelas**: los índices de la partición no pueden salirse del rango, así que no hay
   que comparar índices en cada paso.
2. **Partición de Hoare que se detiene en los iguales** (`Partition`, `NextNotLessThan`, `PreviousNotGreaterThan`).
   Los índices avanzan mientras el elemento sea estrictamente menor (o mayor) que el pivote; al encontrar un elemento
   **igual**, se detienen y lo intercambian. Con muchos valores repetidos esto reparte los iguales entre las dos
   mitades. Si los iguales se fueran todos a un lado (como en la partición de Lomuto), un arreglo de 100,000 valores
   iguales costaría O(n²).
3. **Recursión sobre la parte menor e iteración sobre la mayor** (`SortRange`). Después de partir, se llama
   recursivamente solo para la parte más pequeña y la más grande se sigue procesando en el mismo ciclo `while`
   (eliminación de la recursión de cola). Como la parte menor tiene a lo más la mitad de los elementos, la profundidad
   de la pila de llamadas es como máximo log₂ n: **17 niveles con 100,000 elementos**, incluso en el peor caso. La
   pila de llamadas nunca se desborda.

Los rangos de 3 elementos o menos se ordenan directamente con la misma mediana de tres (`SortSmallRange`): ordenar
`low`, `middle` y `high` deja ordenado cualquier rango de 2 o 3 elementos.

**Invariante del ciclo de `SortRange`:** todo lo que quedó a la izquierda del rango `[low, high]` que falta procesar es
≤ que cualquier elemento del rango, y todo lo que quedó a la derecha es ≥. Por eso, cuando cada rango pendiente queda
ordenado, el arreglo completo queda ordenado.

**Invariante de la partición:** al terminar, todo `[low, split]` es ≤ pivote y todo `[split + 1, high]` es ≥ pivote,
con `low ≤ split < high`. Ninguna parte queda vacía, así que el ciclo siempre avanza (no hay ciclo infinito).

### 3.3 Prueba de escritorio con [5, 1, 4, 2, 3] (valor de verificación)

| Paso | Operación | Arreglo | Comparaciones | Intercambios |
|---|---|---|---|---|
| 1 | `SortRange(0, 4)`: 5 elementos > 3, se particiona. | [5, 1, 4, 2, 3] | 0 | 0 |
| 2 | Mediana de tres: 4 < 5 → intercambia posiciones 0 y 2. | [4, 1, 5, 2, 3] | 1 | 1 |
| 3 | 3 < 4 → intercambia 0 y 4. | [3, 1, 5, 2, 4] | 2 | 2 |
| 4 | 4 < 5 → intercambia 2 y 4. Pivote = items[2] = **4**. | [3, 1, 4, 2, 5] | 3 | 3 |
| 5 | `left` avanza: 3 < 4, 1 < 4, se detiene en 4 (igual) → left = 2. | — | 6 | 3 |
| 6 | `right` retrocede: 5 > 4, se detiene en 2 → right = 3. | — | 8 | 3 |
| 7 | left < right → intercambia 2 y 3. | [3, 1, 2, 4, 5] | 8 | 4 |
| 8 | `left` se detiene en 4 (pos. 3); `right` se detiene en 2 (pos. 2); se cruzan → split = 2. | — | 10 | 4 |
| 9 | Partes [0, 2] (3 elementos) y [3, 4] (2). La izquierda no es menor, así que se llama recursivamente a la derecha. | — | 10 | 4 |
| 10 | `SortSmallRange(3, 4)`: mediana de tres sobre [4, 5], ya ordenado. | [3, 1, 2, 4, 5] | 13 | 4 |
| 11 | El ciclo sigue con [0, 2]: 3 elementos → `SortSmallRange`. 1 < 3 → intercambia 0 y 1. | [1, 3, 2, 4, 5] | 14 | 5 |
| 12 | 2 < 1 no. 2 < 3 → intercambia 1 y 2. | **[1, 2, 3, 4, 5]** | 16 | 6 |

Resultado: **[1, 2, 3, 4, 5]** con **16 comparaciones y 6 intercambios**. La prueba
`VerificationValues_FiveElements_AreSorted` verifica el arreglo y también estos dos conteos.

### 3.4 Casos de borde

| Caso | Comportamiento | Evidencia |
|---|---|---|
| Arreglo nulo o comparador nulo | `ArgumentNullException` con mensaje en español. | `NullArguments_ThrowArgumentNullException` |
| Vacío o de un elemento | No se compara ni se intercambia nada. | `EmptyAndSingleElement_AreUnchangedWithoutComparisons` |
| Ya ordenado (100,000) | Divide a la mitad; ≈ 1.05·n·log₂ n comparaciones. | `LargeAlreadySorted_IsNotQuadratic` |
| Inverso (100,000) | Igual que el ordenado, con n/2 intercambios. | `LargeReversed_IsNotQuadratic` |
| Todos iguales (100,000) | Los iguales se reparten: O(n log n). | `LargeAllEqual_IsNotQuadratic` |
| Pocos valores distintos (100,000 con 3 valores) | Permutación ordenada correcta. | `LargeFewDistinctValues_IsSortedPermutation` |
| "Montaña" (100,000) | Ver 3.5. | `LargeOrganPipe_IsSortedAndGrowsLikeNLogNNotQuadratic` |

Las pruebas de 100,000 elementos tienen límite de 5 segundos y, salvo la montaña, comprueban que las comparaciones no
pasen de 3·n·log₂ n.

### 3.5 El caso "montaña" (organ pipe)

Un arreglo que sube y luego baja es un caso conocido que perjudica a la mediana
de tres: el primero y el último son pequeños y el central es el máximo, así que la mediana elegida es un valor pequeño
y la primera partición queda desbalanceada. Las particiones siguientes ya no conservan la forma de montaña, por lo que
el algoritmo no cae en O(n²), pero sí usa una constante mayor.

En las pruebas se usa una permutación de 0..n−1 con esa forma: los pares en orden creciente en la primera mitad y los
impares en orden decreciente en la segunda (por ejemplo, con n = 8: [0, 2, 4, 6, 7, 5, 3, 1]).

Mediciones de comparaciones (conteos exactos, deterministas):

| n | Comparaciones / (n·log₂ n) | Comentario |
|---|---|---|
| 12,500 | 3.118 | |
| 25,000 | 3.346 | |
| 50,000 | 3.398 | 2,651,827 comparaciones |
| 100,000 | 3.628 | 6,025,422 comparaciones (×2.27 respecto a 50,000) |
| 200,000 | 3.824 | |
| 400,000 | 3.962 | |
| 800,000 | 4.215 | |
| 1,600,000 | 4.277 | |

Como referencia, con datos aleatorios la razón es ≈ 1.25–1.30 y con datos ordenados ≈ 1.04–1.06.

**Interpretación.** Al duplicar n, las comparaciones crecen ≈ ×2.2. Un algoritmo n·log n predice ×2.1 y uno n²
predice ×4. La razón crece lentamente (de 3.1 a 4.3 al multiplicar n por 128), así que en estos tamaños se comporta
como n·log n con una constante entre 3 y 4 veces mayor, lejos del cuadrático. La prueba comprueba ese crecimiento
(razón de duplicación < 3) en lugar del tope de 3·n·log₂ n, que la montaña rebasa.

**Limitación honesta.** La mediana de tres no elimina el peor caso O(n²): existen entradas construidas a propósito
("asesinas de la mediana de tres") que lo provocan. Un pivote aleatorio o un cambio a HeapSort al superar cierta
profundidad (Introsort) lo evitarían, pero se eligió la mediana de tres por ser determinista y fácil de explicar.
Aun en ese peor caso, la recursión sobre la parte menor garantiza que la pila no se desborda.

## 4. Comparadores de paquetes (`Domain/`)

| Clase | Criterio | Desempate |
|---|---|---|
| `PackageWeightComparer` | Peso ascendente (ligero → pesado). | Número de guía. |
| `PackagePostalCodeComparer` | Código postal (comparación ordinal de 5 dígitos). | Número de guía. |
| `PackageUrgencyComparer` | RN-08: Express > Estándar; los pedidos refrigerados son Express. | Peso descendente y luego número de guía. |

`PackageComparer` (abstracta) concentra lo común: valida que ningún paquete sea nulo ("No se puede comparar un paquete
nulo.") y, si el criterio empata, desempata por número de guía con `string.CompareOrdinal`. Las derivadas solo
implementan `CompareByCriterion`. Como los números de guía son únicos, **ningún par de paquetes distintos empata**: el
resultado es determinista aunque QuickSort no sea estable.

## 5. Servicio de ordenamiento (`Services/PackageSortingService`)

Recibe el `SampleScenario` y un `ISorter<Package>` (inversión de dependencias: la interfaz no sabe que es QuickSort).
`Sort(PackageSortCriterion)` ordena **una copia** de los paquetes del escenario con el comparador del criterio y
devuelve un `PackageSortResult` con el criterio, los paquetes ordenados y las estadísticas. El escenario original no
cambia. Con los 80 paquetes del escenario, ordenar por urgencia cuesta 660 comparaciones y 148 intercambios.

## 6. Motor de benchmark (`Services/SortBenchmark`)

### 6.1 Metodología

| Aspecto | Implementación |
|---|---|
| Tamaños | 10,000, 50,000 y 100,000 (`SortBenchmarkSettings.Sizes`). |
| Datos | Semilla fija `new Random(12345)`. El arreglo **ordenado** se construye con sumas acumuladas de saltos aleatorios de 0 a 99, por lo que tiene algunos valores repetidos. El **aleatorio** es una mezcla de Fisher-Yates de ese mismo arreglo y el **inverso** es su reverso: los tres tienen exactamente los mismos valores. |
| Copias idénticas | Antes de cada corrida se copia el arreglo original a un búfer (`SortWorkload.PrepareCopy`, que en la Fase 6 se llamaba `CopyTo`); el algoritmo nunca recibe datos ya ordenados por una corrida anterior. |
| Calentamiento | 1 s ordenando arreglos de 10,000 de los tres tipos (`WarmUpJit`), y además una corrida verificada sin medir antes de cada medición. |
| Repeticiones | 5 por medición; se reporta la mediana, además del promedio, el mínimo y el máximo. |
| Medición | `Stopwatch` solo alrededor de `Sort`; antes de cada corrida se fuerza la recolección de basura para que el GC no interrumpa la medición. |
| Verificación | Cada corrida compara el resultado, elemento por elemento, contra el arreglo ordenado conocido (`MatchesSorted`). Si alguna falla, el resultado queda marcado como no verificado y la interfaz pinta la fila de rojo con "ERROR". |
| Prioridad | `MeasurementPriority` sube la prioridad del proceso (alta) y del hilo (máxima) mientras se mide y la restaura al terminar. |
| Avance y cancelación | `IProgress<SortBenchmarkResult>` reporta cada resultado en cuanto se mide; el `CancellationToken` se revisa antes de cada repetición. |

### 6.2 Por qué `Stopwatch` mide tiempo de CPU en este caso

El benchmark corre en **un solo hilo** y el código medido **no espera nada**: no lee archivos, no usa red, no bloquea
ni duerme. Mientras el `Stopwatch` corre, el hilo está ejecutando instrucciones del algoritmo todo el tiempo, así que
el tiempo transcurrido (de reloj) coincide con el tiempo de CPU del hilo. La única diferencia posible es que el sistema
operativo le quite el núcleo al hilo por un momento; para reducir ese efecto se sube la prioridad y se reporta la
mediana de 5 repeticiones.

**Por qué se descartó `Process.TotalProcessorTime`:**

1. **Resolución insuficiente.** En Windows este contador avanza en saltos de ≈ 15.6 ms (el *tick* del planificador).
   Ordenar 10,000 elementos tarda menos de 1 ms, así que la mayoría de las mediciones darían 0 ms o 15.6 ms. El
   `Stopwatch` tiene resolución de ≈ 100 ns.
2. **Mide todo el proceso, no solo el algoritmo.** Suma el tiempo de **todos** los hilos del proceso: el recolector de
   basura, el compilador JIT en segundo plano y el hilo de la interfaz. Con la aplicación abierta, ese tiempo ajeno se
   sumaría al del QuickSort.

### 6.3 Dos problemas de medición que se encontraron y cómo se resolvieron

1. **Compilación por niveles del JIT.** .NET compila primero cada método con una versión rápida de generar pero lenta
   de ejecutar, y la reemplaza por la versión optimizada después de usarse un rato. Con un calentamiento de 250 ms, las
   primeras mediciones salían **hasta 5 veces** más lentas. Se subió a **1 s** ordenando los tres tipos de datos, más
   una corrida sin medir antes de cada medición. El mismo problema apareció en el benchmark de búsqueda (el ABB con
   10,000 claves salía 3 veces más lento que con 100,000), así que `SearchBenchmarkSettings.JitWarmUpDuration` también
   quedó configurable, con 1 s por omisión. Las pruebas funcionales usan 0 porque no miden tiempos.
2. **Procesador híbrido.** El equipo de medición (Intel Core i5-13450HX: 6 núcleos de rendimiento y 4 de eficiencia,
   plan de energía "Equilibrado", OBS y Spotify abiertos) puede ejecutar el hilo en un núcleo rápido o en uno lento. Un
   cambio de núcleo a mitad de la medición triplicaba el tiempo. Se agregó `MeasurementPriority`, pero entre corridas
   independientes la variación sigue siendo de **hasta 4 veces**. Por eso se reportan cinco corridas completas y las
   **comparaciones**, que no dependen del equipo, son la evidencia principal de la complejidad.

Para mediciones más estables se recomienda cerrar otras aplicaciones y usar el plan "Máximo rendimiento".

## 7. Resultados del benchmark de ordenamiento (Release)

Se ejecutó cinco veces de forma independiente con:

```powershell
$env:PHARMACYLOGISTICS_BENCHMARKS="1"
dotnet test PharmacyLogistics.Tests -c Release --filter "FullyQualifiedName~SortBenchmarkReleaseTests" --logger "console;verbosity=detailed"
```

La salida completa, sin editar, está en [`benchmarks/fase-6-ordenamiento-release.txt`](benchmarks/fase-6-ordenamiento-release.txt)
(.NET 10.0.12, x64, Windows 10.0.26300, 2026-12-06). **Las 45 mediciones quedaron verificadas.**

### 7.1 Tiempos y operaciones

"Mediana de corridas" es la mediana, entre las 5 corridas, de la mediana de 5 repeticiones de cada corrida. "Mejor"
es la corrida más rápida y "Rango" va de la más rápida a la más lenta.

| n | Datos | Mediana de corridas (ms) | Mejor (ms) | Rango (ms) | Comparaciones | Comp. / (n log₂ n) | Intercambios |
|---|---|---|---|---|---|---|---|
| 10,000 | Aleatorio | 0.966 | 0.716 | 0.72–3.09 | 170,616 | 1.284 | 34,577 |
| 10,000 | Ordenado | 0.247 | 0.169 | 0.17–0.92 | 148,745 | 1.119 | 83 |
| 10,000 | Inverso | 0.204 | 0.182 | 0.18–0.85 | 148,746 | 1.119 | 5,085 |
| 50,000 | Aleatorio | 5.520 | 3.910 | 3.91–16.73 | 1,004,024 | 1.286 | 198,342 |
| 50,000 | Ordenado | 2.205 | 0.915 | 0.92–4.79 | 825,507 | 1.058 | 325 |
| 50,000 | Inverso | 1.874 | 0.931 | 0.93–4.68 | 825,508 | 1.058 | 25,327 |
| 100,000 | Aleatorio | 12.893 | 8.632 | 8.63–35.52 | 2,091,039 | 1.259 | 423,791 |
| 100,000 | Ordenado | 2.905 | 1.808 | 1.81–10.20 | 1,751,152 | 1.054 | 666 |
| 100,000 | Inverso | 2.977 | 1.727 | 1.73–9.63 | 1,751,153 | 1.054 | 50,668 |

Las comparaciones y los intercambios fueron **idénticos en las cinco corridas** (y en la ejecución desde la
interfaz): dependen solo de los datos, no del equipo.

### 7.2 Crecimiento: teórico contra empírico

n·log₂ n vale 132,877 (10,000), 780,482 (50,000) y 1,660,964 (100,000). Las razones teóricas son ×5.87 de 10,000 a
50,000 y ×2.13 de 50,000 a 100,000. Un algoritmo O(n²) crecería ×25 y ×4.

| Datos | Medida | 10k → 50k | 50k → 100k |
|---|---|---|---|
| Aleatorio | Comparaciones | ×5.88 | ×2.08 |
| Aleatorio | Tiempo (mejor corrida) | ×5.46 | ×2.21 |
| Ordenado | Comparaciones | ×5.55 | ×2.12 |
| Inverso | Comparaciones | ×5.55 | ×2.12 |
| — | **n·log₂ n teórico** | **×5.87** | **×2.13** |
| — | n² (referencia) | ×25 | ×4 |

Las comparaciones siguen a n·log₂ n casi exactamente. La razón comparaciones / (n log₂ n) se mantiene constante
(≈ 1.26–1.29 aleatorio y ≈ 1.05–1.12 ordenado e inverso), que es justo lo que significa O(n log n). El valor
aleatorio es cercano al teórico de QuickSort con mediana de tres (≈ 1.19·n·log₂ n comparaciones en promedio).

### 7.3 Ajuste por mínimos cuadrados de c·n·log₂ n

La gráfica de tiempo dibuja la curva c·n·log₂ n con la constante c que **mejor se ajusta a los tres tamaños a la vez**
(`Algorithms/ProportionalFit`). Buscar la c que minimiza la suma de errores al cuadrado
Σ (yᵢ − c·fᵢ)², con fᵢ = nᵢ·log₂ nᵢ y yᵢ el tiempo medido, da (derivando e igualando a cero):

c = Σ fᵢ·yᵢ / Σ fᵢ²

Usar solo el punto de 100,000 haría que la curva pasara exactamente por ese punto y escondería el error de los demás;
con los tres tamaños, la distancia de cada punto a la curva muestra qué tan bien se ajusta el modelo.

Con los datos de la tabla 7.1:

| Datos | Serie | c (ms por n·log₂ n) | Predicción 10k / 50k / 100k (ms) | Error relativo |
|---|---|---|---|---|
| Aleatorio | Mediana de corridas | 7.636 × 10⁻⁶ | 1.015 / 5.960 / 12.683 | −5% / −8% / +2% |
| Ordenado | Mediana de corridas | 1.943 × 10⁻⁶ | 0.258 / 1.517 / 3.228 | −5% / +31% / −11% |
| Inverso | Mediana de corridas | 1.901 × 10⁻⁶ | 0.253 / 1.483 / 3.157 | −24% / +21% / −6% |
| Aleatorio | Mejor corrida | 5.164 × 10⁻⁶ | 0.686 / 4.031 / 8.578 | +4% / −3% / +1% |
| Ordenado | Mejor corrida | 1.105 × 10⁻⁶ | 0.147 / 0.862 / 1.835 | +13% / +6% / −1% |
| Inverso | Mejor corrida | 1.069 × 10⁻⁶ | 0.142 / 0.834 / 1.776 | +22% / +10% / −3% |

Con datos aleatorios el modelo c·n·log₂ n explica los tiempos con errores de un dígito. Con ordenados e inversos los
tiempos son muy pequeños (0.2–3 ms) y el ruido del procesador pesa más, pero la mejor corrida también se ajusta bien
en el tamaño mayor. Como la interfaz ajusta c con sus propias mediciones, los valores de c que muestra cambian de una
ejecución a otra; la forma de la curva no.

**¿Por qué los datos ordenados e inversos son ~4 veces más rápidos que los aleatorios, si las comparaciones solo
bajan 15%?** Con datos ordenados casi no hay intercambios (666 contra 423,791) y el procesador **predice** sin fallar
el resultado de cada comparación (siempre "sí, es menor" hasta llegar al pivote). Con datos aleatorios cada
comparación es una moneda al aire y el procesador falla la predicción la mitad de las veces. La complejidad es la
misma, O(n log n); cambia la constante.

## 8. Resultados del benchmark de búsqueda (Release)

El motor de búsqueda de la Fase 4 se integró a la pestaña con avance por resultado (`Run(IProgress, CancellationToken)`)
y recibió el mismo calentamiento de 1 s y la misma prioridad alta. Se ejecutó tres veces de forma independiente; la
salida completa está en [`benchmarks/fase-6-busqueda-release.txt`](benchmarks/fase-6-busqueda-release.txt). **Las 27
mediciones quedaron verificadas.** Cada repetición hace 10,000 búsquedas, la mitad de claves existentes.

| Estructura | n | µs por búsqueda (3 corridas) | Comparaciones por búsqueda | Teórica |
|---|---|---|---|---|
| Tabla hash | 10,000 | 0.103 / 0.091 / 0.070 | 0.92 | O(1) |
| ABB | 10,000 | 0.451 / 0.454 / 0.430 | 16.52 | O(log n) |
| Secuencial | 10,000 | 45.2 / 82.2 / 82.3 | 7,494.38 | O(n) |
| Tabla hash | 50,000 | 0.043 / 0.151 / 0.153 | 1.03 | O(1) |
| ABB | 50,000 | 0.207 / 0.771 / 0.706 | 19.04 | O(log n) |
| Secuencial | 50,000 | 430.1 / 423.6 / 424.7 | 37,454.55 | O(n) |
| Tabla hash | 100,000 | 0.170 / 0.172 / 0.186 | 1.04 | O(1) |
| ABB | 100,000 | 0.936 / 0.854 / 1.077 | 19.83 | O(log n) |
| Secuencial | 100,000 | 770.9 / 880.8 / 852.5 | 75,074.28 | O(n) |

**Análisis.**

- **Comparaciones (evidencia estable):** la tabla hash hace ≈ 1 comparación sin importar n (O(1)); el ABB pasa de 16.5
  a 19.8 al multiplicar n por 10 (+3.3 ≈ log₂ 10, O(log n)); la búsqueda secuencial hace ≈ 0.75·n (la mitad de las
  claves no existe y recorre todo el arreglo; la otra mitad recorre en promedio la mitad: 0.5·n + 0.25·n), O(n).
- **Tiempo:** en todas las corridas, la tabla hash es entre 440 y 9,900 veces más rápida que la búsqueda secuencial y
  el ABB entre 100 y 2,000 veces.
- **Ruido medido:** estas tres corridas salieron ≈ 3.5 veces más lentas que las de la Fase 4 (secuencial con 100,000:
  2.25–2.38 s por repetición en la Fase 4 y 7.7–8.8 s aquí) con el mismo código de búsqueda. Es el efecto del
  procesador híbrido descrito en 6.3: los tiempos absolutos dependen de en qué núcleo y a qué frecuencia corre el hilo.
  Las comparaciones son idénticas a las de la Fase 4.

## 9. Interfaz: pestaña "Ordenamiento y Benchmarks"

![Pestaña con los paquetes ordenados por urgencia](diagramas/fase-6-ui-paquetes.png)

![Benchmark de ordenamiento terminado, con las dos gráficas](diagramas/fase-6-ui-ordenamiento.png)

![Benchmark de búsqueda terminado (escala logarítmica)](diagramas/fase-6-ui-busqueda.png)

| Zona | Controles | Función |
|---|---|---|
| Barra superior (`pnlSortingControls`) | `cmbSortCriterion`, `btnSortPackages`, `lblSortSummary` | Ordena los 80 paquetes del escenario por el criterio elegido y muestra las comparaciones e intercambios. |
| | `rdbSortingBenchmark`, `rdbSearchBenchmark`, `btnStartBenchmark`, `btnCancelBenchmark`, `prgBenchmark`, `lblBenchmarkStatus` | Elige el benchmark, lo inicia, lo cancela y muestra el avance (una unidad por medición). |
| Izquierda (`tabSortingDetails`) | `dgvSortedPackages` | Paquetes ordenados: posición, guía, urgencia, peso, código postal y destino. |
| | `dgvBenchmarkResults` | Resultados de solo lectura: algoritmo, n, tipo de datos, tiempo, comparaciones, intercambios, complejidad teórica y verificación (fila roja con "ERROR" si falla). |
| Derecha (`splCharts`) | `pnlTimeChart`, `pnlOperationsChart` (`ComplexityChartPanel`) | Gráfica de tiempo medido contra c·f(n) ajustada y gráfica de operaciones medidas contra f(n) sin ajuste. |

### 9.1 Las dos gráficas (`UI/BenchmarkCharts` y `UI/ComplexityChartPanel`)

- `BenchmarkCharts` **traduce** resultados a una `ChartDefinition` (título, ejes, escala y series). No dibuja nada, así
  que se prueba sin ventana.
- `ComplexityChartPanel` **dibuja** cualquier `ChartDefinition` con GDI+: doble búfer (sin parpadeo), redibujado al
  cambiar de tamaño, rejilla con marcas "redondas" (1, 2 o 5 × 10ᵏ), escala lineal o logarítmica, series medidas
  sólidas con marcadores y teóricas punteadas, y leyenda en dos columnas. Libera sus fuentes en `Dispose`.
- **Ordenamiento:** tiempo (mediana) contra c·n·log₂ n ajustada por mínimos cuadrados para cada tipo de datos; y
  comparaciones contadas contra n·log₂ n **sin ajuste** (línea gris).
- **Búsqueda:** microsegundos por búsqueda contra c·f(n) ajustada (f = 1, log₂ n y n); y comparaciones por búsqueda
  contra f(n) sin ajuste. Usan escala logarítmica porque la búsqueda secuencial es miles de veces mayor que las otras.
- Si el benchmark se cancela, las gráficas se dibujan con los resultados que alcanzaron a medirse.

### 9.2 Ejecución en segundo plano y cancelación

`btnStartBenchmark_Click` ejecuta `Task.Run(() => benchmark.Run(progress, token), token)` y espera con `await`, así que
el hilo de la interfaz queda libre. `Progress<T>`, creado en el hilo de la interfaz, entrega cada resultado de vuelta a
ese hilo para agregar la fila, avanzar la barra y redibujar las gráficas. "Cancelar" llama a
`CancellationTokenSource.Cancel()`; el motor lo detecta antes de la siguiente repetición y lanza
`OperationCanceledException`, que `TryRunBenchmarkAsync` atrapa para mostrar "Benchmark cancelado; se conservan los
resultados ya medidos.". Al cerrar la ventana, `OnFormClosing` también cancela, y las funciones que llegan después del
`await` revisan `IsDisposed` antes de tocar controles.

Verificación con la aplicación real (prueba temporal fuera de pantalla, en Release):

| Escenario | Resultado observado |
|---|---|
| Benchmark de ordenamiento completo | 9 mediciones verificadas en 2.0 s; a los 1.5 s la etiqueta mostraba "Midiendo en segundo plano: 6 de 9…" y "Cancelar" estaba habilitado (la interfaz respondía). |
| Benchmark de búsqueda completo | 9 mediciones verificadas en 27–34 s, sin congelar la ventana. |
| Cancelar a los 0.7 s | Se detuvo en 0.4 s con "Benchmark cancelado; se conservan los resultados ya medidos." |
| Cerrar la ventana a los 0.7 s | La ventana se cerró y se liberó sin excepciones. |

## 10. Complejidad temporal y espacial

| Operación | Tiempo | Espacio extra | Nota |
|---|---|---|---|
| `QuickSorter.Sort` (promedio y casos ordenado, inverso, iguales) | O(n log n) | O(log n) | La pila de llamadas tiene como máximo ⌊log₂ n⌋ niveles. |
| `QuickSorter.Sort` (peor caso, entradas construidas a propósito) | O(n²) | O(log n) | La recursión sobre la parte menor mantiene la pila en O(log n) aun aquí. |
| `PackageComparer.Compare` | O(1) | O(1) | Comparar guías es O(longitud de la guía), que es constante. |
| `PackageSortingService.Sort` | O(n log n) | O(n) | Copia de los n paquetes. |
| `SortBenchmark.Run` | O(r · Σ nᵢ log nᵢ) | O(máx nᵢ) | r = 5 repeticiones; se guardan el original, el ordenado esperado y un búfer. |
| `ProportionalFit.FitConstant` | O(k) | O(1) | k = número de puntos (3). |
| `BenchmarkCharts.*` | O(k + m) | O(k + m) | m = 40 puntos por curva teórica. |
| `ComplexityChartPanel.OnPaint` | O(puntos dibujados) | O(1) | |

## 11. Matriz de casos de prueba

Resultado de `dotnet test` (Debug) del 2026-12-06: **268 correctas, 3 omitidas** (los tres benchmarks de Release, que
solo corren con `PHARMACYLOGISTICS_BENCHMARKS=1`), 0 con error.

### 11.1 QuickSort (`QuickSorterTests`, 14 pruebas)

| ID | Prueba | Entrada | Esperado | Resultado |
|---|---|---|---|---|
| CP-6-01 | `VerificationValues_FiveElements_AreSorted` | [5, 1, 4, 2, 3] | [1, 2, 3, 4, 5]; 16 comparaciones y 6 intercambios | ✅ |
| CP-6-02 | `EmptyAndSingleElement_AreUnchangedWithoutComparisons` | [], [7] | Sin cambios, 0 operaciones | ✅ |
| CP-6-03 | `ThreeSortedElements_ThreeComparisonsAndNoSwaps` | [1, 2, 3] | 3 comparaciones, 0 intercambios | ✅ |
| CP-6-04 | `ThreeReversedElements_ThreeComparisonsAndThreeSwaps` | [3, 2, 1] | 3 comparaciones, 3 intercambios | ✅ |
| CP-6-05 | `SmallRandomArrays_WithDuplicates_AreSortedPermutations` | Tamaños 0 a 60, 50 arreglos de cada uno, con 5 valores distintos | Ordenados y con los mismos elementos | ✅ |
| CP-6-06 | `LargeRandomDistinct_IsSortedQuicklyWithNLogNComparisons` | 100,000 aleatorios | Ordenado, < 5 s, ≤ 3·n·log₂ n | ✅ |
| CP-6-07 | `LargeAlreadySorted_IsNotQuadratic` | 100,000 ordenados | Ordenado, 0 intercambios, ≤ 3·n·log₂ n | ✅ |
| CP-6-08 | `LargeReversed_IsNotQuadratic` | 100,000 inversos | Ordenado, ≤ 3·n·log₂ n | ✅ |
| CP-6-09 | `LargeAllEqual_IsNotQuadratic` | 100,000 iguales | Sin cambios, ≤ 3·n·log₂ n | ✅ |
| CP-6-10 | `LargeFewDistinctValues_IsSortedPermutation` | 100,000 con 3 valores | Permutación ordenada | ✅ |
| CP-6-11 | `LargeOrganPipe_IsSortedAndGrowsLikeNLogNNotQuadratic` | Montaña de 50,000 y 100,000 | Ordenado; crecimiento al duplicar < 3 | ✅ |
| CP-6-12 | `SameInputTwice_GivesSameStatistics_BecauseTheSorterHasNoState` | Mismo arreglo dos veces | Mismos conteos | ✅ |
| CP-6-13 | `DescendingComparer_SortsFromLargestToSmallest` | [5, 1, 4, 2, 3] | [5, 4, 3, 2, 1] | ✅ |
| CP-6-14 | `NullArguments_ThrowArgumentNullException` | Arreglo o comparador nulos | `ArgumentNullException` | ✅ |

### 11.2 Comparadores y servicio de ordenamiento

| ID | Prueba | Esperado | Resultado |
|---|---|---|---|
| CP-6-15 | `Urgency_FollowsExpressAndStandard_RefrigeratedIsExpress` | Express, Estándar; refrigerado se promueve a Express | ✅ |
| CP-6-16 | `Urgency_SameUrgency_HeaviestFirstThenTrackingNumber` | Más pesado primero; luego por guía | ✅ |
| CP-6-17 | `Weight_LightestFirst_TieByTrackingNumber` | Más ligero primero; empate por guía | ✅ |
| CP-6-18 | `PostalCode_Ascending_TieByTrackingNumber` | C.P. ascendente; empate por guía | ✅ |
| CP-6-19 | `Comparers_AreConsistent_SameIsZeroAndOrderIsAntisymmetric` | compare(a, a) = 0 y signo(a, b) = −signo(b, a) | ✅ |
| CP-6-20 | `NullPackage_ThrowsArgumentNullException` | Excepción con mensaje en español | ✅ |
| CP-6-21..23 | `ScenarioPackages_By{Weight,PostalCode,Urgency}_…` | Los 80 paquetes del escenario quedan en orden | ✅ |
| CP-6-24..26 | `Sort_EveryCriterion_ReturnsAllPackagesInComparerOrderWithStatistics` (3 casos) | Los 80 paquetes, estrictamente en orden, con comparaciones > 0 | ✅ |
| CP-6-27 | `Sort_DoesNotChangeTheScenario` | El orden del escenario no cambia | ✅ |
| CP-6-28 | `PackageSortingServiceTests.InvalidArguments_Throw` | Nulos y criterio inválido lanzan excepción | ✅ |

### 11.3 Motores de benchmark

| ID | Prueba | Esperado | Resultado |
|---|---|---|---|
| CP-6-29 | `Run_SmallSizes_ReturnsVerifiedResultsBySizeAndDataKind` | 6 resultados verificados, en orden de tamaño y tipo | ✅ |
| CP-6-30 | `Run_TimeSummary_MedianAndAverageBetweenMinimumAndMaximum` | mín ≤ mediana, promedio ≤ máx | ✅ |
| CP-6-31 | `Run_Twice_CountsSameComparisonsAndSwaps` | Conteos deterministas | ✅ |
| CP-6-32 | `Run_SortedInput_FewSwapsAndComparisonsCloseToNLogN` | Ordenado: muchos menos intercambios que aleatorio | ✅ |
| CP-6-33 | `Run_ReportsEachResultAsSoonAsItIsMeasured` | Un reporte por resultado, el último igual al final | ✅ |
| CP-6-34 | `Run_SorterThatDoesNothing_IsMarkedAsNotVerified` | Aleatorio e inverso no verificados; ordenado sí | ✅ |
| CP-6-35 | `Run_SorterThatLosesElements_IsMarkedAsNotVerified` | Todo marcado como no verificado | ✅ |
| CP-6-36 | `Run_CancelledToken_ThrowsOperationCanceledException` | Cancelación | ✅ |
| CP-6-37 | `SortBenchmarkTests.InvalidArguments_Throw` | Tamaños < 2, repeticiones < 1, nulos | ✅ |
| CP-6-38 | `RunWithProgress_ReportsEachResultInOrder` (búsqueda) | 6 reportes en el orden de los resultados | ✅ |
| CP-6-39 | `QuickSort_AllSizesAndDataKinds_AreVerifiedAndGrowLikeNLogN` (Release, `[BenchmarkFact]`) | 9 resultados verificados; sección 7 | ✅ 5 corridas |
| CP-6-40 | `Search_HashAndTreeBeatSequential_AtEverySize` (Release) | Hash y ABB más rápidos; sección 8 | ✅ 3 corridas |

### 11.4 Ajuste y gráficas

| ID | Prueba | Esperado | Resultado |
|---|---|---|---|
| CP-6-41 | `ExactlyProportionalPoints_RecoverTheConstant` | (1,2), (2,4), (3,6) → c = 2 | ✅ |
| CP-6-42 | `NoisyPoints_GiveTheLeastSquaresConstant` | (1,1), (2,3) → c = 7/5 = 1.4 | ✅ |
| CP-6-43 | `FittedConstant_MinimizesTheSquaredError` | Mover c ±1% aumenta el error | ✅ |
| CP-6-44 | `InvalidPoints_Throw` | Nulos, vacíos, longitudes distintas, f todo cero | ✅ |
| CP-6-45 | `SortTimes_ExactNLogNTimes_FittedCurveGoesThroughEveryPoint` | Recupera c = 2·10⁻⁷ y la curva pasa por los puntos | ✅ |
| CP-6-46 | `SortComparisons_ReferenceCurveIsNLogNWithoutFit` | La referencia vale n·log₂ n exacto | ✅ |
| CP-6-47 | `PartialAndEmptyResults_DoNotThrow` | Benchmark cancelado o sin datos | ✅ |
| CP-6-48 | `SearchCharts_UseLogScaleAndTheTheoreticalFunctionOfEachStructure` | Escala logarítmica; c·1, c·log₂ n y c·n | ✅ |
| CP-6-49 | `BenchmarkChartsTests.NullResults_ThrowArgumentNullException` | Excepción | ✅ |

### 11.5 Pruebas manuales de la interfaz

| ID | Paso | Esperado |
|---|---|---|
| CP-6-M1 | Elegir cada criterio y presionar "Ordenar paquetes". | La tabla muestra los 80 paquetes en el orden del criterio y la etiqueta, las comparaciones. |
| CP-6-M2 | "Iniciar benchmark" con "Ordenamiento". | La barra avanza, las filas y gráficas aparecen una a una, la ventana se puede mover. |
| CP-6-M3 | "Cancelar" a mitad. | Mensaje de cancelación; se conservan las filas medidas. |
| CP-6-M4 | Cerrar la ventana a mitad. | Se cierra sin errores. |
| CP-6-M5 | "Búsqueda" e "Iniciar benchmark". | Gráficas en escala logarítmica con las tres estructuras. |
| CP-6-M6 | Abrir `MainForm` en el diseñador de Visual Studio. | Abre sin errores y muestra la pestaña. |

## 12. Diagramas

Diagrama de clases (fuente: [`diagramas/fase-6-clases.puml`](diagramas/fase-6-clases.puml)):

![Diagrama de clases de la Fase 6](diagramas/fase-6-clases.png)

Diagrama de secuencia de CU-10 Ejecutar benchmark con la extensión CU-11 Cancelar (fuente:
[`diagramas/fase-6-secuencia-benchmark.puml`](diagramas/fase-6-secuencia-benchmark.puml)):

![Secuencia del benchmark en segundo plano](diagramas/fase-6-secuencia-benchmark.png)

## 13. Decisiones de diseño

1. **Mediana de tres en vez de pivote aleatorio:** determinista (las pruebas pueden fijar conteos exactos) y resuelve
   los casos pedidos (ordenado, inverso). Su debilidad (la montaña) se midió y documentó (3.5).
2. **Hoare y no Lomuto:** hace ≈ 3 veces menos intercambios y reparte los valores iguales.
3. **`SortRun` interno:** el ordenador no guarda estado entre llamadas; los contadores viven solo durante un `Sort`.
4. **Un solo `ISorter<T>` para paquetes y benchmark:** el benchmark mide exactamente el mismo QuickSort que usa la
   interfaz, con `ISorter<int>`.
5. **Mismo multiconjunto para los tres tipos de datos:** las diferencias de tiempo se deben al orden, no a los
   valores.
6. **Mediana de 5 repeticiones:** resiste interrupciones aisladas del sistema operativo mejor que el promedio.
7. **Comparaciones como evidencia principal:** son exactas y reproducibles; el tiempo se reporta con su variación real.
8. **Mínimos cuadrados con los tres tamaños:** la curva no se "fuerza" a pasar por un punto y el error de los demás
   queda visible.
9. **Separar `BenchmarkCharts` (qué dibujar) de `ComplexityChartPanel` (cómo dibujarlo):** la lógica de la gráfica se
   prueba sin ventana y el panel sirve para cualquier gráfica.
10. **`MeasurementPriority` en un archivo propio:** lo usan los dos motores de benchmark (antes estaba anidado solo en
    `SortBenchmark`).

## 14. Trazabilidad

| Requerimiento / rúbrica | Implementación | Pruebas |
|---|---|---|
| RF-20 / CU-09 Ordenar por peso, C.P. o urgencia | `QuickSorter`, `PackageComparer` y derivadas, `PackageSortingService`, `btnSortPackages` | CP-6-01..28, CP-6-M1 |
| RF-21 / CU-10 Benchmarks 10k/50k/100k | `SortBenchmark`, `SearchBenchmark`, `dgvBenchmarkResults` | CP-6-29..40, secciones 7 y 8 |
| RF-22 / CU-11 Cancelar | `CancellationToken`, `btnCancelBenchmark`, `OnFormClosing` | CP-6-36, CP-6-M3, CP-6-M4 |
| RF-23 Curva teórica contra empírica | `ProportionalFit`, `BenchmarkCharts`, `ComplexityChartPanel` | CP-6-41..49, CP-6-M2, CP-6-M5 |
| Regla 6.2: QuickSort sin desbordar la pila con 100,000 | Recursión sobre la parte menor | CP-6-06..11 |
| Sección 7: [5, 1, 4, 2, 3] → [1, 2, 3, 4, 5] | `QuickSorter` | CP-6-01 |
| Sección 9: benchmarks en Release con tiempos reales | `SortBenchmarkReleaseTests`, `SearchBenchmarkReleaseTests` | `docs/benchmarks/` |
| Rúbrica ED (25): ordenamiento O(n log n) funcional | `QuickSorter` | Sección 7.2 |
| Rúbrica ED (20): benchmarks con teórica vs empírica y gráficas | Pestaña y secciones 7 a 9 | CP-6-39, CP-6-40 |
