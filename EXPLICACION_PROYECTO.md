# Explicación Detallada del Proyecto: Árbol Binario de Búsqueda con ASP.NET Core

Este documento explica la estructura y el funcionamiento del proyecto que hemos creado. La aplicación consta de dos partes principales que trabajan juntas:

1.  **La Lógica del Árbol (Backend):** Un conjunto de clases en C# que definen cómo se comporta un Árbol Binario de Búsqueda (ABB).
2.  **La Aplicación Web (Frontend):** Una interfaz web construida con ASP.NET Core Razor Pages que permite al usuario interactuar con el árbol.

---

## 1. Estructura de Archivos

El proyecto se organiza de la siguiente manera dentro de la carpeta `arbolesbinarios`:

-   `ArbolesBinariosWebApp.csproj`: El archivo de proyecto de .NET. Define las configuraciones, dependencias y qué archivos forman parte del proyecto.
-   `Program.cs`: El punto de entrada de la aplicación web. Aquí se configura el servidor web y los servicios necesarios, como el manejo de sesiones.
-   `BinarySearchTree.cs`: **(Lógica Principal)**. Este archivo contiene toda la lógica del ABB. No depende de la web, por lo que podría reutilizarse en otros tipos de aplicaciones (como una de consola).
-   `Pages/`: Esta carpeta contiene las páginas web de la aplicación.
    -   `Index.cshtml`: **(Interfaz de Usuario)**. Es el archivo HTML que define la estructura visual de la página principal: los botones, el campo de texto y las áreas donde se muestran los resultados.
    -   `Index.cshtml.cs`: **(Controlador de la Interfaz)**. Es la clase C# que actúa como "cerebro" de la página `Index.cshtml`. Maneja los clics de los botones y se comunica con la lógica del `BinarySearchTree.cs`.

---

## 2. La Lógica del Árbol (`BinarySearchTree.cs`)

Este archivo define el comportamiento de nuestro árbol.

### Clase `Node<T>`

```csharp
public class Node<T> where T : IComparable<T>
{
    public T Value { get; set; }
    public Node<T>? Left { get; set; }
    public Node<T>? Right { get; set; }
}
```

-   Es la plantilla para cada "nodo" o elemento del árbol.
-   `Value`: Almacena el valor del nodo (en nuestro caso, un número).
-   `Left` y `Right`: Son punteros o referencias a otros nodos. `Left` apunta a un nodo con un valor menor, y `Right` a uno con un valor mayor. Son opcionales (`?`) porque un nodo puede no tener hijo izquierdo, derecho, o ninguno.

### Clase `BinarySearchTree`

Esta clase organiza los nodos y contiene todos los métodos para manipular el árbol.

-   `public Node<int>? Root { get; private set; }`: Es el punto de partida del árbol, el primer nodo. Si `Root` es nulo, el árbol está vacío.

#### Métodos Clave:

-   **`Insert(int value)`**: Añade un nuevo valor. Comienza desde la raíz y baja por el árbol, comparando el valor a insertar. Si es menor que el nodo actual, se va a la izquierda; si es mayor, a la derecha, hasta encontrar un lugar vacío donde crear el nuevo nodo.
-   **`Search(int value)`**: Busca un valor. Sigue la misma lógica que la inserción para determinar si un valor existe en el árbol.
-   **`Delete(int value)`**: Elimina un nodo. Es la operación más compleja, ya que debe reorganizar el árbol para mantener sus propiedades. Maneja tres casos: borrar un nodo sin hijos, con un hijo, o con dos hijos.
-   **Recorridos (`InOrderTraversal`, `PreOrderTraversal`, etc.)**: Son diferentes maneras de visitar todos los nodos y devolverlos en una lista. El más importante para la visualización es `InOrderTraversal`, que devuelve los valores ordenados de menor a mayor.

---

## 3. La Aplicación Web (`Pages/Index.cshtml` y `Pages/Index.cshtml.cs`)

Esta es la parte que el usuario ve y con la que interactúa.

### `Index.cshtml.cs` (El "Cerebro" de la Página)

La clase `IndexModel` gestiona los datos y las acciones de la página.

#### El Problema de "Recordar" el Árbol (Gestión de Estado)

Una aplicación web, por naturaleza, no tiene memoria. Cada vez que haces clic en un botón, el servidor recibe una solicitud completamente nueva y se olvida del estado anterior. Si creáramos un árbol, se destruiría inmediatamente.

