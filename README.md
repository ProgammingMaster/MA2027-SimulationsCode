# MA2027-SimulationsCode
Gesamter Simulationscode meiner Maturitätsarbeit 2027

Einrichtung der Simulation:

In Github:

1. Auf der Startseite https://github.com/ProgammingMaster/MA2027-SimulationsCode kann man unter "Code --> Als ZIP herunterladen" den Simulationscode herunterladen.

Auf dem Laptop:

1. Im Downloads Ordner befindet sich nun ein Zip-Ordner mit dem Simulationscode. Extrahieren Sie diesen an einen von Ihnen gewählten Ort.

Im Internet:

1. Um den im Repository abgelegten Code als Simulation zu verwenden, muss zuerst der **Unity-Hub** installiert werden: https://docs.unity.com/en-us/hub (oder AUR)

2. Um den **Unity-Hub** installieren und verwenden zu können, muss man noch ein **Unity-Konto** erstellen.

Im Unty-Hub:

1. Als Nächstes muss man im **Unity-Hub** unter "Installs --> Install Editor" Unity 6.6 (6000.6.12f1) oder neuer installieren.

2. Sobald der Editor installiert ist, kann man unter "Projects --> New Project" ein neues Unity-Projekt erstellen. 

3. Hierbei ist es wichtig, dass unter "Editor version" 6000.6.12f1 oder neuer gewählt wird.

4. Neben der Suchleiste im Drop-Down sollte von "Learning" zu "Alle" umgeschaltet werden.

5. Jetzt kann Universal 3D (URP) als Template ausgewählt werden.

Im **Unity-Editor**:

Sobald das neue Fenster des **Unity-Editors** erscheint, stellen Sie sicher, dass in der Mitte oben des Bildschirmes ein Play-Knopf neben zwei vertikalen Strichen zu sehen ist. Falls ein Quadrat mit blauem Hintergrund und zwei vertikale Striche zu sehen sind, bitte einmal das Quadrat drücken. Jetzt befindet sich der Editor nicht mehr im Play-Mode. Wenn dies nicht gemacht wird, werden Änderungen nicht gespeichert!

1. Im **Unity-Editor** angekommen, lohnt es sich zuerst am oberen Bildschirmrand unter "Assets --> Create --> Folder" einen neuen Ordner namens "Skripte" zu erstellen. 

2. In diesen Ordner im **Unity-Editor** können nun alle .cs Dateien aus dem vorhin extrahierten Ordner hineinkopiert werden.

3. Am oberen Bildschirmrand unter "GameObject --> Create Empty" kann man jetzt ein leeres Gameobject erstellen und benennen.

4. Im Dateisystem am unteren Rande des Bildschirmes kann man nun alle 19 Skripte auswählen und *auf* das leere Gameobject ziehen.

5. Auf der rechten Seite des Bildschirmes sollte nun ein Fenster namens "Inspector" auftauchen (falls nicht: "Window --> Panels --> 4: Inspector")

6. Die Voreinstellung sollten bereits eingestellt sein.

7. Bevor man loslegen kann, muss man noch das "Directional Light" am linken Bildschirmrand beim "Inspector" am rechten Bildschirmrand dem Skript "Umweltbedingungen" unter "Sun" per Drag-and-Drop einfügen.

    1. (Das leere Gameobject auswählen, danach mit der Maus über das "Directional Light" fahren und die linke Maustaste gedrückt halten)
    2. (Jetzt die Maus über das Feld "Sun: None" im Skript "Umweltbedingungen" ziehen und loslassen.)
        
8. Falls keine Lichtquelle vorhanden ist, kann man unter GameObject --> Lights --> Directional Light ein neues erstellen.

Die Simulation ist nun fertig eingerichtet :)