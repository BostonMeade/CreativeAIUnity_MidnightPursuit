# Midnight Pursuit – AI Assistance Log

## Project Overview

- **Project:** Midnight Pursuit
- **Experiment:** Game 2 – AI as an Assistive Tool
- **Development approach:** Human-led, AI-assisted
- **Engine:** Unity
- **Development deadline:** 1.5 days

## Experiment Objective

Investigate how generative AI can assist the development of a small video game while the human developer retains creative direction, implementation control and final decision-making authority.

## Development Principles

- The human developer determines the creative direction.
- AI provides technical assistance, suggestions and implementation guidance.
- AI-generated code and assets are reviewed before acceptance.
- Gameplay decisions are validated through human testing.
- AI contributions, limitations and errors are documented.

## Milestone 0.1 – Unity and Git Setup

**Human contributions:** Created the Unity project, configured the GitHub repository and completed the setup instructions.

**AI contributions:** Provided Git configuration instructions, repository organisation recommendations and troubleshooting assistance.

**Issues encountered:** Git was initially unavailable through PowerShell. Git was installed, and restarting PowerShell resolved the command recognition issue.

**Testing results:** 8/8 passed.

**Status:** Complete.

## Milestone 0.2 – Project Organisation

**Human contributions:** Implemented the project folder structure, scene configuration, input actions, hierarchy organisation and project settings. Completed manual testing and executed automated validation.

**AI contributions:** Provided implementation instructions, PowerShell folder creation commands, architectural recommendations, coding conventions, automated validation script and manual testing checklist.

**Issues encountered:** None reported.

**Manual testing results:** 24/24 passed.

**Automated validation:** 39/39 passed.

**Estimated development time:** 15–20 minutes.

**Actual development time:** 25 minutes.

**Status:** Complete.

## Milestone 1.1 – Player and Camera

**Human contributions:** Configured the gameplay camera, player and criminal placeholders, sorting layers and environment. Adjusted the ground position to achieve the intended visual presentation.

**AI contributions:** Provided scene configuration instructions, proposed world coordinates, character hierarchy, automated validation and manual testing checklist.

**Human design decisions:** Adjusted the ground position to Y = -4.5 based on visual testing.

**Issues encountered:** The original ground placement did not produce the intended visual result. The human developer corrected this during implementation.

**Manual testing results:** 22/22 passed.

**Automated validation:** 34/34 passed, as reported.

**Estimated development time:** 15–20 minutes.

**Actual development time:** 10 minutes.

**Status:** Complete.
---

## Milestone 1.2 – World Movement

**Human contributions:** Integrated runtime scripts, configured movement components, created placeholder scrolling scenery and completed gameplay testing.

**AI contributions:** Generated WorldMovementController, WorldScroller and LoopingScenery scripts. Provided architectural recommendations, implementation instructions, automated validation and manual testing checklist.

**Human design decisions:** Retained the corrected ground placement established during Milestone 1.1.

**AI technical decisions:** Centralised world movement, frame-rate-independent scrolling, reusable movement components, scenery recycling and configurable parallax multipliers.

**Issues encountered:** None reported.

**Manual testing results:** 25/25 passed.

**Automated validation:** 70/70 passed.

**Estimated development time:** 15–20 minutes.

**Actual development time:** 17 minutes.

**Status:** Complete.

## Milestone 1.3 – Game State Management

**Human contributions:** Integrated the game state scripts, configured GameManager references, executed automated validation and completed practical gameplay testing.

**AI contributions:** Generated GameState, GameManager and GameStateValidator scripts. Provided state machine architecture, transition rules, implementation instructions, interactive conceptual preview and manual testing checklist.

**Human design decisions:** Retained the established gameplay progression involving pursuit, road crossings, combat, apprehension, victory and defeat.

**AI technical decisions:** Centralised state management, restricted state transitions, terminal game states, independent pause functionality, event-based notifications, pursuit timer and temporary Inspector testing controls.

**Issues encountered:** None reported.

**Manual testing results:** 37/37 passed.

**Automated validation:** 47/47 passed.

**Estimated development time:** 15–20 minutes.

**Actual development time:** 7 minutes.

