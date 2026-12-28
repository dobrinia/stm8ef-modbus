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

NVM
  VARIABLE last_in

  :NVM
     IN@ DUP inputs !
     DUP last_in @ XOR
     DUP IF
       coils @ XOR
       DUP coils !
       OUT!
     ELSE
       DROP
     THEN
     last_in !
  ;NVM ( xt-pre )

  :NVM
     coils @ OUT!
  ;NVM ( xt-act )

  : init ( -- )
    ( xt-act ) LITERAL mbact !
    ( xt-pre ) LITERAL mbpre !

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
    IN@ DUP inputs ! last_in !
    0 coils !  0 OUT!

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
