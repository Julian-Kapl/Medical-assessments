[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/7M0Fg2hV)
# Medical Assessments

## Aufgabenstellung

Aus medizinischen Diagnostikgeräten (EKG, Puls, ...) entstandene Datenströme sollen zusätzlich zum Ausdruck auf Papier digital in ein medizinisches Befundsystem integriert werden. Damit können Ärztinnen und Ärzte ortsunabhängig die Datenströme analysieren und medizinische Befunde erfassen.

- Eine `ImportConsoleApp` importiert bestehende Datenströme mit Untersuchungsdatum und Patient:innen (über deren Sozialversicherungsnummer) in die Datenbank. Patient:innen können bereits im System bekannt sein oder neu sein.
- Eine `DesktopApp` (Wpf/Avalonia) ermöglicht
  - das Ergänzen von Patient:innen-Namen zu frisch importierten Sozialversicherungsnummern,
  - den Import neuer Datenstrom-Aufnahmen sowie
  - die Einsichtnahme in Details aller Untersuchungen eines/r Patient:in (Anzeige Aufnahmen und Befundstatus).
- Das `WebApi` liefert Untersuchungen sowie Details einer Untersuchung und kann neue Befunde speichern.
- Das `Angular` Frontend zeigt alle Untersuchungen an und ermöglicht Ärzt:innen die Erfassung von neuen Befunden.

## Datenmodell

![img](./img/ClassDiagram1.png)

- **_Patient_**

  - Die Sozialversicherungsnummer (`SSID`) ist identifizierend und muss beim Erstellen angegeben werden.
  - Fehlende Werte (`FirstName`, `LastName`) werden in der Desktop-Anwendung ergänzt.

- **_Doctor_**

  - Ärzte, die Befunde zu Untersuchungen erstellen, werden hier gespeichert.

- **_Examination_**

  - Eine medizinische Diagnostik-Untersuchung, bei der beispielsweise ein EKG (Elektrokardiogramm) aufgezeichnet wird.
  - `Patient`: Untersuchte/r Patient:in
  - `ExaminationDate`: Datum/Uhrzeit der Untersuchung.
  - `DataStreams`: Eine Untersuchung kann aus mehreren Datenströmen bestehen. Bei einem EKG etwa werden mehrere Sensoren auf den Körper geklebt, die jeweils einen eigenen Datenstrom erzeugen.
  - _optional_:
    - `MedicalFindings`: Befundtext eines/r Arztes / Ärztin .
    - `MedicalFindingsDate`: Befund-Datum
    - `Doctor`: Befund-Arzt oder -Ärztin

- **_DataStream_**

  - `SensorName`: Der Sensor, der den Datenstrom erzeugt hat.
  - `Values`: Eine Zeichenkette, die alle (Mess-)Werte - durch `;` getrennt - enthält.
    - Beispiel: `0;-0.1;0.2` entspricht `[0, -0.1, 0.2]`

## UnitTests

Um Folgen von Gleitkommazahlen (`List<decimal>`) möglichst flexibel aus einem `string` parsen oder in einen `string` serialisieren zu können, wurden _Extension Methods_ in `Core/Extenstions` sowie **UnitTests** vorbereitet.

Implementieren Sie diese _Extension Methods_, um sie später im Import und in den Anwendungen nutzen zu können.

> **Hinweise**
>
> - Die `string`-Funktion `Split(params char[])` bietet die Möglichkeit, mehrere alternative Trennzeichen zu definieren.
> - Zur Vereinfachung soll durchgehend der `'.'` als Dezimaltrennung für Gleitkommazahlen verwendet werden -> `CultureInfo.InvariantCulture`.

## CSV-Import

Ein Diagnosegerät - z.B. ein EKG Gerät - stellt seine Untersuchungsdaten in Dateien bereit. Diese Dateien sind für die `ImportConsoleApp` im Ordner `ImportData/Examinations` vorbereitet und sind alle einzulesen.

### Parsen der `csv`-Dateien

Die Datei einer Untersuchung ist nach dem Schema `<Sozialversicherungsnummer>_<ddMMyyyy-HHmm>.csv` benannt. Damit ist jede Datei

- genau einem `Patient` über deren `SSID` und
- einem `ExaminationDate` zugeordnet.

Die `DataStreams`, also die aufgezeichneten Sensordaten, sind im Datei-Inhalt auf zwei Spalten aufgeteilt:

- `SensorName` in der 1. Spalte
- `Values` in der 2. Spalte enthält einen oder mehrere Sensorwerte (mit `,` oder Leerzeichen `' '` getrennte Gleitkommazahlen mit `.` als Dezimal-Trennzeichen)

> **Hinweise**
>
> - Zu einem Sensor kann es nicht nur in einer Zeile mehrere Werte geben, sondern es kann mehrere Zeilen dafür geben.
> - Sie müssen daher die eingelesenen Daten nach dem `SensorName` gruppieren und alle Werte pro Sensor zusammenfügen (`SelectMany`)

**Beispiel 1**

```
SensorName;Values
Left;0 0 0 0.1 0.2 0.25
```

