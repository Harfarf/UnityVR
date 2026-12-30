# Feria VR

Memoria de la práctica final de Dispositivos Hardware. Feria de realidad virtual para Meta Quest, hecha en Unity 6000.3.26f1.

Al entrar al recinto, lo primero que se ve es la máquina de tickets y los tableros con información en el centro del escenario. A partir de ahí se pueden recorrer las casetas para jugar y coleccionar tickets. De fondo suena la música de ambiente de la feria.




## 1. Introducción

La feria es un recinto a escala real. El jugador se mueve con el XR Origin, se acerca a cada caseta y la activa tocando el botón de reinicio con el mando. Cada caseta trabaja una capacidad del visor diferente. Al terminar una partida, los tickets se suman al marcador general y se guardan en un archivo Json.

Casetas:

| Caseta | Capacidad del hardware |
| --- | --- |
| Simón dice | Input: botones A, B, X, Y, gatillo y grip |
| Alambre eléctrico | Hápticos y pose del mando |
| Torre de latas | Físicas |
| Dark Sounds | Audio espacial 3D |

Casetas extra:

| Caseta | Capacidad del hardware |
| --- | --- |
| Dianas | Físicas, pose del mando y agarre |
| Globos | Físicas, pose del mando y agarre |




## 2. Controles

El movimiento y el giro son los predefinidos en el XR Origin de los Starter Assets.

| Acción | Control |
| --- | --- |
| Moverse | Joystick izquierdo |
| Girar | Snap turn de 45° con el joystick derecho |
| Agarrar y lanzar | Grip, con el `XRGrabInteractable` del objeto |
| Activar o reiniciar una caseta | Tocar el botón de la caseta con el mando |
| Simón dice: empezar | Click del joystick derecho |
| Simón dice: repetir secuencia | A, B, X, Y, gatillo y grip |
| Dark Sounds: repetir el sonido | Botón A |
| Dark Sounds: elegir radio | Apuntar con el mando y pulsar grip |

El input se lee con el asset de Input Actions a través de `InputManager`. El gatillo y el grip se leen como valor analógico entre 0 y 1, y en Simón Dice cuentan como pulsados al pasar de 0,8.




## 3. Cómo se juega cada caseta

### 3.1 Simón dice — Input

La máquina enseña una secuencia de luces y hay que repetirla en el mismo orden.

1. El panel pide pulsar el joystick derecho para empezar.
2. En cada ronda se añade un color aleatorio y se reproduce la secuencia entera. Cada luz se enciende, suena su nota y luego hay una pausa. Mientras se muestra la secuencia, los botones no cuentan.
3. El jugador repite la secuencia. Cada pulsación enciende la luz, suena y da una vibración corta en el mando que se ha usado.
4. Si acierta toda la secuencia, empieza otra ronda con un color más. Si falla, hay vibración larga, sonido de error y se muestra la ronda alcanzada.

Correspondencia de input:

- A: botón primario derecho
- B: botón secundario derecho
- X: botón primario izquierdo
- Y: botón secundario izquierdo
- Color 5: gatillo, cuando el valor supera 0,8
- Color 6: grip, cuando el valor supera 0,8




Cada 3 rondas la secuencia se acelera: la luz y la pausa se multiplican por 0,8. Entre rondas, después de acertar, se espera el tiempo de la luz y 1 segundo más.

Ampliaciones de esta caseta: el gatillo y el grip cuentan como colores 5 y 6, y la secuencia se acelera cada 3 rondas. El modo dos manos está disponible desde un toggle en el editor en el script, en la apk generada está desactivado.

Tickets = rondas superadas. El texto 3D muestra la ronda actual y el récord (`Best Score`).

Hardware usado: botones, gatillo, grip, vibración corta y larga, y audio de cada luz.

### 3.2 Alambre eléctrico — Hápticos y pose del mando

Hay que llevar un aro por un alambre con curvas, de un poste al otro, sin tocarlo.

