# Escena creada

## Nombre

NuevaEscena

## Componentes

- Jugador

    Objeto controlador por el jugador, se controla con las flechas del teclado.

    Principal referencia: Objeto "Villager" de la escena "Villager".

    Script: JugadorMovimiento.

    El método de movimiento es similar a "Villager", eliminando la función de rotación.

- NPC

    Objeto cuya función es seguir al jugador cuando sea indicado.

    Principales referencias: "PigFaster" de "Villager" y "Tank" de "Tank".

    Script: NPCMovimiento.

    Al pulsar la tecla "f" se habilitará el modo seguir que hará que NPC se
    mueva hacia el jugador y se pare a cierta distancia de el, pulsar la tecla
    otra vez deshabilitará el modo seguir y NPC se detendrá.

- Plane

    Plano con color llamativo, es literalmente el mismo componente de "Villager".
    Existe para hacer a "Jugador" y a "NPC" mas fáciles de ver.