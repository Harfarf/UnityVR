# Feria en Unity VR

Memoria de la práctica final de Dispositivos Hardware. Feria en realidad virtual para Meta Quest, hecha en Unity 6000.3.26f1.

Al entrar al recinto, lo primero que se ve es la máquina de tickets y los tableros con información en el centro del escenario. A partir de ahí se pueden recorrer las casetas para jugar y coleccionar tickets. De fondo suena la música de ambiente de feria.

![Vista general de la feria](Resources/GeneralPreview.gif)




## 1. Introducción

La feria es un recinto a escala real. El jugador se mueve con el XR Origin, se acerca a cada caseta y la activa tocando el botón de reinicio con el mando. Cada caseta trabaja una capacidad del hardware diferente. Al terminar una partida, los tickets se suman al marcador general y se guardan en un archivo Json.

Cada caseta tiene un script que implementa la interfaz `IMinigame` (`SetupMinigame` y `ResetMinigame`). El input, la vibración y la detección del dispositivo pasan por `InputManager`, que es un `Singleton`. La gestión de tickets la lleva `PlayerController` y se persisten con `DataManager`, también `Singleton`, serializando `PlayerData` a Json con `JsonUtility`. Los objetos lanzables comparten el script `Throwable`, que guarda un array de `CollisionEvent` donde cada evento tiene el nombre del objeto con el que choca y un `UnityEvent` que añade la puntuación.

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

El input se lee con el asset de Input Actions a través de `InputManager`. Ese script guarda cada acción del asset `InputSystem_Actions` al activarse con los mandos. `GetInput` usa `triggered`, así que un botón cuenta en el frame en que se pulsa. `GetFloat` sin embargo lee el valor continuo de otro tipo de botones como el gatillo y del grip como un valor entre 0 y 1. En Simón Dice, por ejemplo cuentan como pulsados al pasar de 0,8.




## 3. Cómo se juega cada caseta

### 3.1 Simón dice — Input

![Simón dice](Resources/SimonSaysMinigame.gif)

La máquina enseña una secuencia de luces y hay que repetirla en el mismo orden.

1. El panel pide pulsar el joystick derecho para empezar.
2. En cada ronda se añade un color aleatorio y se reproduce la secuencia entera. Cada luz se enciende, suena su nota y luego hay una pausa. Mientras se muestra la secuencia, los botones no cuentan.
3. El jugador repite la secuencia. Cada pulsación enciende la luz, suena y da una vibración corta en el mando que se ha usado.
4. Si acierta toda la secuencia, empieza otra ronda con un color más. Si falla, hay vibración larga, sonido de error y se muestra la ronda alcanzada.

Inputs asociados:

- A: botón primario derecho
- B: botón secundario derecho
- X: botón primario izquierdo
- Y: botón secundario izquierdo
- Color 5: gatillo, cuando el valor supera 0,8
- Color 6: grip, cuando el valor supera 0,8




Cada 3 rondas la secuencia se acelera: la luz y la pausa se multiplican por 0,8. Entre rondas, después de acertar, se espera el tiempo de la luz y 1 segundo más.

Ampliaciones de esta caseta: el gatillo y el grip cuentan como colores 5 y 6, y la secuencia se acelera cada 3 rondas. El modo dos manos está disponible desde un toggle en el editor en el script, aunque en la apk generada está desactivado.

Tickets = rondas superadas. El texto 3D muestra la ronda actual y el récord (`Best Score`).

Hardware usado: botones, gatillo, grip, vibración corta y larga, y audio de cada luz.

Código: `SimonSaysMinigame` guarda la secuencia en una `List<int>` y el estado en el enum `GameState` (`Waiting`, `Showing`, `Repeating`, `End`). Mientras el estado no es `Repeating`, las pulsaciones de botones se ignoran. La secuencia se reproduce con un `async Awaitable` y un `CancellationToken`, para poder cancelarla al reiniciar. Cada color es un `SimonLight`, que al encenderse activa `_EMISSION` del material, enciende la Point Light hija y reproduce su sfx asociado. Espera con `Awaitable.WaitForSecondsAsync`. `turnId` evita que un `TurnOn` anterior apague la luz si se ha vuelto a pulsar el mismo color. El gatillo y el grip son analógicos, cuentan al pasar de 0,8 y no vuelven a contar hasta bajar de 0,2 durante 0,25 s, para no leer una pulsación mantenida como dos. Las rondas superadas son `sequence.Count - 1`, porque la última secuencia es la que se ha fallado. El récord se guarda en la variable `score` durante la sesión. En modo dos manos, el grip solo lee el mando derecho.

