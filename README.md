# SistemaMedico — Laboratorio Semana 12

Sistema de Registro de Pacientes desarrollado con .NET MAUI y SQLite (sqlite-net-pcl), siguiendo la Guía de Laboratorio de la Semana 12 de Desarrollo Multiplataforma, UDLA.

## Grupo 4

- Matías Gutierrez
- José Ignacio Ponce
- Julio de la Cruz
- Martín Velasco

**Materia:** Desarrollo Multiplataforma  
**Profesor:** Luis Aguas  
**Fecha de verificación:** 16 de diciembre de 2026

## Funcionalidades

- Formulario con nombre, apellido, cédula, fecha de nacimiento, teléfono y médico.
- Nombre, apellido, cédula y médico obligatorios. Teléfono opcional, como en la guía.
- Tabla `Paciente`, con clave primaria autoincremental.
- Conexión asíncrona y archivo `pacientes.db` en `FileSystem.AppDataDirectory`.
- Guardado, consulta, listado con `ObservableCollection<Paciente>` y limpieza del formulario.
- Persistencia de los pacientes al cerrar y volver a abrir la aplicación.
- Reto: búsqueda previa e índice único en cédula para impedir duplicados.
- Reto: eliminación por Id con confirmación y actualización de lista y contador.

## Requisitos y ejecución

.NET SDK 11 y carga de trabajo .NET MAUI para Windows (Visual Studio con desarrollo de interfaz de usuario de aplicaciones multiplataforma de .NET). Windows 10 1809 o superior. El proyecto conserva destino Android, que requiere su SDK y carga de trabajo si se utiliza.

1. Abrir `SistemaMedico.slnx` en Visual Studio.
2. Seleccionar **Windows Machine** y ejecutar.

Compilación de Windows utilizada en la verificación:

```powershell
dotnet build SistemaMedico.csproj -f net11.0-windows10.0.19041.0 -p:TargetFrameworks=net11.0-windows10.0.19041.0
```

El ejecutable sin empaquetar se genera en `bin/Debug/net11.0-windows10.0.19041.0/win-x64/SistemaMedico.exe`.

## Estructura

- `Paciente.cs`: tabla y restricción de cédula única.
- `MainPage.xaml`: formulario, botones y ListView.
- `MainPage.xaml.cs`: validación, SQLite, colección observable, consulta y eliminación.
- `consultas.sql`: equivalencias SQL ilustrativas; la app crea y administra su tabla con sqlite-net.
- `evidencias/`: capturas reales del editor y de la aplicación ejecutada en Windows.
- `PRUEBAS.md`: procedimiento y resultados observados.

## Compatibilidad con la guía

Se conservan `Frame`, `ListView` y `ViewCell` para seguir la estructura propuesta. .NET 11 avisa que están obsoletos, pero la compilación Windows finalizó con **0 errores** (16 advertencias por esos controles). Se usa `DisplayAlertAsync`, disponible en la versión instalada, y `DatePickerNacimiento.Date ?? DateTime.Today` por la fecha nullable. La tarea de inicialización se espera antes de consultar o guardar para evitar accesos prematuros a la tabla.

## Verificación

La ejecución se probó en **Windows Machine**. Se comprobó el aviso de campos vacíos, el registro de Ana Torres y Luis Vera con cédulas ficticias, la recuperación de ambos tras reiniciar, el rechazo de duplicados, la limpieza y la eliminación de Luis Vera (contador de 2 a 1). Solo se utilizaron datos ficticios. No se incluyen archivos de base de datos ni directorios generados `bin`, `obj` o `.vs`.

## Referencias

- [Guía Laboratorio Semana 12, Luis Fernando Aguas Bucheli, UDLA (acceso del curso)](https://udla.brightspace.com/d2l/le/lessons/870267/topics/5432631)
- [sqlite-net-pcl 1.11.285, NuGet](https://www.nuget.org/packages/sqlite-net-pcl/1.11.285)
- [ListView, documentación de .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/listview)
