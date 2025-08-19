CREATE TABLE [dbo].[UserPermissons] (
    [UserId]      INT NOT NULL,
    [PermissinId] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([UserId] ASC, [PermissinId] ASC),
    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
);