### 3.2 Alambre eléctrico — Hápticos y pose del mando

![Alambre eléctrico](Resources/ElectricityMinigame.gif)

Hay que llevar un aro por un alambre con curvas, de un poste al otro, sin tocarlo.

1. Al reiniciar la caseta, el aro se coloca en la mano derecha, con el palo colocado hacia el mando.
2. El cronómetro empieza cuando el centro del aro entra en la zona de inicio.
3. Si el aro se acerca a menos de 2 cm del alambre, los dos mandos vibran. La amplitud es `0,6 * (1 - distancia / 0,02)`, más fuerte cuanto más cerca.
4. Si la distancia baja a 0,001 m o menos, cuenta un toque: se pierde una vida, suena el chispazo y hay vibración larga. Hay 1 segundo de margen antes de poder contar otro toque.
5. La partida termina al llegar a la meta o al perder las 3 vidas.

La distancia no se mide con un choque físico del aro contra el alambre. Cada frame, `CheckDistanceWithWires` lanza un `Physics.OverlapSphere` de 10 cm alrededor del centro del aro y solo compara con los 8 segmentos del array `allWires`. El aro tiene 4 lados en `hoopParts`. Para cada lado y cada segmento cercano se calcula la distancia y se guarda la menor.

Unity devuelve con `Collider.ClosestPoint(punto)`, el punto de un collider más cercano a un punto dado. La distancia entre dos colliders se aproxima llamando a `ClosestPoint` varias veces. La primera llamada usa como punto de partida `side.transform.position` (el centro de uno de los 4 lados del aro), y devuelve un punto del alambre. Ese centro aún está lejos del punto real de contacto entre ese lado del aro y el alambre, así que hace falta un segundo ajuste:

1. `segment.ClosestPoint(centro del lado del aro)`: punto del alambre más cercano al centro de ese lado del aro.
2. `side.ClosestPoint(punto del alambre)`: punto de ese lado del aro más cercano a ese punto del alambre.
3. `segment.ClosestPoint(punto del lado del aro)`: segundo ajuste, otra vez sobre el alambre, ahora desde el punto real del lado del aro.

Como trabajamos con cajas y cápsulas, esos dos ajustes bastan. La distancia es `Vector3.Distance` entre el punto del lado y el punto del alambre. Si el aro cruza el alambre, esa distancia baja a 0 y cuenta el toque. Hay 1 segundo de margen (`nextHitTime`) antes de poder perder otra vida.

Tickets = vidas restantes si se llega a la meta. Si se pierden las 3 vidas, 0 tickets.

Hardware usado: pose del mando derecho, porque el aro sigue la posición y rotación de la mano, y vibración progresiva.

Código: al reiniciar, `ParentUnparentHoopToHand` hace `SetParent` del aro al mando derecho, lo coloca 28 cm por delante y lo gira para que la posición se ajuste a la mano. El aro sigue la pose y movimiento del mando derecho y así no es necesario agarrarlo con el grip. Al terminar, vuelve a su soporte, con el padre, la posición y la rotación locales que tenía al inicio. Los colliders de los 4 lados están marcados como trigger, así que el toque se calcula por distancia.

El centro del aro es la media de las posiciones de los 4 lados. El cronómetro empieza cuando ese centro está a 0,2 m o menos de `startZone`. La meta se comprueba igual con `endZone`. `OverlapSphere` de 10 cm evita comparar cada frame el aro con segmentos lejanos. Mientras la distancia es menor de 2 cm, la vibración progresiva se manda en cada frame.

### 3.3 Torre de latas — Físicas

![Torre de latas](Resources/CansMinigame.gif)

Hay una pirámide de latas y hay que tirarlas lanzando pelotas.