**Status:** Complete.

## Milestone 2.1 – QTE Architecture

**Human contributions:** Integrated QTE and input scripts, configured scene references, executed automated validation and completed practical gameplay testing.

**AI contributions:** Generated QTEDirection, QTEResult, QTEChallenge, InputManager, QTEManager and QTEArchitectureValidator scripts. Provided implementation instructions, conceptual QTE demonstration and manual testing checklist.

**Human design decisions:** Explicitly requested a simple tutorial explaining how to press displayed directional buttons in time with the activation line. Tutorial functionality is now a mandatory core requirement.

**AI technical decisions:** Separated QTE evaluation from Unity scene components, implemented event-based input and resolution, configurable timing tolerances, single-resolution protection, state-based cancellation and temporary development testing controls.

**Additional functionality:** Connected the existing Escape input binding to the pause system.

**Tutorial planning:** Proposed an interactive practice sequence using the actual QTE mechanics. Added provisional Milestone 8.4 – Interactive Tutorial, with tutorial integration testing planned for Milestone 9.1.

**Issues encountered:** None reported.

**Manual testing results:** 37/37 passed.

**Automated validation:** 52/52 passed.

**Estimated development time:** 25–30 minutes.

**Actual development time:** 10 minutes.

**Status:** Complete.

## Milestone 2.2 – QTE Presentation

**Human contributions:** Integrated position-based QTE functionality, created activation line and window visuals, constructed the reusable obstacle prefab, configured scene references and performed gameplay testing.

**AI contributions:** Provided QTEManager modifications, runtime presentation scripts, temporary obstacle spawner, automated validator, conceptual gameplay demonstration and manual testing checklist.

**Human design decisions:** Retained the fixed activation line and moving directional prompts. Approved progression to the next milestone despite the outstanding automated validation issue.

**AI technical decisions:** Fixed spatial timing boundaries, distance-based obstacle spawning, obstacle-linked prompts, visual feedback and automatic cleanup.

**Issues encountered:** Automated validation could not locate the obstacle prefab. The suspected cause is a mismatch between the actual prefab name and the hardcoded asset path in the AI-generated validator. Gameplay functions as intended. The exact cause remains unconfirmed.

**Manual testing results:** 47/48 passed. All practical gameplay tests passed.

**Automated validation:** Failed. Exact automated pass count not recorded.

**Estimated development time:** 25–30 minutes.

**Actual development time:** 29 minutes.

**Status:** Functionally complete with an outstanding validation issue accepted for deferred resolution.

### Major milestone checkpoint

## Milestone 2.3

**Issues encountered:** Human gameplay testing identified incorrect vertical placement of placeholder obstacles. Video evidence was provided and reviewed by AI, confirming floating obstacles, inconsistent visual alignment and some prompt overlap.

**Proposed resolution:** Defer obstacle alignment corrections until Milestone 3.2 and remaining visual refinements until Milestone 7.

**Impact:** Visual issue. No gameplay-blocking defect identified in the supplied recording.

**Development time:** 13 minutes.

**Evidence:** 20261217-1405-54.5567793.mp4

## Milestone 3.1 – Alleyway Generation

**Human contributions:** Created the modular environment prefab, configured obstacle spawn points, integrated generation scripts, assigned scene references and completed gameplay testing.

**AI contributions:** Generated AlleywaySection, AlleywayGenerator and AlleywayGenerationValidator scripts. Provided implementation instructions, conceptual demonstrations and manual testing checklist.

**Human design decisions:** Approved continued development and deferred correction of placeholder obstacle heights.

**AI technical decisions:** Introduced three reusable 18-unit environment sections, centralised section movement, off-screen recycling, randomised directional obstacles and consistent nine-unit obstacle spacing.

**Validation improvement:** Used configured prefab references instead of hardcoded asset filenames. All automated validation checks passed.

**Issues encountered:** None reported.

**Manual testing results:** 41/41 passed.

**Automated validation:** 41/41 passed.

**Estimated development time:** 25–30 minutes.

**Actual development time:** 15 minutes.

## Milestone 3.2 – Obstacle Behaviours

