using System;
using System.Collections.Generic;
using System.Linq;
using CarsEntities;
using CarsContext;

CarsDatabase db = new CarsDatabase();

// THIS CREATES THE DATABASE FILE (Cars.db) AND THE CARS TABLE AUTOMATICALLY - YOU DON'T NEED TO CREATE IT YOURSELF
// EnsureCreated() checks if Cars.db exists, if not it creates it. Then it creates the Cars table if it doesn't exist.
db.Database.EnsureCreated();

// If the Cars table is empty, add 5 sample cars so you can test reading them
// YOU HAD WRONG: Line 14 was empty - missing the car data. Also you had "new Book" instead of "new Car"
if (!db.Cars.Any())
{
    db.Cars.AddRange(
        new Car { Make = "Ford", Model = "Fiesta", Year = 2018 },
        new Car { Make = "Vauxhall", Model = "Corsa", Year = 2019 },
        new Car { Make = "Volkswagen", Model = "Golf", Year = 2020 },
        new Car { Make = "BMW", Model = "3 Series", Year = 2021 },
        new Car { Make = "Audi", Model = "A3", Year = 2017 }
    );
    db.SaveChanges(); // SaveChanges() writes the cars to the database
}

// Get all cars from the database and print them
// YOU HAD WRONG: List<Book> books - must be List<Car> cars
List<Car> cars = db.Cars.ToList();

// YOU HAD WRONG: foreach (car car in car) - must be foreach (Car car in cars) - capital C and "cars" not "car"
foreach (Car car in cars)
{
    // YOU HAD WRONG: $ " (space after $) and car.carID (lowercase) - must be $"{car.CarID}" (no space, capital C)
    // Also removed "by" - that was for books, cars don't need "by"
    Console.WriteLine($"{car.CarID}. {car.Make} {car.Model} ({car.Year})");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
