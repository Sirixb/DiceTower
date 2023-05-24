# DiceTower Documentation
<hr/>

Aquí yace toda la información que se debe tener respecto al proyecto de **Timba** denominado como **DiceTower**.

> Motor Gráfico: **Unity**

> Versión del Motor Gráfico: **2021.3.16**

> Control de versiones: **GitHub**

> La rama principal al actualizar este documento: **Master**

> Última versión estable del juego: **No se posee**

> Fecha de última modificación de la ficha técnica: **14 de Febrero del 2023**

## Content Table

* [GDD](manual/GDD.md "Game Design Document")<br>
    Principal documento que explica, desde el punto de vista del Game Designer, toda la estructura del juego.

* [TDD](manual/TDD.md "Technical Design Document")<br>
    Información que detalla las principales características del juego así como su tratamiento más a detalle
    
    1. [Gameplay](manual/TDD/Gameplay.md "Gameplay")<br>
        El core del juego. Posee el sistema de torres y los cuartos disponibles en cada piso, así como sus respectivos features y minijuegos

        1. [Tower](manual/TDD/Gameplay/Tower.md "Tower")<br>
            El sistema de agrupación de cuartos del juego. Genera un sistem de nodos semi-proceduralmente
        
        1. [DiceSystem](manual/TDD/Gameplay/DiceSystem.md "DiceSystem")<br>
            Sistema usado para que los datos sean determinísticos

        1. [Rooms](manual/TDD/Gameplay/Rooms.md "Rooms")<br>
            Lugar donde se llevan a cabo los diversos retos definidos para cada cuarto en particular

            1. [TDD](manual/TDD/Gameplay/Rooms/CombatRoom.md "CombatRoom")<br>
                Cuarto donde se combate por medio de apuestas y probabilidad

            1. [TDD](manual/TDD/Gameplay/Rooms/NPCRoom.md "NPCRoom")<br>
                Cuarto donde los diálogos que escojan determinan tu avance

            1. [TDD](manual/TDD/Gameplay/Rooms/TrapRoom.md "TrapRoom")<br>
                Cuarto que te presenta diversas trampas. Si la superas puedes obtener recompensas

            1. [TDD](manual/TDD/Gameplay/Rooms/PVPRoom.md "PVPRoom")<br>
                Cuarto de combate player vs player

        1. [Minigames](manual/TDD/Gameplay/Minigames.md "Minigames")<br>
            Estas son las pruebas que los jugadores deben afrontar al entrar en cada cuarto
            
            1. [Minigames](manual/TDD/Gameplay/Minigames/RPS.md "RPS")<br>
                Juego de probabilidad donde se tiene 1/3 probabilidades de conseguir recompensas

    1. [Home](manual/TDD/Home.md "Home")<br>
        Menú principal del juego. Aquí se pueden escoger entre varios features que conformar el juego

        1. [Achievements](manual/TDD/Home/Achievements.md "Achievements")<br>
            Aquí se pueden apreciar los logros del personaje

        1. [Battle](manual/TDD/Home/Battle.md "Battle")<br>
            Aquí se puede seleccionar el principal modo de juego de DiceTower

        1. [BattlePass](manual/TDD/Home/BattlePass.md "BattlePass")<br>
            Aquí se puede observar y desbloquear diversas recompensas a medida que se avance en el juego

        1. [Equipment](manual/TDD/Home/Equipment.md "Equipment")<br>
            Aquí se pueden equipar diver ítems que podrían faciltiar el avance por las torres

        1. [Events](manual/TDD/Home/Events.md "Events")<br>
            Aquí se pueden ver los diversos eventos generados 

        1. [IdleRewards](manual/TDD/Home/IdleRewards.md "IdleRewards")<br>
            Aquí se pueden obtener las recompensas para el usuario

        1. [LimitedOffers](manual/TDD/Home/LimitedOffers.md "LimitedOffers")<br>
            Aquí se pueden observar y comprar ofertas de tiempo limitado

        1. [Notifications](manual/TDD/Home/Notifications.md "Notifications")<br>
            Aquí se pueden ver todas las notificaciones in-game recibidas

        1. [Profile](manual/TDD/Home/Profile.md "Profile")<br>
            Aquí se puede observar la información básica del usuario

        1. [PvP](manual/TDD/Home/PvP.md "PvP")<br>
            Aquí se puede seleccionar el modo de combate de player vs player

        1. [Settings](manual/TDD/Home/Settings.md "Settings")<br>
            Aquí se pueden alterar la configuración del juego

        1. [Store](manual/TDD/Home/Store.md "Store")<br>
            Aquí se puede observar todos los articulos a la venta

        1. [TimedTasks](manual/TDD/Home/TimedTasks.md "TimedTasks")<br>
            Aquí se pueden ver todas las actividades de tiempo limitado ofrecidas por el juego

        1. [Upgrades](manual/TDD/Home/Upgrades.md "Upgrades")<br>
            Aquí se pueden mejorar las habilidades de los diversos personajes del juego
    
* [Server](manual/Server.md "Server")<br>
        El sistema que permite asegurar remotamente la información delicada del juego