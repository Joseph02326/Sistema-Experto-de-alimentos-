<div align="center">

<img src="docs/logo.svg" alt="Logo del Sistema Experto" width="130"/>

# Sistema Experto: Formalización de Negocios de Alimentos en Panamá

**Una guía paso a paso para quien quiere abrir un negocio de comida y no sabe por dónde empezar.**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)
![Gemini](https://img.shields.io/badge/Gemini-opcional-4285F4?style=for-the-badge&logo=googlegemini&logoColor=white)

![Estado](https://img.shields.io/badge/estado-proyecto%20acad%C3%A9mico-informational)
![Plataforma](https://img.shields.io/badge/plataforma-Windows-blue)

</div>

<p align="center">
  <img src="docs/images/pantalla-diagnostico.png" alt="Pantalla principal con un diagnóstico generado" width="90%"/>
</p>

---

## Contenido

1. [¿Por qué existe este proyecto?](#por-qué-existe-este-proyecto)
2. [¿Qué hace?](#qué-hace)
3. [Un recorrido por la aplicación](#un-recorrido-por-la-aplicación)
4. [Cómo razona el sistema](#cómo-razona-el-sistema)
5. [Ejemplo de una consulta](#ejemplo-de-una-consulta)
6. [Base de conocimiento](#base-de-conocimiento)
7. [Asistente con IA (opcional)](#asistente-con-ia-opcional)
8. [Instalación y uso](#instalación-y-uso)
9. [Estructura del proyecto](#estructura-del-proyecto)
10. [Limitaciones](#limitaciones)
11. [Ideas a futuro](#ideas-a-futuro)
12. [Autores](#autores)

---

## ¿Por qué existe este proyecto?

Abrir una fonda, una cafetería o un puesto de comida suena sencillo hasta que aparecen las preguntas: ¿necesito carné de salud?, ¿qué pide Bomberos si uso gas?, ¿cuándo me toca inscribirme en la CSS?, ¿dónde saco el Aviso de Operación? La información existe, pero está repartida entre varias instituciones y no siempre es fácil saber **cuáles trámites aplican a cada caso**.

Este sistema nació para ordenar esa duda. El usuario responde unas preguntas sobre su negocio y la aplicación le entrega una **hoja de ruta** con lo que debe tramitar y en qué institución.

Fue desarrollado en grupo como proyecto de la materia de Inteligencia Artificial. La idea del curso era retomar un sistema experto que ya habíamos hecho y **reimplementarlo con una tecnología nueva**: una aplicación de escritorio en C# con Windows Forms.

## ¿Qué hace?

A partir de las respuestas del usuario, el sistema genera un diagnóstico dividido en tres áreas:

| Área | Instituciones involucradas | Ejemplos de lo que puede indicar |
|---|---|---|
| **Trámites sanitarios** | MINSA, APA | Carné de manipulador, permiso sanitario, cadena de frío, importación de alimentos |
| **Apertura comercial** | MICI (PanamaEmprende), Municipio, Bomberos, AMPYME | Aviso de Operación, uso de suelo, inspección de Bomberos, licencia de alcohol, rótulo |
| **Obligaciones fiscales y laborales** | DGI, CSS, MITRADEL | RUC y facturación, tasa única, inscripción patronal |

Además:

- Explica **por qué** llegó a cada conclusión (traza del motor).
- Permite **consultar la base de reglas** completa.
- Guarda un **historial** de consultas.
- Incluye un **chat de asistencia** para dudas escritas con libertad.

## Un recorrido por la aplicación

El formulario está organizado en pestañas para que la persona avance paso a paso.

### 1. Tipo de negocio
Se elige el giro (restaurante, fonda, cafetería, panadería, food truck…), el nombre comercial y el distrito donde funcionará. También se marcan los productos que se venderán.

<p align="center">
  <img src="docs/images/pantalla-negocio.png" alt="Pestaña Tipo de Negocios" width="85%"/>
</p>

### 2. Estructura
Aquí se define la personería (persona natural, S.A. o S.E.R.L.), la escala según AMPYME, cuántas personas trabajarán y cómo se venderá: en local, para llevar, desde casa o en un food truck.

### 3. Condiciones
Se marcan las situaciones particulares: manipulación de alimentos, uso de gas, venta de empacados, bebidas alcohólicas, rótulo exterior o importación de insumos. Al final se elige el enfoque de la asesoría, que decide qué área aparece primero en el resultado.

<p align="center">
  <img src="docs/images/pantalla-condiciones.png" alt="Pestaña Condiciones" width="85%"/>
</p>

### 4. Asistencia de IA
Un chat para preguntar cosas como "¿qué necesito de Bomberos?". Se puede enviar el contexto del caso para que la respuesta esté relacionada con el diagnóstico.

<p align="center">
  <img src="docs/images/pantalla-asistente-ia.png" alt="Pestaña de asistencia de IA" width="85%"/>
</p>

### Botones principales

| Botón | Qué hace |
|---|---|
| **Generar Diagnóstico** | Ejecuta el motor de inferencia y muestra la hoja de ruta |
| **Limpiar Selección** | Reinicia el formulario para una nueva consulta |
| **Copiar Resultado** | Copia el diagnóstico al portapapeles |
| **Ver Historial** | Abre las consultas guardadas anteriormente |
| **Ver Reglas (Base)** | Muestra todas las reglas SI-ENTONCES en una tabla |
| **Mostrar Traza** | Muestra paso a paso qué reglas se activaron |
| **Asesor Normativo PA** | Abre el asistente con el resumen del caso |
| **¿Cómo razona el motor?** | Explica brevemente el funcionamiento del motor |

## Cómo razona el sistema

Es un **sistema experto basado en reglas** con un motor de **encadenamiento hacia adelante**: parte de los datos que da el usuario y va deduciendo conclusiones hasta que no puede deducir nada más.

```mermaid
flowchart LR
    A[Respuestas del formulario] --> B[Hechos iniciales]
    B --> C{¿Hay reglas<br/>que se cumplan?}
    C -- Sí --> D[Activar reglas<br/>y agregar hechos o trámites]
    D --> C
    C -- No --> E[Diagnóstico y hoja de ruta]
    D -.-> F[Traza de reglas activadas]
```

Un ejemplo de cómo se encadenan las reglas:

1. El usuario marca que usa gas → hecho `gas`.
2. La regla **I2** deduce que hay riesgo de incendio → nuevo hecho `riesgoIncendio`.
3. La regla **C4** usa ese hecho y agrega: *inspección de Bomberos*.

La decisión del diagnóstico **no depende de ninguna IA**: sale únicamente de las reglas, por lo que es predecible y se puede explicar.

## Ejemplo de una consulta

| Dato | Respuesta |
|---|---|
| Personería | Persona natural |
| Escala | Microempresa |
| Modalidad | Local con consumo en sitio |
| Productos | Comidas preparadas |
| Condiciones | Uso de gas, bebidas alcohólicas y rótulo exterior |

**Resultado esperado:**

- **Sanitarios:** carné de manipulador y de salud; permiso sanitario del establecimiento.
- **Apertura comercial:** Aviso de Operación; uso de suelo y municipio; inspección de Bomberos; revisión de la instalación de gas; licencia de alcohol; permiso del rótulo; inscripción en AMPYME.
- **Fiscales:** inscripción en el RUC y facturación.

Al ser persona natural y sin empleados, el sistema **no** pide constitución de sociedad ni inscripción patronal en la CSS.

## Base de conocimiento

El sistema cuenta con **22 reglas** agrupadas así:

| Grupo | Reglas | Descripción |
|---|---|---|
| Inferencia | I1 – I4 | Deducen hechos intermedios: riesgo sanitario, riesgo de incendio, empleador y persona jurídica |
| Sanitarias | S1 – S7 | Carné, permiso sanitario, food truck, cocina doméstica, cadena de frío, registro sanitario e importación |
| Apertura | C1 – C8 | Registro de sociedad, Aviso de Operación, municipio, Bomberos, gas, alcohol, rótulo y AMPYME |
| Fiscales y laborales | F1 – F3 | RUC, obligaciones de personas jurídicas e inscripción patronal |

Dentro de la aplicación puedes verlas todas con el botón **Ver Reglas (Base)**.

## Asistente con IA (opcional)

El chat puede conectarse a la **API de Gemini** para responder preguntas libres usando el diagnóstico como contexto. Es un apoyo, no el cerebro del sistema:

- Si no hay internet o la clave no funciona, el chat responde con una búsqueda sencilla sobre las reglas locales.
- El diagnóstico principal funciona igual con o sin IA.
- Las respuestas de la IA pueden contener errores: **siempre deben confirmarse** con la institución correspondiente.

> 🔒 **Este repositorio no incluye ninguna clave.** Si quieres activar el chat, crea tu propia clave en Google AI Studio y escríbela solo en tu computadora, en la constante `ClaveGemini` de `Form1.cs`. Nunca la subas a GitHub.

## Instalación y uso

**Requisitos**

- Windows 10 u 11
- Visual Studio 2022 (o superior) con la carga de trabajo *Desarrollo de escritorio con .NET*
- SDK de .NET compatible con el proyecto

**Pasos**

1. Clona el repositorio:
   ```bash
   git clone https://github.com/Joseph02326/Sistema-Experto-de-alimentos-.git
   ```
2. Abre el archivo de solución (`.sln` o `.slnx`) con Visual Studio.
3. *(Opcional)* Configura tu clave de Gemini como se explicó arriba.
4. Compila con **Ctrl + Shift + B** y ejecuta con **F5**.

**Uso rápido**

1. Completa las tres primeras pestañas.
2. Pulsa **▶ Generar Diagnóstico**.
3. Revisa la hoja de ruta y usa **Mostrar Traza** para ver por qué salió cada trámite.
4. Si tienes dudas, abre **Asistencia de IA**.

## Estructura del proyecto

```text
Sistema-Experto-de-alimentos-/
├── Sistema Experto de Alimento/
│   ├── Form1.cs              # Lógica: reglas, motor de inferencia, historial y chat
│   ├── Form1.Designer.cs     # Diseño del formulario (controles)
│   ├── Program.cs            # Punto de entrada
│   └── *.csproj              # Configuración del proyecto
├── docs/
│   ├── logo.svg
│   └── images/               # Capturas usadas en este README
└── README.md
```

## Limitaciones

- Es un **proyecto académico**: la información es orientativa y no sustituye la asesoría de un profesional ni la consulta directa a las instituciones.
- Los requisitos, costos y plazos **cambian con el tiempo**; deben verificarse en MINSA, MICI, DGI, CSS, Bomberos y el municipio.
- Las reglas cubren los casos más comunes, no todas las situaciones posibles.
- Solo funciona en Windows.

## Ideas a futuro

- [ ] Agregar costos y tiempos estimados por trámite.
- [ ] Exportar el diagnóstico a PDF.
- [ ] Incluir enlaces directos a los portales oficiales.
- [ ] Ampliar la base de reglas con más tipos de negocio.
- [ ] Permitir respuestas "Desconocido" en el formulario.
- [ ] Agregar pruebas automáticas para el motor de inferencia.

## Autores

Proyecto desarrollado en grupo para la materia de Inteligencia Artificial.

| Nombre | GitHub |
|---|---|
| Joseph (completa tu nombre) | [@Joseph02326](https://github.com/Joseph02326) |
| *Nombre del compañero* | *@usuario* |
| *Nombre del compañero* | *@usuario* |

---

<p align="center">Hecho con dedicación para facilitar los primeros pasos de quienes quieren emprender. 🍽️🇵🇦</p>
