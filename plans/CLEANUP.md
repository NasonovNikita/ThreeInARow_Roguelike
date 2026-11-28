# Clean-up plan — ThreeInARow_Roguelike

Source: clean-code review of `Assets/Scripts` (4 parallel passes + Pro verification + manual
re-check), 2026-11-28. Rule numbers refer to the coding rules in the global `AGENTS.md` (R2 =
no unnecessary abstractions, R3 = traceable call graph, R4 = don't copy bad patterns, R5 =
comments/constants/layout, R6 = smallest diff, R7 = reuse, R8 = no speculative code, R9 =
explicit over hidden, R10 = single source of truth, R12 = tests).

## How to use this plan

Humans: point an agent at one task ID, e.g.

- "Read `plans/CLEANUP.md`, do T1.1 and T1.2, then report."
- "Continue `plans/CLEANUP.md` from T1.3."
- "Do Phase 2 of `plans/CLEANUP.md`."

Agents:

1. Read this whole file before editing. Do **not** re-review the codebase; the findings were
   already verified.
2. Do **one task per commit**. Do not mix phases.
3. `[verified]` = confirmed against the code; `[verify]` = quick check before editing.
4. After each phase: compile the project (Unity CLI / editor) and report. There are **no tests
   for game code** (R12), so compilation plus the acceptance criteria below are the gate.
5. Follow `AGENTS.md`: smallest diff, no drive-by refactors, no new dependencies, no new
   abstractions unless a task explicitly asks for one.
6. If a task turns out to need a design decision (Phase 3), stop and ask the user first.

## Progress (2026-11-28)

- **Phase 0** — baseline compile was green; re-verified after every phase below.
- **Phase 1 (T1.1–T1.5)** — done. `Plot` now populates its actions before the first redraw;
  grid indexing follows the `Box[y, x]` convention; the 4-spell warning callback can abort so
  no free spell is granted; `MoveCounter` has idempotent `Init` + `UnInit`, `Reset`, and
  `PanicButton` reuses its counter; reflected damage has a re-entrancy guard.
- **Phase 2 (T2.1–T2.8)** — done. Dead classes/fields/methods and commented-out blocks removed.
  `Core.SceneManager` and `LocalizedStringsKeysContainer` were still attached in
  `Settings.unity` / `MainMenu.unity`, so those components (and the empty `LocalizedStrings`
  object) were removed from the scenes too; `ModInfo`/`ArgInfo` and `ProcessHolder` had no
  references at all.
- **Phase 3 (T3.1–T3.6)** — done for the agreed subset, by user decision:
  - **T3.1 done** — `Player.MaxSpells` is the single cap used by `Good`, `TreasureBox`,
    `SpellReplacingWindow`, `SpellsContainer`.
  - **T3.3 done (minimum)** — the 10 unguarded scene singletons now guard against duplicates and
    clear `Instance` on destroy; the three public mutable `Instance` fields are now
    `{ get; private set; }`. Event-teardown work for statuses/cells beyond `MoveCounter` is
    still open (see "Related event-lifecycle work" in T3.3).
  - **T3.5 done** — `Spell`, `Picker`, `Deal`, `SpellsContainer` use the existing `Instance`
    instead of `FindAnyObjectByType`. Note: `Spell.BattleFlowManager` is now a lazy property
    (`=> BattleFlowManager.Instance`), not a cached field, because `Spell.Init` runs inside the
    `Awake` cycle where `Instance` may still be null. `Picker` subscribes in `Start` for the
    same reason.
  - **T3.6 done** — `GlobalsReference` (reflection over `Globals`) is deleted together with its
    custom inspector; `ConnectedSlider` now switches on a typed `Setting` enum. `Slider.prefab`
    and the two `Settings.unity` overrides were migrated (`volume` -> `0`, `difficulty` -> `1`).
  - **T3.2 and T3.4 deliberately skipped** — user chose not to refactor the combat damage /
    shield copies and not to rename magic numbers without design intent.
