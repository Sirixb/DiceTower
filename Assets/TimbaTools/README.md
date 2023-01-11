# Instalacion
1. Install Playfab Editor Extensions
2. Log in to Playfab using the Playfab Editor Extension
3. Use Playfab Editor Extension to install Playfab SDK
4. Install Odin Inspector and Serializer
5. Instala este paquete usando el Package Manager de unity y la direccion de git de este repositorio

- git@github.com:ifalvarez/timbatools.git

Para instrucciones detalladas ver: https://docs.unity3d.com/Manual/upm-ui-giturl.html

Ver la seccion de Herramientas de Terceros para encontrar el link al drive que contiene los paquetes de unity.

# Contenido del paquete
## Authentication
Sistema de autenticacion

## Boot
Manejador de secuencia de inicio. Carga las escenas necesarias en orden y con filtro por plataforma objetivo. 

## Database
Bases de datos de personajes, items, habilidades, etc.

## Inventory
Sistema de inventario

## Navigation
Sistema de navegacion entre escenas. La implementacion actual, SimpleNavigation tiene historial y soporte para Back

## Patterns
Coleccion de implementaciones de patrones comunes

### Service Locator
### SingleInstanceMonoBehaviour
### SingletonMonoBehaviour

## Platform
Clases utilitarias para la segmentacion por plataforma

## ProceduralGeneration

## ThirdPartyConnectors

## UI
### LoadingScreen
### PopUpSystem
### Preview
### Selector
### Social

## UnityExtensions



# Herramientas de terceros
Este es un conjunto de herramientas que hemos elegido usar como soluciones estandar. 

Los paquetes de unity se pueden encontrar en: https://drive.google.com/drive/folders/1XqDVYk9vwbnhVXXGVSc-c3WBmVg-DRzy
Es posible que estos paquetes esten desactualizados, hay que revisar las versiones al importarlos y pedir actualizaciones al PM si es necesario

## Playfab
Servicio de backend para videojuegos.
- https://playfab.com/

Todas clases que usan playfab deben implementar interfaces que tengan cuando menos una implementacion alternativa que funciona sin ningun servicio de terceros. Ej: PlayfabCustomIdAuthentication implementa autenticacion usando playfab, pero la alternativa DummyAuthentication implementa autenticacion local simulada.

Todas las clases que usan playfab estan en el assembly Timba.Tools.Playfab dentro de la carpeta PlayfabConnectors

## Doozy UI Manager
Herramientas para la creacion de UI.  
- Asset Store Link: https://assetstore.unity.com/packages/tools/visual-scripting/doozy-ui-manager-203601
- Tutoriales en Youtube: https://www.youtube.com/c/DoozyEntertainment
- Documentacion: https://www.doozyui.com/docs/documentation/

## Odin Inspector
Crea editores facilmente y bases de datos con scriptable objects. 
- Asset Store Link: https://assetstore.unity.com/packages/tools/utilities/odin-inspector-and-serializer-89041
- Documentacion: https://odininspector.com/tutorials



# Dependencias

## Addressable Assets
El assembly Timba.Tools necesita referencias a dos assemblies dentro de Addressable assets:
- Unity.Addressables
- Unity.ResourceManager

Lo usa el sistema de navegacoin simple

## TextMeshPro
El assembly Timba.Tools necesita referencia a Unity.TextMeshPro. Lo usa en los scrips de UI

## Odin Inspector
Los assemblies de Odin estan autoreferenciados. Hay que importar el asset al proyecto y ya funciona.

Es usado por el sistema de Database