**Solución:** Usamos **Sesiones**. La sesión es un pequeño almacén de memoria en el servidor, único para cada usuario.

-   `GetTreeFromSession()`: Antes de cada operación, este método revisa la sesión. Si encuentra una lista de números guardada, la recupera y **reconstruye el árbol** desde cero insertando cada número.
-   `SaveTreeToSession(BinarySearchTree tree)`: Después de una operación que modifica el árbol (insertar, borrar), este método toma los valores del árbol (usando `InOrderTraversal`), los convierte en una lista y los guarda en la sesión para la próxima vez.

#### Propiedades y Métodos

-   `public string Message`: Almacena el mensaje que se mostrará al usuario (ej: "Valor 5 insertado").
-   `public List<int> TreeData`: Contiene la lista de nodos del árbol para mostrarla en pantalla.
-   `OnGet()`: Se ejecuta cuando la página se carga por primera vez. Carga el árbol desde la sesión.
-   `OnPost()`: **El método más importante**. Se ejecuta cada vez que el usuario hace clic en uno de los botones del formulario.
    -   Usa una estructura `switch` que lee el `value` del botón presionado (`Operation`).
    -   Dependiendo del botón, llama al método correspondiente de la clase `BinarySearchTree`.
    -   Finalmente, actualiza las propiedades `Message` y `TreeData` para que la página `Index.cshtml` pueda mostrar los resultados.

### `Index.cshtml` (La Interfaz Visual)

Este archivo es una mezcla de HTML y un poco de C# (Razor) para mostrar contenido dinámico.

-   `@model IndexModel`: Conecta esta vista con su "cerebro", la clase `IndexModel`, permitiendo acceder a sus propiedades.
-   `<form method="post">`: Define el formulario que contiene los botones y el campo de texto. `method="post"` asegura que al enviar, se llame al método `OnPost()` del `IndexModel`.
-   `<input asp-for="Value">`: Es el campo de texto. `asp-for="Value"` lo vincula directamente a la propiedad `Value` del `IndexModel`.
-   `<button type="submit" name="Operation" value="1">`: Cada botón tiene `name="Operation"` y un `value` único (del 1 al 13). Cuando se hace clic, estos dos datos se envían al `IndexModel` para que el `switch` en `OnPost()` sepa qué hacer.
-   `@Model.Message` y `@string.Join(" - ", Model.TreeData)`: Estas expresiones leen los valores de las propiedades del `IndexModel` y los "imprimen" en el HTML para que el usuario vea el resultado de la operación y el estado actual del árbol.

---

## 4. Cómo se Ejecuta y Funciona Todo Junto

1.  **Ejecución**: Escribes `dotnet run` en la terminal, dentro de la carpeta `arbolesbinarios`.
2.  **Inicio**: .NET compila todo el código C# y levanta un servidor web local.
3.  **Navegador**: Abres la URL que te da la terminal (ej: `http://localhost:5138`). Tu navegador solicita la página principal.
4.  **Primera Carga (`OnGet`)**: El servidor ejecuta `OnGet()`. Este método intenta cargar el árbol desde la sesión (que al principio está vacía) y prepara un mensaje de bienvenida. Devuelve la página `Index.cshtml` renderizada.
5.  **Interacción del Usuario**: Ingresas el número `10` y haces clic en el botón **"1. Insertar"**.
6.  **Envío de Formulario (`OnPost`)**: El navegador envía los datos al servidor: `Value=10` y `Operation=1`.
7.  **Procesamiento**: El servidor ejecuta `OnPost()`.
    -   `GetTreeFromSession()` se ejecuta (el árbol está vacío).
    -   El `switch` ve que `Operation` es `1`.
    -   Llama a `tree.Insert(10)`.
    -   Llama a `SaveTreeToSession(tree)`, guardando una lista que contiene `[10]` en la sesión.
    -   Actualiza `Message` a "Valor 10 insertado." y `TreeData` a `[10]`.
8.  **Respuesta**: El servidor vuelve a renderizar la página `Index.cshtml` con los nuevos datos y la envía de vuelta al navegador, que la muestra actualizada.

Este ciclo se repite con cada botón que presionas, reconstruyendo, operando y guardando el estado del árbol a través de la sesión.

Espero que esta explicación te sea de gran ayuda para entender el proyecto. ¡Déjame saber si tienes alguna otra pregunta!
