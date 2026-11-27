# Metaballs ScreenSaver: How It Works, From Zero

This guide is for someone who has **never written a program**, never mind a screensaver.
It explains what the program does, step by step, and the math behind the glowing "lava lamp" blobs.
Every formula is explained in plain words first, then worked out with real numbers, the same numbers the program uses.

You don't need to know VB.NET to follow it. You need school math: adding, multiplying, dividing,
squares, and (for the movement part) a little bit of angles. Everything else is explained on the way.

---

## Contents

1. [What is a program? What is a screensaver?](#1-what-is-a-program-what-is-a-screensaver)
2. [How a picture moves: frames](#2-how-a-picture-moves-frames)
3. [The screen is a grid of numbers](#3-the-screen-is-a-grid-of-numbers)
4. [The idea: blobs are heaters](#4-the-idea-blobs-are-heaters)
5. [Formula 1: how far is a point from a blob? (Pythagoras)](#5-formula-1-how-far-is-a-point-from-a-blob-pythagoras)
6. [Formula 2: how much "heat" reaches that point? (inverse square)](#6-formula-2-how-much-heat-reaches-that-point-inverse-square)
7. [Formula 3: adding the blobs together, the "merge"](#7-formula-3-adding-the-blobs-together-the-merge)
8. [Formula 4: squeezing any number into 0 to 1](#8-formula-4-squeezing-any-number-into-0-to-1)
9. [Formula 5: turning 0 to 1 into a color (gradients and "lerp")](#9-formula-5-turning-0-to-1-into-a-color-gradients-and-lerp)
10. [The speed trick: compute small, stretch big](#10-the-speed-trick-compute-small-stretch-big)
11. [Writing the pixels](#11-writing-the-pixels)
12. [Making the blobs move: speed, angles, sine and cosine](#12-making-the-blobs-move-speed-angles-sine-and-cosine)
13. [Lazy wandering: steering toward a target](#13-lazy-wandering-steering-toward-a-target)
14. [The edges of the screen](#14-the-edges-of-the-screen)
15. [Time: why movement uses "dt"](#15-time-why-movement-uses-dt)
16. [The screensaver part: how Windows talks to the program](#16-the-screensaver-part-how-windows-talks-to-the-program)
17. [Where everything is in the code](#17-where-everything-is-in-the-code)
18. [Things to try](#18-things-to-try)
19. [Glossary](#19-glossary)

---

## 1. What is a program? What is a screensaver?

A **program** (or app) is a list of instructions the computer follows, one after another, very fast.
"Add these two numbers", "if the user pressed a key, stop", "paint this rectangle blue".
This project is written in **VB.NET** (Visual Basic), one of many languages for writing those instructions.

A **window** is the rectangle a program draws in. A **form** is what VB.NET calls a window.

A **screensaver** on Windows is an ordinary program with two differences:

* Its file ends in `.scr` instead of `.exe`. It's the very same kind of file, only renamed,
  so Windows lists it in the **Screen Saver Settings** dialog.
* Windows starts it with a short message telling it what to do (more in [section 16](#16-the-screensaver-part-how-windows-talks-to-the-program)):
  run full screen, show the settings, or draw a small preview.

Everything else, the blobs, the colors, the movement, is just the program drawing pictures.

---

## 2. How a picture moves: frames

A screen can't really "move" anything. A cartoon or a film is a fast series of still pictures,
called **frames**, and your eyes blend them into motion.

This screensaver does the same:

```
repeat about 30 times every second:
    1. move every blob a tiny bit
    2. draw a completely new picture
    3. show it
```

30 pictures a second means a new frame every **33 milliseconds** (1000 ms / 30 = 33 ms).
In the code, a **timer** goes off every 33 ms and runs steps 1 to 3. That repeating cycle
is called the **render loop** or **game loop**, and almost every animation, game and screensaver has one.

So the whole problem is: *how do we draw one picture?* If we can draw one, we can draw 30 a second.

---

## 3. The screen is a grid of numbers

A screen is a grid of tiny colored squares called **pixels**.
A common "1080p" monitor is **1920 pixels wide and 1080 pixels tall**: about 2 million pixels.

Every pixel has an address, two numbers called **coordinates**: `x` (how far from the left) and `y` (how far from the top).

```
 (0,0) ----------------------------> x grows to the right
   |
   |       • (300, 200)  = 300 pixels from the left, 200 down
   |
   v
 y grows DOWNWARDS
```

> Careful: in school math, `y` grows **upwards**. On computer screens it grows **downwards**:
> `y = 0` is the top edge. That's the only surprise; everything else works like normal graph paper.

Every pixel's color is made of three numbers, **Red, Green, Blue (RGB)**, each from 0 to 255:

| Color | R | G | B |
|-|-|-|-|
| black | 0 | 0 | 0 |
| white | 255 | 255 | 255 |
| pure blue | 0 | 0 | 255 |
| dark navy | 8 | 20 | 60 |

So drawing a picture means: **for every pixel, decide three numbers.**
The rest of this guide is about how the program decides them.

---

## 4. The idea: blobs are heaters

Here's the whole idea in one picture:

> Imagine each blob is a small **heater** placed somewhere on the screen.
> Stand at any point: you feel warmth from **every** heater. Close to one, it's hot. Far from all of them, it's cold.
> Now color every point by how warm it is: cold = dark, warm = blue, hot = glowing white.

That's it. That is what a **metaball** effect is. Each blob only stores three numbers:

* `X`, `Y`: where its center is on the screen
* `Radius`: how big (how strong) it is

Nobody draws a circle. The round, glowing blobs, and the way two of them **melt together** when they get close,
come out of the "heat" math by themselves. The next sections build that math one small formula at a time.

---

## 5. Formula 1: how far is a point from a blob? (Pythagoras)

To know how much heat reaches a point, we first need its **distance** from the blob's center.

Say the blob is at `(500, 300)` and our point is at `(530, 340)`.
Going from the blob to the point, we move:

* `dx = 530 - 500 = 30` pixels sideways
* `dy = 340 - 300 = 40` pixels down

Those two moves form the two short sides of a right-angled triangle, and the distance is the long side:

```
 blob •
      |\
   40 | \  distance = ?
      |  \
      +---• point
        30
```

**Pythagoras' theorem** says: *long side² = short side² + other short side²*.

```
distance² = dx² + dy²
          = 30² + 40²
          = 900 + 1600
          = 2500
distance  = √2500 = 50 pixels
```

**A shortcut the program uses:** it never takes the square root. As you'll see in the next section,
the formula needs `distance²` anyway, so the program keeps `2500` and skips the `√`.
Square roots are slow for a computer, and this calculation runs millions of times a second, so skipping it really helps.

In the code (`LavaField.vb`, `ComputeField`):

```vb
Dim dx = px - b.X
Dim dy = py - b.Y
Dim distSq = dx * dx + dy * dy + 1.0     ' distSq = "distance squared"
```

Why the `+ 1.0`? The next formula **divides** by `distSq`. Exactly at the blob's center,
`dx` and `dy` are both 0, and dividing by 0 is impossible (the program would get "infinity").
Adding 1 is far too small to see, but it makes sure we never divide by zero.

---

## 6. Formula 2: how much "heat" reaches that point? (inverse square)

Now the heat itself. For one blob with radius `r`, at distance `d`:

```
heat = r² / d²
```

In words: **the blob's radius squared, divided by the distance squared.**

This is called an **inverse-square** law: "inverse" because the distance is on the **bottom**
(farther away = smaller number), "square" because it's squared. It's the same rule real light and
gravity follow: twice as far away, you get **a quarter** of the light.

Let's do real numbers. On a 1080p screen, a blob's radius is 16% to 25% of the screen height
(173 to 270 pixels). Take a blob with **r = 200 pixels**, so `r² = 40,000`:

| distance from center | d² | heat = 40,000 / d² | in words |
|-|-|-|-|
| 0 (the center) | 0 (+1) | 40,000 | enormous |
| 100 px (half a radius) | 10,000 | **4** | very hot |
| 200 px (one radius) | 40,000 | **1** | exactly 1, by design |
| 300 px | 90,000 | **0.44** | warm |
| 400 px (two radii) | 160,000 | **0.25** | a quarter of "one radius" |
| 800 px (four radii) | 640,000 | **0.06** | almost cold |

Notice the nice property: **at exactly one radius away, the heat is exactly 1.**
That's why `r²` is on top: it makes "1" mean "the edge of the blob", whatever size the blob is.
A bigger blob gives more heat everywhere, so it looks bigger.

In the code:

```vb
total += (b.Radius * b.Radius) / distSq
```

---

## 7. Formula 3: adding the blobs together, the "merge"

There are 2 or 3 blobs (you choose in Settings). The heat at a point is simply
**the heat from blob 1 + the heat from blob 2 + the heat from blob 3**:

```
total = r₁²/d₁² + r₂²/d₂² + r₃²/d₃²
```

(Mathematicians write this with the "sum" sign Σ: `total = Σ r²/d²`. It only means "add them all up".)

This one decision, to **add** the heat instead of drawing separate circles, is what makes the magic.
Here's why, with numbers. Two blobs, both `r = 200`, with their centers **600 pixels apart**.
Look at the point exactly halfway between them, 300 px from each:

* heat from blob 1 = 40,000 / 90,000 = **0.44**
* heat from blob 2 = 40,000 / 90,000 = **0.44**
* total = **0.89**

With only one blob, that point would have heat 0.44. With two, it's **twice as warm**.
So the space *between* two nearby blobs fills in and glows, and the two blobs look like they're
**reaching toward each other and melting together**. When they drift apart, the in-between heat drops
and they "pull apart" again:

```
  far apart:                   close:                      very close:

    .:+#+:.     .:+#+:.          .:+#+:..:+#+:.              .:=+*#%#*+=:.
    :+###+:     :+###+:          :+###++###+:               :+#%%%%%%%%%#+:
     .:+:.       .:+:.            .:+:..:+:.                 .:=+*#%#*+=:.
```

Nobody wrote any "merge" instructions. It falls out of adding numbers. That's the whole trick of metaballs.

---

## 8. Formula 4: squeezing any number into 0 to 1

We now have a heat number for every point, but it can be anything: 0.06, 0.89, 4, 40,000...
To pick a color we want a number between **0 (coldest)** and **1 (hottest)**.

The easy idea, "anything above 1 counts as 1", gives ugly results: every hot point becomes the same flat
white, with a hard edge. Instead the program uses this formula:

```
brightness = heat / (heat + 1)
```

Try it:

| heat | heat / (heat + 1) | brightness |
|-|-|-|
| 0 | 0 / 1 | 0 |
| 0.25 | 0.25 / 1.25 | 0.2 |
| 1 | 1 / 2 | **0.5** |
| 4 | 4 / 5 | 0.8 |
| 9 | 9 / 10 | 0.9 |
| 99 | 99 / 100 | 0.99 |
| 40,000 | 40,000 / 40,001 | 0.99998 |

It rises fast at first, then gets **slower and slower**, creeping toward 1 but never reaching it.
So hot areas keep getting a little brighter toward the center instead of turning into a flat white disc.
That soft glow is the "wax" look. Cameras and games use the same kind of curve, called **tone mapping**,
to fit very bright scenes onto a screen.

And look: at the edge of a blob (heat = 1) the brightness is exactly **0.5**, half way.

**The Glow intensity setting** multiplies the heat before this step (`heat × glow`).
With glow 2, a point with heat 0.5 behaves like heat 1, so more of the screen looks hot,
without moving or resizing any blob.

In the code (`PaintLowResBitmap`):

```vb
Dim v = _fieldValues(rowOffset + gx) * CSng(_glowIntensity)
Dim intensity As Single = v / (v + 1.0F)
```

---

## 9. Formula 5: turning 0 to 1 into a color (gradients and "lerp")

### The color ladder (palette)

The program builds a **ladder of 256 colors**, from the darkest (step 0) to the brightest (step 255),
once, when it starts. Every frame it only has to look up a step: much faster than working out a color from scratch
two million times. This kind of ready-made table is called a **lookup table** or **palette**.

To pick a step, multiply the brightness by 255:

```
step = brightness × 255          (rounded to a whole number)
```

Brightness 0.8 gives step `0.8 × 255 = 204`.

### Building the ladder from a few "stops"

Nobody types in 256 colors. The blue palette is described by just **6 colors**, each pinned at a position
on the ladder, like color stops in a paint program's gradient tool (`ColorPalette.vb`):

| position | color (R, G, B) | looks like |
|-|-|-|
| 0.00 | 2, 4, 12 | almost black |
| 0.35 | 8, 20, 60 | dark navy |
| 0.55 | 20, 60, 140 | deep blue |
| 0.75 | 40, 130, 220 | bright blue |
| 0.90 | 120, 210, 250 | light cyan |
| 1.00 | 235, 250, 255 | almost white |

Every color *between* two stops is a **blend** of the two.

### Lerp: blending two numbers

**Lerp** is short for **linear interpolation**, which is a fancy name for "a fraction of the way from A to B":

```
lerp(a, b, t) = a + (b - a) × t
```

where `t` goes from 0 to 1. `t = 0` gives `a`, `t = 1` gives `b`, and `t = 0.5` gives exactly halfway.

Example: halfway between 40 and 120 is `40 + (120 - 40) × 0.5 = 40 + 40 = 80`. Easy.
This is probably the most-used formula in all of graphics; it's worth remembering.

### Full worked example: one point, from distance to color

Take our blob with r = 200 and a point **100 pixels** from its center:

1. **Heat** (section 6): `40,000 / 10,000 = 4`
2. **Brightness** (section 8): `4 / 5 = 0.8`
3. **Step** on the ladder: `0.8 × 255 = 204`
4. Step 204 is at position `204 / 255 = 0.80`, which is between the stops at **0.75** (40, 130, 220) and **0.90** (120, 210, 250)
5. How far between them? The gap is `0.90 - 0.75 = 0.15`, and we're `0.80 - 0.75 = 0.05` into it, so `t = 0.05 / 0.15 = 0.333` (one third)
6. **Lerp** each channel by one third:
   * Red: `40 + (120 - 40) × 0.333 = 40 + 26.7 ≈ 67`
   * Green: `130 + (210 - 130) × 0.333 = 130 + 26.7 ≈ 157`
   * Blue: `220 + (250 - 220) × 0.333 = 220 + 10 = 230`

The pixel becomes **RGB (67, 157, 230)**: a bright sky blue.
The same steps for a point **400 pixels** away give heat 0.25, brightness 0.2, step 51 and **RGB (5, 13, 39)**: almost black.
That's the whole picture: bright near blobs, dark far away, smooth in between.

The Red palette works exactly the same way, with different stops (black, dark red, red, orange, golden yellow, pale cream).

---

## 10. The speed trick: compute small, stretch big

Here's the problem. A 1080p screen has **2,073,600** pixels. With 3 blobs, that's 3 heat calculations per pixel,
30 times a second:

```
2,073,600 pixels × 3 blobs × 30 frames = about 187 million calculations per second
```

That's too much for an ordinary processor, with all the other work around it.

The program cheats, cleverly. It doesn't calculate every pixel. It cuts the screen into squares of
**6 × 6 pixels** (called **cells**) and calculates the heat only once per cell, at the cell's center:

```
1920 / 6 = 320 cells across
1080 / 6 = 180 cells down
320 × 180 = 57,600 cells        (36 times fewer than pixels, because 6 × 6 = 36)

57,600 cells × 3 blobs × 30 frames = about 5.2 million calculations per second
```

That's easy. The result is a small 320 × 180 picture, which the program then **stretches** to fill the screen.

If you stretched it the simple way, every cell would become a flat 6 × 6 block, like a pixelated old video game.
Instead the stretch uses **bicubic** smoothing: each screen pixel is a smooth blend of the 16 cells around it.
So the block edges vanish and the color flows smoothly. This blur is a big part of why the blobs look soft and waxy.

In the code, `CellSize = 6` is at the top of `LavaField.vb`, and the smoothing is one line in `Render`:

```vb
g.InterpolationMode = InterpolationMode.HighQualityBicubic
```

(Bigger cells = faster but blurrier. Smaller cells = sharper but slower. 6 is a good middle.)

---

## 11. Writing the pixels

Last step of the picture: putting all 57,600 colors into the small image.

There is a simple command to color one pixel (`SetPixel`), but it's slow, because every call does extra checks.
Calling it 57,600 times per frame would waste most of the time.

So the program writes all the numbers into a plain list of bytes first, and then copies the whole list into
the image's memory **in one go**. For each pixel it writes **4 bytes**:

```
Blue, Green, Red, Alpha
```

Two details beginners trip over:

* **The order is B, G, R, A**, not R, G, B. That's how Windows stores this kind of image in memory.
  If you swap them, nothing crashes, the blobs just come out in the wrong color, which makes the mistake easy to miss.
* **Alpha** means "how see-through". 255 means completely solid; the program always uses 255.

---

## 12. Making the blobs move: speed, angles, sine and cosine

So far we can draw one picture. To animate, each frame we move every blob a little before drawing.

### Speed and direction

Each blob moves at a **constant speed**: 2.5% of the screen's longer side (the width, on a normal monitor) per second, times the Speed setting.
On a 1920-wide screen that's `1920 × 0.025 = 48 pixels per second`: slow and lazy, like real wax.

The direction is an **angle**, the way a compass works:

```
              270° (up, because y grows downwards)
                 |
   180° (left) --+-- 0° (right)
                 |
              90° (down)
```

Computers measure angles in **radians** instead of degrees. You only need to know:
**π radians = 180°** (π ≈ 3.14159), so a full turn is 2π ≈ 6.28 radians, and a right angle is π/2.

### From an angle to "how much sideways, how much down": cosine and sine

To move, we need to split "48 pixels per second at 30°" into
"so many pixels per second sideways (`vx`)" and "so many down (`vy`)".
That's exactly what **cosine** and **sine** do:

```
vx = speed × cos(angle)       the sideways part
vy = speed × sin(angle)       the up/down part
```

Think of the blob moving along the long side of a right triangle: cosine gives the length of the bottom side,
sine the height. For 48 px/s at 30°:

```
vx = 48 × cos(30°) = 48 × 0.866 = 41.6 pixels per second to the right
vy = 48 × sin(30°) = 48 × 0.5   = 24.0 pixels per second down
```

(Check with Pythagoras: √(41.6² + 24²) = √(1730 + 576) = √2306 = 48. The speed is preserved.)

The `v` stands for **velocity**: a speed *with* a direction.

### The other way round: atan2

Sometimes the program has `vx` and `vy` and needs the angle back. The function **atan2(vy, vx)** does that:
`atan2(24, 41.6)` gives 30° (in radians, 0.52). Together with Pythagoras for the speed
(`speed = √(vx² + vy²)`), you can go back and forth between "angle + speed" and "sideways + down".

---

## 13. Lazy wandering: steering toward a target

If blobs went in a straight line forever, it would look boring. If they turned randomly every frame,
they'd shake. Real wax **drifts in slow curves**. The program gets that with two rules (`Blob.vb`, `Update`):

### Rule 1: every few seconds, choose a new target direction

Every **1.5 to 4 seconds** (randomly), the blob picks a new **target angle**: its current direction
plus a random turn of up to **81°** to the left or right (that's `0.45 × π` radians).
It's always a *turn*, never a random new direction, so a blob never suddenly reverses.

### Rule 2: every frame, turn a little toward the target

The blob doesn't snap to the new direction. Each frame it closes a small part of the gap:

```
new angle = angle + (target - angle) × (dt × 0.6)
```

`dt` is the time since the last frame, about 0.033 seconds, so `dt × 0.6 ≈ 0.02`:
**each frame, the blob turns 2% of the remaining way** toward the target.

Because it's always 2% of what's *left*, the turn starts quickly and then gently eases in:

* after 1 second (30 frames): about **45%** of the turn is done
* after 3 seconds: about **83%**

Long before it finishes, a new target usually appears, so the blob is always curving a little. That's the lazy drift.
This "close a fixed fraction of the gap each frame" trick is called **easing** or **smoothing** and is used everywhere in animation.

### One trap: angles go round in a circle

Say the blob points at **170°** and the target is **-170°** (the same as 190°).
Simple subtraction says the gap is `-170 - 170 = -340°`: turn almost all the way round the other way.
But the real gap is only **20°**: 170° → 180° → 190°.

The function `NormalizeAngle` fixes this. It adds or removes full turns (360°, or 2π) until the gap is between
-180° and +180°: `-340° + 360° = +20°`. Now the blob takes the short way round.

---

## 14. The edges of the screen

What happens when a blob reaches the edge? A ball would bounce hard. Wax should just drift back.

The program keeps every blob's center at least **half a radius** inside the screen (the **margin**).
If a blob crosses it, say on the right side:

1. It's put back on the margin line.
2. Only its sideways movement is flipped to point left (`vx` becomes negative). Its up/down movement is untouched.
3. Its target direction is set to this new direction, so it doesn't steer straight back into the edge.

So the blob slides along and away from the edge, as if it "changed its mind", instead of ricocheting.

---

## 15. Time: why movement uses "dt"

Each frame, the blob moves:

```
X = X + vx × dt
Y = Y + vy × dt
```

`dt` ("delta time", the Greek letter **delta** means "change") is **how many seconds passed since the last frame**.
With our example, `vx = 41.6` pixels per second and `dt = 0.033` seconds:

```
41.6 × 0.033 = 1.37 pixels to the right this frame
```

Why not simply "move 1.37 pixels every frame"? Because frames don't always arrive on time.
If the computer is busy and a frame comes late (say after 0.066 s), `dt` is twice as big,
so the blob moves twice as far and **catches up**. The speed on screen stays the same, whether the computer
manages 30 frames a second or only 20. Using `dt` is the standard way every game keeps motion smooth.

One safety rule: `dt` is never allowed above **0.1 seconds**. If the computer froze for 2 seconds,
the blobs would otherwise jump a long way at once; capped, they just pause briefly.

The program measures time with a **stopwatch** (`OnTick` in `frmSS.vb`):

```vb
Dim dt = (now - _lastTicks) / CDbl(Stopwatch.Frequency)
dt = Math.Min(dt, 0.1)
```

---

## 16. The screensaver part: how Windows talks to the program

When Windows starts a screensaver, it adds a short **command** after the program's name, the way you
might type extra words after a command in a terminal:

| Windows runs | Meaning | What this program does |
|-|-|-|
| `MetaballsSS.scr /s` | **s**creensaver: start | one full-screen window per monitor |
| `MetaballsSS.scr /c` | **c**onfigure | open the Settings dialog |
| `MetaballsSS.scr /p 12345` | **p**review | draw inside the small monitor picture in Screen Saver Settings |
| `MetaballsSS.scr` (nothing) | someone double-clicked the file | start full screen, like `/s` |

`Main.vb` reads that command and picks what to do.

A few more screensaver details:

* **The preview.** For `/p`, Windows passes a number (`12345` above). It's a **handle**: an ID for the small
  preview window inside the Settings dialog. The program puts its own window *inside* that one
  (with two Windows functions, `SetParent` and `SetWindowLong`) and draws there, only slower: 15 frames a second is plenty for a thumbnail.
* **One window per monitor.** With two screens, the program opens two full-screen windows, each with its own blobs.
* **Stopping.** Any key, any click, or moving the mouse more than **8 pixels** stops the screensaver on *all* monitors.
  (The 8-pixel limit means a tiny wobble of the desk doesn't wake the computer.)
* **No flicker.** Drawing a frame directly on the screen would show it half-finished for an instant (flicker).
  So the program draws each frame on a hidden picture first and then shows it all at once. This is called **double buffering**.
* **Update, then paint.** Each timer tick first **moves** the blobs, then asks Windows to **repaint**
  (`Invalidate`). Windows then calls `OnPaint`, which draws. Keeping "move" and "draw" separate means that if Windows
  asks for an extra repaint (another window was on top, say), the blobs don't secretly move twice.
* **Settings.** They're stored in the Windows **registry** (a settings database every Windows program can use) under
  `HKEY_CURRENT_USER\Software\Remus RIGO\MetaballsSS.VB-NET`. The Settings dialog has a live preview, which runs the very
  same blob code in a small box.
* **From `.exe` to `.scr`.** Visual Studio builds `MetaballsSS.exe`. A step at the end of the build (`RenameToScr`
  in `MetaballsSS.vbproj`) renames it to `MetaballsSS.scr`.

---

## 17. Where everything is in the code

```
 Windows ──/s /c /p──> Main.vb
                         │
           ┌─────────────┴───────────────┐
           v                             v
       frmSS.vb (one per monitor)     frmCfg.vb (Settings, with a live preview)
           │  timer, 30×/second           │
           v                             v
       LavaField.vb  <──────────────  AppSettings.vb (registry)
           │   heat math, pixels
           ├──> Blob.vb  ×2 or ×3       (position, movement)
           └──> ColorPalette.vb         (the 256-color ladder)
```

| File | What it does | Sections |
|-|-|-|
| `Modules/Main.vb` | Reads the `/s`, `/c`, `/p` command and opens the right window | 16 |
| `Forms/frmSS.vb` | The screensaver window: timer, `dt`, input that stops it | 2, 15, 16 |
| `Classes/LavaField.vb` | **The heart**: distances, heat, brightness, colors, the small grid, stretching | 5 to 11 |
| `Classes/Blob.vb` | One blob: speed, angle, wandering, edges | 12 to 14 |
| `Modules/ColorPalette.vb` | Builds the 256-color ladders from the color stops (lerp) | 9 |
| `Modules/AppSettings.vb` | Loads and saves the settings in the registry | 16 |
| `Forms/frmCfg.vb` | The Settings dialog and its live preview | 16 |
| `Forms/frmAbout.vb` | The About box (right-click the Settings title bar → **About...**) | |
| `API/` | Declarations for calling Windows functions directly | 16 |

If you read only one file, read `LavaField.vb`: sections 5 to 11 are all in it,
with comments that match this guide.

---

## 18. Things to try

Each change is small. Run the Settings dialog after each one: its live preview shows the result immediately,
without starting the full-screen screensaver.

1. **Watch the grid.** In `LavaField.vb`, `Render`, change `HighQualityBicubic` to `NearestNeighbor`.
   You'll see the raw 6 × 6 cells from [section 10](#10-the-speed-trick-compute-small-stretch-big). Change it back afterwards.

2. **Change the cell size.** Set `CellSize` to 3 (sharper, slower) or 12 (blurrier, faster).
   Twice as small cells means **4 times** as many calculations (2 × 2), so watch how fast it gets slow.

3. **Change how heat fades.** In `ComputeField`, the heat line is `(b.Radius * b.Radius) / distSq`.
   * Try `(b.Radius * b.Radius) ^ 2 / (distSq * distSq)` (that's `r⁴ / d⁴`): heat fades much faster,
     blobs get sharper edges and merge less.
   * Try `b.Radius / Math.Sqrt(distSq)` (that's `r / d`): heat fades slowly, blobs become huge soft clouds.

4. **A different brightness curve.** In `PaintLowResBitmap`, replace `v / (v + 1.0F)` with
   `CSng(1 - Math.Exp(-v))`, another popular tone-mapping curve. Compare the glow around the blob centers.
   Or try the "ugly" version from [section 8](#8-formula-4-squeezing-any-number-into-0-to-1), `Math.Min(v, 1.0F)`, to see why the curve matters.

5. **Make a new palette.** Copy `BuildRedPalette` in `ColorPalette.vb`, rename it, and change the 6 color stops
   (green and purple, say). Then add its name to `PaletteKind`, to `BuildPalette`, to the Settings dialog,
   and to `AppSettings.LoadSettings`. This one teaches you how a setting travels from the dialog, to the registry, to the screen.

6. **Breathing blobs.** While the screensaver runs, a blob's `Radius` never changes (only the Settings preview changes it, with `Rescale`, when you move the size slider). Make it grow and shrink slowly with a sine wave:
   `radius = baseRadius × (1 + 0.1 × sin(time × 0.3))`. Sine swings smoothly between -1 and 1,
   so the radius swings between 90% and 110%.

7. **More blobs.** The count is limited to 2 or 3 (in `LavaField.New`, in `AppSettings.vb`, and in the Settings combo box).
   Raise the limit to 10 and watch the speed: every extra blob adds another 57,600 heat calculations per frame.

---

## 19. Glossary

| Word | Meaning |
|-|-|
| **atan2** | Function that turns a sideways and an up/down amount back into an angle |
| **bicubic** | A smooth way to stretch a small image: each new pixel blends 16 neighbors |
| **cell** | One square of the small 6 × 6-pixel grid the heat is calculated on |
| **coordinates** | The `(x, y)` address of a point; `x` from the left, `y` from the top |
| **cosine / sine** | Functions that split a movement at an angle into its sideways and up/down parts |
| **double buffering** | Drawing a frame out of sight, then showing it all at once, so there's no flicker |
| **dt (delta time)** | Seconds since the previous frame; movement is multiplied by it |
| **easing** | Closing a fixed fraction of the gap each frame, so changes start fast and end gently |
| **form** | VB.NET's name for a window |
| **frame** | One still picture of the animation; this program shows about 30 per second |
| **handle** | A number Windows uses as the ID of a window |
| **inverse square** | "Divided by the distance squared": twice as far gives a quarter |
| **lerp** | Linear interpolation: `a + (b - a) × t`, a fraction `t` of the way from `a` to `b` |
| **lookup table / palette** | A ready-made list (here 256 colors) you pick from instead of calculating each time |
| **metaballs** | Blobs drawn by adding up a "heat" field, so nearby blobs melt together |
| **pixel** | One tiny colored square of the screen |
| **radian** | The computer's unit for angles: π radians = 180° |
| **registry** | The Windows database where programs keep their settings |
| **render loop** | The repeat of "move, draw, show" that makes the animation |
| **RGB** | A color as three numbers 0 to 255: Red, Green, Blue |
| **tone mapping** | Squeezing a huge range of brightness into what a screen can show, without harsh white |
| **velocity** | A speed with a direction, here stored as `vx` (sideways) and `vy` (up/down) |
