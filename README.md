# 🎓 Campus Market

Platformă web de anunțuri second-hand între studenți (manuale, electronice, mobilier de cămin etc.). Produsele se rezervă în aplicație, iar plata și predarea se fac personal.

## Tehnologii

* **ASP.NET Core 10 MVC** & **C#**
* **Entity Framework Core** (SQL Server / LocalDB)
* **ASP.NET Core Identity** (autentificare & roluri)
* **Bootstrap** (UI)
* **Serviciu AI** (Product Assistant)

## Roluri

* **Vizitator:** vizualizează anunțurile aprobate și review-urile.
* **Utilizator înregistrat:** rezervă produse (coș), salvează favorite, lasă rating/review și poate cere rolul de vânzător.
* **Vânzător:** propune, editează și șterge propriile anunțuri (necesită aprobare admin).
* **Administrator:** aprobă/respinge anunțuri și cereri de vânzător, gestionează categorii, review-uri și utilizatori.

## Funcționalități cheie

* **Categorii dinamice** (CRUD admin, filtrare din meniu).
* **Anunțuri & Review-uri:** validări preț/stoc, stare produs (*Nou*, *Ca nou*, *Folosit*), scor mediu automat din rating-uri (1–5).
* **Coș & Favorite:** validare și scădere automată a stocului la rezervare, mutare rapidă din favorite în coș.
* **Căutare & Filtrare:** căutare parțială după titlu, filtrare după categorie/stare, sortare după preț și stele.
* **Product Assistant (AI):** chat lateral pe pagina produsului care răspunde la întrebări pe baza descrierii și a secțiunii FAQ.
