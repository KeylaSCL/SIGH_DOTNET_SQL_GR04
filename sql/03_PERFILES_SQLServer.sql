/* =============================================================================
   SIGH GR04 - ASIGNACIÓN DE USUARIOS A PERFILES (SQL Server)
   Mismo modelo de seguridad que el proyecto de referencia (P.2.1 Usuarios a Perfil):
     XEPER_PERFI  perfiles
     XEUXP_USUPE  usuario x perfil   (XEUXP_FECRET = NULL -> asignación activa)
     XESIS_SISTE  sistemas / grupos del menú
     XEOPC_OPCIO  opciones del menú
     XEOXP_OPCPE  opción x perfil    (XEOXP_FECRET = NULL -> permiso activo)
   Retirar una asignación o un permiso NO borra la fila: se llena la fecha de retiro (historial).
   Se puede ejecutar varias veces sin duplicar datos.
   ============================================================================= */
USE sigh_gr04_login;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* ------------------------------------------------------------------- Tablas */
IF OBJECT_ID(N'dbo.XEPER_PERFI', N'U') IS NULL
CREATE TABLE dbo.XEPER_PERFI (
    XEPER_CODIGO CHAR(8)        NOT NULL,
    XEPER_DESCRI NVARCHAR(100)  NOT NULL,
    XEPER_OBSER  NVARCHAR(MAX)  NULL,
    CONSTRAINT PK_XEPER_PERFI PRIMARY KEY (XEPER_CODIGO)
);
GO
IF OBJECT_ID(N'dbo.XEUXP_USUPE', N'U') IS NULL
CREATE TABLE dbo.XEUXP_USUPE (
    XEUSU_CODIGO VARCHAR(20) NOT NULL,
    XEPER_CODIGO CHAR(8)     NOT NULL,
    XEUXP_FECASI DATETIME    NOT NULL CONSTRAINT DF_XEUXP_FECASI DEFAULT GETDATE(),
    XEUXP_FECRET DATETIME    NULL,
    CONSTRAINT PK_XEUXP_USUPE PRIMARY KEY (XEUSU_CODIGO, XEPER_CODIGO, XEUXP_FECASI),
    CONSTRAINT FK_XEUXP_USUAR FOREIGN KEY (XEUSU_CODIGO) REFERENCES dbo.XEUSU_USUAR (XEUSU_CODIGO),
    CONSTRAINT FK_XEUXP_PERFI FOREIGN KEY (XEPER_CODIGO) REFERENCES dbo.XEPER_PERFI (XEPER_CODIGO)
);
GO
-- Un usuario tiene como máximo UN perfil activo
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_XEUXP_ACTIVO' AND object_id = OBJECT_ID('dbo.XEUXP_USUPE'))
    CREATE UNIQUE INDEX UX_XEUXP_ACTIVO ON dbo.XEUXP_USUPE (XEUSU_CODIGO) WHERE XEUXP_FECRET IS NULL;
GO
IF OBJECT_ID(N'dbo.XESIS_SISTE', N'U') IS NULL
CREATE TABLE dbo.XESIS_SISTE (
    XESIS_CODIGO CHAR(1)      NOT NULL,
    XESIS_DESCRI NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_XESIS_SISTE PRIMARY KEY (XESIS_CODIGO)
);
GO
IF OBJECT_ID(N'dbo.XEOPC_OPCIO', N'U') IS NULL
CREATE TABLE dbo.XEOPC_OPCIO (
    XEOPC_CODIGO CHAR(3)       NOT NULL,
    XESIS_CODIGO CHAR(1)       NOT NULL,
    XEOPC_DESCRI NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_XEOPC_OPCIO PRIMARY KEY (XEOPC_CODIGO),
    CONSTRAINT FK_XEOPC_SISTE FOREIGN KEY (XESIS_CODIGO) REFERENCES dbo.XESIS_SISTE (XESIS_CODIGO)
);
GO
IF OBJECT_ID(N'dbo.XEOXP_OPCPE', N'U') IS NULL
CREATE TABLE dbo.XEOXP_OPCPE (
    XEOPC_CODIGO CHAR(3)  NOT NULL,
    XEPER_CODIGO CHAR(8)  NOT NULL,
    XEOXP_FECASI DATETIME NOT NULL CONSTRAINT DF_XEOXP_FECASI DEFAULT GETDATE(),
    XEOXP_FECRET DATETIME NULL,
    CONSTRAINT PK_XEOXP_OPCPE PRIMARY KEY (XEOPC_CODIGO, XEPER_CODIGO, XEOXP_FECASI),
    CONSTRAINT FK_XEOXP_OPCIO FOREIGN KEY (XEOPC_CODIGO) REFERENCES dbo.XEOPC_OPCIO (XEOPC_CODIGO),
    CONSTRAINT FK_XEOXP_PERFI FOREIGN KEY (XEPER_CODIGO) REFERENCES dbo.XEPER_PERFI (XEPER_CODIGO)
);
GO

