reagent-name-eldritch = eldritch essence
reagent-desc-eldritch = A strange liquid that defies the laws of physics. It re-energizes and heals those who can see beyond this fragile reality, but is incredibly harmful to the closed-minded.

reagent-comp-condition-heretic-or-ghoul = heretic or ghoul

reagent-physical-desc-eldritch = eldritch

flavor-complex-eldritch = Ag'hsj'saje'sh

// Trauma heretic port
crucible-soul-effect-examine-message =
    {"["}color=#fb793a]{ CAPITALIZE(SUBJECT($ent)) } { GENDER($ent) ->
        [epicene] do
       *[other] does
    } not seem to be all there.[/color]

entity-condition-guidebook-environment-temperature = environment temperature is
    { $invert ->
        [true] at least
        *[false] at most
    } {$threshold} degrees

entity-condition-guidebook-heretic-or-ghoul = target is a heretic or ghoul

entity-condition-guidebook-not-heretic-or-ghoul = target is not a heretic or ghoul

entity-condition-guidebook-nullrod-not-protected = target is not protected by nullrod

entity-condition-guidebook-nullrod-protected = target is protected by nullrod

flavor-complex-clarity = like eyes

flavor-complex-crucible-soul = like something between the plains

flavor-complex-ether = refreshing

flavor-complex-marshal = painful

flavor-complex-rust = like rotten copper

reagent-desc-clarity = A dull yellow liquid. It seems to fade in and out with regularity. Allows you to see through walls and objects.

reagent-desc-crucible-soul = A bright orange, translucent liquid. Allows you to walk through walls. After expiring, you are teleported to your original location.

reagent-desc-eldritch-rust = A slurry of viscous, chunky brown liquid.

reagent-desc-ether = Nausea-inducing, thick green liquid. Restores your body completely, then places you into an enhanced sleep for a full minute.

reagent-desc-marshal = A colorless, dark liquid. Increases your physical strength, making your attacks more furious and making you take less damage, the more damaged you are. Your melee attacks heal your health and stamina but you take damage overtime, the healthier you are - the more overtime damage you take.

reagent-effect-guidebook-has-status-effect =
    { $invert ->
        [true] has no
        *[false] has
    } {$effect} status effect

reagent-name-clarity = dusk and dawn

reagent-name-crucible-soul = crucible soul

reagent-name-eldritch-rust = eldritch rust

reagent-name-ether = ether of the newborn

reagent-name-marshal = wounded soldier

reagent-physical-desc-clarity = clear

reagent-physical-desc-crucible-soul = otherworldly

reagent-physical-desc-ether = numbing

reagent-physical-desc-marshal = agonizing

reagent-physical-desc-rusty = rusty

wounded-solider-effect-examine-message = [color=#5e718e]{ CAPITALIZE(SUBJECT($ent)) } { CONJUGATE-BE($ent) } in a state of undying frenzy.[/color]
