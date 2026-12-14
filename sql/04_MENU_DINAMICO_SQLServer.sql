/* =============================================================================
   SIGH GR04 - MENÚ DINÁMICO (SQL Server)
   Organiza las opciones del menú como en el taller "Menú dinámico con MVC":
     Grupo (XESIS_SISTE) -> Categoría (XEOPC_CATEGO) -> Módulo (XEOPC_OPCIO)
   Grupos: Archivo, Personal, Finanzas, Seguridad, Gestión hospitalaria y Ayuda (28 opciones).
   Ejecutar DESPUÉS de 03_PERFILES_SQLServer.sql. Se puede ejecutar varias veces.
   ============================================================================= */
USE sigh_gr04_login;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* ------------------------------------------------------- Nuevas columnas */
IF COL_LENGTH('dbo.XESIS_SISTE', 'XESIS_ORDEN') IS NULL
    ALTER TABLE dbo.XESIS_SISTE ADD XESIS_ORDEN INT NULL;
IF COL_LENGTH('dbo.XEOPC_OPCIO', 'XEOPC_CATEGO') IS NULL
    ALTER TABLE dbo.XEOPC_OPCIO ADD XEOPC_CATEGO NVARCHAR(30) NULL;   -- categoría dentro del grupo
IF COL_LENGTH('dbo.XEOPC_OPCIO', 'XEOPC_ORDEN') IS NULL
    ALTER TABLE dbo.XEOPC_OPCIO ADD XEOPC_ORDEN INT NULL;             -- orden dentro del menú
GO

/* ------------------------------------------------------- Grupos del menú */
MERGE dbo.XESIS_SISTE AS d
USING (VALUES
    ('A', N'Archivo',              1),
    ('P', N'Personal',             2),
    ('F', N'Finanzas',             3),
    ('S', N'Seguridad',            4),
    ('G', N'Gestión hospitalaria', 5),
    ('Y', N'Ayuda',                6)
) AS o (codigo, descri, orden)
ON d.XESIS_CODIGO = o.codigo
WHEN MATCHED THEN UPDATE SET XESIS_DESCRI = o.descri, XESIS_ORDEN = o.orden
WHEN NOT MATCHED THEN INSERT (XESIS_CODIGO, XESIS_DESCRI, XESIS_ORDEN) VALUES (o.codigo, o.descri, o.orden);
GO

/* ------------------------------------------------------- Opciones (módulos) */
MERGE dbo.XEOPC_OPCIO AS d
USING (VALUES
    -- Archivo
    ('CON', 'A', N'Conectar / Desconectar',          NULL,                 1),
    ('IMP', 'A', N'Importar Datos / Exportar Datos', NULL,                 2),
    ('SAL', 'A', N'Salir',                           NULL,                 3),
    -- Personal
    ('DEP', 'P', N'Departamentos',                   N'Mantenimiento',     1),
    ('CAR', 'P', N'Cargos',                          N'Mantenimiento',     2),
    ('PRS', 'P', N'Personas',                        N'Mantenimiento',     3),
    ('TPE', 'P', N'Tipo de Persona',                 N'Mantenimiento',     4),
    ('ROL', 'P', N'Rol de Pago',                     N'Procesos',          5),
    ('FAC', 'P', N'Factura',                         N'Procesos',          6),
    ('RDE', 'P', N'Rep. Departamentos',              N'Reportes',          7),
    ('RCA', 'P', N'Rep. Cargos',                     N'Reportes',          8),
    -- Finanzas
    ('BAN', 'F', N'Bancos',                          N'Mantenimiento',     1),
    ('CTA', 'F', N'Cuentas',                         N'Mantenimiento',     2),
    ('DFA', 'F', N'Detalle de Facturas',             N'Procesos',          3),
    -- Seguridad
    ('SIS', 'S', N'Sistemas',                        N'Mantenimiento',     1),
    ('USU', 'S', N'Usuarios',                        N'Mantenimiento',     2),
    ('POP', 'S', N'Perfiles Opciones',               N'Mantenimiento',     3),
    ('CPW', 'S', N'Cambiar contraseña',              N'Procesos',          4),
    ('PER', 'S', N'Asignar Usuarios Perfil',         N'Procesos',          5),
    ('AOP', 'S', N'Asignar Opción Perfil',           N'Procesos',          6),
    -- Gestión hospitalaria
    ('HOS', 'G', N'Hospital',                        N'Mantenimiento',     1),
    ('ESP', 'G', N'Especialidades',                  N'Mantenimiento',     2),
    ('PAC', 'G', N'Pacientes',                       N'Mantenimiento',     3),
    ('CIT', 'G', N'Agendar Citas',                   N'Procesos',          4),
    ('HCL', 'G', N'Historia clínica',                N'Procesos',          5),
    ('RPA', 'G', N'Rep. Pacientes',                  N'Reportes',          6),
    -- Ayuda
    ('ACE', 'Y', N'Acerca de',                       NULL,                 1),
    ('AYL', 'Y', N'Ayuda en línea',                  NULL,                 2)
) AS o (codigo, sistema, descri, catego, orden)
ON d.XEOPC_CODIGO = o.codigo
WHEN MATCHED THEN UPDATE SET XESIS_CODIGO = o.sistema, XEOPC_DESCRI = o.descri, XEOPC_CATEGO = o.catego, XEOPC_ORDEN = o.orden
WHEN NOT MATCHED THEN INSERT (XEOPC_CODIGO, XESIS_CODIGO, XEOPC_DESCRI, XEOPC_CATEGO, XEOPC_ORDEN)
                      VALUES (o.codigo, o.sistema, o.descri, o.catego, o.orden);
GO

-- El antiguo grupo "Reportes" (R) queda vacío: sus reportes ahora están en la categoría Reportes de cada grupo.
DELETE FROM dbo.XESIS_SISTE
WHERE XESIS_CODIGO = 'R' AND NOT EXISTS (SELECT 1 FROM dbo.XEOPC_OPCIO o WHERE o.XESIS_CODIGO = 'R');
GO

/* ------------------------------------------------------- Permisos iniciales
   Solo se agregan permisos que el perfil aún no tiene activos (no se quitan los existentes). */
INSERT INTO dbo.XEOXP_OPCPE (XEOPC_CODIGO, XEPER_CODIGO, XEOXP_FECASI)
SELECT v.opcion, v.perfil, GETDATE()
FROM (
    -- Administrador: todas las opciones
    SELECT o.XEOPC_CODIGO AS opcion, 'ADM' AS perfil FROM dbo.XEOPC_OPCIO o
    UNION ALL
    -- Médico y Recepción: opciones generales y de atención
    SELECT v2.o, v2.p FROM (VALUES
        ('CON','MED'),('SAL','MED'),('CPW','MED'),('CIT','MED'),('HCL','MED'),('ACE','MED'),('AYL','MED'),
        ('CON','REC'),('SAL','REC'),('CPW','REC'),('CIT','REC'),('ACE','REC'),('AYL','REC')
    ) v2(o, p)
) v
WHERE EXISTS (SELECT 1 FROM dbo.XEPER_PERFI p WHERE p.XEPER_CODIGO = v.perfil)
  AND NOT EXISTS (SELECT 1 FROM dbo.XEOXP_OPCPE x
                  WHERE x.XEOPC_CODIGO = v.opcion AND x.XEPER_CODIGO = v.perfil AND x.XEOXP_FECRET IS NULL);
GO

PRINT 'Menú dinámico listo: 6 grupos y 28 opciones.';
GO