- **Phase 4** — partially done: unused `Battery.count` field, unused `Grid` pool field,
  `LongScythe` menu name, `MapHeal` redundant cast, `PointerTracker.TmeBeforeAct` typo, and the
  shipped TODO/uncertainty comments are fixed. **Still open:** hardcoded UI strings
  (`"Sorry, we are out"`, `"got"`) need new Knot keys plus translations, so that item needs a
  content decision; the optional grid/spell-cap test waits on T3.1.

Note: the repo stores `.cs` and scene files as UTF-8 with LF endings. Some checkouts have CRLF
in the working tree; convert to LF before editing or the diff becomes whole-file.

## Known follow-ups found during implementation (not fixed)

- **`BattleFlowManager.OnDestroy` calls `BattleEnd()`** (pre-existing). Leaving a battle scene
  without win/lose therefore fires `OnBattleEnd`: `Battle/SceneManager` runs `ChangeGridSize(-2)`
  and `Deal.CheckAndAddMod` grants permanent damage for an abandoned battle, and the order
  relative to `Player.OnDestroy → Save()` is undefined. Candidate fix: only fire `OnBattleEnd`
  while the battle is still active / skip it on teardown. Needs a design decision.
- **Event teardown for statuses and cells** other than `MoveCounter` (see T3.3) — e.g.
  `Hourglass`, `PassiveBomb`, `Deal`, `Irritation`, `Sharp`, `TurnCountLabel`,
  `ModIconController` subscribe to global events with no unsubscribe.
- `Logs/Editor.log` currently shows an unrelated `DirectoryNotFoundException` for the Rider
  editor plugin path; it is environment noise, not project code.

## Do NOT "fix" these (they were checked and are not bugs)

- **`BattleFlowManager.OnCycleEnd` accessed "statically"** (`Sharp.cs:36`, `Irritation.cs:40`).
  `Status.cs:18` defines `protected BattleFlowManager BattleFlowManager => BattleFlowManager.Instance;`
  so this compiles. No CS0120. Do not rename/change anything here unless doing T3.3.
- **Shop discount "corrupts a ScriptableObject"** (`Shop/SceneManager.cs:38`).
  `Tools.InstantiateAll` (called on the line above) clones every `Good`, and `ChooseGoods`
  returns a fresh list. Only a runtime clone is mutated; assets and saves are safe. Do not
  "fix" it. The remaining smell is covered by T3.4 (shared discount constant).
- **`Endurance` infinite shield loop** — refuted: `Shield.HiddenCanConcat` absorbs the added
  shield, so `OnModAdded` is not re-fired.
- **`Healing.MapCast` is dead** — it is not: `UI/MapHeal.cs:25` subscribes it. It is a
  duplicate cast path; treated under T3.4, not deleted.
- **`GridGenerator` transposition is not live today** — grids are always square because
  `Battle/SceneManager.cs:108-112` grows both axes. It is still a latent bug (T1.2).

---

## Phase 0 — Baseline (do first, 15 min)

- **T0.1** Compile the project and record the result. If it does not build, stop and report;
  no code task below is valid until the baseline is green.

## Phase 1 — Correctness (small, isolated, sequential)

### T1.1 — Plot null reference on load [verified]
- Where: `Assets/Scripts/Map/PlotRooms/Plot.cs:12,22`, `PlotView.cs:35`.
- Problem: `Plot.Start()` raises `OnChanged` while `CurrentActions` is still null; `PlotView`
  (subscribed in `Awake`) immediately reads `.Count`. `CurrentActions` is only assigned in
  `Choose()`, and it is a `List<Action>` so it cannot come from the inspector.
- Fix: initialize `CurrentActions` in `Start()` before invoking `OnChanged` (e.g. from
  `plot.actions` + `AllActions`), or defer the first `OnChanged`. Also decide what `Plot1`
  (returns `null` from both members) is supposed to be.
- Accept: opening a plot scene spawns buttons with no exception; `Plot1` either works or is
  removed with the user's approval.

### T1.2 — Grid indexing vs array declaration [verified, latent]
- Where: `Assets/Scripts/Battle/Grid/Grid.cs:57`, `GridGenerator.cs:146-167`.
- Problem: `Box = new Cell[sizeY, sizeX]` but every accessor indexes `Box[x, y]` with
  `x < sizeX`, `y < sizeY`. Correct only for square grids; any rectangular grid throws or
  silently transposes.
