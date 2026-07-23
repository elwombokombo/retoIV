Feature: Operación Frazadita

Scenario: Comprar artículos para el invierno

Given que ingreso a Amazon

When busco "electric heater"

And agrego el primer producto al carrito

And vuelvo a buscar "winter blanket"

And agrego el primer producto al carrito

And ingreso al carrito

Then veo los dos productos

And el precio total es correcto

And tomo una captura del carrito