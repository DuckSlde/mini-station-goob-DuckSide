// SPDX-License-Identifier: AGPL-3.0-or-later

guidebook-nested-effect-description =
    {$chance ->
        [1] { $effect }
        *[other] Has a { NATURALPERCENT($chance, 2) } chance to { $effect }
    }{ $conditionCount ->
        [0] {""}
        *[other] {" "}when { $conditions }
    }
