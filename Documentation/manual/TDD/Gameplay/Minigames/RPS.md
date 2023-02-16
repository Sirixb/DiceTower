# Rock, Paper & Scissor
<hr>

Este es el primer minijuego diseñado. Su funcionamiento es muy simple, se selecciona una de tres opciones que representan la piedra, el papel o la tijera, se determina el NPC qué opción va a escoger y se determina quién es el ganador. Se da un feedback al usuario y se anota el progreso en el PlayerTowerProgress. 

Este minijuego hace uso completo del sistema diseñado para los minijuegos. 

* **RockPaperScissorsController**: acciona todo comportamiento relacionado con el minijuego. Es una subclase de MinigameController que hereda sus propiedades y las altera a su conveniencia. 


* **RockPaperScissorUI**: interpreta la información suministrada por el controller y la muestra al usuario. Define los sprites que usarán las cartas de acuerdo a la base de datos del RPS y se encarga de animar la selección del NPC.


* **RockPaperScissorModel**: contiene la información delicada que necesita ser usada por el controlador. Actualmente solo posee la propiedad Duration para definir el tiempo que tarda el NPC en seleccionar su carta.

Realiza un request para obtener información del resultado de la partida. Este request llama la función RPSRequest del script ServerUtilities. Esta función selecciona la carta del NPC de manera aleatoria y determina el ganador de acuerdo a este valor y la selección del jugador. Sí se ganó el juego, aumenta el currency del jugador. 

**Nota**: falta definir cómo y qué ítems puede ganar en vez del currency.
