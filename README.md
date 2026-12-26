# 🦇 Demon Defence — PC & Android Remastered (v1.0.3)

![Descargas](https://img.shields.io/github/downloads/megaodalis2024-ux/Demon-Defence-PC/total)
![Última versión](https://img.shields.io/github/v/release/megaodalis2024-ux/Demon-Defence-PC)

Port nativo para **PC** y **Android** con remasterización visual 4K / 2.5D de **Demon Defence**, el clásico juego de defensa de torres (*Tower Defense*) lanzado originalmente para Windows Phone y retirado posteriormente de las tiendas digitales.

Este proyecto busca preservar el juego original y ofrecer la mejor experiencia posible en dispositivos modernos, sin necesidad de emuladores.

---

## 🆕 Novedades de la v1.0.3
* **HUD sin la franja azul:** el escenario del mapa se ve completo hasta arriba. Diamantes, monedas, oleadas, velocidad y botones siguen en su sitio, con una sombra suave bajo los contadores.
* **Texturas HD sincronizadas:** las 87 imágenes de `ContentHD_Opt` están al día, con más nitidez en torres, enemigos y objetos.
* **Arranque en Android:** corregido un bloqueo de varios segundos al abrir el juego.

### 🧪 Estado de las pruebas
* ✅ PC: Dark Forest e Ice World. Emulador de Android: Dark Forest.
* ⏳ Pendiente: revisar el nuevo HUD en los **8 mundos restantes** y probar el juego en un **Honor X7a**.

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
* **Actualizador integrado inteligente:** descarga automáticamente el `.zip` en PC y el `.apk` en Android.

---

## ⬇️ Descarga e instalación (v1.0.3)

### 💻 Versión PC (Windows x64)
1. Descarga directamente [**`DemonDefence-PC-v1.0.3-HUD.zip`**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/download/v1.0.3/DemonDefence-PC-v1.0.3-HUD.zip) (~270 MB) o entra a [**Releases (Última versión)**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/latest).
2. Instala [**Microsoft .NET 8 Desktop Runtime (x64)**](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) si aún no lo tienes en tu equipo.
3. Descomprime el archivo `.zip` en una carpeta de tu PC.
4. Ejecuta **`DemonDefence.exe`**.

### 📱 Versión Android (APK)
1. Descarga directamente [**`DemonDefence-Android-v1.0.3-HUD.apk`**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/download/v1.0.3/DemonDefence-Android-v1.0.3-HUD.apk) (~277 MB) o entra a [**Releases (Última versión)**](https://github.com/megaodalis2024-ux/Demon-Defence-PC/releases/latest).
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
