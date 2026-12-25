# SPDX-FileCopyrightText: 2025 Aiden <28298836+Aidenkrz@users.noreply.github.com>
# SPDX-FileCopyrightText: 2025 Aviu00 <93730715+Aviu00@users.noreply.github.com>
#
# SPDX-License-Identifier: AGPL-3.0-or-later

reagent-name-eldritch = жуткая эссенция
reagent-desc-eldritch = Странная жидкость, нарушающая законы физики. Заряжает энергией и исцеляет тех, кто способен заглянуть за пределы хрупкой реальности, но невероятно опасна для неверных.
reagent-comp-condition-heretic-or-ghoul = еретик или гуль
reagent-physical-desc-eldritch = жуткая
flavor-complex-eldritch = Вл'к'с'ла

crucible-soul-effect-examine-message =
    {"["}color=#fb793a]{ CAPITALIZE(SUBJECT($ent)) } словно находится не здесь.[/color]

entity-condition-guidebook-environment-temperature =
    температура окружающей среды
    { $invert ->
    [true] не ниже
    *[false] не выше
    } {$threshold} градусов

entity-condition-guidebook-heretic-or-ghoul = цель — еретик или гуль

entity-condition-guidebook-not-heretic-or-ghoul = цель — не еретик и не гуль

entity-condition-guidebook-nullrod-not-protected = цель не защищена нул-родом

entity-condition-guidebook-nullrod-protected = цель защищена нул-родом

flavor-complex-clarity = как глаза

flavor-complex-crucible-soul = как нечто между равнинами

flavor-complex-ether = освежающее

flavor-complex-marshal = болезненное

flavor-complex-rust = как гнилая медь

reagent-desc-clarity = Тускло-жёлтая жидкость. Она будто регулярно то проявляется, то исчезает. Позволяет видеть сквозь стены и предметы.

reagent-desc-crucible-soul = Ярко-оранжевая полупрозрачная жидкость. Позволяет проходить сквозь стены. По истечении эффекта вы телепортируетесь туда, где были.

reagent-desc-eldritch-rust = Вязкая бурая жидкость с комками.

reagent-desc-ether = Вызывающая тошноту густая зелёная жидкость. Полностью восстанавливает ваше тело, после чего погружает вас в усиленный сон на целую минуту.

reagent-desc-marshal = Тёмная бесцветная жидкость. Повышает вашу физическую силу: атаки становятся яростнее, а чем сильнее вы ранены, тем меньше урона получаете. Рукопашные атаки восстанавливают здоровье и выносливость, но вы постоянно теряете здоровье, и чем его больше, тем выше этот урон.

reagent-effect-guidebook-has-status-effect =
    { $invert ->
    [true] не имеет статусного эффекта
    *[false] имеет статусный эффект
    } {$effect}

reagent-name-clarity = сумерки и рассвет

reagent-name-crucible-soul = душа тигля

reagent-name-eldritch-rust = потусторонняя ржавчина

reagent-name-ether = эфир новорождённого

reagent-name-marshal = раненый солдат

reagent-physical-desc-clarity = прозрачное

reagent-physical-desc-crucible-soul = потустороннее

reagent-physical-desc-ether = обезболивающее

reagent-physical-desc-marshal = мучительное

reagent-physical-desc-rusty = ржавое

wounded-solider-effect-examine-message = [color=#5e718e]{ CAPITALIZE(SUBJECT($ent)) } { CONJUGATE-BE($ent) } в состоянии неуёмного неистовства.[/color]
