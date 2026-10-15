# Strajp

**Strajp** är en förenklad simulering av ett riktigt betalningssystem, modellerad efter Stripe API. Det kommer som en förkompilerad DLL-fil (`Strajp.dll`) som du kan referera till i ditt projekt, och använda dess kod. 

## För att knyta Strajp-dllen till ditt projekt måste du först lägga till följande i projektets .csproj-fil (innan `</Project>`):

```xml
<ItemGroup>
  <Reference Include="Strajp">
    <HintPath>..\..\lib\Strajp.dll</HintPath>
  </Reference>
</ItemGroup>
```

## Använd sedan så här:

Förenklad användning med ett hårdkodat test-kortnummer sker så här:

```cs
using Strajp;

try
{
    // 1. Gör om kortnumret till en betalningsmetod
    var paymentMethodService = new PaymentMethodService();
    PaymentMethod paymentMethod = paymentMethodService.Create(new PaymentMethodCreateOptions
    {
        Type = "card",
        Card = new PaymentMethodCardOptions { Number = "1234" },
    });

    // Vad som egentligen händer här i ett riktigt system i `paymentMethodService.Create` är att 
    // kortinformationen skickas över internet till betalningsleverantören, som validerar kortet 
    // och returnerar en token som används för betalningen. Tokenen som fås tillbaka är 
    // `paymentMethod.Id`, som nu Strajp håller reda på och använder för betalningen som sker här nedan.

    // 2. Skapa och bekräfta betalningen
    var paymentIntentService = new PaymentIntentService();
    PaymentIntent intent = paymentIntentService.Create(new PaymentIntentCreateOptions
    {
        Amount = 1000, // in öre, i.e. 10 SEK
        Currency = "sek",
        PaymentMethod = paymentMethod.Id, // Använd tokenen som representerar kortet.
        Confirm = true,  // Bekräfta betalningen direkt vid skapandet.
    });

    Console.WriteLine(intent.Status); // "lyckades"
}
catch (StrajpException e)
{
    Console.WriteLine(e.Message);                  // Ex: "Insufficient funds"
    Console.WriteLine(e.StrajpError.Code);         // "card_declined"
    Console.WriteLine(e.StrajpError.DeclineCode);  // "insufficient_funds"
}
```

## Klasser

Strajp APIet innhåller dessa klasser:

- PaymentMethodService: Hanterar skapandet av betalningsmetoder.
- PaymentMethod: Representerar en betalningsmetod.
- PaymentMethodCreateOptions: Inställningar för att skapa en betalningsmetod.
- PaymentMethodCardOptions: Kortspecifika alternativ för en betalningsmetod.

- PaymentIntentService: Hanterar skapandet och bekräftelsen av betalningar.
- PaymentIntent: Representerar en betalning.
- PaymentIntentCreateOptions: Alternativ för att skapa en betalning.


## Testkort

| Kort   | Saldo         | Vad som händer                     | `Code`             | `DeclineCode`            |
|--------|---------------|------------------------------------|--------------------|--------------------------|
| `1234` | 1,000 SEK     | Fungerar                           | –                  | –                        |
| `9999` | 1,000,000 SEK | Fungerar                           | –                  | –                        |
| `0000` | 0 SEK         | Otillräckliga medel                | `card_declined`    | `insufficient_funds`     |
| `1111` | 1,000 SEK     | Spärrat                            | `card_declined`    | `lost_card`              |
| `2222` | 1,000 SEK     | Utgånget                            | `expired_card`     | `expired_card`           |
| `3333` | 10,000 SEK    | Max 500 SEK per köp                | `card_declined`    | `card_velocity_exceeded` |
| `4444` | 1,000 SEK     | Fungerar aldrig                    | `processing_error` | –                        |
| `5555` | 1,000 SEK     | Varannan gång misslyckas, med start från den första. Försök igen! | `processing_error` | – |
| andra  | –             | Kortet finns inte (kastas av `PaymentMethodService.Create`) | `incorrect_number` | – |

## Fel

Allt som går fel kastar ett `StrajpException`. Kolla `e.StrajpError.Type`:

- `"card_error"` – kortet kunde inte användas. Visa `e.Message` för kunden.
- `"invalid_request_error"` – din kod skickade något fel, t.ex. saknat `Amount` eller `Currency`. Fixa koden.

## Bra att veta

- `Amount` är i **öre**, och `Currency` måste vara `"sek"`.
- Saldo minskar när en betalning lyckas och återställs när programmet startar om.
- Efter ett avslag kan betalningen försökas igen med ett annat kort:
  `paymentIntentService.Confirm(e.StrajpError.PaymentIntent.Id, new PaymentIntentConfirmOptions { PaymentMethod = newPaymentMethod.Id })`.
