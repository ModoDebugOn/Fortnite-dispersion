# Apuntaste al centro y falló

Recreación propia en Unity de la dispersión de las balas en un shooter, inspirada en Fortnite.
Proyecto en desarrollo.

![Disparos que se desvían, el cono de dispersión visto de lado y la nube de impactos](Docs/demo.gif)

**El modelo y sus números son nuestros**, no son los del juego ni usan datos suyos. Proyecto de divulgación sin
relación con los autores ni la distribuidora del juego; no incluye ningún recurso oficial.

## Qué muestra
La bala no siempre sale por el centro de la mira: sale al azar dentro de un cono, que se abre al disparar seguido,
al moverte y al saltar, y se cierra al esperar. Se compara con el retroceso, que empuja la mira siguiendo un patrón
que se puede aprender y corregir. Las capas de debug dibujan lo que no se ve.

## Cómo probarlo
1. Clona el repositorio y ábrelo con Unity 6000.6.8f1.
2. Abre `Assets/_Project/Scenes/Arena.unity` (moverse y disparar) o `Lab.unity` (galería de tiro) y pulsa Play.

## Controles
| Acción | Entrada |
|---|---|
| Capturar el ratón / soltarlo | clic / Esc |
| Apuntar y disparar | ratón y clic izquierdo |
| Moverse / saltar (`Arena`) | WASD / Espacio |
| Modo: sin dispersión, dispersión, retroceso, los dos | F1 / F2 / F3 / F4 |
| Ráfaga / nube de disparos / borrar | B / N / R |
| Cuánto abre el cono cada disparo | - / + |
| Corregir el retroceso (`Lab`) | C |
| Cámara lenta / ocultar el texto | M / H |
| Capas de debug: todas / una a una | Tab / 4-7 |

## Estructura
- `Assets/_Project/Scripts` — código: Domain, Application, Presentation e Infrastructure.
- `Assets/_Project/Tests` — pruebas en EditMode.
- `Assets/_Project/Scenes` — las dos escenas.
- `Docs` — imágenes y GIFs del README.

## Licencia
MIT — consulta [LICENSE](LICENSE).
