# Combat Room
<hr>

Requerirá de una sola solicitud en la que el cliente recibirá los valores de los dados, el total de oro obtenido. El cliente recreará el combate en él para tener los mismos resultados que en el lado del servidor.

Habrá un patrón de grupo de objetos dinámico para reciclar enemigos entre diferentes habitaciones. Combinado con un patrón Fabric que implementa direccionables. Los prefabricados se cargarán utilizando direccionables de paquetes de activos.

Todos los resultados en cada sala, como victoria, derrota, valores de dados, deben solicitarse al servidor usando Azure, para asegurarse de que los resultados no se puedan modificar.

## Bosses
<hr>

Cuando la sala de combate tiene jefes cambia requerirá más de una solicitud, hasta que el jugador muera o los jefes sean derrotados. Pero la lógica sería la misma, la solicitud devolvería el estado del jugador, como la salud, el oro, los valores de los dados y los valores de los dados del jefe.
