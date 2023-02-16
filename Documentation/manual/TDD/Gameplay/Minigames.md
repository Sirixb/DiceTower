# Minigames
<hr>

Cada **Room** de DiceTower, con excepción del **CombatRoom**, tiene vinculado múltiples minijuegos que se podrán jugar a medida que se ingrese al cuarto. Actualmente se poseen 2 minijuegos ya generados y jugables: **Trap** y **Rock, Paper & Scissor (RPS)**. 

El sistema de minijuegos se diseñó para que cada Room puede, fácilmente, seleccionar qué minijuegos quiere usar. Un minijuego es un controlador que hereda sus propiedades de la clase **MinigameController**, permitiendo mantener una estructura con otros minijuegos y poder invocar sus métodos anónimamente. Este controlador base se encarga de obtener información del minijuego por medio de la función SetMinigame, la cual es llamada por la interfaz **IMinigame**, y abrir la UIView (contenedor de elementos gráficos manipulados por medio del sistema de nodos de **Doozy**). Otra de las funciones que se pensó fue PlayMinigame para iniciar el juego por medio de un botón o un evento, pero actualmente no hay quien haga uso de esta función. Y la última función de la base es FinalizeMinigame, la cual se encarga de invocar un action cuyo argumento es el resultado del minijuego.

Actualmente el único que sigue la estructura que se diseñó es el RPS. No se alcanzó a incluir la estructura al Trap. 
<hr>

## Minigame Structure
<hr>

### IMinigame 
Es la interfaz principal del sistema de minijuegos. Esta interfaz se diseñó para que fuese la responsable de obtener la información importante por sí misma y suministrar esta información al MinigameController del minijuego asociado. 


### MinigameDatabase
Es la clase que contiene toda la información respecto a los tipos de minijuegos y los cuartos que los tienen asociados. Tiene 2 arreglos de clases. El primero es de todos los datos de los minijuegos, mientras que el segundo hace uso de estos datos y los asocia a ciertos cuartos.

### MinigameData
Es la clase que contiene la información sensible de cada minijuego. Posee el string minigameEnumName, el cual es usado para generar el enum de MinigameType, un nombre que se mostrará al usuario y cada modelo realizado para un minijuego (aunque normalmente solo se va a usar el que tenga relación con el controlador).

### MinigameModel
Es una clase abstracta de la que deberán heredar todos los modelos de los minijuegos. Con esta clase se podrían obtener y tratar todos los modelos de los minijuegos de ser necesario.

### MinigameType
Es el enum que contendrá todos los minijuegos. Este enum se genera mediante una herramienta que yace en el script DataBaseManager. Actualmente la herramienta está quemada para cada tipo de enum, pero la idea es que solo haya una función y que varié el enum que genera de acuerdo a sus argumentos. 

**Nota:** Para generar un elemento, es necesario acceder al prefab DataBaseManager una vez se hayan generado los modelos con sus respectivos minigameEnumName. En el componente DataBaseManager , se valida que si se tenga referencia al scriptableObject MinigameDatabase y se presiona el botón “Create Minigame Enum”. Acto seguido el enum MinigameType contendrá los valores definidos en la base de datos. Es importante considerar que algunos de los enums puede que ya se estén usando en código o en modelos, por eso se recomienda **agregar** o **modificar los nuevos**, no alterar los ya existentes.

### MinigameController
Clase base que contiene el funcionamiento del minijuego, lo configura, inicia y termina. Sus subclases deben de hacer uso de algunas de sus clases para mantener el sistema funcionando.

### MinigameUI
No está implementado, pero la idea es que haya una clase abstracta que tenga información y funciones comunes
