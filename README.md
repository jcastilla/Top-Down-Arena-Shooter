# 🎮 Top-Down Arena Shooter

Prototipo 3D de arena hecho con Unity. 
El proyecto incluye una arena, personajes y recursos de audio, además del movimiento básico del jugador.

## 📋 Requisitos

- Unity **6000.3.28f1**
- Paquetes gestionados por Unity Package Manager, incluidos en `Packages/manifest.json`

## 🚀 Abrir y ejecutar

1. Añade la carpeta del proyecto desde Unity Hub.
2. Ábrelo con la versión de Unity indicada arriba.
3. Abre `Assets/Scenes/MainArena.unity`.
4. Pulsa **Play**.

## 🕹️ Controles

| Acción | Teclado | Mando |
| --- | --- | --- |
| Moverse | WASD o flechas | Stick izquierdo |
| Saltar | Espacio | Botón configurado en la acción `Jump` |

Los controles están definidos en `Assets/InputSystem_Actions.inputactions`, usando el mapa `Player`.

## ⚙️ Scripts principales

- `Assets/Scripts/MovementPlayer.cs`: lee las acciones `Move` y `Jump`, aplica fuerza al `Rigidbody` y orienta al jugador hacia el movimiento. Para detectar el suelo, el objeto debe tener la etiqueta `Ground`.
- `Assets/Scripts/CameraFollow.cs`: sigue al objetivo manteniendo el desplazamiento inicial entre cámara y jugador. Solo actualiza la posición; no cambia la rotación.

El prefab del jugador debe tener `PlayerInput` y `PlayerMovement`. La escena `MainArena` ya incluye la cámara con `CameraFollow` y el jugador asignado como objetivo. Para ajustar el encuadre, mueve la cámara en la escena: ese desplazamiento inicial se conserva durante el juego.

## 📁 Estructura del proyecto

- `Assets/Scenes/`: escena principal `MainArena`.
- `Assets/Scripts/`: scripts de movimiento y cámara.
- `Assets/Prefabs/`: prefabs de personajes y objetos.
- `Assets/Models/`: modelos y recursos de terceros.
- `Assets/Audio/`: efectos y ambiente.
- `Assets/Settings/`: configuración de renderizado Universal Render Pipeline (URP).
- `Packages/manifest.json`: dependencias del proyecto.

