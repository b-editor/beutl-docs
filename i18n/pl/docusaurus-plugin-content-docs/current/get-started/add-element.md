---
title: Dodawanie elementów
description: >-
  Jak dodawać do sceny w Beutl wideo, obrazy, tekst i inne elementy
sidebar_position: 4
---

Do projektu lub sceny w Beutl można dodawać elementy na trzy sposoby.

![Kategorie Biblioteki używane do dodawania obiektów](../reference/tool-tabs/_images/library.png)

## Sposób 1 {/* #method-1 */}

- Przeciągnij żądany typ obiektu z Biblioteki i upuść go w docelowym miejscu na osi czasu.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-drag-and-drop.mp4" />

## Sposób 2 {/* #method-2 */}

- Kliknij prawym przyciskiem myszy wybrane miejsce na osi czasu.
- Wybierz **Dodaj element**.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-right-click.mp4" />

Zostanie utworzony pusty element, więc później musisz przeciągnąć do niego z Biblioteki obiekt rysowalny (taki jak wideo, obraz lub tekst).

## Sposób 3 {/* #method-3 */}

- Przeciągnij plik wideo, dźwiękowy lub obrazu bezpośrednio na wybrane miejsce na osi czasu i upuść go.
- Pliki SVG są dodawane jako obrazy wektorowe, które pozostają ostre w każdej skali.
- Upuszczenie wielu plików naraz układa je kolejno od miejsca upuszczenia, a pliki zawierające tylko dźwięk trafiają na osobną warstwę.
- Pliki napisów (SRT, WebVTT lub ASS/SSA) są importowane jako jeden element tekstowy na każdy napis. Zobacz [Pliki napisów](../reference/tool-tabs/timeline.md#subtitle-files).
- Aby wybrać pliki w oknie dialogowym, wybierz **Plik → Importuj multimedia…**, gdy scena jest otwarta. Zaimportowane pliki są umieszczane w miejscu głowicy odtwarzania, tak samo jak po przeciągnięciu.

<video controls muted playsInline title="" src="_images/4.add-element/file-drag-and-drop.mp4" />
