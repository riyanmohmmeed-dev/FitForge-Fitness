# FitForge — Workout page UI & symbol proposal

**Review this before we implement.** No code or assets have been changed yet.

---

## 1. What’s wrong today

| Area | Current state | Issue |
|------|----------------|--------|
| **Body-part icons** (`_BodyPartIcon.cshtml`) | Small 24×24 SVGs: rectangles, ellipses, simple paths | Don’t read as chest, back, legs, etc. Look like placeholder clip art. |
| **Workout “Choose your focus” grid** | Cards with icon + label | Icons are the main visual; because they’re weak, the whole section feels low quality. |
| **Exercise cards** | Number + name + one line of meta (equipment · difficulty · sets) | Functional but plain; no clear hierarchy or “premium” feel. |
| **Overall vibe** | Dark theme + green accent is good | Workout page doesn’t feel as polished as the TAXO-style reference (refined dark UI, strong typography, subtle depth). |

---

## 2. UI direction (inspired by your reference)

- **Keep:** FitForge dark theme (`#0a0a0b`, `#111113`), green accent (`#22c55e`), Syne + DM Sans.
- **Add / refine:**
  - **Depth:** Slightly stronger card separation (soft glow or gradient edge on key cards) so the page doesn’t feel flat.
  - **Typography:** Clear hierarchy — one strong hero line, short subline; section titles that feel intentional, not generic.
  - **Spacing & rhythm:** More consistent vertical rhythm and padding so the workout page feels like one layout system, not stacked blocks.
  - **No full redesign of the app:** Only the Workouts page and its shared parts (body icons, exercise list) get this treatment so the rest of FitForge stays consistent.

So: **same FitForge identity, but workout page brought up to a “premium” level** (TAXO-like polish: clear, confident, minimal clutter).

---

## 3. Symbol / icon strategy

### Option A — Use a known icon set (recommended)

- **Library:** **Lucide** (or Heroicons) for **non–body-part** UI (e.g. dumbbell, activity, filter).
- **Body parts:** Use **one style** of icon per muscle group, from a single source so they feel consistent:
  - **Source:** SVG Repo / Noun Project–style **outline or line** icons for: Chest, Back, Legs, Shoulders, Arms, Core.
  - **Format:** Inline SVG in `_BodyPartIcon.cshtml`, same viewBox and stroke/fill rules so we can color them with CSS (`currentColor` / `var(--accent)`).
- **Size:** Slightly larger in the “Choose your focus” cards (e.g. 48px) so they read clearly; keep them scalable (SVG).

**Why this:** Recognizable, professional, and easy to maintain. We avoid mixing random clip-art styles.

### Option B — Custom “body silhouette” only

- Replace the 6 separate body-part icons with **one front + one back body silhouette** (like your existing `_MuscleMap` idea but refined).
- In “Choose your focus” we could use **two small figures** (front/back) and **highlight one region** per card (e.g. chest area lit, rest muted).
- **Pros:** Very unique, on-brand. **Cons:** More design and implementation work; might be heavier for a simple “pick one of 6” grid.

**Recommendation:** Start with **Option A** (consistent third-party body-part icons + Lucide for the rest). We can later add Option B as an alternate “muscle map” view if you want.

### Suggested icon mapping (Option A)

| Body part | Icon idea | Source type |
|-----------|-----------|-------------|
| Chest | Pectoral / chest outline or simple torso front | SVG Repo / Noun Project “chest muscles” |
| Back | Back outline / shoulder blades | Same family |
| Legs | Legs or lower body outline | Same family |
| Shoulders | Shoulder / delt outline | Same family |
| Arms | Arm / bicep outline | Same family |
| Core | Abs / core outline | Same family |

All: **single weight, outline style**, so they look like one set. We’ll pick concrete SVGs when we implement and paste them into `_BodyPartIcon.cshtml` with the same viewBox convention.

---

## 4. Workout page layout changes (concrete)

1. **Hero**
   - One clear headline (e.g. “Workouts” or “Choose your focus”).
   - One short subline (e.g. “Pick a muscle group, filter by equipment, get your plan.”).
   - Optional: very subtle gradient or glow behind the hero text (no heavy animation).

2. **“Choose your focus”**
   - **Body-part cards:** Larger tap targets, more padding, icon at **48px** (or 44px), label below. Optional: soft border or glow on hover/active.
   - **Icons:** Replace current `_BodyPartIcon` SVGs with the new set (Option A). Same markup, new paths.

3. **Equipment**
   - Keep pills; align spacing and border-radius with the rest of the page. Optional: use a Lucide “filter” or “dumbbell” icon next to the section title.

4. **Exercise list**
   - **Cards:** Clear hierarchy: exercise name (primary), then equipment · difficulty · sets (secondary, muted).
   - Optional: small Lucide icon (e.g. dumbbell or list) on the left or number in a circle.
   - Enough padding and contrast so each row is easy to scan.

5. **AI block**
   - Keep as is; only ensure padding and typography match the new spacing/rhythm.

---

## 5. What we will not do (yet)

- No new pages or new features.
- No change to Dashboard, Nutrition, Shop, Account.
- No new dependencies beyond inlined SVGs (no npm icon package if we inline Lucide SVGs where needed).

---

## 6. Next step

- **You:** Confirm you’re good with:
  - **UI direction** (section 2),
  - **Option A for symbols** (section 3),
  - **Workout layout changes** (section 4).
- **Then we:** Update `_BodyPartIcon.cshtml` with the new body-part SVGs, tweak Workouts/Index and `site.css` for the workout page only, and optionally add a couple of Lucide-style SVGs (e.g. dumbbell) where it helps. After that we can push the project when you’re happy with it.

If you want Option B (body silhouette) instead of or in addition to Option A, say so and we’ll adjust the plan before touching code.