1. Al reiniciar, las latas vuelven a su sitio y las pelotas aparecen en la mesa.
2. Se coge una pelota con el grip y se lanza.
3. Cada lata que cae suma puntos. El recuento lo hace la lata al tocar `CansCollider`, el collider colocado en el suelo de la caseta.
4. Cuando todas las pelotas han terminado el lanzamiento, se acaba la partida.

Para no contar dos veces la misma lata, cada lata lleva el script `Throwable`. En `OnCollisionEnter`, ese script recorre sus `CollisionEvent` y compara el nombre del objeto con el que ha chocado. Si coincide con `CansCollider`, dispara el UnityEvent de ese evento, que llama a `AddScore(1)` en la caseta. Tras el primer acierto, `canCollide` pasa a `false`, así que los rebotes siguientes de esa lata contra el mismo collider ya no suman. Al reiniciar, `ResetThrow` vuelve a poner `canCollide` en `true`. `CansMinigame` guarda las 10 latas en un array y, en `SetupMinigame`, copia su pose inicial a dos diccionarios: `Dictionary<GameObject, Vector3>` para la posición y `Dictionary<GameObject, Quaternion>` para la rotación. Al reiniciar se restauran esas poses, se anulan las velocidades y se llama a `Rigidbody.Sleep()`.

El prefab de lata tiene masa 0,1 kg. En escena hay 10 latas: algunas conservan esa masa y otras tienen 0,5, 1, 2 o 3 kg, para que no todas caigan igual. Las pelotas de esta caseta tienen masa 0,15 kg, y al igual que el resto de `throwables` tienen físicas: `Rigidbody` con interpolación y detección de colisión continua (`Continuous Dynamic`), para que un lanzamiento rápido no atraviese las latas. Las latas usan el Physic Material `Ice` (poca fricción y sin rebote) y los throwables usan `Bounce` o `Wood` (con diferentes propiedades).

`CansCollider` no es trigger: las latas tienen `Rigidbody` y el recuento usa `OnCollisionEnter`. Ese objeto tiene tag `Floor`, así que también sirve para el sonido y la vibración de impacto. En `Start`, las latas se ponen en `Sleep` para que la pirámide no se mueva sola. Las pelotas empiezan desactivadas y aparecen al reiniciar. En `Update`, la caseta mira `IsThrowFinished` de cada pelota, y cuando las tres han terminado, llama a `EndGame`.

Al chocar, si el objeto se ha lanzado y la velocidad es al menos 0,4 m/s, suena el impacto con volumen `velocidad / 8`, limitado a 1. Si el choque es contra el suelo, también vibra con esa misma proporción. El clip de impacto se precarga con `LoadAudioData` en el `Awake` de `Throwable`.

Ampliaciones de esta caseta: la pirámide tiene 10 latas, variantes del prefab original, algunas latas tienen más masa (0,5, 1, 2 o 3 kg).

Tickets = latas caídas. Si caen todas, se suman 3 tickets extra.

Hardware usado: físicas, agarre, pose del mando al lanzar, sonido 3D de impacto y vibración según la velocidad.

### 3.4 Dark Sounds — Audio espacial

![Dark Sounds](Resources/DarkSoundsMinigame.gif)

Caseta en la que hay que localizar de qué radio sale el sonido.

1. Al reiniciar, el jugador debe colocarse en la plataforma.
2. Cuando el jugador está a menos de 2 m del centro de la plataforma, empieza la partida.
3. Hay 5 rondas. En cada una suena una radio al azar. El sonido dura 2 s en la primera ronda y se acorta 0,25 s cada ronda.
4. Se puede repetir el sonido una vez con el botón A.
5. Para responder se apunta a una radio con el mando y se pulsa el grip, izquierdo o derecho. Un raycast desde la posición del mando indica qué radio se ha elegido.
6. Si acierta, la radio correcta enciende una luz verde, suena el sfx de acierto y el mando vibra a 0,6. Si falla, la luz se pone roja, la otra radio que sí era correcta en verde, suena el sfx de fallo y el mando vibra a 0,3.
7. Tras 5 rondas se muestra el tiempo medio de reacción.