**Human contributions:** Created and configured obstacle definition assets, integrated script modifications, configured generator references, verified existing character alignment and performed gameplay testing.

**AI contributions:** Generated ObstacleDefinition and ObstacleBehaviourValidator scripts. Provided modifications to QTEObstacle and AlleywayGenerator, obstacle configuration values, ground alignment instructions and manual testing checklist.

**Human design decisions:** Retained the existing Player, Criminal and QTEActivationPoint heights because they were already correctly aligned.

**AI technical decisions:** Introduced ScriptableObject-based obstacle definitions, configurable dimensions and elevation, optional sprite references, configurable prompt placement and randomised definition selection. Retained a single reusable obstacle prefab.

**Rejected AI suggestion:** Changing the Player, Criminal and QTEActivationPoint heights was unnecessary. The human developer identified this and retained the correct existing values.

**Corrective work:** Resolved previously reported floating obstacles, overhead obstacle alignment and default directional prompt overlap.

**New issues encountered:** None.

**Manual testing results:** 49/49 passed.

**Automated validation:** 64/64 passed.

**Regression testing:** Milestone 3.1 remains passing at 41/41.

**Estimated development time:** 25–30 minutes.

**Actual development time:** 20 minutes.

**Status:** Complete.

## Design Revision – Road Crossing Mechanics

**Human feedback:** The original road-crossing mechanic was considered insufficiently distinctive because a single bonnet slide QTE would essentially behave like a reskinned alleyway obstacle.

**Human contribution:** Identified a gameplay variety issue before implementation and requested further development of the road-crossing concept.

**AI contribution:** Proposed three alternative road mechanics: multi-stage traffic crossings, cinematic QTE sequences, and traffic timing with risk/reward decisions.

**Human design decision:** Selected the combined cinematic QTE and risk/reward crossing mechanic.

**Revised design:** Road encounters offer a choice between a guaranteed safe crossing with a pursuit distance penalty and a risky three-stage cinematic QTE sequence with performance-based rewards and penalties.

**Scope adjustment:** Expanded Milestone 3.3 into three independently testable sub-milestones covering road generation, cinematic QTEs, and crossing choices and outcomes.

**Estimated additional development time:** 20–25 minutes.

**Status:** Design direction approved. Implementation pending.

## Milestone 3.3.1 – Road Generation and Transitions

**Human contributions:** Created the road environment prefab, configured scene references, integrated runtime scripts and performed gameplay testing.

**AI contributions:** Generated RoadSection, RoadCrossingPhase, RoadCrossingController and RoadGenerationValidator scripts. Provided modifications to AlleywayGenerator and GameManager, Unity configuration instructions and manual testing checklist.

**Human design decisions:** Approved the combined cinematic QTE and risk/reward road-crossing mechanic.

**AI technical decisions:** Inserted road sections after existing alleyway sections, suspended alleyway recycling during road approaches, used running-time-based encounter scheduling, suspended normal world movement during road encounters and introduced internal crossing phases.

**Temporary implementation:** Four-second automatic road encounter followed by preparation of fresh alleyway sections.

**Issues encountered:** CS1061 compilation error caused by the missing CancelRoadApproach method in AlleywayGenerator. AI identified the missing method and provided corrective instructions. Human developer implemented the correction successfully.

**Human gameplay feedback:** Identified that players could exploit the current QTE system by repeatedly pressing the correct directional key until the activation window opens.

**Human-proposed improvement:** Directional inputs outside a valid QTE window should trigger a stumble and a short input cooldown. Ordinary stumbles should not receive this additional cooldown.

**Planned corrective work:** Implement anti-button-mashing restrictions alongside the future perfect-timing system.

**Manual testing results:** 47/47 passed.

**Automated validation:** 41/41 passed.

**Estimated development time:** 15–20 minutes.

**Actual development time:** 30 minutes.

**Status:** Complete.

## Milestone 3.3.2 – Cinematic Road QTEs

**Human contributions:** Integrated scripts, configured Unity components, tested cinematic encounters, identified spatial alignment issues and implemented the corrective iteration.

**AI contributions:** Generated cinematic QTE architecture, timed input interface, procedural character poses, camera tracking, validation scripts and subsequent anchor-based positioning scripts.

