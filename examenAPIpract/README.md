✅ 1. Instalar lo necesario
1.1. Instalar .NET SDK

Para usar C# necesitas el .NET SDK.

📥 Descárgalo desde:
https://dotnet.microsoft.com/en-us/download

Elige la versión .NET SDK (no Runtime), e instálalo.

1.2. Instalar Visual Studio Code

Si no lo tienes:
https://code.visualstudio.com/

1.3. Instalar la extensión de C#

Abre VS Code → pestaña Extensiones (Ctrl+Shift+X)
Busca "C#" (de Microsoft) y dale a instalar.

✅ 2. Crear un proyecto en C#

Tienes que hacerlo desde la terminal.

2.1. Abrir terminal en VS Code

Menú: Terminal → New Terminal

O usa: Ctrl + ñ (en teclado español)

2.2. Crear una carpeta para tu proyecto
mkdir MiProyecto
cd MiProyecto

2.3. Crear un proyecto C# tipo consola
dotnet new console


Esto genera:

Program.cs → tu archivo principal

MiProyecto.csproj → configuración del proyecto

✅ 3. Abrir el proyecto en VS Code

Si ya estás en la carpeta:

code .


VS Code abrirá el proyecto completo.

✅ 4. Ejecutar el proyecto

En la terminal dentro de esa carpeta:

dotnet run


Si todo salió bien verás:

Hello, World!

✅ 5. Editar tu código

Abre Program.cs. Deberías ver algo como:

Console.WriteLine("Hello, World!");


Puedes cambiarlo por ejemplo:

Console.WriteLine("Hola desde mi primer proyecto en C#!");


Luego ejecuta otra vez:

dotnet run