1. Al reiniciar la caseta, el aro se coloca en la mano derecha, con el palo hacia el mando.
2. El cronómetro empieza cuando el centro del aro entra en la zona de inicio.
3. Si el aro se acerca a menos de 2 cm del alambre, los dos mandos vibran. La amplitud es `0,6 * (1 - distancia / 0,02)`, más fuerte cuanto más cerca.
4. Si la distancia baja a 0,001 m o menos, cuenta un toque: se pierde una vida, suena el chispazo y hay vibración larga. Hay 1 segundo de margen antes de poder contar otro toque.
5. La partida termina al llegar a la meta o al perder las 3 vidas.

La distancia no se mide con un choque físico del aro contra el alambre. Cada frame se buscan los segmentos cercanos con `Physics.OverlapSphere` y se aproxima la distancia con `ClosestPoint`, yendo del lado del aro al alambre y volviendo, para quedarse con el lado más cercano.

Tickets = vidas restantes si se llega a la meta. Si se pierden las 3 vidas, 0 tickets.

Hardware usado: pose del mando derecho, porque el aro sigue la posición y rotación de la mano, y vibración progresiva más descarga.

### 3.3 Torre de latas — Físicas

Hay una pirámide de latas y hay que tirarlas lanzando pelotas.

1. Al reiniciar, las latas vuelven a su sitio y las pelotas aparecen en la mesa.
2. Se coge una pelota con el grip y se lanza.
3. Cada lata que cae suma puntos. El recuento lo hace la lata al tocar el collider colocado en el suelo de la caseta.
4. Cuando todas las pelotas han terminado el lanzamiento, se acaba la partida.

Las latas tienen una masa de 0,1 kg. Las pelotas y el resto de `throwables` tienen físicas: `Rigidbody` con masa 0,3 kg, interpolación y detección de colisión continua (`Continuous Dynamic`), para que un lanzamiento rápido no atraviese las latas. Las latas usan el Physics Material `Ice` (poca fricción y sin rebote) y los throwables usan `Bounce` (rebote 0,9).

Al chocar, si el objeto se ha lanzado y la velocidad es al menos 0,4 m/s, suena el impacto con volumen `velocidad / 8`, limitado a 1. Si el choque es contra el suelo, también vibra con esa misma proporción.

Tickets = latas caídas. Si caen todas, se suman 3 tickets extra.

Hardware usado: físicas, agarre, pose del mando al lanzar, sonido 3D de impacto y vibración según la velocidad.

### 3.4 Dark Sounds — Audio espacial

Caseta en la que hay que localizar de qué radio sale el sonido.

1. Al reiniciar, el jugador debe colocarse en la plataforma.
2. Cuando el jugador está a menos de 2 m del centro de la plataforma, empieza la partida.
3. Hay 5 rondas. En cada una suena una radio al azar. El sonido dura 2 s en la primera ronda y se acorta 0,25 s cada ronda.
4. Se puede repetir el sonido una vez con el botón A.
5. Para responder se apunta a una radio con el mando y se pulsa el grip, izquierdo o derecho. Un raycast desde la posición del mando indica qué radio se ha elegido.
6. Si acierta, la radio correcta enciende una luz verde, suena el sfx de acierto y el mando vibra a 0,6. Si falla, la luz se pone roja, la otra radio que sí era correcta en verde, suena el sfx de fallo y el mando vibra a 0,3.
7. Tras 5 rondas se muestra el tiempo medio de reacción.

Las radios usan `AudioSource` 3D, Spatial Blend 1, Doppler 0, distancia mínima 12 y máxima 25, para que el volumen y la dirección se noten al girar la cabeza.

Ampliaciones de esta caseta: el sonido se acorta en cada ronda y se mide el tiempo de reacción.

Tickets = aciertos.

Hardware usado: audio espacial 3D, pose del mando para apuntar, grip, botón A y vibración.

### 3.5 Dianas — Caseta extra, físicas

Esta caseta es una ampliación de la feria. Usa físicas, agarre y pose del mando.

Se lanzan los dardos o pelotas de la caseta contra la diana.

1. Al reiniciar aparecen las pelotas lanzables sobre la mesa.
2. Se agarran con el grip y se lanzan.
3. Si la pelota toca la diana, suma puntos (más cuanto más cerca del centro).
4. Cuando todas las pelotas han sido lanzadas, se termina la partida.

Tickets = puntos conseguidos.

Hardware usado: físicas, agarre, pose del mando, sonido 3D de impacto y vibración al caer al suelo.

### 3.6 Globos — Caseta extra, físicas