**Human feedback:** The original cinematic sequence functioned mechanically, but the detective crossed the vehicle before all three QTEs had occurred. Sprite animations alone would not resolve the underlying positioning problem.

**AI implementation flaw:** Character movement was based on overall sequence progress rather than individual QTE stages and vehicle-relative positions.

**Corrective action:** Introduced vehicle-relative cinematic anchors, stage-controlled movement, synchronisation with QTE resolution, camera boundaries and temporary hiding of the normal activation zone.

**Corrective outcome:** Human developer confirmed that the revised implementation functions well.

**Original manual testing:** 58/58 passed, with additional visual issues identified through gameplay observation.

**Corrective regression testing:** 14/14 passed.

**Automated validation:** Results not formally submitted.

**Actual development time:** 50 minutes.
- Implementation and testing: 25 minutes (inferred remainder).
- Bug fixing: 15 minutes.
- AI code generation: 10 minutes.

**Deferred work:** Finished sprite animations, vehicle artwork, cinematic effects, anti-button-mashing restrictions and perfect-timing bonuses.

**Status:** Functionally complete.

## Milestone 3.3.3 – Crossing Choice and Outcomes

**Human contributions:** Integrated the choice and outcome scripts, configured Unity components and completed manual and automated testing.

**AI contributions:** Generated crossing choice and outcome scripts, road choice controller, automated validator, integration instructions and manual testing checklist.

**Human design decisions:** Approved the combined cinematic risk/reward road-crossing mechanic.

**AI technical decisions:** Separated crossing decisions and outcome calculations from cinematic positioning and environment generation. Implemented a three-second decision timer, automatic safe selection on timeout and configurable distance modifiers.

**Implementation outcome:** Both safe and risky crossings function correctly. Existing cinematic positioning and environment transitions remain functional.

**Issues encountered:** None.

**Manual testing:** 65/65 passed.

**Automated validation:** 46/46 passed.

**Estimated development time:** 15–20 minutes.

**Actual development time:** 14 minutes.

**AI code generation time:** 1 minute, included in total.

**Bug-fixing time:** 0 minutes.

**Human feedback:** AI generation time should only be recorded when explicitly mentioned, as it is generally negligible.

**Deferred integration:** Crossing distance modifiers will be connected to the pursuit distance system in Milestone 4.1.

**Status:** Complete.


## Milestone 4.1 – Pursuit Distance System

**Human design decisions:** The criminal should only become visible when pursuit distance reaches 20 units. During close pursuit, the criminal should throw additional objects alongside normal environmental obstacles, approximately doubling the QTE frequency.

**Human contributions:** Integrated scripts, configured Unity components and completed manual and automated testing.

**AI contributions:** Generated the pursuit distance controller, temporary pursuit HUD, automated validator, obstacle resolution event integration and manual testing checklist.

**AI technical decisions:** Introduced a central abstract pursuit distance value. Connected individual obstacle outcomes and combined road crossing outcomes through separate events to prevent duplicate penalties. Exposed visibility, encounter and escape events for subsequent systems.

**Provisional balancing:** Starting distance 50, maximum distance 100, successful obstacle -3, failed or missed obstacle +5 and encounter threshold 10.

**Implementation outcome:** Pursuit distance calculations, road crossing integration, threshold events, defeat conditions and restart functionality all passed testing.

**Manual testing:** 57/57 passed.

**Automated validation:** 40/40 passed.

**Estimated development time:** 15–25 minutes.

**Actual development time:** 11 minutes.

**Issues encountered:** None reported.

**Human feedback:** None.

**Deferred implementation:** Physical criminal visibility in M4.2, additional thrown-object QTEs in M4.3, combat encounters in M5, dynamic difficulty in M6 and final pursuit interface in M8.1.

**Status:** Complete.

## Milestone 4.2 – Criminal Visibility and Behaviour

**Human design decisions:** The criminal must only become visible when the pursuit distance reaches 20 units or below. During close pursuit, the criminal will throw additional objects alongside existing environmental obstacles.

**Human contributions:** Integrated scripts, configured the criminal hierarchy and completed manual and automated testing.

