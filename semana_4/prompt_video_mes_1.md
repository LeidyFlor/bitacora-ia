# Video del mes 1 con HyperFrames

**Leidy Marcela Flor López**<br>
Aprendiz SENA, Análisis y Desarrollo de Software

> **Resultado:** el video está publicado en [YouTube](https://youtube.com/shorts/0t0o0TgHKgY). La portada es [portada_youtube_vertical.jpg](portada_youtube_vertical.jpg). Este archivo se conserva como registro del proceso de creación.

Video **vertical (9:16)** de máximo 2 minutos que resume las semanas 1 a 4 y el informe del mes 1. Se narra con mi voz, con subtítulos, y lo protagonizan **Clara Tinta**, una cronista original, y **Gotita**, una gota de agua. El estilo es sencillo y plano, con un toque de periódico: textura de papel de fondo y títulos con tipografía de periódico.

HyperFrames no genera movimiento como las IA de video: anima las imágenes que se le entregan. Por eso Clara y Gotita se ven iguales en todo el video, y sus reacciones se hacen cambiando de pose.

---

## 1. Pasos

| Paso | Qué se hace | Herramienta |
|---|---|---|
| 1 | Generar la hoja de personaje (sección 3.1) | ChatGPT o Gemini |
| 2 | Generar las poses, los objetos y el fondo (secciones 3.2 a 3.4) | ChatGPT o Gemini, con la hoja adjunta |
| 3 | Quitar el fondo de las poses y los objetos, si la IA no lo hizo | Paint de Windows 11 ("Quitar fondo") o Canva |
| 4 | Tomar y recortar las capturas reales (sección 3.5) | Herramienta Recortes de Windows |
| 5 | Grabar la narración (sección 2) | Grabadora del celular o de Windows |
| 6 | Pedir el video a HyperFrames con todos los archivos (sección 5) | HyperFrames Studio o el conector de HyperFrames en Claude |
| 7 | Revisar subtítulos y tiempos, y renderizar (sección 6) | HyperFrames |

Estructura de carpetas sugerida:

```text
video_mes_1/
├── audio/        narracion.m4a (o .wav), musica.mp3
├── personajes/   clara_*.png, gotita_*.png
├── objetos/      *.png
├── fondo/        fondo_papel.png
└── capturas/     *.png
```

## 2. Libreto para grabar

Unas 220 palabras: entre 1:40 y 1:55 a ritmo tranquilo.

- `/` es una pausa corta.
- `//` es una pausa larga, para el cambio de semana.

> Edición especial: / el primer mes de mis prácticas. / Cuatro semanas, / una sola regla: / verificar. //
>
> La primera semana aprendí qué es un modelo de lenguaje / y por qué a veces inventa respuestas. / Le pedí a una IA el vocabulario del acueducto / y verifiqué cada término en fuentes oficiales. / No me avisó que hoy las pérdidas de agua se miden con el IPUF. //
>
> En la segunda semana trabajé con Git: / ramas, / pull requests / y un conflicto creado a propósito. / Lo resolví entendiendo qué aportaba cada versión, / no eligiendo al azar. //
>
> La tercera semana escribí mi primer programa en C#: / lee las lecturas de los medidores, / calcula el consumo, / detecta cuando el medidor da la vuelta / y alerta consumos fuera de lo normal. / Una IA me dijo que mi código tenía un error. / Lo ejecuté… / y estaba bien. //
>
> En la cuarta semana estudié la Ley 142 y los plazos de las PQR. / Creé una librería pública que calcula festivos y días hábiles de Colombia, / con treinta y siete pruebas, / y una guía de una página para el usuario. / Al revisar la ley, / corregí dos errores de la IA. //
>
> En total, / encontré siete errores de inteligencia artificial en un mes. / La IA es una gran ayudante, / pero la última palabra la tiene la fuente oficial. / Próxima edición: / bases de datos con PostgreSQL.

**Consejos para grabar:**

- En un lugar callado, con el celular a un palmo de la boca y sin tocarlo mientras hablas.
- Deja 1 segundo de silencio al inicio y al final.
- Si te equivocas, haz una pausa y repite la frase completa. Luego cortas el error.
- Graba 2 o 3 tomas completas y elige la más natural.

## 3. Imágenes necesarias

En total son **24 imágenes**: 1 hoja de personaje, 9 poses, 6 objetos, 1 fondo y 7 capturas.

### 3.1 Hoja de personaje (generar primero)

```text
Crea una hoja de personaje original en ilustración 2D plana y sencilla,
para animar en un video vertical.

Personaje: Clara Tinta, joven cronista de periódico.
- Cabello corto ondulado castaño rojizo, con un lápiz detrás de la oreja.
- Gafas redondas doradas.
- Boina verde azulado (#2F7F86) con una tarjeta de prensa en blanco.
- Blusa blanca con corbatín mostaza, chaleco mostaza (#D9A441),
  pantalón café (#7A5233) y botines cafés.
- Lleva una libreta, una pluma y una lupa de bronce.
- Expresión curiosa, inteligente y amable.

Compañera: Gotita, una pequeña gota de agua azul claro (#8FD3F4)
con ojos grandes y expresivos.

Estilo: ilustración plana tipo vector, contorno oscuro limpio de grosor uniforme,
colores sólidos con una sola sombra suave, proporciones simples y amigables,
cabeza algo grande. Sin texturas dentro de los personajes.

Muestra: Clara de frente y de perfil, Gotita de frente.
Fondo blanco liso. Sin texto ni letras en la imagen.
```

Guárdala como `personajes/hoja_personaje.png` y adjúntala en todos los pedidos siguientes.

### 3.2 Poses de Clara y Gotita (9 imágenes)

Pide cada pose por separado con este texto base y cambia solo la última línea:

```text
Usando exactamente el personaje de la hoja adjunta (mismos colores, ropa,
proporciones y estilo plano), dibuja una sola figura de cuerpo completo,
centrada, con fondo transparente, sin texto,
en formato vertical. Pose:
```

| Archivo | Pose (última línea del prompt) | Se usa para |
|---|---|---|
| `clara_neutral.png` | Clara de pie, de frente, sonriendo levemente, con la libreta bajo el brazo. | Inicio de cada semana |
| `clara_hablando.png` | Clara de frente con la boca abierta como hablando y una mano abierta explicando. | Mientras narras |
| `clara_lupa.png` | Clara mirando a través de su lupa de bronce hacia un lado, concentrada. | Verificar |
| `clara_sorprendida.png` | Clara con los ojos muy abiertos, las cejas arriba y una mano en la mejilla. | Cuando aparece un error de la IA |
| `clara_contenta.png` | Clara sonriendo con los ojos cerrados y el puño arriba, celebrando. | "Estaba bien", "37 pruebas" |
| `clara_senalando.png` | Clara de perfil señalando hacia arriba con el dedo índice, como mostrando algo. | Cuando aparece una captura |
| `gotita_feliz.png` | Gotita sola, sonriendo con los ojos brillantes. | Acompañar a Clara |
| `gotita_confundida.png` | Gotita sola con un gesto de duda y la cabeza un poco inclinada. | Errores de la IA |
| `gotita_mareada.png` | Gotita sola con los ojos en espiral, mareada. | La vuelta del medidor |

**Para que se vean iguales:** si una pose sale con otro color de boina o con la ropa distinta, pide "Repite la pose con exactamente los mismos colores y la misma ropa de la hoja adjunta". Antes de seguir, revisa las 9 juntas.

### 3.3 Objetos (6 imágenes)

Mismo estilo plano, objeto solo, centrado, con fondo transparente y sin texto:

| Archivo | Prompt (después de "En el mismo estilo plano de la hoja adjunta, dibuja…") | Semana |
|---|---|---|
| `objetos/chat_ia.png` | …una burbuja de chat con tres puntos y un signo de interrogación grande. | 1 |
| `objetos/ramas_git.png` | …dos caminos que se separan como ramas de un árbol y se vuelven a unir, con círculos en los puntos de unión. | 2 |
| `objetos/medidor.png` | …un medidor de agua redondo con su carátula y una aguja, sin números. | 3 |
| `objetos/robot_ia.png` | …un pequeño robot amigable de juguete, con antena y una pantalla en la cara. | 3 |
| `objetos/libro_ley.png` | …un libro grueso cerrado con tapa verde azulado y un separador mostaza, sin letras. | 4 |
| `objetos/sello.png` | …un sello de tinta redondo y rojo con un visto bueno, sin letras. | Cierre |

### 3.4 Fondo (1 imagen)

```text
Textura de papel de periódico antiguo color crema claro (#F5EEDC), muy suave,
con fibras finas y bordes apenas más oscuros. Sin texto, sin manchas fuertes,
sin objetos. Formato vertical 1080 × 1920.
```

Guárdalo como `fondo/fondo_papel.png`. Debe ser suave para que los personajes y los subtítulos se lean bien encima.

### 3.5 Capturas reales (7 imágenes)

Recórtalas para que se vea **solo lo importante**, porque en vertical una pantalla completa queda ilegible. Guárdalas en `capturas/`.

| Archivo | De dónde sale | Qué dejar en el recorte |
|---|---|---|
| `s1_tabla_copilot.png` | Tabla 1 de `semana_1/Informe_Semana_1.md`, abierta en GitHub | Las filas de Consumo m³ y ANC, con la columna "Verificación" |
| `s2_pr_conflicto.png` | `semana_2/PR_creado.png` | El mensaje de conflicto del pull request |
| `s2_conflicto_resuelto.png` | `semana_2/conflicto_resuelto.png` | La parte que muestra el conflicto resuelto |
| `s3_consumo_agua.png` | Terminal al ejecutar `dotnet run -- ..\casos_lectura_csv\caso_6_depuracion_errores.csv` en `semana_3/ConsumoAgua` | Las 4 líneas de resultado (E1, E2, E3 y P2) |
| `s4_pruebas_ok.png` | `semana_4/evidencias/Pruebas_ok.png` | La línea del resumen con las 37 pruebas correctas |
| `s4_guia_pqr.png` | `semana_4/guia_pqr.html` abierta en el navegador | La página completa, en vertical |
| `s4_repositorio.png` | Página de GitHub de `dias-habiles-colombia` | El nombre del repositorio, la licencia MIT y el inicio del README |

Antes de usarlas, revisa que no se vean contraseñas, tokens, correos ni otras pestañas.

### 3.6 Audio

| Archivo | Qué es |
|---|---|
| `audio/narracion.m4a` | Tu voz, con la mejor toma |
| `audio/musica.mp3` | Música instrumental suave, sin derechos de autor (por ejemplo, de la biblioteca de audio de YouTube) |

## 4. Escenas en vertical

Distribución de cada pantalla (1080 × 1920):

```text
┌──────────────────────┐
│  TÍTULO DE SEMANA    │  franja superior (≈15 %): tipografía de periódico
├──────────────────────┤
│                      │
│   captura u objeto   │  zona central (≈45 %)
│                      │
├──────────────────────┤
│  Clara    Gotita     │  zona de personajes (≈20 %)
├──────────────────────┤
│     subtítulos       │  zona inferior (≈20 %): libre de otros elementos
└──────────────────────┘
```

La columna "Frase" es la que dispara el cambio: cuando la voz dice esa frase, ocurre la acción.

| # | Parte | Frase | Qué aparece | Animación y reacción |
|---|---|---|---|---|
| 1 | Portada | "Edición especial" | Título "EDICIÓN ESPECIAL · MES 1" y `clara_neutral` | El título cae como un sello; Clara entra desde abajo |
| 2 | Portada | "una sola regla: verificar" | `clara_lupa`, `gotita_feliz` | Zoom suave a la lupa |
| 3 | Semana 1 | "La primera semana" | Título "SEMANA 1 · La IA y el negocio", `objetos/chat_ia`, `clara_hablando` | La burbuja aparece con un rebote |
| 4 | Semana 1 | "verifiqué cada término" | `s1_tabla_copilot`, `clara_senalando` | La captura entra un poco inclinada, como un recorte pegado |
| 5 | Semana 1 | "No me avisó" | `clara_sorprendida`, `gotita_confundida` | Círculo rojo dibujado alrededor de la fila ANC |
| 6 | Semana 2 | "En la segunda semana" | Título "SEMANA 2 · Git y GitHub", `objetos/ramas_git`, `clara_hablando` | Las ramas se dibujan de abajo hacia arriba |
| 7 | Semana 2 | "un conflicto creado a propósito" | `s2_pr_conflicto`, `gotita_confundida` | Ligera sacudida de la captura |
| 8 | Semana 2 | "Lo resolví" | `s2_conflicto_resuelto`, `clara_contenta` | Cambio a la captura resuelta con un barrido |
| 9 | Semana 3 | "La tercera semana" | Título "SEMANA 3 · IA, lecturas y C#", `objetos/medidor`, `clara_hablando` | La aguja del medidor gira |
| 10 | Semana 3 | "el medidor da la vuelta" | `objetos/medidor`, `gotita_mareada` | El medidor da una vuelta completa y Gotita gira |
| 11 | Semana 3 | "Una IA me dijo" | `objetos/robot_ia`, `clara_sorprendida` | El robot entra con una X roja sobre la pantalla |
| 12 | Semana 3 | "y estaba bien" | `s3_consumo_agua`, `clara_contenta` | La X del robot se vuelve un visto bueno verde |
| 13 | Semana 4 | "En la cuarta semana" | Título "SEMANA 4 · PQR y días hábiles", `objetos/libro_ley`, `clara_lupa` | El libro se abre con un giro suave |
| 14 | Semana 4 | "treinta y siete pruebas" | `s4_pruebas_ok`, `clara_contenta`, texto "37 pruebas · 0 errores" | El número cuenta de 0 a 37 |
| 15 | Semana 4 | "y una guía de una página" | `s4_guia_pqr` | La guía sube despacio, de arriba hacia abajo |
| 16 | Semana 4 | "corregí dos errores" | `clara_lupa`, `gotita_feliz` | Dos sellos rojos caen sobre el libro |
| 17 | Cierre | "siete errores" | `objetos/sello` repetido, texto "7 errores de IA detectados" | Caen 7 sellos uno por uno, al ritmo de la voz |
| 18 | Cierre | "la fuente oficial" | `s4_repositorio`, `clara_senalando` | La captura entra como recorte pegado |
| 19 | Cierre | "Próxima edición" | `clara_neutral`, `gotita_feliz`, texto "Próxima edición: PostgreSQL" y nombre | Clara se despide; fundido al fondo de papel |

## 5. Prompt para HyperFrames

Pégalo en HyperFrames Studio, o en Claude con el conector de HyperFrames, y adjunta la carpeta `video_mes_1` y este archivo.

```text
Crea un video vertical 9:16 (1080 × 1920), de máximo 2 minutos,
a partir de mi narración en audio/narracion.m4a.

1. Usa mi voz como pista principal y como reloj del video:
   cada escena empieza cuando digo la frase indicada en la tabla de la sección 4
   de prompt_video_mes_1.md.
2. Agrega subtítulos en español sincronizados con mi voz, en la franja inferior,
   2 líneas como máximo, letra sans legible, texto oscuro sobre fondo crema
   semitransparente. Escribe así estas palabras: IPUF, PQR, C#, Git,
   pull requests, Ley 142, PostgreSQL.
3. Fondo en todas las escenas: fondo/fondo_papel.png.
4. Títulos de semana con tipografía de periódico con serifa
   (Playfair Display o Old Standard TT), en negro, en la franja superior.
5. Personajes: usa solo las imágenes de personajes/ y cambia de pose según la
   tabla. Animaciones suaves: entrada desde abajo, pequeño rebote al cambiar de
   pose y una respiración sutil (escala 100 % a 102 %) mientras están quietos.
6. Capturas de capturas/: preséntalas como recortes de papel pegados,
   con borde blanco, una inclinación de 2 a 4 grados y sombra suave.
   No las deformes; escálalas para que quepan en la zona central.
7. Música de audio/musica.mp3 al 15 %, que baje cuando hablo.
8. Estilo general sencillo y limpio, colores crema, verde azulado (#2F7F86),
   mostaza (#D9A441) y café (#7A5233). Transiciones cortas (0,3 a 0,5 s),
   sin efectos exagerados.
9. Deja libres los márgenes superior e inferior (al menos 150 px)
   para que no los tapen los botones de las redes sociales.
```

## 6. Revisión antes de publicar

- [ ] Dura 2 minutos o menos.
- [ ] Clara y Gotita se ven iguales en todas las poses.
- [ ] Los subtítulos están bien escritos, sobre todo IPUF, PQR, C# y PostgreSQL.
- [ ] Cada reacción coincide con la frase correcta.
- [ ] Las capturas se leen en el celular.
- [ ] Las capturas no muestran contraseñas, tokens ni datos personales.
- [ ] Las cifras coinciden con los informes: 37 pruebas, 7 errores de IA y 2 correcciones en la semana 4.
- [ ] En la descripción del video se indica qué IA generó las imágenes y que el video se armó con HyperFrames.
