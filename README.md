# 🖥️ TechInventory S.A. - Server Management System

![.NET](https://img.shields.io/badge/.NET-7.3-purple)
![IDE](https://img.shields.io/badge/IDE-VS%20Code-blue)
![License](https://img.shields.io/badge/License-MIT-gray)

## 📝 Descripción del Proyecto
Este sistema es una solución robusta desarrollada en **C#** para **TechInventory S.A.**, diseñada para mitigar los problemas actuales de redundancia e inconsistencia en el inventario de servidores físicos y virtuales.

El prototipo implementa un patrón de diseño orientado a objetos que asegura la **integridad referencial** y proporciona una interfaz limpia para operaciones CRUD.

## 🛠️ Stack Tecnológico
* **Lenguaje:** C# 
* **Framework:** .NET (Versión 7.3)
* **Entorno de Desarrollo:** Visual Studio Code (VS Code)

## 🚀 Configuración del Entorno en VS Code

Para garantizar que el proyecto corra correctamente en Visual Studio Code, sigue estos pasos:

1.  **Extensiones recomendadas:**
    * `C#` (Microsoft)

2.  **Clonar y Restaurar:**
    ```bash
    git clone [https://github.com/tu-usuario/TechInventory-SA.git](https://github.com/tu-usuario/TechInventory-SA.git)
    cd TechInventory-SA
    dotnet restore
    ```

3.  **Compilación:**
    ```bash
    dotnet build
    ```

## 📋 Funcionalidades Implementadas
* **Validación de Unicidad:** Algoritmos para prevenir la duplicidad de Service Tags y direcciones IP.
* **CRUD Completo:**
    * `Create`: Registro de nuevos servidores con validación de estado.
    * `Read`: Listado filtrado por ubicación o criticidad.
    * `Update`: Modificación de especificaciones técnicas (RAM, CPU, Almacenamiento).
    * `Delete`: Eliminación lógica/física de activos.
* **Manejo de Excepciones:** Control de errores personalizado para asegurar la estabilidad del sistema local.

## 🏗️ Estructura del Proyecto
```text
TechInventory.App/
├── Models/           # Definición de la entidad Servidor (Atributos e Integridad)
├── Services/         # Lógica de negocio y validaciones CRUD
├── Data/             # Contexto de datos o persistencia local
├── Program.cs        # Punto de entrada de la aplicación