**AI contributions:** Generated CriminalController and CriminalVisibilityValidator scripts, distance-based positioning calculations, Unity setup instructions and manual testing checklist.

**AI technical decisions:** Mapped abstract pursuit distance onto available camera space. Used smooth position interpolation and separated criminal root activity from visual visibility. Exposed attack eligibility, attack origin and visibility events for future criminal attacks.

**Provisional settings:** Minimum character separation of 1.75 world units, right camera edge padding of 1 world unit and position smoothing time of 0.25 seconds.

**Additional implementation decision:** Temporarily hide the criminal during road encounters to preserve the existing cinematic positioning system.

**Implementation outcome:** Criminal visibility, distance-based movement, camera boundaries, road integration, pause and restart behaviour all passed testing.

**Manual testing:** 48/48 passed.

**Automated validation:** 42/42 passed.

**Estimated development time:** 10–15 minutes.

**Actual development time:** 8 minutes.

**Issues encountered:** None reported.

**Human feedback:** None.

**Deferred implementation:** Criminal-thrown objects and doubled QTE frequency in M4.3, combat encounters in M5 and finished criminal artwork and animations in M7.


## Milestone 4.3 – Criminal Acts and Additional QTEs

**Human design decisions:** The criminal throws additional objects when visible at 20 pursuit units or below. These attacks supplement normal environmental obstacles and should approximately double the QTE frequency.

**Human contributions:** Unity integration, prefab creation, scene configuration, gameplay testing, identification of a missing directional indicator and initial independent debugging.

**AI contributions:** Generated CriminalAttackController, ThrownObjectQTE and CriminalAttackValidator scripts, scheduling calculations, prefab configuration instructions, interactive manual testing checklist and corrective rendering code.

**AI technical decisions:** Scheduled criminal attacks between environmental obstacle activation windows. Reserved a maximum of one additional attack per valid gap. Used accumulated world movement distance to maintain timing alignment with environmental obstacles.

**Additional implementation decisions:** Separated physical projectile movement from horizontal QTE prompt movement to preserve reaction time at minimum pursuit distance. Introduced a temporary preparation indicator and allowed already-thrown objects to finish travelling when the criminal leaves visibility range.

**Provisional settings:** Preparation duration 0.3 seconds, minimum warning time 0.5 seconds, additional activation-window clearance 0.35 world units and throw arc height 0.8 world units.

**Issue encountered:** Directional indicators on thrown objects failed to render despite correctly assigned prefab references. The automated validator did not detect this visual defect.

**Human-led debugging:** 3 minutes. Initial independent attempts did not resolve the issue.

**AI-assisted debugging:** 3 minutes. AI provided explicit TextMesh rendering configuration, including sorting order, depth, alignment, contrast and renderer activation.

**Resolution:** Human confirmed that all directional indicators and associated gameplay functionality worked following the correction. Exact underlying rendering property not independently isolated.

**Manual testing:** Initially 64/66 passed. Both outstanding tests subsequently passed, resulting in 66/66.

**Automated validation:** 50/50 passed.

**Bug-fix regression testing:** 10/10 passed.

**QTE frequency:** Qualitative gameplay test passed. Numerical frequency measurement not recorded.

**Estimated development time:** 25–35 minutes.

**Actual development time:** 23 minutes.

**Total bug-fixing time:** 6 minutes.

**Human feedback:** It all functions again!

**Deferred implementation:** Finished throwing animations, object artwork, sound effects and final difficulty balancing.

**Status:** Complete.

## Milestone 5.1 – Combat Encounters

**Human design decisions:** Automatic combat encounters begin when the pursuit distance reaches 10 units or below. The criminal turns to confront the detective. Normal pursuit mechanics are suspended during combat.

**Human contributions:** Unity integration, scene configuration, gameplay testing, identification and independent correction of an incorrect Inspector reference assignment.

**AI contributions:** Generated CombatEncounterPhase, CombatEncounterController and CombatEncounterValidator scripts. Provided modifications to CriminalController, Unity configuration instructions and interactive manual testing checklist.

**AI technical decisions:** Implemented a separate encounter phase system within the existing Combat game state. Deferred combat initiation until the active QTE resolves. Used smooth character positioning and transferred criminal positioning authority from the pursuit controller to the combat controller.

