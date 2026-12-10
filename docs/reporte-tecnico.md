<!--
Instrucciones para convertir este documento en el reporte PDF (formato APA 7):
1. Abrir este archivo en Visual Studio Code u otro visor de Markdown y copiar el contenido a Word, o importarlo con
   Pandoc si se tiene instalado: pandoc reporte-tecnico.md -o reporte-tecnico.docx
2. En Word: letra Times New Roman 12 o Calibri 11, interlineado doble, márgenes de 2.54 cm, sangría de 1.27 cm en la
   primera línea de cada párrafo, número de página en la esquina superior derecha.
3. Títulos con los estilos "Título 1/2/3" (APA: nivel 1 centrado en negritas; nivel 2 alineado a la izquierda en
   negritas; nivel 3 a la izquierda en negritas y cursivas) y generar la tabla de contenido automática.
4. Insertar las imágenes de docs/diagramas/ donde se indica "[Figura: ...]", con número y título arriba (APA) y
   la nota de fuente abajo. Las tablas también llevan número y título arriba.
5. Referencias con sangría francesa de 1.27 cm y orden alfabético.
6. Reemplazar los datos entre corchetes: portada, fechas de consulta de las referencias y URL de los anexos.
7. Guardar como PDF: Archivo > Guardar como > PDF.
-->

# Portada

**[Instituto Tecnológico de ...]**
Tecnológico Nacional de México

**Ingeniería Informática — 3er semestre**

**PharmacyLogistics: sistema de gestión logística y ruteo dinámico de envíos para una cadena de farmacias**

Proyecto integrador de las materias:
Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)

Alumno: [Nombre del alumno] · Número de control: [Número de control]
Profesor(a): [Profesor(a)]

[Fecha]

---

# Resumen ejecutivo

