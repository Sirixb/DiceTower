# Technical Design Document
<hr/>

Este documento tiene la información sobre las arquitecturas de diferentes mecánicas del juego DiceTower.

> ***Link del documento del Drive en inglés:*** [DiceTowerTechnicalDesign](https://docs.google.com/document/d/1LD3Iz3qkLMr9Yi5H_rxil8KuN1YsZEpLBi6V_EJNgTA/edit?usp=sharing, "Technical Design Document")

<hr/>

## List of all features
<hr>

### Home

Primera escena que se visualiza al entrar al juego, donde se pueden visualizar todos los features relacioandos con el progreso del juego. Posee referencias a múltiples funcionalidades permitidas por el plugin CBS. Aquí es donde se puede acceder a las torres y empezar a jugar. Las funcionalidades que ofrece el menú son:

* Auth
* Idle rewards
* Daily, weekly and monthly
* Loot Boxes
* Weapons and Armors
* Upgrade system(Equipment)
* Character selection
* Level Tower System
* Battle Pass
* Settings
* Achievements
* (Store)Limited Offers
* Events

### Gameplay

En esta escena se puede visualizar la torre seleccionada así como cada room que la comprende. Al iniciar partida, lo primero que verás es la torre con todos los cuartos definidos en un sistema de nodos. Solo podrás entrar a aquellos disponibles. Los features que se pueden apreciar en esta escena son:

* Map level system
* Dices
* Special Dices and Modifications(Shape, values changes)
* Basic Gameplay Mechanics (Bet, Roll, Rerolls)
* Character Mechanics
* NPC System
* Enemy System
* Room Mechanics
* Health and energy bars system 
* Combat
* Treasure
* Pvp
* Trap


### General

* Ads
* Data Base

<hr>

## Choice of Game engine
<hr>

> **Unity 2021.3.16f1 LTS1.**

El motor de juego que se utilizará para desarrollar e implementar todas las funciones anteriores es unity 2021.3.16. Por las herramientas que proporciona el motor para trabajar en un flujo modular; la posibilidad de crear nuestras herramientas o importar herramientas de terceros para mejorar la velocidad de las tareas requeridas.

<hr>

## Diagrams
<hr>

### Login

![Login](~/resources/TDD/Login.png)
<hr>

### Home

![Home](~/resources/TDD/Home.png)
<hr>

### Gameplay

> FlowChart<br>
![Gameplay](~/resources/TDD/Gameplay_FlowChart.png)

> UML<br>
![Gameplay](~/resources/TDD/Gameplay_UML.png)