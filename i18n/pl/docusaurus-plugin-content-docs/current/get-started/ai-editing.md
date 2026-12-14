---
title: Edycja z agentami AI
description: Skonfiguruj agenta AI do kodowania i edytuj projekt Beutl za pomocą języka naturalnego
sidebar_position: 8
---

**Agenci AI do kodowania**, tacy jak Claude Code i Codex, mogą edytować projekty Beutl bezpośrednio. Opisz zwykłym językiem, czego chcesz — na przykład „spraw, by tytuł płynnie się pojawiał” albo „dodaj winietę do każdego ujęcia” — a agent zastosuje te zmiany w otwartym projekcie. Zmiany pojawiają się **na żywo w podglądzie i na osi czasu**, a każda edycja jest zapisywana w historii cofania, więc w każdej chwili możesz cokolwiek cofnąć.

## Wymagania wstępne {/* #prerequisites */}

- Agent AI do kodowania zainstalowany na komputerze (taki jak [Claude Code](https://code.claude.com/docs/) lub Codex). Aby rozmawiać z nim na karcie Agent w Beutl zamiast w terminalu, dodaj go jako [dostawcę](../advanced/ai-agents.md#providers).
- Projekt Beutl. Jeśli jeszcze go nie masz, zobacz [Tworzenie projektu](./create-project.md).

## 1. Zainstaluj integrację {/* #1-install-the-integration */}

1. Otwórz **Ustawienia → Agenci AI**.
2. Wybierz swojego **Agenta** (obsługiwani są między innymi Claude Code, Codex, Cursor i Gemini CLI).
3. Wybierz **Zakres instalacji**:
   - **Projekt**: Instaluje w folderze jednego projektu — idealne do wypróbowania.
   - **Globalny (profil użytkownika)**: Udostępnia integrację we wszystkich folderach.
4. Pozostaw zaznaczone **Składniki** (Umiejętności, Podagenci, Serwer MCP) i kliknij **Zainstaluj**.

Instalacja dodaje instrukcje edycji w Beutl i automatycznie rejestruje ustawienia połączenia MCP agenta (przez zapis plików konfiguracyjnych lub uruchomienie polecenia rejestracji agenta). Jeśli automatyczna rejestracja jest niedostępna lub się nie powiedzie, postępuj zgodnie z instrukcjami ręcznymi wyświetlonymi na stronie.

Jeśli aktualizujesz z wersji preview.8, zainstaluj integrację ponownie. Poprzednie połączenie `beutl-live` i token zostały zastąpione jednym serwerem `beutl-agent`. Beutl automatycznie tworzy kopie zapasowe zmodyfikowanych plików umiejętności i podagentów przed ich nadpisaniem.

## 2. Edytuj za pomocą agenta {/* #2-edit-with-the-agent */}

1. Otwórz projekt w Beutl.
2. Uruchom agenta w folderze projektu (wbudowana [karta Terminal](../reference/tool-tabs/terminal.md) otwiera się automatycznie w folderze projektu — dla Claude Code uruchom `claude`).
3. Opisz edycje, które chcesz wykonać, na przykład:

```text
Add a dark blue background and a title that fades in over the first second.
```

Agent wywołuje narzędzia `list_instances` i `list_scenes` serwera `beutl-agent`, aby wykryć uruchomione instancje Beutl i ich sceny, a następnie przekazuje wybrane `instanceId` i `sceneId` przy każdym wywołaniu edycji. Jeśli masz otwartych wiele projektów lub scen, powiedz agentowi, którą edytować. Zmiany aktualizują się w czasie rzeczywistym w podglądzie i na osi czasu.

:::tip
Włącz **Śledź edycje MCP na żywo (eksperymentalne)** w **Ustawienia → Agenci AI**, aby automatycznie podążać za edycjami agenta w aktywnej scenie, głowicy odtwarzania i edytorze właściwości. Jeśli agent pominie `instanceId`, edycja zostanie wykonana bez interfejsu na plikach projektu, zamiast modyfikować uruchomiony edytor.
:::

## 3. Sprawdź wynik {/* #3-review-the-result */}

- Każda edycja agenta jest zapisywana w **historii cofania** — naciśnij `Ctrl + Z` (`Cmd + Z` w macOS), aby cofnąć niechciane zmiany.
- Choć agenci potrafią renderować klatki i storyboardy, aby sprawdzić swoją pracę, zawsze odtwórz scenę samodzielnie przed [eksportem](./encode.md).

## Dowiedz się więcej {/* #learn-more */}

- [Edycja z agentami AI (zaawansowane)](../advanced/ai-agents.md) — szczegóły połączenia, automatyzacja bez interfejsu i pełna dokumentacja narzędzi.

## Powiązane dokumenty {/* #related-documents */}

- [Wbudowany obszar roboczy AI](../reference/tool-tabs/ai-workspace.md)

## Źródło {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
