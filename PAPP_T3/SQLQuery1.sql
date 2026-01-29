-- 1. Cria a Role Admin se não existir
IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name = 'Admin')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES ('admin-role-id', 'Admin', 'ADMIN');
END

-- 2. Dá permissão de Admin ao teu utilizador (Substitui pelo teu email se necessário)
-- Atenção: Isto pega no PRIMEIRO utilizador que encontrar na base de dados.
DECLARE @UserId nvarchar(450) = (gustavotgdsn12@gmail.com);

INSERT INTO AspNetUserRoles (UserId, RoleId) 
SELECT @UserId, 'admin-role-id'
WHERE NOT EXISTS (SELECT * FROM AspNetUserRoles WHERE UserId = @UserId AND RoleId = 'admin-role-id');