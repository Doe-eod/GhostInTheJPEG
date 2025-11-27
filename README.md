

# GhostInTheJPEG
**Ein einfaches konsolenbasiertes Steganografie-Tool zum Verstecken und Extrahieren von Nachrichten in Bildern mit dem Least-Significant-Bit-Verfahren**

---

## Kurzbeschreibung
GhostInTheJPEG ist ein C#-basiertes Konsolenprogramm, das kontrolliert Nachrichten in Bilddateien versteckt und wieder extrahiert. Das Tool eignet sich für kleinere Tests im Bereich Steganografie.
Es verwendet das Least Significant Bit (LSB)-Verfahren, um Nachrichten in den Farbkanälen von Bildern zu codieren.

---

## Wichtiger Hinweis

**Wichtig:** Dieses Projekt dient ausschließlich zu Testzwecken. Die Nutzung für schädliche Zwecke ist untersagt.

---

## Eigenschaften

- Verstecken von Nachrichten in beliebigen Bilddateien (PNG, JPEG, etc.)
- Extraktion versteckter Nachrichten aus Bildern
- Automatische Null-Byte-Termination für Nachrichten
- Detailliertes Pixel-Logging mit Farbcodierung der Kanäle (R, G, B)
- Konsolenbasiertes Menü
- Dynamische Dateinamensgenerierung bei Ausgabedateien
- Nutzung der ImageSharp-Bibliothek für Bildmanipulation

---

## Nutzung

**Abhängigkeiten installieren:**

```
dotnet add package SixLabors.ImageSharp
```


**Projekt kompilieren:**

```
dotnet build -c Release
```


**Ausführbare Datei erstellen (optional):**

```
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```





---

## Start des Programms

**Beim Start des Programms erscheint ein Menü:**

```
1 - Hide a message in an image
2 - Extract a message from an image
0 - Exit
```

**Beispiel:**

Nachricht verstecken:

1. Pfad zum Bild + Name des Bildes angeben, in das Informationen geschrieben werden soll (Original-Datei bleibt unberührt)
2. Textnachnachricht oder Code eingeben
3. Ausgabepfad + Dateiname angeben (Dateiname kann auch automatisch generiert werden lassen)

## Nachricht extrahieren

1. Pfad zum Bild + Name des Bildes angeben
2. Die extrahierte Nachricht wird angezeigt

---

## Vorkompillierte Version
Auf meiner Webseite kann auch die vorkompillierte EXE heruntergeladen werden.

Link: https://sven-rommerskirch.de/wp-content/uploads/2025/11/GhostInTheJPEG.zip