Esta caseta es una ampliación de la feria. Usa físicas, agarre y pose del mando.

Se lanzan dardos para explotar globos.

1. Al reiniciar aparecen los dardos y se restauran los globos.
2. Se agarra un dardo con el grip y se lanza.
3. Si el dardo toca un globo, el globo se pincha, suena y suma puntos.
4. Cuando todos los dardos han sido lanzados, se acaba la partida.

Tickets = globos explotados.

Hardware usado: físicas, agarre, pose del mando y sonido del pinchazo.




## 4. Tickets y reinicio

El conteo de tickets lo lleva el script `PlayerController`. Cada caseta tiene su propio script de minijuego, que llama a `GiveTickets` al terminar si el jugador ha ganado tickets. El valor se guarda en `Data.json` dentro de `Application.persistentDataPath`, porque en Android `Application.dataPath` apunta al APK y no se puede escribir en él.

Al terminar cualquier caseta, se gane o se pierda, reproducimos un sfx desde el propio XR Origin para indicar el final del minijuego.

Para volver a jugar una caseta hay que tocar su botón de reinicio físicamente con el mando. Eso llama a `ResetMinigame` y deja la caseta lista para volver a ser jugada otra vez. `ResetMinigame` es una de las funciones que comparten todos los scripts de minijuegos, ya que todos implementan la interfaz `IMinigame`.




## 5. Adaptación al visor

Al inicio, `PlayerController` obtiene mediante `InputManager.GetDevice()` la información del visor y la escribe en un texto 3D. Se lee:

- `SystemInfo.deviceModel`, el modelo del visor
- el nombre del mando derecho, con `InputDevices.GetDeviceAtXRNode(XRNode.RightHand)`
- la frecuencia de refresco del visor, con `XRDisplaySubsystem.TryGetDisplayRefreshRate`

En OpenXR están activos los perfiles de Quest, Quest 2, Quest Pro, Quest 3 y Quest 3S, y los perfiles de mando Oculus Touch, Quest Touch Plus y Quest Touch Pro. Así el mismo APK puede instalarse en esos visores. El input de la feria usa las acciones genéricas de gatillo, grip, botones y joystick, que OpenXR traduce a cada mando.

En el visor, la APK usa el perfil de calidad Mobile de URP, con escala de render 0,8.

La iluminación de la feria está horneada. Todo lo que no se mueve (suelo, casetas, carpa, árboles y decorado) está marcado como Static, para que Unity pueda calcular de antemano su luz y sus sombras. El Directional Light está en modo Mixed y el resto de luces de color están en Baked. Al generar la iluminación se crean lightmaps y shadowmasks: los objetos estáticos reciben la luz indirecta y las sombras bakeadas, sin tener que calcularlas todas en tiempo real. Los objetos que sí se mueven, como latas, pelotas y demás throwables, no pueden usar lightmaps, así que toman la luz de los Light Probe Groups colocados en la escena.




## 6. FPS medidos

El contador de FPS está siempre visible junto a la información del visor. Calcula la media de los últimos 30 frames con `Time.unscaledDeltaTime`.

| Visor | FPS medidos | Notas |
| --- | --- | --- |
| Meta Quest 3S | 72 FPS estables | Único visor en el que se ha medido |
| Meta Quest 2 | No medido | |
| Meta Quest 3 | No medido | |
| Meta Quest Pro | No medido | |

En Quest 3S el visor iba a 72 Hz y el contador se mantenía en 72 FPS durante el recorrido y las casetas.




## 7. Assets de terceros

| Asset | Autor | Licencia / origen |
| --- | --- | --- |
| XR Interaction Toolkit 3.3.2 y Starter Assets | Unity Technologies | Licencia del paquete de Unity |
| XR Plugin Management, OpenXR, URP, Input System, TextMesh Pro | Unity Technologies | Licencia del paquete de Unity |
| Liberation Sans | Liberation Fonts | SIL Open Font License, incluida en TextMesh Pro |
| Modelos 3D | Exportados desde Roblox Studio | Roblox |
| Clips de audio | Freesound | Todos los clips son de freesound.org |




## 8. Cómo probar el APK

El APK está en `Builds/LuciaVR.apk`. Se instala en el visor con SideQuest o `adb install`.