- Fix: make the declaration match the indexing convention used everywhere (`new Cell[sizeX, sizeY]`)
  or swap all indices; prefer fixing the declaration. Add a one-line comment stating the
  convention.
- Accept: `CellToShuffleWith` and `SetCell`/`RemoveCell` are correct for `sizeX != sizeY`;
  square-grid behaviour unchanged.

### T1.3 — Spell can be granted without paying [verified]
- Where: `Shop/Good.cs:36-40`, `UI/MessageWindows/SpellGettingWarningWindow.cs:22-27`,
  `SpellReplacingWindow.cs:31-35`.
- Problem: the confirm callback re-checks money and may `return`, but `Yes()` then opens
  `SpellReplacingWindow`, whose `ReplaceSpell` assigns the spell with no charge.
- Fix: validate and charge in exactly one place (recommended: inside `SpellReplacingWindow`
  before replacing, or have `Yes()` abort when the callback declined). Remove the duplicate
  check.
- Accept: no code path assigns `Player.Data.spells[...]` without deducting `price`.

### T1.4 — Event handlers accumulate [verified]
- Where: `Assets/Scripts/Battle/MoveCounter.cs:30-33`, `Battle/Grid/Cells/PanicButton.cs:45-46`;
  same shape in `Grid/Cells/MovingCells/MatchingCells/Hourglass.cs` and the statuses named in
  T3.3.
- Problem: `Init()` subscribes to the global cycle event and never unsubscribes.
  `PanicButton.OnPointerClick` creates a **new** `MoveCounter` per click, so each click leaves
  another live handler.
- Fix: add a teardown (`UnInit`/`OnDestroy`/`OnDisabled`) and call it from the owner's
  lifecycle; make `PanicButton` reset the existing counter instead of creating one.
- Accept: after N clicks only one handler per live counter exists; no growth across cycles.

### T1.5 — Reflected damage applied inside damage computation [verified]
- Where: `Assets/Scripts/Battle/Units/StatModifiers/Reflection.cs:22`.
- Problem: `Modify()` calls `target.TakeDamage(...)`, re-entering the modifier list (bounded by
  `Counter`, but order-dependent).
- Fix: queue reflected damage and apply it after `UseModList` completes, or guard against
  re-entry (e.g. a `_isApplyingReflection` flag).
- Accept: mutual `Reflection` on both units does not recurse beyond the counters; each source
  is applied once.

## Phase 2 — Dead code removal (mechanical, low risk)

Verify with a project-wide search before deleting; `[verified]` items already returned only
their own declaration.

- **T2.1** [verify] Delete `Assets/Scripts/Core/SceneManager.cs` — stub, commented-out code,
  name clashes with `UnityEngine.SceneManagement.SceneManager`.
- **T2.2** [verified] Delete `Assets/Scripts/Core/Singleton/LocalizedStringsKeysContainer.cs`
  (`[Obsolete]`, zero usages).
- **T2.3** [verified] Remove `Grid.InvokeSwitchCells()` (`Grid.cs:83`) and
  `Grid.SetCellInvoked(...)` (`Grid.cs:103`) — no call sites.
- **T2.4** [verified] Remove `Tools.Json` (`Tools.cs:229-250`) — no external callers, and
  `ListToJson` emits invalid JSON. Keep the parser only if something in `GameSave` uses it.
- **T2.5** [verified] Remove `ToolSet.cs` — `Use()` throws `NotImplementedException`, and no
  prefab/asset references the type.
- **T2.6** [verify] Remove `Other/ProcessHolder.cs`; remove `DevTools/DeveloperConsole/ModInfo.cs`
  if nothing calls `new ModInfo(...)` / `new ArgInfo(...)`.
- **T2.7** [verified] Remove `Player.AddMove()` (`Player.cs:60`, no calls) and
  `BattleFlowManager.CyclesDone` (`BattleFlowManager.cs:47,162`, only self-increment).
