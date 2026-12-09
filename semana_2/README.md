# Resolución de un conflicto de merge en GitHub

**Informe de la Semana 2**

**Leidy Marcela Flor López**<br>
Aprendiz SENA, Análisis y Desarrollo de Software<br>
Servicio Nacional de Aprendizaje (SENA)

**Presentado a:** Laura López y Franz Marín, jefes inmediatos

---

## Contexto

Como práctica del flujo de trabajo con ramas y Pull Requests, se generó a propósito un conflicto entre la rama principal `main` y la rama secundaria `PR-GenerarConflicto`. Ambas ramas modificaron la **misma línea (línea 61)** del archivo `README.md` ubicado en la raíz del repositorio, por lo que Git no pudo decidir automáticamente qué versión conservar.

## Detección del conflicto

El conflicto se detectó al crear el Pull Request de `PR-GenerarConflicto` hacia `main`: GitHub indicó que la rama tenía conflictos que debían resolverse antes de poder hacer el merge.

![Pull Request creado](PR_creado.png)

## Versiones en conflicto

| Rama | Contenido de la línea 61 de `README.md` |
|------|------------------------------------------|
| `main` | `-Conflcito del PR` |
| `PR-GenerarConflicto` | `-----------------------` |

Así se veía el conflicto con los marcadores que Git inserta en el archivo:

```diff
<<<<<<< main
-Conflcito del PR
=======
-----------------------
>>>>>>> PR-GenerarConflicto
```

- Entre `<<<<<<<` y `=======` está la versión de una rama (`main`).
- Entre `=======` y `>>>>>>>` está la versión de la otra rama (`PR-GenerarConflicto`).

## Resolución

Se conservó la versión de la rama `PR-GenerarConflicto` (`-----------------------`), porque es una línea divisora que separa la tabla de conceptos de la sección *Flujo de trabajo* y cumple una función dentro del documento. El texto `-Conflcito del PR` era solo un comentario suelto creado para provocar el conflicto, así que se descartó.

Resultado final de la línea 61:

```markdown
-----------------------
```

Pasos realizados:

1. Abrir el archivo en conflicto y ubicar los marcadores `<<<<<<<`, `=======` y `>>>>>>>`.
2. Elegir la versión a conservar y borrar la otra junto con los marcadores.
3. Guardar el archivo, marcarlo como resuelto y hacer el commit de la resolución.
4. Subir los cambios para que el Pull Request quedara sin conflictos.

![Conflicto resuelto](conflicto_resuelto.png)

## Conclusión

Un conflicto aparece cuando dos ramas cambian la misma línea de un archivo y Git no sabe cuál es la correcta. La decisión no es técnica sino de contenido: hay que entender qué aporta cada versión. En este caso, la línea divisora tenía un propósito en el documento y el comentario no, por lo que se mantuvo la versión de `PR-GenerarConflicto`.
