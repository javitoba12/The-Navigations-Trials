# Requisitos para el proyecto

1. Superficies dinámicas.

Obligatorio utilizar el paquete **com.unity.ai.navigation**. Prohibido utilizar el paquete **Legacy de NavMesh**.
Superficies dinámicas (con Runtime Baking).

2. Conectividad compleja.

Los enemigos deben de poder moverse (Saltar y Bajar) entre distintas plataformas con **NavMeshLink**.

3. Tipos de Agentes.

Debe de haber al menos 2 enemigos:
    - The Scout (Pequeño): Rápido, capaz de pasar por túneles estrechos.
    - The Behemoth (Grande): Lento, con un radio de colisión grande que le impide pasar por donde el Scout sí puede.

4. Áreas y Costes (con NavMeshModifier).

Zonas con diferentes costes de movimiento:
- Zonas de Agua: Incrementan el coste (la IA solo entrará ahí si no tiene otra ruta más corta).
- Obstáculos: Áreas prohibidas que la IA debe rodear obligatoriamente.

5. Escenarios.

El alumno debe entregar **3 niveles diferenciados**, cada uno enfocado en una mecánica de navegación:

- "Las Ruinas Verticales": **Uso intensivo de NavMeshLinks**. Enemigos que persiguen al jugador saltando vacíos. (Escenario con piedras flotantes).
- "La Fortaleza Cambiante": **Uso de NavMeshObstacle (modo Carve) y NavMeshSurface dinámico** (puentes/puertas).
- "El Pantano Táctico": **Uso de NavMeshModifier para crear rutas inteligentes** (la IA elige el camino seco).

6. Mecánicas de Juego y Power-ups.

El jugador tendrá habilidades que interactúan con la navegación de la IA:
- Power-up de Señuelo: El enemigo persigue al señuelo en vez de al jugador.
- Power-up de Bloqueo: El jugador puede colocar obstáculos físicos en tiempo real (que la IA debe detectar y rodear usando NavMeshObstacle).
- Power-up de Sigilo: Reduce el rango de detección del enemigo.


# Elementos de escenario

- Plataformas.
- Suelo.
- Agua.
- Puerta.
- Tunel estrecho.