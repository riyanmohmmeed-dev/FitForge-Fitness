# FitForge UI Research: Webflow & Framer–Level Quality

Research summary and actionable recommendations to bring FitForge’s UI to the same level of polish as sites built with Webflow and Framer. Use this when you’re ready to implement UI upgrades.

---

## 1. How Webflow & Framer Achieve Their Look

### Webflow
- **Design system first:** Shared tokens (colors, spacing, type), reusable components (atomic → molecular → sections), and clear patterns. Edits to a component propagate everywhere with optional overrides.
- **Granular control:** CSS-like styling panel for precise typography, spacing, and layout. Clean exported code and performance focus.
- **Interactions:** GSAP-powered timelines for scroll and hover; CSS transitions for simple states. Motion is purposeful (feedback, focus, flow), not decorative.

### Framer
- **Designer-first:** Figma-like canvas and layout tools; design and hierarchy are primary.
- **Motion built in:** Scroll-triggered and scroll-linked animations (fade/slide on viewport, parallax, progress). Micro-interactions and transitions are part of the default workflow.
- **Fast iteration:** Components + interactions + (optionally) AI; good for MVPs that still look premium.

### Shared principles
- **Consistency** via design tokens and component libraries.
- **Purposeful motion** (hover, scroll-in, feedback) and **refined polish** (shadows, borders, typography).
- **Responsive, accessible** foundations (breakpoints, reduced motion, contrast).

---

## 2. Design Tokens (Concrete Values)

### Spacing (8pt grid)
Use a scale based on 8px (4px for tight spots). Expose as CSS variables so all padding/margins/gaps use the same rhythm.

```css
/* Recommended spacing scale (add to :root) */
--space-0: 0;
--space-1: 4px;   /* half-step, tight */
--space-2: 8px;
--space-3: 12px;
--space-4: 16px;
--space-5: 24px;
--space-6: 32px;
--space-7: 40px;
--space-8: 48px;
--space-9: 56px;
--space-10: 64px;
--space-11: 80px;
--space-12: 96px;
```

**Usage:** Replace ad-hoc `1.5rem`, `2rem`, `padding: 1rem` with `var(--space-4)`, `var(--space-6)`, etc. Carbon, Graphite, and Material use similar scales.

### Typography scale
Define 5–7 steps and assign roles (display, h1–h3, body, small, caption). Keep a limited font palette (e.g. Syne + DM Sans).

```css
/* Example type scale (rem) */
--text-xs: 0.75rem;    /* 12px - captions */
--text-sm: 0.875rem;  /* 14px - secondary */
--text-base: 1rem;     /* 16px - body */
--text-lg: 1.125rem;   /* 18px - card titles */
--text-xl: 1.25rem;    /* 20px - section titles */
--text-2xl: 1.5rem;   /* 24px */
--text-3xl: 2rem;     /* 32px - hero sub */
--text-display: clamp(2.5rem, 6vw, 4rem); /* hero */
```

Use these in `.ff-card-title`, `.ff-muted`, body, and headings so hierarchy is consistent site-wide.

### Shadow scale (dark theme)
On dark backgrounds, heavy drop shadows disappear. Use **layered surfaces, subtle glows, and soft highlights** instead of one big shadow.

```css
/* Elevation / depth (dark theme) */
--shadow-sm: 0 1px 2px rgba(0, 0, 0, 0.3);
--shadow-md: 0 4px 12px rgba(0, 0, 0, 0.35);
--shadow-lg: 0 8px 24px rgba(0, 0, 0, 0.4);
--shadow-glow: 0 0 20px var(--accent-glow);  /* accent only */
```

