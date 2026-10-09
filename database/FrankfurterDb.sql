USE master;
GO

IF DB_ID('FrankfurterDb') IS NULL
BEGIN
    CREATE DATABASE FrankfurterDb;
END
GO

USE FrankfurterDb;
GO

IF OBJECT_ID('dbo.ExchangeRates', 'U') IS NOT NULL
    DROP TABLE dbo.ExchangeRates;
GO

IF OBJECT_ID('dbo.Currencies', 'U') IS NOT NULL
    DROP TABLE dbo.Currencies;
GO

CREATE TABLE dbo.Currencies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Symbol NVARCHAR(3) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.ExchangeRates (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BaseCurrency NVARCHAR(3) NOT NULL,
    TargetCurrency NVARCHAR(3) NOT NULL,
    Rate DECIMAL(18,6) NOT NULL,
    Date DATETIME NOT NULL,

    CONSTRAINT FK_ExchangeRates_BaseCurrency
        FOREIGN KEY (BaseCurrency) REFERENCES dbo.Currencies(Symbol),

    CONSTRAINT FK_ExchangeRates_TargetCurrency
        FOREIGN KEY (TargetCurrency) REFERENCES dbo.Currencies(Symbol),

    CONSTRAINT CK_ExchangeRates_ValidCurrencies CHECK (BaseCurrency <> '' AND TargetCurrency <> '')
);

CREATE INDEX IX_ExchangeRates_BaseCurrency
    ON dbo.ExchangeRates(BaseCurrency);

CREATE INDEX IX_ExchangeRates_TargetCurrency
    ON dbo.ExchangeRates(TargetCurrency);

CREATE INDEX IX_ExchangeRates_Date
    ON dbo.ExchangeRates(Date);

INSERT INTO dbo.Currencies (Symbol, Name)
VALUES
    ('EUR', 'Euro'),
    ('USD', 'US Dollar'),
    ('GBP', 'British Pound Sterling'),
    ('JPY', 'Japanese Yen'),
    ('CHF', 'Swiss Franc'),
    ('CAD', 'Canadian Dollar');

INSERT INTO dbo.ExchangeRates (BaseCurrency, TargetCurrency, Rate, Date)
VALUES
    ('EUR', 'USD', 1.08, '2024-01-01'),
    ('EUR', 'GBP', 0.85, '2024-01-01'),
    ('EUR', 'JPY', 160.20, '2024-01-01'),
    ('USD', 'EUR', 0.92, '2024-01-02'),
    ('USD', 'GBP', 0.78, '2024-01-02'),
    ('GBP', 'USD', 1.28, '2024-01-03');

SELECT * FROM dbo.Currencies;
SELECT * FROM dbo.ExchangeRates;
