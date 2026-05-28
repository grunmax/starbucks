module Starbucks
open System
open System.Configuration
open Cups

let firstThreeToTuple (a : _[]) = (a.[0], a.[1], a.[2])


let latte =
    ConfigurationManager.AppSettings.["Latte"].ToString().Split [|','|]
    |> Array.map (fun i -> Convert.ToDouble i)
    |> firstThreeToTuple

    
let Price (cup:Cup) =
    let tall, grande, venti = 
        match cup.drink with
        | Latte      -> latte
        | Cappuccino -> 2.69, 3.19, 3.49
        | Mocha      -> 2.99, 3.49, 3.79
        | Americano  -> 1.89, 2.19, 2.59

    let basePrice =
        match cup.size with
        | Tall -> tall 
        | Grande -> grande
        | Venti -> venti

    let extras =
        cup.extras |> List.sumBy (function
            | Shot -> 0.59
            | Syrup -> 0.39
            | Vodka -> 0.75
        )

    let distall, disgrande, disventi = 
        match cup.drink with
        | Latte      -> 0.22, 0.32, 0.40
        | Cappuccino -> 0.11, 0.20, 0.25
        | Mocha      -> 0.30, 0.35, 0.40
        | Americano  -> 0.15, 0.20, 0.30

    let baseDiscount =
        match cup.size with
        | Tall -> distall 
        | Grande -> disgrande
        | Venti -> disventi

    let koefDiscount =
        match cup.discount with
        | None -> 0. 
        | Base -> 1.
        | Vip -> 1.2

    basePrice + extras - (baseDiscount * koefDiscount)



[<EntryPoint>]
let main argv = 
    let myCup = Cup.Of Latte Venti + Syrup + Vodka - Vip
    let price = Price myCup
    printfn "price = %A" price 
    Console.ReadLine() |> ignore
    0