Material Dark and premium dark UIs avoid pure black (#000); use stepped grays (#0a0a0b, #111113, #18181b) and subtle borders/overlays for depth.

### Radius scale
Keep radii consistent per component type.

```css
--radius-sm: 8px;
--radius-md: 12px;
--radius-lg: 16px;
--radius-xl: 20px;
--radius-full: 9999px;
```

---

## 3. Dark Theme Best Practices (Premium Feel)

- **Avoid pure black:** Use dark grays (#0a0a0b, #111113) for backgrounds; slightly lighter for surfaces (#18181b) so layers read clearly. FitForge already does this.
- **Contrast:** Primary text high contrast; secondary/muted ≥ AA where possible. Don’t over-saturate accents on dark—slightly toned green reads more premium.
- **Depth:** Prefer surface layers + subtle borders + soft glow over heavy drop shadows. Your `--bg-card`, `--border`, and `--accent-glow` align with this.
- **Typography:** Prefer medium weight and readable x-height; avoid very thin strokes in dark mode.
- **Tokens:** Keep color roles (bg-primary, bg-card, text-primary, border, accent) so a future light mode or theme toggle only swaps token values.

---

## 4. Motion & Interactions

### Hover / focus (CSS only)
You already use `transition` on cards and buttons. Ensure all interactive elements have a visible focus state (e.g. `outline` or `box-shadow` with `--accent`) for keyboard users.

### Scroll-in animations (CSS + minimal JS)
Pure CSS cannot detect viewport. Use **Intersection Observer** to add a class when an element enters view, then animate with CSS.

**Pattern:**
- **CSS:** e.g. `.ff-scroll-reveal { opacity: 0; transform: translateY(20px); transition: opacity 0.6s, transform 0.6s; }` and `.ff-scroll-reveal.is-visible { opacity: 1; transform: translateY(0); }`.
- **JS:** One observer, `threshold` (e.g. 0.1–0.25), add `.is-visible` when `entry.isIntersecting`. Optionally unobserve after first trigger so animation runs once.

Apply to hero, pricing cards, and “Why FitForge” section for a Webflow/Framer-style reveal.

### Reduced motion (accessibility)
Respect `prefers-reduced-motion: reduce` so users who need less motion aren’t overwhelmed.

```css
@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after {
    animation-duration: 0.01ms !important;
    animation-iteration-count: 1 !important;
    transition-duration: 0.01ms !important;
  }
}
```

You can instead target only decorative classes (e.g. `.ff-scroll-reveal`) and leave essential UI transitions (e.g. focus) slightly longer if needed.

---

## 5. Fitness / Landing Page Conventions

- **Hero:** One clear value prop + bold headline + single primary CTA above the fold. FitForge’s “Forge your best body” + “Start free” fits; keep hero copy and CTA prominent.
- **Social proof & features:** Near hero or just below (testimonials, key benefits, trial terms). Your “Why FitForge” cards are good; consider adding a short testimonial or trust line later.
- **CTA clarity:** One main conversion goal per section. Trial/pricing terms (e.g. “Free forever”, “Upgrade when ready”) build trust.
- **Mobile-first:** Fast load and responsive layout; spacing and touch targets (min 44px) matter for conversion.

---

## 6. FitForge Gap Analysis (Current vs. Recommended)

| Area | Current (site.css) | Recommendation |
|------|--------------------|-----------------|
| **Tokens** | Colors, 2 radii, 1 shadow, fonts | Add spacing scale (8pt), type scale, shadow scale, full radius scale; use everywhere. |
| **Typography** | .ff-display, .ff-hero, .ff-card-title, .ff-muted; some inline sizes | Define --text-* scale; replace magic numbers with tokens; consistent hierarchy. |
| **Spacing** | Mixed rem/px (1.5rem, 2rem, 1rem, 0.5rem) | Move to --space-*; apply to sections, cards, grids, gaps. |
| **Motion** | Good hover on cards/buttons; smooth scroll | Add scroll-reveal (Intersection Observer + CSS); add prefers-reduced-motion. |
| **Focus** | Focus styles on inputs | Ensure all interactive elements (links, buttons) have visible focus ring. |
| **Depth** | --shadow single; --bg-card, --border | Add --shadow-sm/md/lg; optional subtle glow on featured card only. |
| **Components** | ff-card, ff-btn, ff-pricing-card, etc. | Document variants (sizes, states); avoid one-off inline styles; use tokens inside components. |

---

## 7. Prioritized Action Checklist

Use this when you implement; order is suggestive.

1. **Tokens**
   - [ ] Add spacing scale (--space-0 … --space-12) to `:root`.
   - [ ] Add type scale (--text-xs … --text-display) and use in typography classes.
   - [ ] Add shadow scale (--shadow-sm, --shadow-md, --shadow-lg) and radius scale (--radius-sm … --radius-full).
2. **Spacing**
   - [ ] Replace ad-hoc padding/margins in layout and components with --space-*.
   - [ ] Use same gap scale in grids (e.g. ff-pricing-grid, ff-body-grid, “Why FitForge”).
3. **Typography**
   - [ ] Assign each heading and body style to a --text-* token; remove inline font-size where possible.
4. **Motion**
   - [ ] Add scroll-reveal utility (class + small JS with Intersection Observer); apply to hero, pricing, Why FitForge.
   - [ ] Add @media (prefers-reduced-motion: reduce) to shorten or disable decorative animations.
5. **Focus & a11y**
   - [ ] Visible focus ring (e.g. box-shadow with --accent) on all buttons and links.
6. **Polish**
   - [ ] Use --shadow-md/lg on cards/modals where appropriate; keep accent glow for primary actions only.
   - [ ] Optional: one gradient or animated border on featured pricing card for a “wow” moment.

---

## 8. Sources & Further Reading

- Webflow: Design systems, components, interactions (webflow.com/webflow-way).
- Framer: Principles, scroll animations, layout (framer.com/blog, framer.com/academy).
- Dark theme: Material Dark Theme; “Dark Mode Done Right” (High Mountain Studio); “Complete Dark Mode Design Guide” (ui-deploy.com).
- Tokens: Material Design 3 tokens; Atlassian Design Tokens; Carbon spacing; Primer primitives.
- Motion: MDN prefers-reduced-motion; Intersection Observer + CSS (dev.to, cssscript.com, web.dev).
- Fitness/conversion: Leadpages fitness templates; Planfit showcase (onboarding, trial messaging).

---

*Document generated from research for FitForge. Implement incrementally; start with tokens and spacing, then typography and motion.*
