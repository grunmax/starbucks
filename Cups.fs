module Cups

type Size = Tall | Grande | Venti
type Drink = Latte | Cappuccino | Mocha | Americano
type Extra = Shot | Syrup | Vodka
type Discount = None | Base | Vip

type Cup = {
    size: Size;
    drink: Drink;
    extras:Extra list;
    discount: Discount } with

    static member Of drink' size'  =
        { drink=drink'; size=size'; extras=[]; discount=None }

    static member (+) (cup:Cup, extra:Extra) =
        { cup with extras = extra :: cup.extras }

    static member (-) (cup:Cup, discount:Discount) =
        { cup with discount = discount }