/* ---------------------------------------------------- Datos de la clínica */
INSERT INTO dbo.XEPER_PERFI (XEPER_CODIGO, XEPER_DESCRI, XEPER_OBSER)
SELECT v.c, v.d, v.o FROM (VALUES
    ('ADM', N'Administrador',            N'Control total del sistema'),
    ('MED', N'Médico',                   N'Atención y seguimiento de pacientes'),
    ('REC', N'Recepción',                N'Admisión y registro de pacientes'),
    ('INV', N'Invitado / Por asignar',   N'Sin acceso a módulos')
) v(c, d, o)
WHERE NOT EXISTS (SELECT 1 FROM dbo.XEPER_PERFI x WHERE x.XEPER_CODIGO = v.c);

INSERT INTO dbo.XESIS_SISTE (XESIS_CODIGO, XESIS_DESCRI)
SELECT v.c, v.d FROM (VALUES ('A', N'Administración'), ('G', N'Gestión hospitalaria'), ('R', N'Reportes')) v(c, d)
WHERE NOT EXISTS (SELECT 1 FROM dbo.XESIS_SISTE x WHERE x.XESIS_CODIGO = v.c);

INSERT INTO dbo.XEOPC_OPCIO (XEOPC_CODIGO, XESIS_CODIGO, XEOPC_DESCRI)
SELECT v.c, v.s, v.d FROM (VALUES
    ('DEP', 'A', N'Departamentos'),
    ('CAR', 'A', N'Cargos'),
    ('PER', 'A', N'Asignar perfiles'),
    ('PAC', 'G', N'Pacientes'),
    ('RDE', 'R', N'Rep. Departamentos'),
    ('RCA', 'R', N'Rep. Cargos'),
    ('RPA', 'R', N'Rep. Pacientes')
) v(c, s, d)
WHERE NOT EXISTS (SELECT 1 FROM dbo.XEOPC_OPCIO x WHERE x.XEOPC_CODIGO = v.c);

-- Permisos iniciales (solo si el perfil aún no tiene ninguno)
INSERT INTO dbo.XEOXP_OPCPE (XEOPC_CODIGO, XEPER_CODIGO, XEOXP_FECASI)
SELECT v.o, v.p, GETDATE() FROM (VALUES
    ('DEP', 'ADM'), ('CAR', 'ADM'), ('PER', 'ADM'), ('PAC', 'ADM'), ('RDE', 'ADM'), ('RCA', 'ADM'), ('RPA', 'ADM'),
    ('PAC', 'MED'), ('RPA', 'MED'),
    ('PAC', 'REC')
) v(o, p)
WHERE NOT EXISTS (SELECT 1 FROM dbo.XEOXP_OPCPE x WHERE x.XEPER_CODIGO = v.p);

-- Los usuarios que ya existían seguían entrando a todo: se les asigna Administrador
INSERT INTO dbo.XEUXP_USUPE (XEUSU_CODIGO, XEPER_CODIGO, XEUXP_FECASI)
SELECT u.XEUSU_CODIGO, 'ADM', GETDATE()
FROM dbo.XEUSU_USUAR u
WHERE NOT EXISTS (SELECT 1 FROM dbo.XEUXP_USUPE x WHERE x.XEUSU_CODIGO = u.XEUSU_CODIGO);
GO

PRINT 'Perfiles listos: ADM, MED, REC, INV. Usuarios existentes asignados a ADM.';
GO