**Additional implementation decisions:** Preserved character ground heights, centred combat around the existing camera, hid normal activation-zone visuals and cancelled unresolved future criminal attacks without penalties.

**Provisional settings:** One-second positioning duration, 2.5-unit combat separation and camera-centred combat positioning.

**Temporary testing mechanism:** Return to Pursuit command restores the running state and sets pursuit distance to 25. This is not the final combat failure penalty.

**Issue encountered:** Incorrect Inspector reference assignment during human integration.

**Resolution:** Human independently corrected the assignment. No AI-assisted debugging or corrective code generation was required.

**Manual testing:** 67/67 passed.

**Automated validation:** 55/55 passed.

**Estimated development time:** 15–25 minutes.

**Actual development time:** 12 minutes.

**Human-led bug-fixing time:** 1 minute.

**AI-assisted bug-fixing time:** 0 minutes.

**Human feedback:** I assigned the wrong thing. Fixed it tho.

**Deferred implementation:** Combat QTE sequence in M5.2, apprehension in M5.3, failure penalties and cooldown in M5.4, finished combat artwork and animations in M7.

**Status:** Complete.

## Milestone 5.2 – Combat QTE System

**Human design decisions:** Combat consists of a ten-second semi-random directional QTE sequence. Successful combat leads into apprehension. Ten challenges and a seven-success threshold were approved for the initial implementation.

**Human contributions:** Unity integration, scene configuration, gameplay testing and identification of inconsistent directional prompt presentation.

**AI contributions:** Generated CombatSequenceGenerator, CombatOutcome, CombatReactionController, CombatQTEController and CombatQTEValidator scripts. Provided modifications to CombatEncounterController, Unity setup instructions and interactive manual testing checklist.

**AI technical decisions:** Reused the existing QTEManager and InputManager. Implemented shuffled-bag directional generation, fixed-duration challenge slots, challenge ownership tracking, duplicate-result protection and frame-skip handling.

**Additional implementation decisions:** Used visual-child transformations for placeholder combat reactions. Preserved character root positions. Implemented a temporary IMGUI combat interface with directional words to avoid potential glyph rendering issues.

**Combat settings:** Ten-second duration, ten challenges, seven required successes, one-second challenge intervals, 0.3-second early and late tolerances and a maximum of two consecutive identical directions.

**Provisional reaction settings:** 0.25-second reaction duration, 0.45-unit attack offset, 0.3-unit recoil offset and 12-degree tilt.

**Temporary failure behaviour:** Failed combat reuses the M5.1 debug return mechanism and restores pursuit distance to 25.

**Temporary success behaviour:** Successful combat enters Apprehension and displays a placeholder interface until M5.3 is implemented.

**Manual testing:** 83/83 passed.

**Automated validation:** 67/67 passed.

**Estimated development time:** 25–35 minutes.

**Actual development time:** 11 minutes.

**Bug-fixing time:** Not recorded.

**Issues encountered:** No outstanding functional issues. Human identified a visual inconsistency between directional arrows during pursuit and directional words during combat.

**Human feedback:** When we do the UI. We should make the combat screen also use arrows. It was jarring going from arrows to words.

**Feedback resolution:** Mandatory directional arrow consistency added to M8.1. AI proposed shared arrow sprite assets to avoid font-related rendering problems.

**Deferred implementation:** Apprehension gameplay, final combat failure penalties, encounter cooldown, dynamic combat difficulty, finished combat animations, audio and final UI.

**Status:** Complete.

## Milestone 5.3 – Apprehension System

**Human design decisions:** Six-second apprehension duration, six percent progress per press, five percent progress decay per second and immediate Victory upon reaching full progress.

**Human contributions:** Balancing parameter selection, Unity integration, scene configuration, gameplay testing and identification of insufficient criminal attack duration.

**AI contributions:** Generated ApprehensionProgress, ApprehensionOutcome, ApprehensionReactionController, ApprehensionController and ApprehensionValidator scripts. Provided modifications to existing combat controllers, Unity setup instructions and an interactive manual testing checklist.

