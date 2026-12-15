# Semana 3: trabajar con IA, verificar, reglas de lectura y primeros pasos en C#

**Leidy Marcela Flor López**<br>
Aprendiz SENA, Análisis y Desarrollo de Software

**Presentado a:** Laura López y Franz Marín, jefes inmediatos

---

## Contenido

1. [Pedir que expliquen el código](#1-pedir-que-expliquen-el-código)
2. [Depurar](#2-depurar)
3. [Verificar](#3-verificar)
4. [Reglas de lectura](#4-reglas-de-lectura)
5. [Primeros pasos en C#](#5-primeros-pasos-en-c)
6. [Errores corregidos en el método de práctica y en ConsumoAgua](#6-errores-corregidos-en-el-método-de-práctica-y-en-consumoagua)
7. [Fuera del alcance](#7-fuera-del-alcance)
8. [Referencias](#referencias)

---

## 1. Pedir que expliquen el código

1. **Decir mi nivel:** primer contacto con C#; en Java llegué hasta clases.
2. **Pedir algo pequeño y dar contexto** [1].
3. **Pedir la explicación antes que la solución:** "Explícame línea por línea y compáralo con Java. No me des el código completo; dame una pista".
4. **Comprobar que entendí:** explicarlo con mis palabras y pedir correcciones.

## 2. Depurar

1. Copiar el error **completo**, con el número de línea.
2. Reducir el código al trozo más pequeño que todavía falla [3].
3. Usar esta plantilla:

```text
Quería que: ...
Pero pasó: ... (error completo)
Datos de entrada: ...
Código: ...
Ya intenté: ...
Ayúdame a entender la causa antes de corregirlo.
```

## 3. Verificar

Verificar es **demostrar** que el programa hace lo correcto. Que no muestre errores no basta.

Una **prueba unitaria** es un código que comprueba automáticamente que un método devuelve lo esperado.

### Tipos de casos [4]

| Tipo | Qué es | Anterior → actual | Esperado |
|---|---|---|---|
| Normal | Lo de todos los días | 120 → 138 | 18 |
| De borde o límite (*boundary*) | Justo en el límite | 500 → 500 | 0 |
| De borde o límite (*boundary*) | Justo al dar la vuelta | 99999 → 0 | 1 |
| Incorrecto | Algo que no debería llegar | 100 → -5 | Rechazarlo |

### Paso a paso

1. Escribir la regla en palabras.
2. Calcular a mano el resultado esperado.
3. Ejecutar el código.
4. Comparar. Si no coincide, revisar el código y también el cálculo.

### No creer algo solo porque lo dijo una IA

- Confirmar en la documentación o norma oficial.
- Revisar el código como el de un compañero: leerlo línea por línea y probarlo [2].

### Nota: comprobación de un error de la IA

Al revisar `Program.cs` con la IA Gemini (prompt 3 de `prompts.md`), afirmó que el `return` dentro de `RevisarPromedio` impedía que `Procesar` imprimiera el resultado de la fila. **Era falso:** `return` solo sale del método en el que está, y `Procesar` continúa hasta imprimir. Se comprobó ejecutando el programa con su propio ejemplo (consumo cero e historial incompleto), que está en la fila `P2_cero_e_historial_vacio` de `casos_lectura_csv/caso_6_depuracion_errores.csv`, y la fila se imprimió con ambas alertas:

```text
P2_cero_e_historial_vacio: consumo 0 m³ | REVISAR: consumo cero; historial incompleto
```

Gemini también supuso que las columnas `mes_X_m3` eran meses sueltos, cuando son periodos de facturación, y por eso consideró incorrecto el historial bimestral.

## 4. Reglas de lectura

### 4.1 Consumo normal

```text
consumo = lectura actual - lectura anterior
```

Ejemplo: 7844 - 7831 = **13 m³** [5].

En el medidor, los dígitos negros son los metros cúbicos y los rojos son fracciones (litros) [6]. Para el consumo se toman los negros.

La medición es la base del cobro. Si no se puede medir sin culpa de las partes, se puede estimar con promedios del mismo usuario, con usuarios en circunstancias similares o con aforos (Ley 142 de 1994, art. 146) [7].

### 4.2 El medidor da la vuelta

Un medidor de 5 dígitos pasa de 99999 a 00000.

```text
consumo = (10^dígitos - anterior) + actual
```

Ejemplo: anterior 99990 y actual 00012 → (100000 - 99990) + 12 = **22 m³**.

**¿Por qué 100000 y no 99999?** Porque es la cantidad de números que tiene el medidor: de 00000 a 99999 hay 100.000, el cero también cuenta.

Con un medidor de un solo dígito que pasa de 8 a 2: `8 → 9 → 0 → 1 → 2` son **4 m³**.

- (10 - 8) + 2 = 4, correcto.
- (9 - 8) + 2 = 3, incorrecto: se pierde el paso de 9 a 0.

Ejercicio: de 7 a 1 → (10 - 7) + 1 = **4 m³**.

**Número de dígitos:** hay medidores de agua de **4 y de 5 dígitos**, así que es un dato de cada medidor y no un valor fijo. Usar el número equivocado daña el cálculo. En un medidor de 4 dígitos que pasa de 9990 a 0012:

- Con 4 dígitos: (10000 - 9990) + 12 = **22 m³**, correcto.
- Con 5 dígitos: (100000 - 9990) + 12 = **90022 m³**, incorrecto.

**Una lectura menor no siempre es una vuelta.** Puede ser un error de digitación, un cambio de medidor o una estimación anterior demasiado alta. Propuesta (no es norma): tratarla como vuelta solo si la anterior estaba cerca del tope y la actual cerca de cero; si no, marcarla para revisión.

### 4.3 Cambio de medidor

Se retira el medidor viejo y se instala otro. Las lecturas de uno y otro no se restan entre sí.

```text
consumo = (final del viejo - anterior) + (actual del nuevo - inicial del nuevo)
```

Ejemplo: (4592 - 4580) + (7 - 0) = **19 m³**.

### 4.4 Desviación significativa (acueducto)

#### Periodicidad

La facturación es **bimestral** (periodos de 58 a 62 días) en la mayoría de los casos; también existe la mensual (28 a 32 días) [14].

En febrero de 2026, algunos usuarios de Suba, Chapinero y Usaquén recibieron una factura de un periodo menor a dos meses, por un ajuste temporal de los ciclos [15]. Una noticia de RCN menciona también marzo [16]; la nota oficial consultada solo menciona febrero.

#### Cálculo

**Paso 1.** Calcular el promedio de los últimos 3 periodos si la facturación es bimestral, o de los últimos 6 si es mensual [8].

**Paso 2.**

```text
variación % = (consumo actual - promedio) / promedio * 100
```

**Paso 3.** Comparar la variación, sea subida o bajada [8]. El criterio de 40 m³ es **mensual** [9][17], así que en facturación bimestral equivale a 80 m³ por periodo:

| Promedio bimestral | Es significativa si la variación es mayor que |
|---|---|
| 80 m³ o más | 35 % |
| Menos de 80 m³ | 65 % |

| Promedio bimestral | Actual | Variación | ¿Significativa? |
|---|---|---|---|
| 40 | 70 | +75 % | Sí |
| 40 | 66 | +65 % | No, debe ser mayor |
| 40 | 12 | -70 % | Sí |
| 100 | 140 | +40 % | Sí |
| 100 | 132 | +32 % | No |

**Historial en la factura:** las columnas `mes_1_m3` a `mes_6_m3` son **periodos de facturación**, no meses sueltos; `mes_6_m3` es el más reciente. En facturación bimestral, las últimas 3 (`mes_4_m3` a `mes_6_m3`) cubren 6 meses.

**Periodos cortos:** un periodo de un mes no se debe comparar directamente con un promedio de dos meses, porque parecería una caída. Propuesta (no es norma): comparar el consumo por día y confirmar con la empresa cómo lo hace.

**Casos especiales:**

- Instalaciones nuevas o sin historial válido: límite superior de 1,65 veces el promedio del estrato o categoría, e inferior de 0,35 veces [7].
- Zonas con estacionalidad: se puede comparar con el mismo mes del año anterior [7].

**Paso 4. Qué pasa después** [7]:

- La empresa debe investigar la desviación al preparar las facturas (Ley 142, art. 149).
- Mientras tanto puede facturar provisionalmente.
- Al aclarar la causa, las diferencias se abonan o se cargan al usuario.
- "Desviado" no significa "mal cobrado", sino "hay que revisar".

## 5. Primeros pasos en C#

### Videos

- [Aprende C# en 15 minutos, Programador X](https://www.youtube.com/watch?v=axHut2e84fc): introducción corta.
- [Curso de C# desde cero, Sinergia](https://www.youtube.com/watch?v=8IKEiKU-1-c): control de flujo (1:33:38), métodos (3:25:55) y listas (6:12:05).

### De Java a C# [10]

| Java | C# |
|---|---|
| `System.out.println()` | `Console.WriteLine()` |
| `boolean`, `String` | `bool`, `string` |
| `final` | `const` (para valores fijos al compilar) |
| `for (x : lista)` | `foreach (var x in lista)` |
| `lista.size()` | `lista.Count` |
| `calcularTotal()` | `CalcularTotal()` |

### Ejemplo con variables, condiciones, ciclos, listas y métodos

```csharp
var anteriores = new List<int> { 120, 99990, 500, 9990 }; // listas
var actuales   = new List<int> { 138, 12, 500, 12 };
var digitos    = new List<int> { 5, 5, 5, 4 };            // dígitos de cada medidor

for (int i = 0; i < anteriores.Count; i++)          // ciclo
{
    int consumo = CalcularConsumo(anteriores[i], actuales[i], digitos[i]);
    Console.WriteLine($"Medidor {i + 1}: {consumo} m³");
}

// Pruebas
Probar(120, 138, 5, 18);
Probar(500, 500, 5, 0);
Probar(99999, 0, 5, 1);
Probar(9999, 0, 4, 1);

static void Probar(int anterior, int actual, int digitos, int esperado) // método
{
    int obtenido = CalcularConsumo(anterior, actual, digitos);
    string estado = obtenido == esperado ? "OK" : "FALLÓ";
    Console.WriteLine($"{estado}: {anterior} -> {actual} = {obtenido}");
}

static int CalcularConsumo(int anterior, int actual, int digitos)
{
    int limite = (int)Math.Pow(10, digitos);

    if (anterior < 0 || actual < 0 || anterior >= limite || actual >= limite)
        throw new ArgumentException("Lectura fuera de rango");

    if (actual >= anterior)                          // condición
        return actual - anterior;

    return limite - anterior + actual;               // supone que dio la vuelta
}
```

Para ejecutarlo: `dotnet new console`, pegar el código en `Program.cs` y usar `dotnet run`.

**Limitación:** el método supone que toda lectura menor es una vuelta. Con 100 → 99 devuelve 99999, así que falta la revisión descrita en 4.2.

**Cuidado con la división entera:** `(35 - 20) / 20 * 100` da 0. Lo correcto es `(35 - 20) * 100.0 / 20`, que da 75.

### Casos de borde para practicar

- Lecturas iguales.
- Lectura vacía o negativa.
- Promedio igual a cero (no se puede dividir).
- Variación de exactamente 35 % o 65 %.
- Promedio bimestral de exactamente 80 m³.
- Medidores de 4 y de 5 dígitos.
- Periodo de facturación más corto de lo normal.

## 6. Errores corregidos en el método de práctica y en ConsumoAgua

El programa está en `ConsumoAgua` y lee un CSV con las columnas de una factura (`cuenta_contrato`, `periodo_facturado`, `lectura_anterior`, `ultima_lectura` y `mes_1_m3` a `mes_6_m3`). Los casos de prueba están en `casos_lectura_csv`, con datos inventados.

Estos son tres errores que se corrigieron con ayuda de la IA, cada uno con su prueba. Los errores 1 y 2 se detectaron en el método de práctica de la sección 5 y su corrección se incorporó a `ConsumoAgua`; el error 3 se detectó directamente en `ConsumoAgua`.

Las filas `E1`, `E2` y `E3` de las verificaciones están en `casos_lectura_csv/caso_6_depuracion_errores.csv`, que solo tiene las columnas que usa el programa. Para repetirlas, desde la carpeta `ConsumoAgua`:

```powershell
dotnet run -- ..\casos_lectura_csv\caso_6_depuracion_errores.csv
```

### Error 1 (método de práctica): una lectura negativa daba un consumo enorme

**Síntoma:** con lectura anterior 100 y actual -5, el método de práctica de la sección 5 devolvía **99895 m³**.

**Cómo se detectó:** la IA lo señaló al explicar los casos incorrectos de la sección 3 (Verificar).

**Causa:** como -5 es menor que 100, el código creía que el medidor había dado la vuelta y aplicaba `limite - anterior + actual`. Nunca comprobaba que las lecturas fueran válidas.

**Corrección:** validar las lecturas antes de calcular.

Antes:

```csharp
if (actual >= anterior)
    return actual - anterior;

int tope = (int)Math.Pow(10, digitos);
return tope - anterior + actual;
```

Después:

```csharp
int limite = (int)Math.Pow(10, digitos);
if (anterior < 0 || actual < 0 || anterior >= limite || actual >= limite)
    throw new FormatException($"{suscriptor}: lectura fuera de rango");
```

**Verificación:** fila `E1`, con lectura anterior `0100` y actual `-005`:

```text
Fila 2: ERROR, E1: lectura fuera de rango
```

### Error 2 (método de práctica): toda lectura menor se trataba como vuelta del medidor

**Síntoma:** con lectura anterior 00100 y actual 00099, el cálculo daba **99999 m³**.

**Cómo se detectó:** la IA lo marcó como limitación del ejemplo de la sección 5, porque una lectura menor también puede ser un error de digitación o un cambio de medidor (sección 4.2).

**Causa:** el código solo preguntaba si la lectura actual era menor, sin revisar si los valores eran razonables para una vuelta.

**Corrección:** se agregó `PareceVuelta`. Solo se acepta la vuelta si la lectura anterior está en el último 10 % del medidor y la actual en el primer 10 %. Si no, el consumo no se calcula y se marca para revisión. Es un criterio propio, no una norma.

```csharp
static bool PareceVuelta(int anterior, int actual, int limite)
{
    return anterior >= limite * 9 / 10 && actual < limite / 10;
}
```

**Verificación:** fila `E2`, con lectura anterior `00100` y actual `00099`:

```text
E2: consumo SIN CALCULAR | REVISAR: lectura menor a la anterior
```

Y una vuelta real sigue funcionando (`caso_4_vuelta_medidor_5_digitos.csv`):

```text
11567890: consumo 19 m³ | REVISAR: lectura menor a la anterior (posible vuelta del medidor)
```

### Error 3 (ConsumoAgua, caso de depuración documentado): un periodo con espacios de más se rechazaba

**Síntoma:** con `periodo_facturado` igual a `2026-10-01  al  2026-11-30` (doble espacio), el programa respondía `periodo facturado no válido`.

**Cómo se detectó:** en la revisión de `Program.cs` con la IA Gemini, usando el prompt 3 (Revisar código) de `prompts.md`.

**Causa:** `Split(" al ")` deja las fechas con espacios, como `"2026-10-01 "`, y `DateTime.TryParseExact` no las reconoce.

**Corrección:** quitar los espacios de cada fecha con `.Trim()`.

```csharp
for (int i = 0; i < fechas.Length; i++)
    fechas[i] = fechas[i].Trim();
```

**Verificación:** fila `E3`, con el mismo periodo de doble espacio:

```text
E3: consumo 15 m³ | normal
```

**Decisión sobre las observaciones de Gemini:** cada una se comprobó ejecutando el programa antes de aplicarla.

- **Aplicada:** el `.Trim()` en las fechas.
- **No aplicada:** cambiar `Split(',')` por un analizador de CSV, porque los archivos actuales no tienen campos con comas entre comillas.
- **No aplicada:** agregar una columna `digitos`, porque ese dato no aparece en una factura real.
- **Descartadas por falsas:** que el historial bimestral y el corte de 80 m³ estaban mal (las columnas `mes_X_m3` son periodos de facturación) y que el `return` impedía imprimir el resultado (ver la nota de la sección 3).

Además, después de cada corrección se volvieron a ejecutar los casos de `casos_lectura_csv` y siguieron dando el resultado esperado.

## 7. Fuera del alcance

Estos casos se dejaron por fuera intencionalmente:

- **Bajadas de consumo:** la norma considera desviación significativa tanto las subidas como las bajadas (sección 4.4), pero el programa solo marca las subidas como "consumo muy alto". De las bajadas, solo marca el consumo cero.
- **Cambio de medidor (4.3):** el programa no lo calcula, porque la factura no trae la lectura final del medidor viejo ni la inicial del nuevo.
- **Periodos cortos:** cuando el periodo no es mensual ni bimestral, el consumo se calcula pero no se compara con el promedio.
- **Dígitos del medidor:** se deducen por el número de cifras de las lecturas. No se agregó una columna `digitos` porque ese dato no aparece en una factura real.

## Referencias

1. Visual Studio Code. [Best practices for using AI in VS Code](https://code.visualstudio.com/docs/copilot/best-practices).
2. GitHub Docs. [Prompt engineering for GitHub Copilot](https://docs.github.com/en/copilot/concepts/prompting-and-context/prompt-engineering).
3. Wikipedia. [Minimal reproducible example](https://en.wikipedia.org/wiki/Minimal_reproducible_example).
4. Microsoft Learn. [Unit test basics](https://learn.microsoft.com/visualstudio/test/unit-test-basics).
5. ASEP Panamá. [¿Cómo leer su medidor de consumo de agua potable?](https://asep.gob.pa/wp-content/uploads/agua/instructivos/leer_medidor_agua_jul2024.pdf)
6. Radio Santa Fe. [Así se lee el contador del agua en Bogotá](https://www.radiosantafe.com/2024/08/21/asi-se-lee-el-contador-del-agua-en-bogota/).
7. Superservicios. [Concepto 086 de 2026](https://www.superservicios.gov.co/sites/default/files/2026-04/Concepto-086-de-2026.pdf).
8. CRA. [Concepto SSPD 433 de 2025, que cita la Res. CRA 943 de 2021, art. 1.13.1.6](https://normas.cra.gov.co/gestor/docs/concepto_superservicios_0000433_2025.htm).
9. CRA, Gestor Normativo. [Desviaciones significativas](https://normas.cra.gov.co/gestor/acue_cto_desviaciones_significativas.html).
10. Microsoft Learn. [Roadmap for Java developers learning C#](https://learn.microsoft.com/en-ca/dotnet/csharp/tour-of-csharp/tips-for-java-developers).
11. Programador X. [Aprende C# en 15 minutos](https://www.youtube.com/watch?v=axHut2e84fc).
12. Sinergia. [Curso de C# desde cero](https://www.youtube.com/watch?v=8IKEiKU-1-c).
13. IBM Docs. [Billing register accounts](https://www.ibm.com/docs/en/SSFJN8P/topics/billing_register_accounts.html) (consulta sobre reinicio del medidor).
14. Acueducto de Bogotá. [Conozca la factura](https://www.acueducto.com.co/wps/portal/EAB2/Home/mi-cuenta/facturacion/conozca_la_factura).
15. Alcaldía de Bogotá. [Facturas del Acueducto en febrero de 2026](https://bogota.gov.co/mi-ciudad/habitat/valor-facturas-acueducto-de-bogota-en-febrero-de-2026-puede-ser-menor).
16. RCN Radio. [Cambios en el recibo del agua](https://newsroom.rcnradio.com/actualidad/acueducto-anuncia-cambios-en-el-recibo-del-agua-para-miles-de-hogares-en-bogota).
17. Acueducto de Bogotá. [Contrato de condiciones uniformes](https://www.acueducto.com.co/wps/html/resources/empresa/contratodecondicionesuniformes.pdf).
