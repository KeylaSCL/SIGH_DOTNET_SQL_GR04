/* =============================================================================
   SIGH GR04 - Documento de identidad OPCIONAL en GHPAC_PACIE (SQL Server)
   - El tipo y el número de documento pasan a aceptar NULL (paciente sin documento).
   - Solo se permiten los tipos CED (Cédula) y PAS (Pasaporte): se elimina "OTR".
   - No se repite un documento, pero varios pacientes pueden quedar sin documento.
   Ejecutar UNA vez sobre una base creada con 01_BASE_COMPLETA_SIGH_GR04_SQLServer.sql.
   Se puede volver a ejecutar sin errores.
   ============================================================================= */
USE sigh_gr04_login;
GO
-- Necesario para el índice filtrado UX_PAC_DOC (SSMS ya lo activa; sqlcmd no)
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- 1. Pacientes existentes con tipo "OTR": se pasan a Pasaporte para no perder el número.
UPDATE dbo.GHPAC_PACIE SET GHPAC_TIPDOC = 'PAS' WHERE GHPAC_TIPDOC = 'OTR';
GO

-- 2. La restricción UNIQUE original no admite varios NULL: se reemplaza por un índice filtrado.
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UK_PAC_DOC' AND parent_object_id = OBJECT_ID('dbo.GHPAC_PACIE'))
    ALTER TABLE dbo.GHPAC_PACIE DROP CONSTRAINT UK_PAC_DOC;
GO

-- 3. Columnas opcionales
ALTER TABLE dbo.GHPAC_PACIE ALTER COLUMN GHPAC_TIPDOC CHAR(3)     NULL;
ALTER TABLE dbo.GHPAC_PACIE ALTER COLUMN GHPAC_NUMDOC VARCHAR(20) NULL;
GO

-- 4. Reglas: solo CED / PAS, y tipo y número van juntos (los dos o ninguno)
IF OBJECT_ID('dbo.CK_PAC_TIPDOC', 'C') IS NULL
    ALTER TABLE dbo.GHPAC_PACIE ADD CONSTRAINT CK_PAC_TIPDOC CHECK (GHPAC_TIPDOC IN ('CED', 'PAS'));
IF OBJECT_ID('dbo.CK_PAC_DOC_COMPLETO', 'C') IS NULL
    ALTER TABLE dbo.GHPAC_PACIE ADD CONSTRAINT CK_PAC_DOC_COMPLETO CHECK (
        (GHPAC_TIPDOC IS NULL AND GHPAC_NUMDOC IS NULL) OR (GHPAC_TIPDOC IS NOT NULL AND GHPAC_NUMDOC IS NOT NULL));
GO

-- 5. Un mismo documento no puede repetirse (solo cuando existe)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_PAC_DOC' AND object_id = OBJECT_ID('dbo.GHPAC_PACIE'))
    CREATE UNIQUE INDEX UX_PAC_DOC ON dbo.GHPAC_PACIE (GHPAC_TIPDOC, GHPAC_NUMDOC)
    WHERE GHPAC_NUMDOC IS NOT NULL;
GO

PRINT 'Documento de identidad ahora es opcional (tipos permitidos: CED, PAS).';
GO