Las radios usan `AudioSource` 3D, Spatial Blend 1, Doppler 0, distancia mínima 12 y máxima 25, para que el volumen y la dirección se noten al girar la cabeza. El rolloff es logarítmico, y doppler seteado a 0 evita que el tono cambie al mover la cabeza. Esas distancias mantienen el volumen audible, porque las radios están lejos de la plataforma. La duración del sonido es `2 - ronda * 0,25` segundos: 2 s en la primera ronda y 1 s en la quinta.

Ampliaciones de esta caseta: el sonido se acorta en cada ronda y se mide el tiempo de reacción.

Tickets = aciertos.

Hardware usado: audio espacial 3D, pose del mando para apuntar, grip, botón A y vibración.

Código: hay 8 radios en el array `allRadios`. La partida espera a que `Camera.main` esté a menos de 2 m de la plataforma de inicio y entonces comienza un `async Awaitable` con su `CancellationToken`. En cada ronda se elige una radio con `Random.Range`. La respuesta se detecta con el input del grip, izquierdo o derecho, leído con `InputManager.GetInput`, y con un `Physics.Raycast` desde la posición y el forward de ese mando, hasta 20 m. El raycast vale si toca la radio o un hijo suyo. El botón A, también por input, permite repetir el sonido una vez. El tiempo de reacción se mide con `Time.time` desde que termina el sonido hasta que se elige radio. El acierto y el fallo usan el mismo `AudioSource` de la plataforma, con `PlayOneShot` y un clip distinto.

### 3.5 Dianas — Caseta extra, físicas

![Dianas](Resources/TargetMinigame.gif)

Esta caseta es una ampliación de la feria. Usa físicas, agarre y pose del mando.

Se lanzan las pelotas de la caseta contra la diana.

1. Al reiniciar aparecen las pelotas lanzables sobre la mesa.
2. Se agarran con el grip y se lanzan.
3. Si la pelota toca la diana, suma puntos (más cuanto más cerca del centro).
4. Cuando todas las pelotas han sido lanzadas, se termina la partida.

Tickets = puntos conseguidos.

Código: cada throwable tiene tres `CollisionEvent`, uno por anillo: `CansTarget1` suma 1, `CansTarget2` suma 5 y `CansTarget3` suma 10. El mismo flag `canCollide` de `Throwable` hace que cada pelota lanzada puntúe una sola vez. En `Start`, las pelotas se desactivan. Al reiniciar se activan y se llama a `ResetThrow`. `AddScore` solo suma si la partida está activa y no ha terminado. En `Update`, la caseta recorre `allBalls` y acaba cuando todos tienen `IsThrowFinished`.

Hardware usado: físicas, agarre, pose del mando, sonido 3D de impacto y vibración al caer al suelo.

### 3.6 Globos — Caseta extra, físicas

![Globos](Resources/BalloonsMinigame.gif)

Esta caseta es una ampliación de la feria. Usa físicas, agarre y pose del mando.

Se lanzan dardos para explotar globos.

1. Al reiniciar aparecen los dardos y se restauran los globos.
2. Se agarra un dardo con el grip y se lanza.
3. Si el dardo toca un globo, el globo se pincha, suena y suma puntos.
4. Cuando todos los dardos han sido lanzados, se acaba la partida.

Tickets = globos explotados.

Código: hay 4 dardos en `allDards` y 9 globos en `allBalloons`. Los globos también llevan `Throwable`. Cuando el dardo choca con un globo, el `CollisionEvent` llama a `Pop` en el globo y a `AddScore(1)` en la caseta. `Pop` reproduce el sonido, apaga los `MeshRenderer` hijos y desactiva el collider, para que el globo desaparezca y no se pueda volver a pinchar. `canCollide` evita que el mismo dardo sume dos veces. Al reiniciar se reactivan dardos y globos, y `ResetThrow` vuelve a encender malla y collider. La partida acaba cuando los 4 dardos tienen `IsThrowFinished` en true.

Hardware usado: físicas, agarre, pose del mando y sonido del pinchazo.




## 4. Tickets y reinicio