_Ergebnis_:

- Ein Datenstrom mit dem Namen `Left` und den 6 Werten `[0, 0, 0, 0.1, 0.2, 0.25]`

**Beispiel 2**

```
SensorName;Values
Left;0,0,0,0.1,0.2,0,0.25,0.3,0.4,0.3,0.1,0
Right;0
Right;0.2
Right;0.4
Right;0.3
Right;0.1
Right;0
```

_Ergebnis_

- Ein Datenstrom `Left` mit 11 Werten
- Ein Datenstrom `Right` mit 6 Werten

### `Examination` in Datenbank importieren

Berücksichtigen Sie beim Import einer `Examination` in die Datenbank:

- `Patient`: Über die im Dateinamen angegebene SV-Nummer wird ein `Patient` in der Datenbank gesucht. Kann dieser nicht gefunden werden, wird ein neuer Patient angelegt.

- `ExaminationDate`: Der Formatstring **yyyyMMdd-HHmm** kann mithilfe der Funktion `DateTime.ParseExact` und `CultureInfo.InvariantCulture` verwendet werden, um das `ExaminationDate` zu erstellen.

### Importieren `Doctors.csv`

Zur Vorbereitung der Befunderfassung sind 100 Ärztinnen und Ärzte aus der CSV-Datei `Doctors.csv` einzulesen und in die Datenbank zu speichern.

### Erwartete Konsolenausgabe

```
Import Examinations, Patients and Doctors
Deleting database ...
Recreating and migrating database ...
 - created Examination for 1230290204 on 30.03.2025 20:49:00 with 2 data streams
 - created Examination for 1231240225 on 01.04.2025 10:49:00 with 1 data streams
 - created Examination for 1231240225 on 01.04.2025 11:49:00 with 2 data streams
 - created Examination for 4320111111 on 30.03.2025 21:49:00 with 2 data streams
 - created Examination for 4320111111 on 31.03.2025 20:17:00 with 3 data streams
 - created Examination for 4328240225 on 30.03.2025 22:49:00 with 1 data streams
 100 doctors stored in DB
 6 examinations stored in DB
 4 patients stored in DB
Done. Press a key to exit ...
```

## DesktopApp (WPF/Avalonia)

Die Verwaltung der Patientendaten und der Untersuchungen soll in einer Desktop-Anwendung umgesetzt werden.

### Übersicht aller Patient:innen

**Checkbox-Filter**

- Die Hauptseite kann entweder alle Patient:innen anzeigen,
- oder mit **Nur Patient:innen ohne Namen** nur die, die entweder keinen Vornamen oder keinen Nachnamen zugeordnet haben.
- Dieser Filter wirkt erst beim Click auf den **Filtern**-Button.

<img src="./img/desktop-main-01.jpg">

**Anzeige der Daten**

- Die Anzahl der Untersuchungen je Patient:in ist in der Datenbank zu ermitteln.
- Die Spalte _Letzte Untersuchung_ enthält das Datum der spätesten (=neuesten) Untersuchung.

<table>
<tr>
<td><img src="./img/desktop-main-02-patient-selected.jpg"></td>
<td><img src="./img/desktop-main-03-name-edited.jpg"></td>
</tr>
</table>

**Buttons**

- Ist kein/e Patient:in ausgewählt, ist nur der **Import**-Button aktiv. Dieser öffnet einen `FileDialog` zur Auswahl einer Untersuchungsdatei, die zu importieren ist.
- Ist ein/e Patient:in ausgewählt, so können `Vorname` und `Nachname` in den Textfeldern eingegeben werden.
- Erst nach Änderungen in den Textfeldern wird der **Ändern**-Button aktiv, der die neuen Patientendaten in der Datenbank speichert.
- Bei einer Auswahl kann schließlich der **Untersuchungsdetails**-Button ausgeführt werden, der einen modalen Dialog öffnet.

> **Hinweis**
>
> - Die Datei `ImportData\Desktop\1230290204_20250409-0741.csv` enthält eine neue Untersuchung für die Person mit der SV-Nummer `1230290204` vom 9. April 2025 und kann zum Testen verwendet werden.

### Vorschau Untersuchungen

Der Dialog dient zur Kontrolle, ob die Daten vom Fremdsystem korrekt übernommen wurden.

- Im oberen Bereich werden die Patientendaten (nur lesend) angezeigt.
- Eine Liste (DataGrid) enthält alle Untersuchungen dieses Patienten.
- Bei einer korrekten Selektion einer Untersuchung im DataGrid werden alle `DataStreams` der Untersuchung im unteren Teil des Dialogs angezeigt.
- Der Button **Close** schließt den Dialog - er ist immer aktiv.

**Beispiele**

<table>
<tr>
<td><img src="./img/desktop-details-02.jpg"></td>
<td><img src="./img/desktop-details-01.jpg"></td>
</tr>
</table>