- **T2.8** [verified] Delete commented-out code blocks: `Core/SceneManager.cs`,
  `MatchingCells/TemporaryStrength.cs:29-33`, and the "kept to possibly use" comment in
  `BattleFlowManager.cs:45-47`.
- Accept: project compiles; no references to removed symbols remain.

## Phase 3 — Consolidation (design work; ask the user before starting)

Each task is cross-cutting. Present a short options table, get approval, then implement.

### T3.1 — One source of truth for the spell-slot cap [verified]
- Duplicated in `Shop/Good.cs:28-42`, `UI/MessageWindows/SpellReplacingWindow.cs:19-23`,
  `Battle/UI/SpellsContainer.cs:18`, `Treasure/TreasureBox.cs:35-43`.
- The checks disagree (`> 4` throws in one place, `!= 4` throws in another). Introduce one
  named constant/helper and make all four call sites use it.

### T3.2 — Shared damage/shield application helper [verified]
- Damage-then-`InvokeOnMadeHit` is copy-pasted in `Attack.cs:18-26`, `HeavyAttack.cs:20-26`,
  `Battery.cs:34-42`; shield-granting in `PanicButton.cs:43`, `Shield.cs:20-22`,
  `TemporaryStrength.cs:25`. Extract only if at least two real call sites survive the change.

### T3.3 — One singleton convention [verified: 22 `Instance` statics]
- Three inconsistent styles today: guarded `DontDestroyOnLoad`, unguarded overwrite, and public
  mutable fields. Minimum: guard duplicates and clear `Instance` in `OnDestroy`; do not
  introduce a generic base unless the user asks.
- Related event-lifecycle work: `Hourglass.cs:14-15`, `PassiveBomb.cs:38`, `Deal.cs:43`,
  `Irritation.cs:40`, `Sharp.cs:36`, `TurnCountLabel`, `ModIconController`.

### T3.4 — Named constants for domain values [verified]
- `Battery.cs` `Size / 6`, `LightHouse.cs:86` `Size / 22`, `HUD.cs:36-39` `Move(-0.1f)`,
  `BattleFlowManager.cs:125` shuffle `100000`, `Shop/SceneManager.cs:15` `0.8f` (shared with
  `DiscountCoupon.sale`), `Burning.cs:13` `_dmg = 10`.
- Also fold in `Healing.MapCast` as a duplicate cast path (not dead code).

### T3.5 — Use existing singletons instead of parallel discovery [verified]
- Replace `FindAnyObjectByType<...>()` with the existing `Instance` in `Spell.cs:29`,
  `Deal.cs:43`, `SpellsContainer.cs:13`, `PickerManager.cs:21-24`.

### T3.6 — Remove reflection-based settings access [verify]
- `Other/GlobalsReference.cs:15,18` reads/writes `Globals` fields via `GetField(string)`.
  Replace with typed serialized references or events (R3/R9).

## Phase 4 — Hygiene (batch, parallelisable, low risk)

- Replace hardcoded UI strings with Knot keys: `"Sorry, we are out"` (`GoodBox.cs:26,32`),
  `"got"` (`TreasureBox.cs:51`).
- Remove shipped TODOs/uncertainty comments (`TreasureBox.cs:18`, `GameWin.cs:7-10`,
  `SmartCoroutine.cs:24-25`, `MovingCell.cs:77-80`, `RowlingCell.cs:24`).
- Delete unused serialized fields (`Battery.cs:17` `count`, `Grid.cs:4,23` pool leftovers).
- Fix naming/menu mismatches (`LongScythe.cs:6`), redundant casts (`MapHeal.cs:24`),
  misspellings (`PointerTracker.TmeBeforeAct`).
- Optional (R12): add a small EditMode test for the grid index convention and the spell-cap
  helper once T1.2/T3.1 exist.

## Suggested agent routing

- Phase 0, 1, 2: implementation agent (Flash).
- Phase 3: planning + user approval, then implementation; final review by a Pro reviewer.
- Phase 4: any cheap agent; review only the diff.
- Before declaring any phase complete: run a review pass (`reviewer-final`) on the diff.
