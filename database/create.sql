CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Cities] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(60) NOT NULL,
    [Country] nvarchar(60) NOT NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Stations] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(60) NOT NULL,
    [ApiKey] nvarchar(64) NOT NULL,
    [LastSeen] datetime2 NULL,
    [CityId] int NOT NULL,
    CONSTRAINT [PK_Stations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Stations_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cities] ([Id])
);
GO

CREATE TABLE [Readings] (
    [Id] int NOT NULL IDENTITY,
    [Time] datetime2 NOT NULL,
    [Temperature] float NOT NULL,
    [Humidity] float NULL,
    [WindSpeed] float NULL,
    [StationId] int NOT NULL,
    CONSTRAINT [PK_Readings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Readings_Stations_StationId] FOREIGN KEY ([StationId]) REFERENCES [Stations] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Forecasts] (
    [Id] int NOT NULL IDENTITY,
    [Date] datetime2 NOT NULL,
    [Min] float NOT NULL,
    [Max] float NOT NULL,
    [Condition] nvarchar(30) NOT NULL,
    [CityId] int NOT NULL,
    CONSTRAINT [PK_Forecasts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Forecasts_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cities] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Alerts] (
    [Id] int NOT NULL IDENTITY,
    [Time] datetime2 NOT NULL,
    [Type] nvarchar(20) NOT NULL,
    [Message] nvarchar(200) NOT NULL,
    [CityId] int NOT NULL,
    CONSTRAINT [PK_Alerts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Alerts_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cities] ([Id]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
CREATE UNIQUE INDEX [IX_Cities_Name_Country] ON [Cities] ([Name], [Country]);
CREATE UNIQUE INDEX [IX_Stations_ApiKey] ON [Stations] ([ApiKey]);
CREATE INDEX [IX_Stations_CityId] ON [Stations] ([CityId]);
CREATE INDEX [IX_Readings_StationId_Time] ON [Readings] ([StationId], [Time]);
CREATE UNIQUE INDEX [IX_Forecasts_CityId_Date] ON [Forecasts] ([CityId], [Date]);
CREATE INDEX [IX_Alerts_CityId] ON [Alerts] ([CityId]);
GO
