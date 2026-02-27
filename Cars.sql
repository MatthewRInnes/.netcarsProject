DROP TABLE IF EXISTS Cars;

CREATE TABLE Cars (
    CarID INTEGER PRIMARY KEY,
    Make VARCHAR(100),
    Model VARCHAR(100),
    Year INTEGER
);

INSERT INTO Cars (Make, Model, Year)
VALUES
    ('Ford', 'Fiesta', 2018),
    ('Vauxhall', 'Corsa', 2019),
    ('Volkswagen', 'Golf', 2020),
    ('BMW', '3 Series', 2021),
    ('Audi', 'A3', 2017);
