# Movement Animations: Authored Metrics

Reference values for driving gameplay (NavMeshAgent speed, blend-tree thresholds, turn rates) so the feet don't slide.

## How these were measured

- **Looping locomotion is in place.** The root curves have zero travel and zero yaw, so Unity reports 0 average speed. The speeds below were measured from the planted foot instead: how fast it slides under the body is the ground speed at which the feet stay locked.
- **Reference rig:** Synty `CharactersAvatar`, hip height **0.881 m**. For another rig, multiply speeds by `rigHipHeight / 0.881`.
- All clips are 30 fps.

## Locomotion

| Clip family | Cycle | Speed | Cadence | Step length |
|---|---|---|---|---|
| **Walk01** (F, FL, FR, L, R) | 0.80 s | **1.80 m/s** | 150 steps/min | 0.72 m |
| Walk01 backward (B, BL, BR) | 0.80 s | 1.76 m/s | 150 steps/min | 0.70 m |
| **Run01** (F, diagonals, L, R) | 0.60 s | **3.56 m/s** | 200 steps/min | 1.07 m |
| Run01 backward | 0.60 s | 3.49 m/s | 200 steps/min | 1.05 m |
| **Sprint01** | 0.533 s | **5.5 m/s** | 225 steps/min | 1.48 m |
| **StrafeRun01** | 0.60 s | **2.75 m/s** | 200 steps/min | 0.83 m |

These rates were measured consistently across all directions.

### Lower confidence

Side-stepping and crossing feet make these measurements noisy.

| Clip family | Cycle | Speed | Note |
|---|---|---|---|
| StrafeWalk01 | 0.80 s | ~1.5 m/s | Left and right disagree (1.3–1.8) |
| Crouch01_Walk | 0.80 s | ~1.85 m/s | Same as the upright walk. Check visually before relying on it |
| CrouchStrafe01 | 0.80 s | ~1.5 m/s | Noisy (1.3–1.65) |
| Prone Crawling01 (unarmed) | 1.00 s | ~0.77 m/s | Contact is hands and knees |
| Prone Crawling01 (weapons) | 1.00 s | ~0.3–0.4 m/s | Inconsistent |
| Swim01 | 1.07–1.47 s | n/a | No ground contact |

## Turning in place

| Clip | Cycle | Rotation |
|---|---|---|
| **Turn01_Left / Right** | 1.00 s | **~40°/s** |
| CrouchTurn01_L / R | 2.00 s | None measurable (cosmetic shuffle) |

## Clips with real root motion

These values are exact, read from the root curves.

| Clip | Duration | Displacement |
|---|---|---|
| Ladder climb 75° (loop) | 0.667 s | 0.61 m up + 0.16 m forward per cycle (~0.92 m/s) |
| Ladder climb 90° (loop) | 0.667 s | 0.63 m up per cycle (~0.95 m/s) |
| Ladder ExitTop / EnterTop | 2.0 s | ±1.53 m vertical, ±0.90 m (75°) or ±0.62 m (90°) horizontal |
| Ladder EnterBottom / ExitBottom | 0.667 s | Negligible (0.04–0.08 m) |
| Jump01 | 1.53 s | 0.52 m from lowest crouch to apex |
| Jump01-Begin / Land | 0.667 s / 0.6 s | Begin rises 0.45 m |
| Prone Begin / End | 1.167 s | ∓0.82 m vertical |
| Roll01 | 1.3 s | No forward travel. Gameplay must supply the distance |
| RunSlide01 | 1.4 s | No forward travel. Gameplay must supply the distance |

## Quick use

- Set the agent's or controller's speed to the clip's speed, and use that same value as its blend-tree threshold.
- To move at a different speed, scale the clip's playback speed by `actualSpeed / authoredSpeed` instead of only changing the movement speed.
- To turn in place with Turn01, rotate at ~40°/s, or scale the turn clip's playback to match a faster rotation.
