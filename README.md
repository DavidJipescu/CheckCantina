# CheckCantina — Platformă de Monitorizare și Rezervare Cantine UPB

Aplicație web **ASP.NET Core MVC (.NET 10)** cu **PostgreSQL** și **Docker**, construită pe o arhitectură stratificată conform principiilor **SOLID**, destinată studenților și administratorilor din campusul universitar UPB.

---

## 1. Funcționalități și User Stories Implementate

1. **US1 — Autentificare și Înregistrare cu Email Instituțional UPB (`AccountController`):**
   Utilizatorii se autentifică și își creează conturi exclusiv cu adrese `@stud.upb.ro` sau `@upb.ro`, cu separare clară între rolurile **Student** și **Admin**.
2. **US2 — Vizualizare Cantine și Meniuri (`Home/Index`, `Cantina/Details`):**
   Studenții consultă lista cantinelor UPB, preparatele grupate pe 4 categorii (*Supe / Ciorbe*, *Fel principal*, *Garnituri*, *Desert*), prețul în RON și numărul de porții disponibile în timp real.
3. **US3 — Rezervare Porții cu Scădere Automată a Stocului (`OrderController`):**
   Studenții pot rezerva între 1 și 5 porții dintr-un preparat disponibil; numărul de porții scade automat în baza de date (iar la 0 porții preparatul devine indisponibil) și se generează un cod de ridicare (`CC-XXXX`). Rezervările active pot fi anulate (cu restituirea porțiilor în stoc) sau marcate ca ridicate de către administrator.
4. **US4 — Administrare Cantine și Meniuri (`CantinaController`, `MenuController`):**
   Exclusiv administratorii pot adăuga/edita/șterge cantine și pot modifica numele meniului, prețul, numărul de porții și disponibilitatea preparatelor.
5. **US5 — Recenzii pe 4 Categorii de 5 Stele (`Cantina/AddReview`):**
   Exclusiv studenții pot publica recenzii cu note 1–5 stele pentru **Mâncare**, **Personal**, **Experiență** și **Salon**, iar aplicația calculează automat mediile pe categorii și media generală.
6. **US6 — Cupoane și Oferte cu Cod QR (`CouponController`):**
   Studenții vizualizează ofertele active și pot deschide fiecare cupon într-o pagină dedicată cu **cod QR** și **număr unic de cupon**.

---

## 2. Aplicarea Principiilor SOLID

- **S — Single Responsibility Principle (SRP):** Controlerele (`AccountController`, `HomeController`, `CantinaController`, `MenuController`, `CouponController`, `OrderController`) sunt subțiri și delegă operațiile către servicii; `Services` conțin logica de domeniu; `Repositories` încapsulează interogările EF Core; `DTOs`/`ViewModels` sunt separate de entitățile persistente (`Models/Entities`).
- **O — Open/Closed Principle (OCP):** Calculul mediilor pe categorii de review, media generală și metadatele categoriilor de meniu sunt implementate prin Extension Methods în `Extensions/CantinaExtensions.cs`.
- **L — Liskov Substitution Principle (LSP):** Toate implementările de repository și servicii respectă contractele interfețelor și returnează `ServiceResult`, fără a arunca `NotImplementedException`.
- **I — Interface Segregation Principle (ISP):** Interfețele sunt segregate granular pe nevoile clienților (`IAuthService`, `ICantinaReadService`, `ICantinaWriteService`, `IMenuService`, `IReviewService`, `ICouponReadService`, `ICouponWriteService`, `IOrderService`).
- **D — Dependency Inversion Principle (DIP):** Controlerele și serviciile depind exclusiv de interfețe injectate prin Dependency Injection nativ în `Program.cs`.

---

## 3. Structura Bazei de Date (PostgreSQL)

1. `users` (`Id` PK, `FullName`, `Email` unique, `PasswordHash`, `Role`, `CreatedAtUtc`)
2. `cantinas` (`Id` PK, `Name`, `Location`, `Schedule`, `CreatedAtUtc`, `UpdatedAtUtc`)
3. `menu_items` (`Id` PK, `CantinaId` FK → `cantinas`, `Name`, `Category`, `Price`, `AvailablePortions`, `IsAvailable`, `UpdatedAtUtc`)
4. `reviews` (`Id` PK, `CantinaId` FK → `cantinas`, `AuthorName`, `FoodRating`, `StaffRating`, `ExperienceRating`, `HallRating`, `Comment`, `CreatedAtUtc`)
5. `coupons` (`Id` PK, `Title`, `Description`, `DiscountLabel`, `Code` unique, `CantinaScope`, `ExpiresAtUtc`, `IsActive`)
6. `portion_orders` (`Id` PK, `UserId` FK → `users`, `CantinaId` FK → `cantinas`, `MenuItemId` FK → `menu_items`, `Quantity`, `UnitPrice`, `TotalPrice`, `PickupCode`, `Status`, `CreatedAtUtc`)

---

## 4. Comenzi de Rulare

```powershell
cd CheckCantina
docker compose up --build -d
```

Aplicația rulează la **http://localhost:8080**.

### Conturi demo pre-populate
- **Admin:** `admin@upb.ro` / `Admin123!`
- **Student:** `andrei.popescu@stud.upb.ro` / `Student123!`
