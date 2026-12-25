# MA2027-SimulationsCode
Gesamter Simulationscode meiner Maturitätsarbeit 2027

Einrichtung der Simulation:
Um den im Repository abgelegten Code als Simulation zu verwenden, muss zuerst der Unity-Hub installiert werden: https://docs.unity.com/en-us/hub (oder AUR)

Als Nächstes muss man im Unity Hub unter Installs --> Install Editor; Unity 6.6 (6000.6.12f1) oder neuer installieren.

Sobald der Editor installiert ist, kann man unter Projects --> New Project ein neues Unity-Projekt erstellen. 
Hierbei ist es wichtig, 
    1. dass unter "Editor version" 6000.6.12f1 oder neuer gewählt wird.
    2. dass Universal 3D (URP) als Template ausgewählt wird.

Im Unity-Editor angekommen, lohnt es sich zuerst unter Assets --> Create --> Folder einen neuen Ordner namens "Skripte" zu erstellen. In diesen Ordner können nun alle .cs Dateien aus dem GitHub-Repository hineinkopiert werden.

Unter GameObject --> Create Empty kann man jetzt ein leeres Gameobject erstellen und benennen.

Im Dateisystem am unteren Rande des Bildschirmes kann man nun alle 19 Skripte auswählen und auf das leere Gameobject ziehen.

Auf der rechten Seite des Bildschirmes sollte nun ein Fenster namens "Inspector" auftauchen (falls nicht: Window --> Panels --> 4: Inspector)
    
    Die Voreinstellung sollten bereits eingestellt sein.

Bevor man loslegen kann, muss man noch das "Directional Light" beim Skript "Umweltbedingungen" unter "Sun" mit Drag-and-Drop einfügen.
    
    Falls keine Lichtquelle vorhanden ist, kann man unter GameObject --> Lights --> Directional Light ein neues erstellen.

Die Simulation ist nun fertig eingerichtet :)