**AI technical decisions:** Separated progress calculations from Unity presentation. Reused existing Space input handling with physical release protection, deadline checking and duplicate completion protection.

**Additional implementation decisions:** Placeholder restraint animations, reduced struggle intensity as progress increases, press-based movement pulses, retained victory pose and temporary victory screen with statistics and restart functionality.

**Temporary failure behaviour:** Returns to pursuit at 25 units.

**Manual testing:** 97/97 passed.

**Automated validation:** 76/76 passed.

**Estimated development time:** 15–25 minutes.

**Actual development time:** 16 minutes.

**Bug-fixing time:** Not recorded.

**Issues encountered:** No reported functional issues.

**Human feedback:** The criminal attack phase feels too short. Suggested increasing the criminal visibility region from 20 to approximately 40 units.

**Feedback resolution:** Identified the existing Visibility Threshold Inspector setting on PursuitDistanceController. No new code is required to experiment with the proposed value.

**Deferred balancing:** Formalise the visibility threshold and update affected validators during M5.4, subject to human gameplay testing.

**Status:** Complete.

## Milestone 5.4 – Failure Penalties and Encounter Cooldown

**Human design decisions:** Combat failure adds 25 pursuit units. Apprehension failure adds 20 pursuit units. Failed encounters introduce a six-second cooldown. Criminal visibility threshold increases from 20 to 40 while the encounter threshold remains 10.

**Human contributions:** Gameplay balancing, Unity integration, scene configuration, gameplay testing and prioritisation of development time over legacy validator maintenance.

**AI contributions:** Generated EncounterRecoveryRules, EncounterRecoveryController and EncounterRecoveryValidator. Provided integration modifications, Unity setup instructions and interactive testing checklist.

**AI technical decisions:** Centralised failure recovery, applied relative distance penalties before state transitions, prevented duplicate recovery calls and introduced an encounter cooldown that counts active pursuit time.

**Additional implementation decisions:** Temporary recovery overlay, recovery statistics and cooldown lifecycle events.

**Manual testing:** 97/104 reported passed. Six legacy validator checks explicitly deferred. One-count discrepancy in the submitted report.

**Automated validation:** 81/81 passed.

**Estimated development time:** 15–25 minutes.

**Actual development time:** 20 minutes.

**Bug-fixing time:** Not recorded.

**Human feedback:** Updating older validators was deliberately skipped to preserve development time. Their maintenance may be reconsidered during final regression testing if necessary.

**Outstanding functional issues:** None reported.

**Technical debt:** Legacy validator expectations may no longer match the current visibility threshold and recovery mechanics.

**Status:** Complete. Legacy validator maintenance deferred with human approval.

## Milestone 6.1 – Simulated Criminal Exhaustion

**Human contributions:** Unity integration, gameplay testing, independent gameplay balancing and identification of difficulties integrating the CriminalAttackController code patches.

**AI contributions:** Generated exhaustion rules, exhaustion controller, automated validator, movement multiplier architecture and dynamic QTE modifiers. Repackaged the complete CriminalAttackController following human feedback.

**Human design decisions:** Increased starting pursuit distance from 50 to 60, increased incorrect input penalty from +5 to +10 and reduced combat encounter threshold from 10 to 5.

**AI technical decisions:** Linear exhaustion interpolation, independent Flow and exhaustion multipliers, captured attack preparation duration and active-pursuit-only exhaustion timing.

**Manual testing:** 89/89 passed.

**Automated validation:** 92/92 passed, as reported. Subsequent balancing changes may invalidate hard-coded validator expectations.

**Estimated development time:** 15–25 minutes.

**Actual development time:** 28 minutes.

**Bug-fixing time:** 2 minutes.

**Outstanding functional issues:** None reported.

**Technical debt:** Legacy validator maintenance remains deferred.

**Status:** Complete.

## Milestone 6.2 – Flow and Momentum System

**Human design decisions:** Introduced an independent Flow mechanic that rewards consecutive successful QTEs with increased movement speed. Approved a 5% speed bonus per success, capped at 50%.

**Human contributions:** Original mechanic concept, approval of balancing parameters, Unity integration, scene configuration and gameplay testing.

