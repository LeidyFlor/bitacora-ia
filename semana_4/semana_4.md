# Semana 4: PQR en la Ley 142, días hábiles y festivos, y una librería pública en C#

**Leidy Marcela Flor López**<br>
Aprendiz SENA, Análisis y Desarrollo de Software

**Presentado a:** Laura López y Franz Marín, jefes inmediatos

**Entregables de la semana:**

- Librería pública: [dias-habiles-colombia](https://github.com/LeidyFlor/dias-habiles-colombia) (C#, .NET 10, licencia MIT, 37 pruebas con xUnit).
- Guía de 1 página para el trámite de una PQR: [guia_pqr.html](guia_pqr.html) (contenido y diagramación en [guia_pqr.md](guia_pqr.md)).
- Video resumen del mes 1: [YouTube](https://youtube.com/shorts/0t0o0TgHKgY) (plan, libreto y prompts en [prompt_video_mes_1.md](prompt_video_mes_1.md)).

---

## Contenido

1. [Las PQR en la Ley 142 de 1994](#1-las-pqr-en-la-ley-142-de-1994)
2. [Días hábiles y festivos en Colombia](#2-días-hábiles-y-festivos-en-colombia)
3. [Licencias open source y documentación de un repositorio público](#3-licencias-open-source-y-documentación-de-un-repositorio-público)
4. [La librería dias-habiles-colombia](#4-la-librería-dias-habiles-colombia)
5. [Pruebas con xUnit](#5-pruebas-con-xunit)
6. [Guía de 1 página para una PQR](#6-guía-de-1-página-para-una-pqr)
7. [Uso de la IA](#7-uso-de-la-ia)
8. [Aprendizajes](#8-aprendizajes)
9. [Fuera del alcance](#9-fuera-del-alcance)
10. [Referencias](#referencias)

---

## 1. Las PQR en la Ley 142 de 1994

El capítulo VII de la Ley 142 regula la defensa de los usuarios ante la empresa [1].

| Artículo | Qué dice |
|---|---|
| 152 | El usuario tiene derecho a presentar peticiones, quejas y recursos a la empresa. |
| 153 | La empresa debe tener una oficina que reciba, tramite y responda las PQR, y llevar registro de ellas. |
| 154 | El recurso de reposición se presenta dentro de los 5 días siguientes a conocer la decisión. No se pueden reclamar facturas con más de 5 meses de expedidas. La Corte declaró exequible ese límite (C-513 de 2019) [2]. |
| 155 | La empresa no puede exigir el pago de la factura reclamada para tramitar el recurso. El usuario sí debe acreditar el pago de lo que no reclama o del promedio de consumo de los últimos 5 periodos. |
| 156 | Se puede recurrir por violación de la ley o de las condiciones uniformes del contrato. |
| 157 | La personería municipal asesora a quien lo pida para presentar recursos. |
| 158 | La empresa responde en 15 días hábiles contados a partir de la presentación. Este artículo fue subrogado por el artículo 123 del Decreto 2150 de 1995. |
| 159 | La decisión se notifica según el código de procedimiento administrativo. La apelación solo se presenta en subsidio de la reposición, ante el gerente o representante legal de la empresa, que debe enviar el expediente a la Superservicios (modificado por la Ley 689 de 2001). |

### Silencio administrativo positivo

Si la empresa no responde en 15 días hábiles, se entiende que la PQR se resolvió **a favor del usuario**, salvo que el usuario haya causado la demora o que se hayan tenido que practicar pruebas (art. 158, texto del Decreto 2150 de 1995). La empresa debe reconocer ese efecto dentro de las 72 horas siguientes. Si no lo hace, el usuario puede pedirlo a la Superservicios.

Según la Superservicios, el silencio positivo se configura en tres casos [3]:

1. La empresa no responde dentro del término.
2. Responde, pero sin resolver de fondo todo lo pedido.
3. No notifica la respuesta en debida forma.

Solo aplica a PQR presentadas en desarrollo del contrato de servicios públicos.

### Notificación

Si el usuario no se presenta a notificarse en persona dentro de los 5 días siguientes a la citación, se notifica por aviso (Ley 1437 de 2011, arts. 68 y 69) [4].

## 2. Días hábiles y festivos en Colombia

### Qué días no son hábiles

- Domingos y festivos.
- **Sábados:** depende de la empresa. La Superservicios indica que el sábado puede contarse como día hábil para las PQR si la empresa atiende al público ese día [5].

### Los tres tipos de festivos

| Tipo | Festivos | Regla |
|---|---|---|
| Fijos | 1 ene, 1 may, 20 jul, 7 ago, 8 dic, 25 dic, Jueves y Viernes Santo | Se quedan en su fecha, aunque caigan en fin de semana |
| Trasladables (Ley 51 de 1983) [6] | 6 ene, 19 mar, 29 jun, 15 ago, 12 oct, 1 nov, 11 nov y, desde 2026, 9 jul (Ley 2578 de 2026) [7] | Si no caen en lunes, pasan al lunes siguiente |
| Dependen de la Pascua | Ascensión (+43), Corpus Christi (+64), Sagrado Corazón (+71) | Días contados desde el Domingo de Pascua; ya caen en lunes |

La Pascua cambia cada año y se calcula con el algoritmo gregoriano anónimo (Meeus/Jones/Butcher). Por ejemplo, fue el 20 de abril de 2025, es el 5 de abril de 2026 y será el 28 de marzo de 2027.

### Casos de borde encontrados

- **2025:** el Sagrado Corazón y San Pedro y San Pablo cayeron el mismo día, el 30 de junio. Hubo 18 festivos en 17 días distintos.
- **Antes de 1984** no aplicaba la Ley 51, así que no se pueden calcular los festivos con estas reglas.
- **La Ley 2578 de 2026** (Virgen de Chiquinquirá) está demandada ante la Corte Constitucional. Si la anulan, hay que actualizar la librería.

## 3. Licencias open source y documentación de un repositorio público

### ¿Para qué sirve una licencia?

Publicar código en un repositorio público **no** da permiso para usarlo. Sin licencia se aplican las reglas normales de derechos de autor: otras personas pueden ver el código, pero no copiarlo, modificarlo ni redistribuirlo [10]. La licencia es el texto que dice qué se permite y con qué condiciones.

### Licencias más usadas

| Licencia | Tipo | Qué permite | Qué exige |
|---|---|---|---|
| **MIT** | Permisiva | Usar, copiar, modificar y vender, incluso dentro de software cerrado | Conservar el aviso de copyright y el texto de la licencia |
| **Apache 2.0** | Permisiva | Lo mismo que MIT, más una licencia expresa sobre las patentes del autor | Conservar avisos, indicar qué archivos se modificaron e incluir el archivo `NOTICE` si existe |
| **GPL 3.0** | Copyleft | Usar, copiar y modificar | Si se distribuye una versión modificada, debe publicarse con la misma licencia y con su código fuente |

Las tres se entregan "tal cual": el autor no responde por errores del software [11][15].

### Por qué MIT para esta librería

- Es la más corta y fácil de entender.
- Permite que cualquier empresa de servicios públicos use la librería en su sistema, aunque ese sistema no sea público.
- La librería no tiene inventos que requieran proteger patentes, así que Apache 2.0 no aporta una ventaja clara.
- Es la que indicaron los verificadores.

### Archivos de un repositorio público

GitHub revisa si un repositorio público tiene los archivos recomendados para la comunidad y los muestra en su perfil de comunidad [12].

| Archivo | Qué debe tener | En dias-habiles-colombia |
|---|---|---|
| `README.md` | Para qué sirve, requisitos, cómo instalar y probar, ejemplos de uso, limitaciones, fuentes y cómo reportar errores | Sí: ejemplos verificados, explicación de `SabadoEsHabil`, años soportados, fuentes legales y aviso de que no es asesoría legal |
| `LICENSE` | El texto completo de la licencia, con el año y el titular | Sí: MIT, 2026, Leidy Marcela Flor López |
| `CHANGELOG.md` | Los cambios de cada versión, de la más nueva a la más antigua | Sí: versión 1.0.0 y la nota sobre la demanda de la Ley 2578 |
| `CONTRIBUTING.md` | Cómo proponer cambios: issues, ramas, pruebas | No por ahora (opcional) |
| `.gitignore` | Archivos que no se suben, como `bin/` y `obj/` | Sí |

Para las versiones se usa **versionado semántico** (MAYOR.MENOR.PARCHE) [13]:

- **PARCHE** (1.0.1): se corrige un error.
- **MENOR** (1.1.0): se agrega algo sin romper lo anterior.
- **MAYOR** (2.0.0): un cambio obliga a quien usa la librería a modificar su código.

Si la Corte anulara la Ley 2578, quitar el festivo cambiaría los resultados, así que habría que pensar si es un cambio MENOR o MAYOR y anotarlo en el `CHANGELOG`.

### Datos para publicar en NuGet

NuGet es el repositorio de librerías de .NET. Si algún día se publica la librería, el `.csproj` ya tiene los datos necesarios [14]:

| Propiedad | Valor | Para qué |
|---|---|---|
| `PackageId` | `DiasHabilesColombia` | Nombre único del paquete |
| `Version` | `1.0.0` | Versión semántica |
| `PackageLicenseExpression` | `MIT` | Licencia, con su identificador SPDX |
| `PackageReadmeFile` | `README.md` | README que se muestra en la página del paquete |
| `RepositoryUrl` | Enlace de GitHub | Para llegar al código fuente |

## 4. La librería dias-habiles-colombia

Repositorio: **https://github.com/LeidyFlor/dias-habiles-colombia**

Es una librería en C# (.NET 10) que calcula los festivos de Colombia desde 1984, indica si una fecha es día hábil y suma días hábiles. Por ejemplo, calcula el vencimiento de una PQR:

```csharp
DateOnly vence = DiasHabiles.SumarDiasHabiles(new DateOnly(2026, 6, 26), 15);
// 22 de julio de 2026 (sábado no hábil)
```

### Estructura

| Elemento | Qué es |
|---|---|
| `DiasHabilesColombia.slnx` | Solución: agrupa los dos proyectos |
| `src/DiasHabilesColombia` | Proyecto de la librería (produce una `.dll`) |
| `Festivo` | Un festivo: nombre, fecha original y fecha de descanso |
| `CalendarioColombia` | Calcula la Pascua y los festivos de un año |
| `OpcionesDiasHabiles` | Configuración: `SabadoEsHabil` |
| `DiasHabiles` | `EsDiaHabil` y `SumarDiasHabiles` |
| `tests/DiasHabilesColombia.Tests` | Proyecto de pruebas con xUnit |
| `README.md`, `LICENSE`, `CHANGELOG.md` | Documentación, licencia MIT e historial de versiones |

### Decisiones

| Decisión | Por qué |
|---|---|
| Repositorio aparte y público, licencia MIT | Indicación de los verificadores; la librería sirve para cualquier proyecto, no solo para esta bitácora (sección 3) |
| `DateOnly` en vez de `DateTime` | Representa solo la fecha y no cambia de día por la zona horaria [8] |
| Sábado **no** hábil por defecto, configurable con `SabadoEsHabil` | Depende del horario de atención de cada empresa |
| El conteo empieza el día siguiente a la fecha de inicio | El día de presentación no es uno de los 15 días del plazo |
| Sumar 0 días devuelve la misma fecha | No hay nada que contar |
| Días negativos y años antes de 1984 lanzan `ArgumentOutOfRangeException` | Es mejor un error claro que un resultado falso |
| La librería recibe los días como número (15, 5…) y no conoce los tipos de trámite | Así sirve para otros plazos además de las PQR; se dejó por fuera agregar constantes de la Ley 142 (sección 9) |

## 5. Pruebas con xUnit

Las pruebas comprueban automáticamente que el código da el resultado esperado [9].

- `[Fact]`: una prueba sin datos de entrada, que se ejecuta una vez.
- `[Theory]` con `[InlineData]`: la misma prueba con varias filas de datos. Cada fila cuenta como una prueba.
- Cada prueba sigue tres pasos: **preparar** los datos, **ejecutar** el método y **comprobar** el resultado con `Assert`.

Por indicación de la verificadora, las pruebas se agruparon por comportamiento:

| Archivo | Comportamiento | Pruebas |
|---|---|---|
| `FestivosFijosTests` | Los festivos fijos no se mueven (incluido el 7 ago 2027, que es sábado) | 6 |
| `FestivosTrasladablesTests` | Ley 51: un festivo en lunes se queda y si no, se traslada (San Pedro 2026 y 2025, Reyes y Chiquinquirá 2026) | 5 |
| `PascuaTests` | Pascua en 2026 y 2027, y Semana Santa | 6 |
| `BisiestoTests` | Año bisiesto 2024 | 4 |
| `SumarDiasHabilesTests` | PQR presentada el 26 jun 2026 + 15 días: 22 jul (sábado no hábil) o 16 jul (sábado hábil) | 2 |
| `CasosDeBordeTests` | Empezar en viernes o en festivo, cruzar Navidad, 0 días, días negativos, años fuera de rango, Chiquinquirá antes de 2026 y el día doble de 2025 | 12 |
| `CalendarioCompletoTests` | Los 19 festivos de 2026 y de 2027 | 2 |
| **Total** | | **37** |

### Evidencias

Ejecución con `dotnet test`: 37 pruebas correctas.

![37 pruebas correctas](evidencias/Pruebas_ok.png)

Para comprobar que las pruebas sí detectan errores, cambié a propósito la fecha esperada de la PQR de 22 a 23 de julio. La prueba falló mostrando lo esperado (23/07/2026) y lo obtenido (22/07/2026). Después restauré el valor correcto.

![Prueba que falla a propósito](evidencias/Pruebas_fallos.png)

## 6. Guía de 1 página para una PQR

La guía terminada está en [guia_pqr.html](guia_pqr.html), con las ilustraciones en la carpeta `imágenes_pqr`. Se abre en el navegador y se imprime o guarda como PDF en una hoja carta.

El contenido, la diagramación y los prompts de las imágenes están en [guia_pqr.md](guia_pqr.md). Antes de diseñarla se verificó el texto vigente de los artículos 152 a 159, lo que llevó a dos correcciones (sección 7).

| Parte | Herramienta |
|---|---|
| Texto, diagramación y prompts | Claude, con verificación en la ley vigente |
| Página HTML | Gemini, a partir de `guia_pqr.md` |
| Ilustraciones (8) | ChatGPT, con los prompts de la sección 3 de `guia_pqr.md` |
| Revisión final | Yo: texto frente a la versión verificada, imágenes sin texto ni personajes conocidos, que quepa en una hoja |

## 7. Uso de la IA

### Quién hizo qué

| | Qué hizo |
|---|---|
| **Claude** | Investigación con el prompt 5 de `semana_3/prompts.md` (Ley 142, festivos, licencias, documentación de repositorios, xUnit); propuesta de diseño, código y pruebas de la librería; explicación del código paso a paso. |
| **Yo** | Decidí el sábado no hábil por defecto, el comportamiento con 0 días y con días negativos, y entregar según lo acordado sin agregar constantes de plazos. Creé el repositorio, ejecuté las pruebas en mi equipo e hice la prueba de fallo a propósito. |
| **Gemini y ChatGPT** | Gemini generó la página HTML de la guía y ChatGPT las ilustraciones (sección 6). |
| **Verificadores** | Indicaron el repositorio aparte con licencia MIT y la agrupación de las pruebas por comportamiento, y confirmaron que cada `InlineData` cuenta como una prueba. |

### Errores de la IA encontrados al verificar

Al comparar la primera versión de la guía con el texto vigente de la ley [1] aparecieron dos imprecisiones:

1. **Ante quién se presenta la apelación.** La guía decía "apelación ante la Superservicios". El artículo 159 dice que la apelación se presenta **ante el gerente o representante legal de la empresa**, que envía el expediente a la Superservicios. Quien decide es la Superservicios, pero el escrito se entrega a la empresa.
2. **Desde cuándo se cuentan los 15 días.** La guía atribuía al artículo 158 la frase "desde el día siguiente". El texto vigente dice "contados a partir de la fecha de su presentación". El resultado no cambia (el día de presentación no es uno de los 15), pero la cita no era literal. Se corrigió en la guía y en el README de la librería.

Esto confirma lo aprendido en la semana 3: un resumen de la IA sirve para orientarse, pero lo que se publica se verifica en la fuente oficial.

## 8. Aprendizajes

- **Solución, proyecto y namespace son cosas distintas.** La solución agrupa proyectos, cada proyecto produce una `.dll` o un `.exe`, y el namespace es como el apellido de las clases. A diferencia de los paquetes de Java, en C# el namespace no controla quién puede usar una clase: eso lo hacen `public`, `internal` y `private`.
- **`%` en programación es el residuo de la división, no el porcentaje.** Con `(1 − día + 7) % 7` se calcula cuántos días faltan para el lunes.
- **En un ciclo, la variable que se cuenta y el límite son distintos.** En `SumarDiasHabiles`, la fecha avanza en cada vuelta, pero el contador solo sube cuando el día es hábil.
- **Una prueba que nunca falla no demuestra nada.** Al hacerla fallar a propósito vi que de verdad compara el resultado.
- **Las leyes cambian y tienen casos raros** (Chiquinquirá desde 2026, dos festivos el mismo día en 2025). Por eso la librería documenta sus fuentes y lleva un `CHANGELOG`.

## 9. Fuera del alcance

- **Constantes de plazos de la Ley 142** (15 días para responder, 5 para recurrir): se consideró agregarlas, pero no estaban en lo acordado. Quedan como posible mejora.
- **Publicación en NuGet:** el proyecto tiene los datos del paquete, pero no se publicó.
- **Horario de atención:** la librería trabaja con días, no con horas. No resuelve qué pasa con una PQR presentada por internet un domingo o de noche; eso depende de cada empresa.
- **Plazos con período probatorio:** cuando hay que practicar pruebas, el plazo se amplía; la librería no lo calcula.

## Referencias

1. CRA, Gestor Normativo. [Ley 142 de 1994, arts. 152 a 159](https://normas.cra.gov.co/Gestor/Docs/ley_0142_1994.htm), con el art. 158 subrogado por el art. 123 del Decreto 2150 de 1995 y el art. 159 modificado por el art. 20 de la Ley 689 de 2001.
2. Corte Constitucional. [Sentencia C-513 de 2019](https://www.corteconstitucional.gov.co/relatoria/2019/C-513-19.htm).
3. Superservicios. [Concepto 949 de 2021](https://www.ambitojuridico.com/sites/default/files/2022-02/Cpto-949SS-21.pdf) (silencio administrativo positivo y art. 155).
4. Alcaldía de Cali. [Avisos, notificaciones y citaciones](https://www.cali.gov.co/contratacion/publicaciones/162082/avisos-notificaciones-y-citaciones/?genPagdoc4609=4) (Ley 1437 de 2011, art. 69).
5. Superservicios. [Concepto 735 de 2019](https://www.ambitojuridico.com/sites/default/files/BancoMedios/Archivos/cpto-735ss-19.pdf) (el sábado como día hábil).
6. Función Pública. [Ley 51 de 1983](https://funcionpublica.gov.co/eva/gestornormativo/norma_pdf.php?i=4954).
7. Alcaldía de Bogotá. [Ley 2578 de 2026](https://www.alcaldiabogota.gov.co/sisjur/normas/Norma1.jsp?i=193309).
8. Microsoft Learn. [Cómo usar DateOnly y TimeOnly](https://learn.microsoft.com/dotnet/standard/datetime/how-to-use-dateonly-timeonly).
9. Microsoft Learn. [Pruebas unitarias de C# con xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit).
10. GitHub Docs. [Licencias de un repositorio](https://docs.github.com/en/enterprise-cloud@latest/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/licensing-a-repository).
11. Choose a License. [Licencias de código abierto](https://choosealicense.com/licenses/).
12. GitHub Docs. [Perfil de comunidad de los repositorios públicos](https://docs.github.com/en/communities/setting-up-your-project-for-healthy-contributions/about-community-profiles-for-public-repositories).
13. Semantic Versioning. [Versionado semántico 2.0.0](https://semver.org/lang/es/).
14. Microsoft Learn. [Buenas prácticas para crear paquetes NuGet](https://learn.microsoft.com/nuget/create-packages/package-authoring-best-practices).
15. Runestone Academy. [Licencias típicas de código abierto](https://runestone.academy/ns/books/published/opensource/sec_licensing_typical.html).
