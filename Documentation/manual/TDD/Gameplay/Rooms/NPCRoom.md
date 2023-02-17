# NPC Room
<hr>

El NPCRoom es una subclase del controlador **DiceRoomController**.

Este cuarto hace uso del sistema de diálogos ofrecido por el plugin **DialogueSystem**. Desde el Awake se subscribe la función OnTakeDecision para ser usada por medio del sistema de eventos que ofrece el DialogueSystem denominado **Lua**.

El Room se configura por medio de la función base SetRoom. De ahí se selecciona la UIView, de Doozy, del NPCRoom para mostrar la UI que corresponde al Room. Luego, usando la información obtenida del **RoomData**, se instancia con el **PoolManager** el **NPCController** y se obtiene la información de la conversación que se va a usar. A continuación, se muestra el título de la conversación y da inicio a esta usando la función estática StartConversation de la clase DialogueManager.

Cuando se tome una decisión y se responda al NPC, se enviará un request con la información de la decisión y se desencadenará uno de los 4 posibles resultados dentro de la función NpcUtility que yace en ServerUtilities. Estos son:

* **Leave**: abandona el cuarto sin realizar ninguna acción.

* **Hurt**: obtiene una cantidad de coins aleatoria entre dos rangos definidos en playfab

* **Help**: obtiene una cantidad de coins o un ítem. 
    
    **Nota**: Actualmente solo obtiene coins.

* **Challenge**: inicia el proceso de l minijuego de acuerdo al tipo de MinigameData obtenida mediante el RoomData.

<hr>

## ¿Cómo usar el DialogueSystem en DiceTower?
<hr>

Para poder iniciar debidamente la conversación, antes debemos asegurarnos de su existencia en la base de datos **DiceTower_DialogueDatabase**; para ello, accedemos a la ventana Dialogue de Unity (se abre por medio de ***Tools > Pixel Crushers > Dialogue System > Dialogue Editor***) y podremos ver toda la información de la base de datos que tengamos seleccionada. Aquí definimos toda la información que vayamos a usar en el juego como los actores (el héroe, los NPCs, los enemigos, etc..), variables (usadas por el LUA system) pero principalmente las conversaciones. Al presionar el tab de Conversation podremos ver un sistema de nodos de la conversación actual (esta se podrá cambiar mediante el dropdown que yace en la esquina superior izquierda de la ventana). 
<hr>

## Generación de Nodos
<hr>

Al seleccionar la conversación podremos generar nuevos nodos solo presionando click derecho en un espacio vacío de la ventana y pulsar la opción CreateNode. Una vez creado, debemos definirle en el inspector quienes son los que están participando. El Actor muestra quien está hablando en este diálogo específico, mientras que el Conversant es a quien está dirigidas las palabras. Para escribir una respuesta, seleccionamos el nodo que queramos responder, presionamos el click derecho sobre él y le damos a la opción CreateChildNode; de esta forma, podremos generar un nuevo nodo que enlaza con el anterior cuyos Actors y Conversants están intercambiados.
<hr>

## ¿Cómo invocar métodos desde los diálogos?
<hr>

Para invocar un método se debe hacer uso de un sistema de referencia del DialogueSystem denominado LUA. La función que se quiera usar debe usar argumentos sencillos como string, bool o double. Una vez realizada la función, debemos registrarla en la base de datos ya existente **DiceTower_LuaFunctions**; para generarla (en caso de que se borre o solo para saber) se debe hacer una base de datos de tipo CustomLuaFunctionInfo; para ello, presionamos click derecho en la ubicación donde queremos crear la base de datos, dentro de los assets, y seleccionamos **Create > Pixel Crushers > Dialogue System > CustomLuaFunctionInfo**, de esta manera habremos generado la base de datos. En esta base de datos debes registrar en ScriptFunction el nombre de la función así como los parámetros de la misma y si tiene un tipo de retorno. También se pueden registrar Conditions en el caso que las requieras. Una vez definida la LUA function en la base de datos, ya podremos usarla en los dialogos. Para ello nos vamos al dialogo donde queremos llamar al evento y en la sección de script presionamos los tres puntos **(.)** que yacen en la esquina superior derecha de esta opción para abir el Lua Wizard. Presionamos el botón más **(+)** y ya podremos observar el constructor de la función. En Set seleccionamos la opción Custom y nos saldrá otro recuadro con las funciones que hemos registrado. Seleccionamos la función que queremos usar y le definimos el parámetro. Una vez lsita le damos Apply y nos habrá generado un evento que se comunicará a esta función.
<hr>

## ¿Cómo subscribir la función a Lua system?
<hr>

El proceso de subscripción de la función es único de acuerdo a la función y es recomendable hacerlo en el Awake del script donde yace la función. Primero accedemos a la clase Lua y llamamos a la función RegisterFunction, ingresamos el nombre de la función (recomiendo usar nameof()), la instancia que apuntará para hacer el llamado y por último la información del método (se debe usar la función estática GetMethodInfo de la clase SymbolExtensions pasando como referencia la función). De esta forma la función quedará registrada en el sistema Lua y ya podrás usar el dialogue system sin inconvenientes. 
<hr>
