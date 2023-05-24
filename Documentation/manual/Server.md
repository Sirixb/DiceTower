# Server Playfab & Azure
<hr>

Todos los datos sobre el juego se almacenarán en los **TitleData** en Playfab. Es necesarios usar los datos internos para guardar los datos sensibles y los datos del título para almacenar los datos a los que todos los clientes pueden tener acceso.

La información sobre el "Run" del jugador, el progreso dentro de una torre como las habitaciones seleccionadas, la moneda y las recompensas, se guardarán en los datos internos del título del jugador. Se creará cuando el jugador comience el run de la torre y, una vez finalizado, el servidor agregará las recompensas y la moneda obtenida dentro del juego utilizando el inventario de Playfab y las monedas de Playfab.

Azure leerá los datos de la torre y el progreso del jugador para saber en qué sala y qué datos necesita el jugador. De esta forma el servidor solo enviará la información necesaria y gestionará todos los cálculos por sí mismo.

El progreso del jugador se administrará dentro de Playfab en los **TitleInternalData**, y solo puede ser modificado por el servidor. Este código es para una clase que almacena el progreso de un jugador en una torre. Tiene un campo CurrentFloor que almacena el piso actual en el que se encuentra el jugador, un campo TowerId que almacena la identificación de la torre, una matriz TowerProgress que almacena el progreso de cada piso, un campo TowerMap que almacena el mapa de la torre y un Campo PlayerData que almacena los datos del jugador. La clase TowerProgress tiene 3 campos; SelectedRoom, que almacena la habitación en la que se encuentra actualmente el jugador, IsCompleted, que almacena si el piso se ha completado, y step, que almacena el paso en el que se encuentra actualmente el jugador en el piso. La clase TowerProgress tiene un constructor que establece los campos SelectedRoom e IsCompleted en -1 y false respectivamente. Cuando la habitación seleccionada es -1 significa que el jugador aún no ha ingresado a ninguna habitación en ese piso.

Las funciones de Azure y el código de Unity se escribirán en C#, lo que nos permite compartir los mismos modelos y enumeraciones. Esto es importante porque podemos asegurarnos de que todos los datos y json se generarán correctamente, ahorrándonos mucho tiempo.

La carpeta "**Shared Models**" contiene todos los modelos y utilidades que serán necesarios para Unity y el Servidor. La clase "**ServerUtilities**" contendrá todos los métodos que son responsables de la lógica y modifican los datos, por lo que se puede aplicar la misma lógica tanto al servidor local como a la función de Azure. Esto es beneficioso para la depuración, ya que los errores se pueden replicar en el servidor y localmente, ya que comparten el mismo código. El servidor local se usa para simular el servidor dentro de Unity, pero **NUNCA** debe incluirse en la compilación y solo debe usarse en el Editor de Unity.
<hr>

## Dice Tower Tools
<hr>

Los scripts dentro de la carpeta DataScriptables se pueden usar para crear archivos JSON a partir de datos del juego. Estos archivos JSON se pueden cargar en PlayFab utilizando el "**PlayFab Data Management API**". Los scripts nos permiten crear fácilmente un archivo JSON con los datos que necesitamos y subirlo al servidor de PlayFab de manera rápida y eficiente. Podemos generar torres usando ***TowerScriptable***, el **TowersContainerScriptable** y **DiceDB** usando **DatabaseManager**. La idea es modificar y generar todos los datos fácilmente para subirlos a Playfab permitiéndonos hacer actualizaciones del juego de forma rápida y eficiente.
