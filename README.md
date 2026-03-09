# Proyecto ASP.NET MVC

## Formularios, Validaciones y Manejo de Errores HTTP

### Descripción

Este proyecto es una aplicación web desarrollada utilizando **ASP.NET Core MVC**. El objetivo es implementar un formulario con validaciones utilizando **Data Annotations**, aplicar **Model Binding** para procesar los datos enviados por el usuario y manejar errores HTTP comunes como **404 (Página no encontrada)** y **500 (Error interno del servidor)**.

---

### Tecnologías utilizadas

* ASP.NET Core MVC
* .NET
* C#
* HTML
* Razor Views
* Visual Studio

---

### Funcionalidades del proyecto

#### Formularios

Se implementó un formulario que permite al usuario ingresar información personal como:

* Nombre
* Correo electrónico
* Edad

El formulario permite enviar los datos al servidor para ser procesados mediante un controlador.

---

#### Model Binding

ASP.NET MVC utiliza **Model Binding** para mapear automáticamente los datos enviados desde el formulario hacia un modelo en el servidor.

En este proyecto, los datos ingresados en el formulario se asignan automáticamente a un objeto del modelo **Persona**.

---

#### Validaciones con Data Annotations

Se utilizaron **Data Annotations** en el modelo para validar los datos ingresados por el usuario.

Validaciones implementadas:

* **Required** → Campo obligatorio
* **EmailAddress** → Verifica que el correo tenga un formato válido
* **Range** → Limita el rango permitido para la edad

Estas validaciones se aplican tanto del lado del cliente como del lado del servidor.

---

#### Validación del lado del cliente y del servidor

**Client-Side Validation:**
Se ejecuta en el navegador antes de enviar el formulario, mostrando mensajes de error si los datos no son válidos.

**Server-Side Validation:**
Se ejecuta en el controlador utilizando `ModelState.IsValid` para verificar que los datos cumplan con las reglas definidas en el modelo.

---

#### Manejo de errores HTTP

El proyecto incluye manejo de errores para los siguientes códigos HTTP:

* **404:** Página no encontrada
* **500:** Error interno del servidor

Se crearon vistas específicas para mostrar mensajes cuando ocurre alguno de estos errores.

---

### Estructura del proyecto

Controllers

* PersonaController.cs
* ErrorController.cs

Models

* Persona.cs

Views

* Persona

  * Formulario.cshtml
  * Resultado.cshtml
* Error

  * 404.cshtml
  * 500.cshtml

---

### Cómo ejecutar el proyecto

1. Abrir el proyecto en **Visual Studio**
2. Restaurar las dependencias del proyecto
3. Ejecutar la aplicación presionando **F5** o **Run**
4. Abrir el navegador en la dirección proporcionada por el servidor local

---

### Autor

Proyecto desarrollado con fines educativos para demostrar el uso de **formularios, validaciones, Model Binding y manejo de errores en ASP.NET MVC**.
