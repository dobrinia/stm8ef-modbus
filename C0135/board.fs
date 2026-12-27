\ C0135 STM8 eForth MODBUS board code (Autonomous Toggle on Switch Change)

#include C0135/BUSCTRL
#require MBSERVER
#include C0135/IN@
#require :NVM
#require WIPE
#require LOCK
#require ULOCK
#require 'IDLE

$4000  CONSTANT  EE_NODE
$4002  CONSTANT  EE_BAUD

\ Переменная для хранения прошлого состояния входов (для отслеживания переключения)
VARIABLE last_in

NVM
  \ Обработчик фонового цикла (вызывается постоянно и перед ответом Modbus)
  :NVM
     IN@ DUP inputs !          \ Считать входы и обновить регистр Modbus inputs
     DUP last_in @ XOR         \ Найти биты, которые изменились (вкл->выкл или выкл->вкл)
     DUP IF                    \ Если хотя бы один выключатель переключили:
       coils @ XOR             \ Инвертировать соответствующие реле (проходной режим)
       DUP coils !             \ Обновить регистр Modbus coils (чтобы HA увидел изменение)
       OUT!                    \ Физически переключить реле
     ELSE
       DROP
     THEN
     last_in !                 \ Запомнить текущее состояние входов
  ;NVM ( xt-pre )

  \ Обработчик команд от Home Assistant (Modbus Write Coil)
  :NVM
     coils @ OUT!
  ;NVM ( xt-act )

  \ --- Инициализация при старте платы
  : init ( -- )
    ( xt-act ) LITERAL mbact !
    ( xt-pre ) LITERAL mbpre !

    \ Сброс ID на 1 при удержании кнопки S2 во время подачи питания
    BKEY IF
      ULOCK
      1 EE_NODE !
      0 EE_BAUD !
      LOCK
      BEGIN
        TIM 16 AND OUT!
        BKEY 0=
      UNTIL
    THEN

    IN@INIT
    IN@ DUP inputs ! last_in !  \ Запомнить начальное положение клавиш при старте
    0 coils !  0 OUT!          \ При подаче питания все реле выключены

    EE_NODE @ DUP 0 256 WITHIN NOT IF
      DROP 1
    THEN
    ( n ) mbnode !

    EE_BAUD @ UARTISR
    [ ' MBPROTO ] LITERAL 'IDLE !

    ." STM8EF-MODBUS C0135 AUTO" hi
  ;

  ' init 'BOOT !
WIPE RAM