PharmacyLogistics es una aplicación de escritorio (C# 14, .NET 10, Windows Forms) que simula la operación logística
de una cadena de farmacias: recibe pedidos de medicamentos, los despacha según su prioridad en una flota con
capacidad limitada, permite deshacer operaciones, busca medicamentos y envíos al instante, calcula rutas óptimas en
una red de 37 nodos (fábricas, almacenes y farmacias) y ordena miles de paquetes.

**Enfoque de Ingeniería de Software.** El estudio de viabilidad concluyó que el sistema es viable en lo técnico, lo
operativo, lo económico y, como prototipo con datos ficticios, en lo legal. Con cifras supuestas, la inversión de
$39,490 MXN se recupera en unos 5.6 meses, con un valor presente neto a 3 años de $162,444 MXN y una relación
beneficio/costo de 4.20; incluso con la mitad de los beneficios, la recuperación ocurre antes de un año. Se
identificaron 16 riesgos con una matriz probabilidad × impacto, se planearon 90 horas de trabajo con un diagrama de
Gantt y se especificaron 23 requerimientos funcionales y 14 no funcionales (IEEE 830), trazados a 13 casos de uso.

**Enfoque de Estructura de Datos.** Todas las estructuras se implementaron desde cero, sin colecciones de .NET ni
LINQ: cola de prioridad con heap binario, pila enlazada para la auditoría reversible, tabla hash con encadenamiento y
función hash propia, árbol binario de búsqueda, grafo con lista de adyacencia con el algoritmo de Dijkstra y
QuickSort con mediana de tres. En los benchmarks con 100,000 elementos, la búsqueda en tabla hash necesitó en
promedio 1.04 comparaciones, el ABB 19.83 y la búsqueda secuencial 75,074; QuickSort hizo 1.26·n·log₂ n
comparaciones con datos aleatorios. En tiempo (mediana de 5 corridas en Release), QuickSort ordenó 100,000 enteros
aleatorios en 8.2 ms, y una búsqueda tardó 0.029 µs en la tabla hash, 0.160 µs en el ABB y 135.9 µs en forma
secuencial: la tabla hash fue unas 4,700 veces más rápida.

**Calidad.** La solución tiene 330 pruebas automatizadas (316 unitarias, 11 de integración y 3 de benchmark), todas
correctas, y una auditoría final de las reglas de Clean Code y de las reglas de estructura de datos del proyecto.

---

# Índice

1. Introducción
2. Bloque de Ingeniería de Software
   2.1 Estudio de viabilidad · 2.2 Análisis costo/beneficio · 2.3 Matriz de riesgos · 2.4 Cronograma ·
   2.5 Requerimientos (IEEE 830) · 2.6 Casos de uso · 2.7 Diseño y arquitectura · 2.8 Plan de pruebas y resultados
3. Bloque de Estructura de Datos
   3.1 Estructuras lineales · 3.2 Búsqueda: tabla hash y ABB · 3.3 Grafo y Dijkstra · 3.4 Ordenamiento: QuickSort ·
   3.5 Benchmarks: complejidad teórica contra empírica · 3.6 Gestión de memoria
4. Conclusiones
5. Referencias
6. Anexos

---

# 1. Introducción

## 1.1 Planteamiento del problema

Una cadena de farmacias que surte a sus sucursales desde fábricas y almacenes necesita decidir qué pedido despachar primero (un medicamento
refrigerado o controlado no puede esperar igual que uno común), en qué vehículo cabe, por qué ruta llegar y cómo
corregir un error de captura sin perder el control de lo que ya ocurrió. Hacerlo a mano provoca rutas largas, merma
de medicamentos refrigerados y reenvíos.

## 1.2 Objetivos

- **General:** construir un prototipo que gestione pedidos, catálogo, rutas y ordenamiento de paquetes usando
  estructuras de datos propias, y demostrar con mediciones que su complejidad corresponde a la teórica.
- **Específicos:** despachar por prioridad con desempate por antigüedad; revertir operaciones; buscar por guía en
  O(1) promedio y por medicamento en O(log n) promedio; calcular rutas mínimas con traza visible; ordenar 100,000
  elementos en O(n log n) sin desbordar la pila; aplicar un proceso de ingeniería de software documentado.

## 1.3 Alcance y limitaciones

Prototipo académico de escritorio con datos ficticios generados en memoria (semilla 2026): 37 nodos (2 fábricas, 10 almacenes y
25 farmacias de Monterrey), 55 medicamentos con lotes (algunos caducados, para FEFO), 80 pedidos de farmacias (solo para la pestaña de Ordenamiento; la cola de despacho
arranca vacía) y 8 vehículos. No usa base de datos ni archivos, y no está pensado para operar con datos
reales sin una revisión legal y sanitaria formal.

> Fuente de apoyo: `docs/fase-1-ingenieria-informatica.md` §1.1 y `README.md`.

---

# 2. Bloque de Ingeniería de Software

## 2.1 Estudio de viabilidad

Resumir el dictamen de las cuatro viabilidades (técnica, operativa, económica y legal) con su justificación.

> Fuente: `docs/fase-1-ingenieria-informatica.md` §1.2–§1.6 (tabla del dictamen en §1.6).

## 2.2 Análisis costo/beneficio

Incluir la tabla de costos (inversión inicial $39,490), la de beneficios (beneficio neto anual $84,075), los
indicadores (VPN $162,444; B/C 4.20; ROI 538.7 %; recuperación ≈ 5.6 meses) y el análisis de sensibilidad
pesimista. Aclarar en el texto que todas las cifras son supuestos académicos.

> Fuente: `docs/fase-1-ingenieria-informatica.md` §2.

## 2.3 Matriz de riesgos cuantitativa

Incluir las escalas, la matriz de 16 riesgos (probabilidad × impacto, con mitigación y contingencia) y el mapa de
calor. Comentar qué riesgos se materializaron y cómo se mitigaron, por ejemplo:

- R-07 (bloqueo de herramientas por Smart App Control) ocurrió en la Fase 0 y se resolvió con la contingencia.
- R-11 (uso involuntario de colecciones prohibidas) se controló con la búsqueda global antes de cada commit; la
  auditoría final no encontró ninguna ocurrencia.
- R-15 (benchmarks no reproducibles) se manifestó por el procesador híbrido; se mitigó con mediana, repeticiones y
  conteos de comparaciones independientes del equipo.

> Fuente: `docs/fase-1-ingenieria-informatica.md` §3; `docs/fase-7-pruebas-y-cierre.md` §9 y §10.

## 2.4 Cronograma (diagrama de Gantt)

Incluir los supuestos, la estimación de 90 horas por fase y el diagrama.

> Fuente: `docs/fase-1-ingenieria-informatica.md` §4. [Figura: diagrama de Gantt — exportar el bloque Mermaid de
> §4.3 como imagen.]

## 2.5 Especificación de requerimientos (IEEE 830)

Incluir la introducción (propósito, alcance, definiciones), los 23 requerimientos funcionales y los 14 no
funcionales con su criterio de aceptación, y la matriz de trazabilidad requerimientos ↔ casos de uso.

> Fuente: `docs/fase-1-ingenieria-informatica.md` §5.

## 2.6 Casos de uso

Incluir el diagrama, el resumen de los 13 casos de uso y la especificación de los principales (CU-01, CU-02, CU-03,
CU-07, CU-10).

> Fuente: `docs/fase-1-ingenieria-informatica.md` §6.

## 2.7 Diseño y arquitectura

- Arquitectura por capas y regla de dependencias. [Figura: `docs/diagramas/fase-7-arquitectura-final.png`.]
- Especificación de los TDA (interfaces) antes de su implementación: `docs/fase-2-arquitectura-y-tdas.md` §4.
- Diagramas de clases por módulo. [Figuras: `fase-2-clases.png`, `fase-3-clases.png`, `fase-4-clases.png`,
  `fase-5-clases.png`, `fase-6-clases.png`.]
- Diagramas de secuencia de los casos de uso principales. [Figuras: `fase-3-secuencia-despacho.png` (CU-02),
  `fase-5-secuencia-ruta.png` (CU-07/CU-08), `fase-6-secuencia-benchmark.png` (CU-10/CU-11).]
- Patrón *Command* para la bitácora reversible (`IReversibleOperation`): `docs/fase-3-despacho-y-auditoria.md` §6.
- Consistencia UML ↔ código: en la Fase 7 se verificó cada diagrama con un script que compara tipos, miembros,
  número de parámetros y visibilidad contra el código final; se corrigieron 5 diferencias
  (`docs/fase-7-pruebas-y-cierre.md`, sección 12).

## 2.8 Plan de pruebas y resultados

Incluir los niveles de prueba (unitarias, integración, benchmark y manuales), los criterios de entrada y salida, la
matriz consolidada (284 de 284 correctas en la corrida de cierre; 330 en total tras los cambios del profesor, §15), la tabla de
valores de verificación, las pruebas de integración IT-01 a IT-10 y la tabla de casos límite.

> Fuente: `docs/fase-7-pruebas-y-cierre.md` §2–§8 y §14.

---

# 3. Bloque de Estructura de Datos

Para cada estructura: representación en memoria (nodos y referencias), operaciones con su complejidad temporal y
espacial, prueba de escritorio con los valores de verificación y casos de borde.

## 3.1 Estructuras lineales

- Buffer de recepción estático (arreglo circular) contra dinámico (nodos enlazados), con medición real de memoria:
  `docs/fase-2-arquitectura-y-tdas.md` §8.
- Cola de prioridad con heap binario (P2, P4, P1, P3) y construcción O(n) de Floyd:
  `docs/fase-3-despacho-y-auditoria.md` §4.
- Pila enlazada (push 1, 2, 3 → pop 3, 2, 1) y bitácora reversible: `docs/fase-3-despacho-y-auditoria.md` §5–§6.

## 3.2 Búsqueda: tabla hash y árbol binario de búsqueda

- Función hash polinomial propia, encadenamiento y redimensionado (capacidad 4 con 20 claves):
  `docs/fase-4-catalogo-e-indexacion.md` §3.
- ABB: inserción, búsqueda, los tres casos de eliminación (raíz final 60) y recorrido in-order:
  `docs/fase-4-catalogo-e-indexacion.md` §4.
- Catálogo con dos índices y barajado de Fisher–Yates para evitar un ABB degenerado: §5.

## 3.3 Grafo ponderado y algoritmo de Dijkstra

- Lista de adyacencia de un grafo no dirigido: `docs/fase-5-red-logistica-y-ruteo.md` §3–§4.
- Dijkstra con min-heap propio y eliminación perezosa, O((V + E) log V); prueba de escritorio desde A (A=0, B=3,
  C=2, D=8, E=10) y reconstrucción recursiva del camino A→C→B→D→E: §5.1–§5.3.
- Destino inalcanzable (nodo F) con resultado explícito "sin ruta": §5.4.
- [Figuras: `fase-5-ui-ruta.png`, `fase-5-ui-animacion.png`, `fase-5-ui-inalcanzable.png`.]

## 3.4 Ordenamiento: QuickSort

- Mediana de tres, partición de Hoare, recursión sobre la partición menor e iteración sobre la mayor (pila de
  recursión O(log n) con 100,000 elementos): `docs/fase-6-ordenamiento-y-benchmarks.md` §3.
- Prueba de escritorio con [5, 1, 4, 2, 3]: §3.3.
- Comparadores de paquetes por peso, código postal y urgencia: §4–§5. [Figura: `fase-6-ui-paquetes.png`.]

## 3.5 Benchmarks: complejidad teórica contra empírica

**Metodología.** Tamaños de 10,000, 50,000 y 100,000 elementos; datos con `new Random(12345)`; todas las estructuras
reciben copias idénticas; calentamiento que no se cuenta; varias repeticiones; `Stopwatch` en milisegundos;
verificación del resultado en cada corrida; configuración Release.
(`docs/fase-6-ordenamiento-y-benchmarks.md` §6.)

**Conteos de operaciones (deterministas, no dependen del equipo).**

**Aclaración de complejidad.** La búsqueda secuencial tiene tiempo O(n); QuickSort no ofrece tiempo O(n) para ordenar
entradas arbitrarias. Por eso su benchmark se contrasta con O(n log n) en el caso promedio y con O(n²) como peor caso.
Esta lectura conserva la exigencia de eficiencia de la guía sin atribuir al algoritmo una complejidad que no tiene.

| Medición | n = 10,000 | n = 50,000 | n = 100,000 | Teórica |
|---|---|---|---|---|
| QuickSort aleatorio: comparaciones / (n log₂ n) | 1.284 | 1.286 | 1.259 | O(n log n): cociente constante |
| QuickSort ordenado: comparaciones / (n log₂ n) | 1.119 | 1.058 | 1.054 | O(n log n) gracias a la mediana de tres |
| Tabla hash: comparaciones por búsqueda | 0.92 | 1.03 | 1.04 | O(1) promedio |
| ABB: comparaciones por búsqueda | 16.52 | 19.04 | 19.83 | O(log n) promedio |
| Secuencial: comparaciones por búsqueda | 7,494 | 37,455 | 75,074 | O(n) |

**Tiempos (mediana de 5 corridas completas en Release).** Equipo conectado al cargador, modo de energía "Mejor
rendimiento" verificado antes y después de cada corrida y sin otras aplicaciones abiertas.

| Medición | n = 10,000 | n = 50,000 | n = 100,000 | Teórica |
|---|---|---|---|---|
| QuickSort, datos aleatorios (ms) | 0.694 | 3.765 | 8.236 | O(n log n) |
| QuickSort, datos ordenados (ms) | 0.176 | 0.877 | 1.814 | O(n log n) |
| QuickSort, datos inversos (ms) | 0.176 | 0.899 | 1.845 | O(n log n) |
| Tabla hash (µs por búsqueda) | 0.016 | 0.028 | 0.029 | O(1) promedio |
| ABB (µs por búsqueda) | 0.075 | 0.128 | 0.160 | O(log n) promedio |
| Secuencial (µs por búsqueda) | 13.238 | 66.434 | 135.904 | O(n) |

[Figura: `docs/diagramas/fase-7-grafica-quicksort.png` — tiempo de QuickSort contra c·n·log₂ n ajustada por
mínimos cuadrados.]
[Figura: `docs/diagramas/fase-7-grafica-busqueda-secuencial.png` — búsqueda secuencial contra c·n.]
[Figura: `docs/diagramas/fase-7-grafica-busqueda-hash-abb.png` — tabla hash y ABB contra sus curvas teóricas.]
[Figura: captura de la pestaña, `fase-6-ui-ordenamiento.png` y `fase-6-ui-busqueda.png`.]

**Análisis.** Los conteos crecen exactamente como predice la teoría:
- de 50,000 a 100,000 elementos, las comparaciones de QuickSort se multiplicaron por 2.08–2.12 (teórico 2.13);
- las de la búsqueda secuencial se multiplicaron por 2.00;
- las de la tabla hash se mantuvieron cerca de 1.

Los tiempos de QuickSort y de la búsqueda secuencial siguen la teoría casi exactamente: de 50,000 a 100,000, el
tiempo creció ×2.05–×2.19 (teórico ×2.13 y ×2), y las curvas ajustadas pasan por los puntos medidos.

En la tabla hash y el ABB, el tiempo creció más que los conteos: ×1.8 y ×2.1 de 10,000 a 100,000. Lo más probable
es que se deba a la memoria caché: con 100,000 elementos las estructuras ya no caben en ella y cada salto entre nodos
va a la memoria principal. El modelo O() cuenta operaciones, no el costo de cada acceso a memoria.

El modo de energía también afecta mucho: una corrida preliminar en modo de eficiencia energética tardó unas 17 veces
más en QuickSort, y algunos de sus tiempos bajaban al crecer n. Por eso los tiempos se reportan con la mediana de
varias corridas y la evidencia principal de complejidad son los conteos. El análisis completo, con mínimos, máximos y
la variación entre corridas, está en `docs/fase-7-pruebas-y-cierre.md` §9.

## 3.6 Gestión de memoria

- Al eliminar un nodo se ponen en `null` sus referencias (`Next`, `Left`, `Right`, `Below`) y su valor, y en los
  arreglos se limpia la casilla liberada, para que el recolector de basura pueda liberar los objetos.
- Los recursos de GDI+ (`Pen`, `Brush`, `Font`) se liberan con `using` o en `Dispose`; los `CancellationTokenSource`
  se crean con `using`.
- No hay campos estáticos modificables que retengan objetos.

> Fuente: `docs/fase-7-pruebas-y-cierre.md` §10.1.

---

# 4. Conclusiones

1. **Elección de la estructura según la operación dominante.** La cola de prioridad con heap resolvió el despacho en
   O(log n); la pila hizo natural deshacer en orden inverso; la tabla hash permitió buscar una guía con cerca de una
   comparación y el ABB mantuvo el catálogo ordenado sin ordenarlo de nuevo. Las mediciones confirmaron que la
   diferencia es enorme: con 100,000 elementos, unas 75,000 comparaciones por búsqueda secuencial contra una en la
   tabla hash.
2. **El peor caso importa.** Sin la mediana de tres, QuickSort sería cuadrático con datos ya ordenados; sin
   recursión sobre la partición menor, podría desbordar la pila. Las pruebas con 100,000 elementos ordenados,
   inversos e iguales lo demostraron.
3. **Medir con honestidad.** Los tiempos de un procesador híbrido varían entre corridas; los conteos de operaciones
   son la evidencia estable de la complejidad, y los tiempos se reportan con mediana y sin descartar resultados.
4. **Ingeniería de software.** Trabajar por fases con pruebas, commits y documentación en cada etapa redujo los
   riesgos identificados al inicio; la auditoría final aún encontró defectos reales (métodos que no validaban
   valores nulos y funciones largas), lo que confirma el valor de revisar con herramientas y no solo a simple vista.
5. **Trabajo futuro.** Separar cada pestaña en un `UserControl` (hoy el formulario es una sola clase repartida en
   archivos parciales), balancear el ABB (AVL o rojo-negro) para garantizar O(log n) en el peor caso y conectar el
   sistema a una base de datos para uso real.

---

# 5. Referencias

Cormen, T. H., Leiserson, C. E., Rivest, R. L., & Stein, C. (2022). *Introduction to algorithms* (4th ed.). MIT
Press.

Dijkstra, E. W. (1959). A note on two problems in connexion with graphs. *Numerische Mathematik, 1*(1), 269–271.
https://doi.org/10.1007/BF01386390

Floyd, R. W. (1964). Algorithm 245: Treesort 3. *Communications of the ACM, 7*(12), 701.
https://doi.org/10.1145/355588.365103

Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1994). *Design patterns: Elements of reusable object-oriented
software*. Addison-Wesley.

