// Еретик: порт из Trauma-Station

eldritch-id-card-component-examine-inverted = Текущий эффект [color=yellow]инвертирован[/color]

eldritch-id-card-component-examine-message = 
        Зачаровано Мансусом!
        Использование этой карты на другой карте (или другой карты на этой) израсходует её и позволит скопировать доступы.
        Использование в руке позволяет изменить её внешний вид.
        Использование на паре дверей связывает их. Войдя в одну дверь, вы переместитесь к другой, а язычников вместо этого телепортирует к случайному шлюзу.
        Альт-клик по карте заставит её создавать инвертированные порталы: они переносят вас к случайному шлюзу на станции, а язычников — к месту назначения.

eldritch-id-card-component-invert = Инвертировать

eldritch-id-card-component-invert-message = Заставить карту создавать инвертированные порталы: они переносят вас к случайному шлюзу на станции, а язычников — к месту назначения, или наоборот.

eldritch-id-card-component-link-one = связь 1/2

eldritch-id-card-component-link-two = связь 2/2

eldritch-id-card-component-on-invert = 
        { $inverted ->
        [true] теперь
        *[false] больше не
        } создаёт инвертированные разломы

eldritch-id-card-component-portal-inverted = 
        портал { $inverted ->
        [true] инвертирован
        *[false] больше не инвертирован
        }

lock-portal-component-clear-portals = Очистить обе связи

lock-portal-component-examine-inverted = [color=yellow]инвертирован[/color]

lock-portal-component-examine-message = 
        Портал {$status}.
        Щёлкните по нему потусторонней картой, чтобы инвертировать.
        Альт-клик с потусторонней картой удаляет обе связи.

lock-portal-component-examine-not-inverted = [color=yellow]не инвертирован[/color]
