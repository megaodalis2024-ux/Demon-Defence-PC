# 🦇 Demon Defence — PC & Android Remastered (v1.0.4)

![Descargas](https://img.shields.io/github/downloads/megaodalis2024-ux/Demon-Defence-PC/total)
![Última versión](https://img.shields.io/github/v/release/megaodalis2024-ux/Demon-Defence-PC)

Port nativo para **PC** y **Android** con remasterización visual 4K / 2.5D de **Demon Defence**, el clásico juego de defensa de torres (*Tower Defense*) lanzado originalmente para Windows Phone y retirado posteriormente de las tiendas digitales.

Este proyecto busca preservar el juego original y ofrecer la mejor experiencia posible en dispositivos modernos, sin necesidad de emuladores.

---

## 🆕 Novedades de la v1.0.4
* **Actualizador dentro del juego:** barra de progreso con velocidad y tiempo restante, reanudación si se corta la conexión y comprobación del archivo antes de instalar. Android descarga siempre el `.apk` y PC siempre el `.zip`.
* **Luz solar y lunar por mundo:** haces que recorren el campo de batalla, con charcos de luz en el suelo y sombras de nubes.
* **Partículas que iluminan:** disparos, hechizos y explosiones proyectan luz de color sobre torres, enemigos y suelo.
* **Más estabilidad en oleadas grandes:** corregidos varios cierres; si la gráfica va justa, el juego baja los efectos por sí solo.

> ⚠️ **¿Tienes la v1.0.0 en Android?** Su botón de actualizar baja por error la versión de PC. Instala una vez a mano el APK de abajo, encima del que tienes: no pierdes la partida y las siguientes se actualizan solas.

### 🧪 Estado de las pruebas
* ✅ Actualización completa en PC (Windows 11) y en LDPlayer 9 (Android 9).
* ⏳ Pendiente: probar el juego en un teléfono real.

---

## ✨ Características principales
* **Ejecución nativa en PC y Android:** construido sobre MonoGame con soporte para pantallas panorámicas, cámara clásica 2D o inclinada **2.5D a resolución nativa 1:1**, controles táctiles y **60 FPS estables**.
* **Gráficos remasterizados en HD / 4K:** todos los sprites, mapas, torres y enemigos reescalados en alta definición con mipmaps y filtrado anisotrópico.
* **Efectos cinematográficos 2.5D:**
  * Profundidad de campo (*DoF*) en los 4 bordes con protección de nitidez en el plano jugable.
  * Iluminación dinámica reforzada, oclusión ambiental (AO) calibrada por mundo y reflejos en el suelo tipo *path tracing* escalables por perfil (`Ultra`, `Equilibrado`, `Limpio 60 FPS`).
  * VFX ambientales por mapa (ceniza, polvo, chispas, bruma), distorsión radial corta de impacto y Bloom realista calibrado.
* **Nueva pestaña «Medidores» en Opciones Gráficas:** ajusta en tiempo real (`0 %` – `150 %`) la **Iluminación**, la **Profundidad de campo** y las **Partículas** tanto en PC (`F2`) como en Android (ícono de engranaje).
* **Transiciones `Next` ultrarrápidas (< 1 s):** precarga asíncrona en segundo plano sin congelamientos al pasar a batalla.
* **Actualizador integrado:** descarga la versión nueva dentro del juego, con barra de progreso. En PC se instala y se reinicia solo; en Android se abre el instalador del sistema. La partida se conserva.

---

## ⬇️ Descarga e instalación (v1.0.4)

### 💻 Versión PC (Windows x64)
1. Descarga directamente [**`DemonDefence-PC-v1.0.4.zip`**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/download/v1.0.4/DemonDefence-PC-v1.0.4.zip) (~270 MB) o entra a [**Releases (Última versión)**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/latest).
2. Instala [**Microsoft .NET 8 Desktop Runtime (x64)**](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) si aún no lo tienes en tu equipo.
3. Descomprime el archivo `.zip` en una carpeta de tu PC.
4. Ejecuta **`DemonDefence.exe`**.

### 📱 Versión Android (APK)
1. Descarga directamente [**`DemonDefence-Android-v1.0.4.apk`**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/download/v1.0.4/DemonDefence-Android-v1.0.4.apk) (~277 MB) o entra a [**Releases (Última versión)**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/latest).
2. Abre el archivo `.apk` desde tu teléfono (si Android lo pide, habilita **Instalar apps de orígenes desconocidos** para tu navegador o gestor de archivos).
3. Instala y juega.

---

## ⚙️ Requisitos del sistema

| Plataforma | Requisitos recomendados |
| :--- | :--- |
| **PC (Windows)** | Windows 10 / 11 (64-bit), [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0), GPU OpenGL 3.0+, ~350 MB libres |
| **Android** | Android 8.0 o superior, pantalla táctil, ~350 MB libres |

---

## ⚠️ Aviso de seguridad (SmartScreen / Play Protect)
Al tratarse de un proyecto comunitario independiente sin certificado de firma comercial:
* **En Windows:** puede aparecer el aviso azul de SmartScreen la primera vez que abras `DemonDefence.exe`. Haz clic en **Más información** y luego en **Ejecutar de todas formas**.
* **En Android:** si Google Play Protect muestra un aviso al instalar el APK, selecciona **Más detalles** → **Instalar de todas formas**.

---

## 📜 Preservación y créditos
Proyecto fan sin fines de lucro dedicado a la preservación histórica de títulos desaparecidos de Windows Phone. Todos los derechos de los diseños, personajes y marca original pertenecen a sus respectivos creadores.