El conteo de tickets lo lleva el script `PlayerController`. En `Start` carga `Data.json` con `DataManager.LoadData` y escribe el valor en el texto 3D. Cada caseta llama a `GiveTickets` al terminar si el jugador ha ganado tickets. `GiveTickets` suma, actualiza el texto y vuelve a guardarlo. El valor se guarda en `Data.json` dentro de `Application.persistentDataPath`, porque en Android `Application.dataPath` apunta al APK y no se puede escribir en él. `PlayerData` es una clase serializable con el campo `playerTickets`. `JsonUtility` convierte ese objeto a texto Json y `File.WriteAllText` lo escribe en disco.

Al terminar cualquier caseta, se gane o se pierda, se llama a `OnMinigameFinishedSFX`. El `AudioSource` está en el XR Origin, y de esta forma hacemos más evidente para el jugador el fin de un minijuego.

Para volver a jugar una caseta hay que tocar su botón de reinicio físicamente con el mando. El botón tiene un collider trigger. En `OnTriggerEnter`, si el otro objeto tiene tag `VRcontroller`, suena el `AudioSource` del botón y se llama a `ResetMinigame`. Ese script busca `IMinigame` en el mismo objeto con `TryGetComponent` y llama a `ResetMinigame` de la caseta. `SetupMinigame` deja score, flags y textos a cero. `ResetMinigame` además reactiva la partida: recoloca los objetos, reactiva los throwable y deja la caseta lista otra vez.




## 5. Adaptación a las gafas VR

Las gafas se detectan al inicio, en el `Start` de `PlayerController`. Ese script llama a `InputManager.GetDevice()` y escribe el resultado en un texto 3D. `GetDevice` lee tres datos:

- `SystemInfo.deviceModel`, el modelo de las gafas (en nuestro caso, Meta Quest 3S)
- el nombre del mando derecho, con `InputDevices.GetDeviceAtXRNode(XRNode.RightHand)`
- la frecuencia de refresco, pidiendo los `XRDisplaySubsystem` con `SubsystemManager.GetSubsystems` y llamando a `TryGetDisplayRefreshRate`

En OpenXR están activos los perfiles de Quest, Quest 2, Quest Pro, Quest 3 y Quest 3S, y los perfiles de mando Oculus Touch, Quest Touch Plus y Quest Touch Pro. El mismo APK se puede instalar en esos modelos. El input de la feria usa las acciones genéricas de gatillo, grip, botones y joystick, que OpenXR traduce a cada mando. El texto de dispositivo muestra en qué gafas y a qué Hz está corriendo la APK.

En las gafas VR, la APK usa el quality level `Mobile` (`Edit > Project Settings > Quality`). Ese nivel tiene asignado el URP Asset `Mobile_RPAsset`, con `Render Scale` 0,8.
El scripting backend de Android es IL2CPP (`Edit > Project Settings > Player > Android > Other Settings > Configuration > Scripting Backend`).
El mismo código funciona igual para cualquier dispositivo OpenXR, y el texto 3D colocado en el centro del escenario muestra el modelo, el mando y los Hz reales del dispositivo que se esté usando en ese momento.

La iluminación de la feria está horneada. Todo lo que no se mueve (suelo, casetas, carpa, árboles y decorado) está marcado como Static, para que Unity pueda calcular de antemano su luz y sus sombras. El Directional Light está en modo Mixed y el resto de luces de color están en Baked. Al generar la iluminación se crean lightmaps y shadowmasks: los objetos estáticos reciben la luz indirecta y las sombras bakeadas, sin tener que calcularlas todas en tiempo real. Los objetos que sí se mueven, como latas, pelotas y demás throwables, no pueden usar lightmaps, así que toman la luz de los Light Probe Groups colocados en la escena.




## 6. FPS medidos

El contador de FPS está siempre visible junto a la información del dispositivo. `FPScounter` guarda en un array de 30 posiciones el `Time.unscaledDeltaTime` de cada frame, usando el índice `i % 30`. El FPS es `30 / suma de esos 30 tiempos`. `PlayerController` escribe ese valor en el texto 3D en cada `Update`. Se usa `unscaledDeltaTime` para que la medida no dependa de `Time.timeScale`.

| Dispositivo | FPS medidos |
| --- | --- |
| Meta Quest 3S | 72 FPS estables |