Hoare, C. A. R. (1962). Quicksort. *The Computer Journal, 5*(1), 10–16. https://doi.org/10.1093/comjnl/5.1.10

Institute of Electrical and Electronics Engineers. (1998). *IEEE recommended practice for software requirements
specifications* (IEEE Std 830-1998). https://doi.org/10.1109/IEEESTD.1998.88286

Martin, R. C. (2008). *Clean code: A handbook of agile software craftsmanship*. Prentice Hall.

Microsoft. (s. f.-a). *Cancelación en subprocesos administrados*. Microsoft Learn. Recuperado el [fecha de
consulta], de https://learn.microsoft.com/es-es/dotnet/standard/threading/cancellation-in-managed-threads

Microsoft. (s. f.-b). *Documentación de Windows Forms para .NET*. Microsoft Learn. Recuperado el [fecha de
consulta], de https://learn.microsoft.com/es-es/dotnet/desktop/winforms/

Pressman, R. S., & Maxim, B. R. (2020). *Software engineering: A practitioner's approach* (9th ed.). McGraw-Hill
Education.

Sedgewick, R., & Wayne, K. (2011). *Algorithms* (4th ed.). Addison-Wesley.

Sommerville, I. (2016). *Software engineering* (10th ed.). Pearson.

Weiss, M. A. (2014). *Data structures and algorithm analysis in C++* (4th ed.). Pearson.

> Antes de entregar: abrir cada DOI y URL para confirmar que funcionan, escribir la fecha de consulta de las páginas
> de Microsoft y, si se consultó la edición en español de algún libro, citar esa edición en lugar de la inglesa.

---

# 6. Anexos

- A. Repositorio: [URL del repositorio en GitHub] — tags `fase-0` a `fase-7`.
- B. Matriz completa de pruebas: `docs/fase-7-pruebas-y-cierre.md` §4.
- C. Salidas completas de los benchmarks: `docs/benchmarks/`.
- D. Documentación detallada por fase: `docs/fase-0-preparacion.md` a `docs/fase-7-pruebas-y-cierre.md`.
- E. Guion del video: `docs/guion-video.md` y enlace al video: [URL del video en YouTube].