> **Hinweise**:
>
> - Beim Öffnen des Dialog werden die Daten der `Examination` von der Datenbank geladen (inklusive der `DataStreams`).
> - Die `DataStreams` werden mit einem `UserControl` zu zeichnen, das in der Vorlage vorbereitet ist. Sind mehrere Streams enthalten, müssen diese in der Höhe versetzt (untereinander) gezeichnet werden.

## WebApi

Für der Versorgung des Angular Frontends sind folgende 3 Endpoints vorzubereiten:

### GET all examinations

```
GET {{baseUrl}}/examinations
```

- Mit dem optionalen Query-Parameter `?withoutFindingsOnly=true` kann die Menge der gelieferten Untersuchungen auf diejenigen, für die noch kein Befund existiert, eingeschränkt werden.

**Beispiel-Response**

```json
[
  {
    "id": 1,
    "doctorId": null,
    "ssid": "1230290204",
    "firstName": "Sabine",
    "lastName": "Muster",
    "examinationDate": "2025-03-30T20:49:00",
    "findingsDate": null,
    "findings": null
  },
  {
    "id": 4,
    "doctorId": null,
    "ssid": "4320111111",
    "firstName": null,
    "lastName": null,
    "examinationDate": "2025-03-30T21:49:00",
    "findingsDate": null,
    "findings": null
  },
  ...
]
```

### GET Examination Details

```
GET {{baseUrl}}/examinations/1
```

- Dieser Endpoint liefert neben den Untersuchungsdaten auch die einzelnen Datenströme für eine konkrete Untersuchung mit.
- Zur Erleichterung für das Angular Frontend werden die Ausdehnungen der Datenströme vorberechnet:
  - `top` und `bottom` geben den höchsten und den niedrigsten Sensorwert an
  - `width` die Anzahl der Sensorwerte pro Datenstrom
  - `height` den Unterschied zwischen dem höchsten und dem niedrigsten Sensorwert.

**Beispiel-Response**

```json
{
  "id": 1,
  "doctorId": null,
  "examinationDate": "2025-03-30T20:49:00",
  "findingsDate": null,
  "findings": null,
  "ssid": "1230290204",
  "firstName": "Sabine",
  "lastName": "Muster",
  "dataStreams": [
    {
      "id": 1,
      "name": "Left",
      "values": [0, 0, 0, 0.1, 0.2, 0, 0.25, 0.3, 0.4, 0.3, 0.1, 0],
      "top": 0.4,
      "bottom": 0,
      "width": 12,
      "height": 0.4
    },
    {
      "id": 2,
      "name": "Right",
      "values": [0, 0.2, 0.4, 0.3, 0.1, 0],
      "top": 0.4,
      "bottom": 0,
      "width": 6,
      "height": 0.4
    }
  ]
}
```

### PATCH Medical Findings

- Ein `Doctor` erfasst einen Befundtext `MedicalFindings`, dieser wird über den PATCH-Request vom Backend in der Datenbank gespeichert.
- Das `MedicalFindingsDate` wird im Backend aus dem aktuellen Zeitstempel erfasst.

```
PATCH {{baseUrl}}/examinations/1

{
  "id": 1,
  "findings": "Deutliche Tachykardie",
  "doctorId": 5
}
```

## Angular WebUi

### Übersicht Untersuchungen

<img src="./img/webui-overview.jpg">

- Die Seite zeigt standardmäßig nur die noch zu begutachtenden Untersuchungen (ohne Befund) an - siehe Query-Parameter `withoutFindingsOnly` im **WebApi**-Request.
- Mit der Checkbox **Alle anzeigen** werden alle - auch die bereits abgeschlossenen Untersuchungen - angezeigt.
- Beim Ändern der Checkbox sind die Daten vom WebAPI neu zu laden!
- Sortieren Sie die List nach dem Untersuchungsdatum (aufsteigend, älteste zuerst).
- Mit dem Button **Befund erfassen** (noch keine Befundung) bzw. **Befund ändern** (es existiert bereits ein Befund) wird auf die Seite zur Eingabe des Befunds gewechselt.

### Befund erfassen

Wegen der großen Datenmenge (manche Messwertreihen haben einige tausend Werte) dauert das Laden einige Zeit. Währenddessen ist ein **Border spinner** anzuzeigen (siehe Vorlage).

Konnten die Daten geladen werden wird die Seite wie folgt angezeigt:

<img src="./img/webui-enter-findings.jpg">

- Im oberen Bereich der Seite werden die Daten der Untersuchung angeführt.
- Im mittleren Teil werden (alle) Datenstreams gezeichnet.  
  Verwenden Sie dafür die vorbereitete Komponente `examination-data-stream` und _Component Input Binding_, um jeweils einen `DataStream` in die Komponente zu binden.
- Unten gibt der Arzt oder die Ärztin den Befund (= _Medical findings_) in einer `<textarea>` ein, erst dann kann der **Speichern**-Button ausgeführt werden.

> **Hinweis**
>
> - Statt des Erfassens von `Doctor` in einer Select-Box kann eine beliebige Zahl zwischen 1 und 100 als `doctorId` für den Patch-Request verwendet werden.

# Viel Erfolg 👍
