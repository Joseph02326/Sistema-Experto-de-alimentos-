# Sistema Experto: Formalización de Negocios de Alimentos (Panamá)

Aplicación de escritorio en **C# y Windows Forms** que orienta a emprendedores sobre los trámites necesarios para formalizar un negocio de alimentos en Panamá. Fue desarrollada como proyecto de la materia de Inteligencia Artificial.

> **Aviso:** es un proyecto académico. Los requisitos son orientativos y deben confirmarse en cada institución.

## ¿Qué hace?

El usuario responde un formulario y el sistema genera un **diagnóstico y una hoja de ruta** con los trámites que le corresponden:

- **Sanitarios:** MINSA y APA
- **Apertura comercial:** MICI (PanamaEmprende), Municipio y Bomberos
- **Fiscales y laborales:** DGI y CSS

## Cómo funciona

Es un **sistema experto basado en reglas** con un motor de inferencia de **encadenamiento hacia adelante**:

1. Las respuestas del formulario se convierten en *hechos*.
2. El motor evalúa las reglas **SI-ENTONCES** de la base de conocimiento.
3. Cada regla activada puede generar nuevos hechos o un trámite.
4. Se repite hasta que no se activen más reglas.

## Pantallas del formulario

| Pestaña | Controles | Datos que recoge |
|---|---|---|
| 1. Tipo de Negocios | ComboBox, TextBox, ListBox | Giro, nombre comercial, distrito y productos |
| 2. Estructura | RadioButton | Personería, escala (AMPYME), personal y modalidad de venta |
| 3. Condiciones | CheckBox, RadioButton | Gas, alcohol, rótulo, importación y enfoque de asesoría |
| Asistencia de IA | Chat | Preguntas libres sobre los trámites |

## Funciones

- **Generar Diagnóstico:** ejecuta el motor de inferencia.
- **Mostrar Traza:** explica qué reglas se activaron y en qué orden.
- **Ver Reglas (Base):** muestra la base de conocimiento.
- **Ver Historial:** guarda las consultas anteriores.
- **Copiar Resultado** y **Limpiar Selección.**
- **Asesor Normativo PA:** abre el asistente con el resumen del caso.
- **Chat con IA (opcional):** usa la API de Gemini para responder dudas. Si falla o no hay internet, responde con las reglas locales. El diagnóstico no depende de la IA.

## Tecnologías

- C# con .NET y Windows Forms
- Visual Studio
- API de Gemini (opcional)

## Cómo ejecutarlo

1. Clona el repositorio.
2. Abre la solución (`.sln`) en Visual Studio.
3. *(Opcional)* Para el chat con IA, escribe tu propia clave de Gemini en la constante `ClaveGemini` de `Form1.cs`. **No subas tu clave a GitHub.**
4. Presiona **F5** para ejecutar.

## Autores

Proyecto realizado en grupo para la materia de Inteligencia Artificial.
