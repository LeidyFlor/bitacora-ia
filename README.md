# Ruta de prácticas: IA, PostgreSQL, Git y gestión comercial de servicios públicos

> Cuatro meses para aprender a trabajar con IA con criterio, dominar PostgreSQL y Git, y mantener un gestor comercial de acueducto y aseo hecho en Angular y .NET: lecturas, facturación, tarifas, PQR, ANC y reportes tipo SUI. Cada mes cierra con una entrega formal. Al final, un portafolio para buscar trabajo.

![Estado](https://img.shields.io/badge/estado-en%20curso-blue)
![Angular](https://img.shields.io/badge/Angular-frontend-DD0031?logo=angular&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%20(C%23)-backend-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-base%20de%20datos-4169E1?logo=postgresql&logoColor=white)
![Git](https://img.shields.io/badge/Git-control%20de%20versiones-F05032?logo=git&logoColor=white)

## Sobre este repositorio

Este repositorio documenta mi etapa práctica como aprendiz SENA de Análisis y Desarrollo de Software en una empresa que factura y administra servicios públicos domiciliarios. Aquí reúno los informes, ejercicios, scripts y notas técnicas de cada semana.

| | |
|---|---|
| **Duración** | 16 semanas (4 meses de 4 semanas) |
| **Inicio** | Lunes 23 de noviembre de 2026 |
| **Cierre** | 26 de marzo de 2027 |
| **Verificadores** | Laura López y Franz Marín |
| **Semanas de refuerzo** | 2, sin contenido nuevo |

Todo se aprende desde cero: C# empieza en la semana 3, PostgreSQL en la 5 y Angular en la 9.

El objetivo es demostrar que puedo:

- Usar herramientas de IA con criterio: dar instrucciones claras, verificar sus respuestas en fuentes oficiales y detectar cuándo se equivocan.
- Diseñar, consultar y optimizar bases de datos en PostgreSQL.
- Trabajar con Git de forma profesional: ramas, commits claros, pull requests y revisión de código.
- Entender y mantener un sistema comercial real, con reglas de negocio que vienen de la ley y de la regulación del sector.

## Stack

| Área | Tecnología |
|---|---|
| Frontend | Angular |
| Backend | .NET (C#) |
| Bases de datos | PostgreSQL, SQL, MongoDB y Redis |
| Control de versiones | Git y GitHub |
| Automatización y publicación | GitHub Actions y GitHub Pages |
| Apoyo con IA | Claude (plan gratuito), con verificación en fuentes oficiales |

## Glosario

| Término | Definición/Qué hace |
|---|---|
| **Lecturas** | Registra lo que marca el medidor en cada ciclo. El consumo es la lectura actual menos la anterior. |
| **Facturación** | Liquida el cargo fijo y el cargo por consumo de cada suscriptor y genera la factura. |
| **Tarifas** | Aplica subsidios (estratos 1, 2 y 3) o contribuciones (estratos 5 y 6, uso comercial e industrial) según el uso y el estrato del inmueble. |
| **PQR** | Gestiona peticiones, quejas y recursos, con control de plazos legales (15 días hábiles para responder). |
| **ANC** | Mide el agua producida que no se factura. La regulación actual usa el IPUF como indicador de pérdidas. |
| **Reportes tipo SUI** | Prepara información con la estructura que se reporta a la Superintendencia de Servicios Públicos Domiciliarios. |
| **Repositorio** | Elemento base de GitHub. Permite tener un respaldo en la nube de un proyecto (incluida documentación), permite ver todo el historial del proyecto ha tenido.  |
| **Commit** | Es un guardado del trabajo realizado, cuando se crea se le asigna un id único (hash) y guarda quién lo hizo con fecha y hora. Usualmente contiene un mensaje con los cambios realizados. |
| **Rama** | Es una línea de desarrollo independiente, permite trabajar en una funcionalidad o módulo específico sin afectar la rama principal. |
| **Merge** | Es integrar los cambios de una rama en otra (la rama actual). Git busca el ancestro común de ambas ramas y combina lo que cambió desde que se separaron; si no hay conflictos lo hace de forma automática, y si los hay pide intervención manual. |
| **Pull Request(PR)** | Es una propuesta para fusionar los cambios de una rama (rama de comparación o head) en otra (rama base). Muestra las diferencias (diff) entre ambas y permite que el equipo revise, comente y agregue commits antes de integrarlos a la rama objetivo.|
| **Conventional Commits** | Escribir mensajes de commit con estructura fija: <tipo>[ámbito opcional]: <descripción>, más cuerpo y pie opcionales. Entre los tipos más usados están: feat, fix, BREAKING CHANGE/! docs, refactor, test, chore, ci.|
| **.gitignore** | 	Archivo de texto donde cada línea es un patrón de archivos o carpetas que Git debe ignorar intencionalmente (no rastrear), por ejemplo node_modules/, bin/, *.log o .env. Para dejar de rastear un archivo se debe de usar git rm --cached <archivo>.|

-----------------------

## Flujo de trabajo: commit → dev → pull request → main
 
```mermaid
flowchart TD
    A["Hago cambios en el código"] --> B{"¿.env, contraseñas o datos reales<br/>están en .gitignore?"}
    B -- No --> B1["Agregarlos al .gitignore<br/>y sacarlos del stage"] --> B
    B -- Sí --> C["git add<br/>(preparar cambios)"]
    C --> D["git commit con mensaje claro<br/>Conventional Commits<br/>ej: feat(pqrs): agregar filtro por estado"]
    D --> E["git push origin dev<br/>(subir a la rama dev)"]
    E --> F["Abrir Pull Request<br/>dev → main en GitHub"]
    F --> G["Code review<br/>por los colaboradores"]
    G --> H{"Decisión del revisor"}
    H -- "Comment" --> I["Comentarios o dudas<br/>sin aprobar"]
    H -- "Request changes" --> J["Se piden correcciones"]
    I --> K["Respondo y corrijo<br/>en la rama dev"]
    J --> K
    K --> D
    H -- "Approve" --> L["Merge del Pull Request<br/>en la rama main"]
    L --> M["main actualizada con<br/>trabajo revisado y aprobado"]
    M --> N["git pull en local<br/>para sincronizar dev con main"]
    N --> A
 
    classDef rama fill:#e3f2fd,stroke:#1565c0,color:#0d47a1;
    classDef revision fill:#fff3e0,stroke:#ef6c00,color:#e65100;
    classDef ok fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20;
    classDef alerta fill:#ffebee,stroke:#c62828,color:#b71c1c;
    class C,D,E rama;
    class F,G,H,I,J,K revision;
    class L,M,N ok;
    class B,B1 alerta;
```

Marco normativo principal: Ley 142 de 1994, regulación de la CRA y lineamientos de la Superservicios.

## Mapa de la ruta

| Mes | Semanas | Enfoque | Contenido | Entrega formal |
|---|---|---|---|---|
| **1** | S1–S4 | Fundamentos: IA, Git, negocio y PQR | IA con criterio, GitHub, el negocio de acueducto y aseo, y la regulación de las PQR. | Semana 4 |
| **2** | S5–S8 | PostgreSQL con datos comerciales | Modelar suscriptores, lecturas, facturas y PQR, y calcular indicadores como el ANC. | Semana 8 |
| **3** | S9–S12 | Sistema heredado: Angular y .NET | Recibir un gestor comercial ya construido, con MongoDB y Redis, y corregir 23 pendientes. | Semana 12 |
| **4** | S13–S16 | Producto final y portafolio | Reportes tipo SUI, protección de datos personales, portafolio y Demo Day. | Semana 16 |

## Avances

- [X] **Mes 1:** S1 · S2 · S3 · S4 (entrega formal) · [Informe del mes](semana_4/informe_mes_1.md) · [Video resumen](https://youtube.com/shorts/0t0o0TgHKgY)
- [ ] **Mes 2:** S5 · S6 · S7 · S8 (entrega formal)
- [ ] **Mes 3:** S9 · S10 · S11 · S12 (entrega formal)
- [ ] **Mes 4:** S13 · S14 · S15 · S16 (entrega formal y Demo Day)

Semana actual: **S4**.

## Confidencialidad

Este repositorio **no contiene código, datos ni documentos internos de la empresa**. Los ejemplos usan datos ficticios, en cumplimiento de la Ley 1581 de 2012 de protección de datos personales y de los acuerdos de confidencialidad de la práctica.

## Autora

**Leidy Marcela Flor López**
Aprendiz SENA, Análisis y Desarrollo de Software