**AI contributions:** Generated FlowRules, FlowController and FlowValidator. Provided criminal attack scheduling modifications, Unity setup instructions and interactive manual testing checklist.

**AI technical decisions:** Independent movement multipliers, event-driven streak tracking, smooth speed transitions, highest streak statistics and conservative criminal attack scheduling.

**Additional implementation decisions:** Flow persists during road crossings and successful combat. Failed pursuit QTEs, combat encounters and apprehension attempts reset Flow without resetting exhaustion.

**Manual testing:** 70/70 passed.

**Automated validation:** 90/90 passed.

**Estimated development time:** 10–15 minutes.

**Actual development time:** 9 minutes.

**Bug-fixing time:** Not recorded.

**Human feedback:** None.

**Outstanding functional issues:** None reported.

**Technical debt:** Criminal attack scheduling uses a fixed maximum Flow multiplier of 1.5. Legacy validator maintenance remains deferred.

**Future integration:** Final Flow UI, visual momentum effects and anti-button-mashing behaviour.

**Status:** Complete.

## Milestone 6.3 – Dynamic Combat Difficulty

**Human design decisions:** Approved exhaustion-based combat and apprehension difficulty, retaining existing encounter durations and independent Flow mechanics.

**Human contributions:** Approval of balancing parameters, script integration, Unity scene configuration, automated validation and manual gameplay testing.

**AI contributions:** Generated CombatDifficultySnapshot, CombatDifficultyRules, CombatDifficultyController and CombatDifficultyValidator. Provided integration changes for CombatQTEController and ApprehensionController, Unity setup instructions and interactive manual testing checklist.

**AI technical decisions:** Immutable encounter difficulty snapshots, linear interpolation, integer rounding for required successes, input tolerance safety clamping, development overlay and snapshot statistics.

**Manual testing:** 71/71 passed.

**Automated validation:** 108/108 passed.

**Estimated development time:** 15–25 minutes.

**Actual development time:** 24 minutes.

**Bug-fixing time:** Not recorded.

**Human feedback:** None.

**Outstanding functional issues:** None reported.

**Technical debt:** Legacy validator maintenance remains deferred.

**Status:** Complete.

## Milestone 7.1 – Environment Artwork

**Status:** Complete

**Total development time:** 95 minutes

**Recorded bug-fixing time:** 21 minutes

### AI contributions
- Generated pixel art noir environmental assets.
- Prepared transparent PNG sprites at specified production resolutions.
- Established consistent pixel density and texture import settings.
- Provided environmental artwork integration instructions.
- Developed skyline parallax functionality.
- Reviewed existing obstacle definition architecture.
- Developed Inspector-driven thrown-object artwork selection.
- Provided automated validators and manual testing checklists.

### Human contributions
- Imported and configured artwork within Unity.
- Adjusted environmental positioning, dimensions and visual composition.
- Corrected artwork alignment and layering issues.
- Made independent micro-adjustments to improve the game's appearance.
- Conducted manual visual and functional regression testing.
- Identified when automated validation no longer provided sufficient development value.

### Testing outcomes
- Skyline: 33/33 passed following corrections.
- Alleyway buildings: 25/25 passed.
- Ground and pavement: implementation confirmed by developer.
- Road and vehicles: implementation confirmed by developer.
- Environmental obstacles: 33/33 passed.
- Thrown objects: 33/34 passed, with the automated validation check intentionally omitted.

### Outstanding technical debt
Automated artwork validators may no longer reflect the current project configuration following human-led adjustments. Updating these validators has been deferred.

Decorative environmental props have been deferred to optional polish.

No outstanding functional issues were reported.

### Evaluation
The AI successfully assisted with generating artwork and implementing supporting systems. However, human intervention remained important for visual composition, positioning and practical integration within Unity.

Existing Inspector-driven systems reduced unnecessary code modifications. Manual testing was prioritised where automated validation would have introduced disproportionate development overhead.

## Future Milestone Entry Template

### Milestone X.X – Title

**Human contributions:**

**AI contributions:**

**Human design decisions:**

**AI suggestions accepted or rejected:**

**Issues encountered:**

**Testing results:**

**Development time:**

**Status:**