En Quest 3S el juego corre a 72 Hz y el contador se mantiene en 72 FPS durante los minijuegos. En la APK se usa la calidad Mobile, con render scale 0,8, y la iluminación de lo estático está horneada.




## 7. Código y estructuras

**Casetas.** Cada script de minijuego implementa `IMinigame`, con `SetupMinigame` para colocar los valores iniciales y `ResetMinigame` para volver a jugar. En todas las casetas hay un objeto `Reset Minigame`. Cuando el mando, con tag `VRcontroller`, entra en su trigger, llama a `ResetMinigame` del script de esa caseta.

**Singleton.** `InputManager` y `DataManager` heredan de `Singleton<T>`. En `Awake`, si aún no hay instancia, se guarda esa. Si ya existe otra, se destruye el objeto duplicado. Así las casetas pueden llamar a `InputManager.Instance` y `DataManager.Instance` sin buscarlos en la escena.

**Input y vibración.** `InputManager` es un `Singleton`. Las casetas piden el input con el enum `InputCommand` (`GetInput` para botones, `GetFloat` para gatillo y grip). La vibración sale de `TriggerVibration`, `LongVibration` o `TrigerVibration`, que usan el `HapticImpulsePlayer` de cada mando. `TriggerVibration` manda la misma amplitud a los dos mandos durante 0,1 s. `LongVibration` manda 0,8 durante 0,6 s. `TrigerVibration` mira el `InputCommand` y vibra solo el mando que ha pulsado, a 0,5 durante 0,1 s.

**Throwables.** Pelotas, dardos y latas usan `Throwable`. El agarre se lee con `XRGrabInteractable`: `selectEntered` marca `hasBeenGrabbed` y `selectExited` marca `hasBeenReleased`. Al chocar con algo, el script compara el nombre del objeto con los `CollisionEvent` y, si coincide, dispara el `UnityEvent` asociado (sumar puntos, pinchar un globo, etc.). `IsThrowFinished` se considera `true` cuando el objeto se ha soltado tras agarrarlo y ha tocado el objetivo o el suelo. Las casetas de físicas recorren su array de throwables y su minijuego termina cuando todos han acabado el tiro. `ResetThrow` cancela el agarre si el objeto sigue seleccionado, lo devuelve a su pose inicial, anula las velocidades y reactiva la malla y el collider.

**Audio.** El `AudioMixer` tiene los grupos Master, Ambient, Interactions y Minigames. La música de ambiente va a Ambient. Los impactos y efectos de caseta van a Minigames, con +6 decibelios en el snapshot, para que se oigan por encima de la música.

**Tickets.** `PlayerController` suma los tickets y `DataManager` los guarda en `Data.json` dentro de `persistentDataPath`, serializando `PlayerData` con `JsonUtility`.

**FPS.** `FPScounter` guarda los últimos 30 tiempos de frame en un array y muestra la media.

**Prefabs.** Lo que se repite en escena está guardado como prefab: `Can`, `Radio`, `Hoop`, `Balloon`, `RestartMinigame` y `Throwable`. De `Throwable` hemos creado variantes `Throwable_Ball`, `Throwable_Bear` y `Throwable_Dard`, que heredan el agarre, las físicas y los `CollisionEvent`, y cambian la malla, la masa o el sonido. El recinto usa también prefabs de decorado, como `Booth`, `circusTent` y `Tree`.



## 8. Assets de terceros

| Asset | Autor | Licencia / origen |
| --- | --- | --- |
| XR Interaction Toolkit 3.3.2 y Starter Assets | Unity Technologies | Licencia del paquete de Unity |
| XR Plugin Management, OpenXR, URP, Input System, TextMesh Pro | Unity Technologies | Licencia del paquete de Unity |
| Liberation Sans | Liberation Fonts | SIL Open Font License, incluida en TextMesh Pro |
| Modelos 3D | Exportados desde Roblox Studio | Roblox |
| Clips de audio | Freesound | Todos los clips son de freesound.org |




## 9. Cómo probar el APK

El APK está en `Builds/LuciaVR.apk`. Se puede instalar en las gafas VR directamente.
