-- =============================================================
--  Registro de Estudiantes — Script de base de datos
--  Motor: MySQL 8.0
--  Uso:   mysql -u root -p < schema.sql
-- =============================================================

CREATE DATABASE IF NOT EXISTS registro_estudiantes
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE registro_estudiantes;

-- -------------------------------------------------------------
--  Tablas
-- -------------------------------------------------------------

CREATE TABLE document_types (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    code        VARCHAR(10)  NOT NULL,
    name        VARCHAR(100) NOT NULL,
    created_at  DATETIME(6)  NOT NULL,
    updated_at  DATETIME(6)  NOT NULL,
    CONSTRAINT UQ_document_types_code UNIQUE (code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;


CREATE TABLE professors (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    name        VARCHAR(150) NOT NULL,
    created_at  DATETIME(6)  NOT NULL,
    updated_at  DATETIME(6)  NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;


CREATE TABLE subjects (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    name        VARCHAR(150) NOT NULL,
    credits     INT          NOT NULL DEFAULT 3,
    created_at  DATETIME(6)  NOT NULL,
    updated_at  DATETIME(6)  NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;


CREATE TABLE students (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    first_name       VARCHAR(100) NOT NULL,
    middle_name      VARCHAR(100),
    last_name        VARCHAR(100) NOT NULL,
    second_last_name VARCHAR(100),
    email            VARCHAR(200) NOT NULL,
    phone            VARCHAR(20),
    document_type_id INT         NOT NULL,
    document_number  VARCHAR(50) NOT NULL,
    password_hash    LONGTEXT    NOT NULL,
    created_at       DATETIME(6) NOT NULL,
    updated_at       DATETIME(6) NOT NULL,
    CONSTRAINT UQ_students_email           UNIQUE (email),
    CONSTRAINT UQ_students_document_number UNIQUE (document_number),
    CONSTRAINT FK_students_document_types
        FOREIGN KEY (document_type_id) REFERENCES document_types(id)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE INDEX IDX_students_last_name        ON students (last_name);
CREATE INDEX IDX_students_document_type_id ON students (document_type_id);
CREATE FULLTEXT INDEX IDX_students_fulltext ON students (first_name, middle_name, last_name, second_last_name);


CREATE TABLE professor_subjects (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    professor_id INT         NOT NULL,
    subject_id   INT         NOT NULL,
    created_at   DATETIME(6) NOT NULL,
    updated_at   DATETIME(6) NOT NULL,
    CONSTRAINT FK_professor_subjects_professors
        FOREIGN KEY (professor_id) REFERENCES professors(id)
        ON DELETE CASCADE,
    CONSTRAINT FK_professor_subjects_subjects
        FOREIGN KEY (subject_id) REFERENCES subjects(id)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE INDEX IDX_professor_subjects_professor ON professor_subjects (professor_id);
CREATE INDEX IDX_professor_subjects_subject   ON professor_subjects (subject_id);


CREATE TABLE enrollments (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT         NOT NULL,
    subject_id INT         NOT NULL,
    created_at DATETIME(6) NOT NULL,
    updated_at DATETIME(6) NOT NULL,
    CONSTRAINT UQ_enrollments_student_subject UNIQUE (student_id, subject_id),
    CONSTRAINT FK_enrollments_students
        FOREIGN KEY (student_id) REFERENCES students(id)
        ON DELETE CASCADE,
    CONSTRAINT FK_enrollments_subjects
        FOREIGN KEY (subject_id) REFERENCES subjects(id)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE INDEX IDX_enrollments_student ON enrollments (student_id);
CREATE INDEX IDX_enrollments_subject ON enrollments (subject_id);


-- EF Core migrations table (requerida si se usa la API con migraciones automáticas)
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    MigrationId    VARCHAR(150) NOT NULL PRIMARY KEY,
    ProductVersion VARCHAR(32)  NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO `__EFMigrationsHistory` VALUES
    ('20260526180710_InitialCreate', '8.0.0');


-- -------------------------------------------------------------
--  Datos de seed
-- -------------------------------------------------------------

INSERT INTO document_types (id, code, name, created_at, updated_at) VALUES
    (1, 'CC', 'Cédula de Ciudadanía',  '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (2, 'TI', 'Tarjeta de Identidad',  '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (3, 'CE', 'Cédula de Extranjería', '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (4, 'PP', 'Pasaporte',             '2026-05-26 00:00:00', '2026-05-26 00:00:00');


INSERT INTO professors (id, name, created_at, updated_at) VALUES
    (1, 'Prof. Carlos Mendoza', '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (2, 'Prof. Ana Rodríguez',  '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (3, 'Prof. Luis Herrera',   '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (4, 'Prof. María Torres',   '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (5, 'Prof. Jorge Ramírez',  '2026-05-26 00:00:00', '2026-05-26 00:00:00');


-- 10 materias, 3 créditos cada una
INSERT INTO subjects (id, name, credits, created_at, updated_at) VALUES
    ( 1, 'Matemáticas',          3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 2, 'Estadística',          3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 3, 'Física',               3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 4, 'Química',              3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 5, 'Programación',         3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 6, 'Estructuras de Datos', 3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 7, 'Historia',             3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 8, 'Geografía',            3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 9, 'Inglés',               3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (10, 'Comunicación',         3, '2026-05-26 00:00:00', '2026-05-26 00:00:00');


-- Cada profesor dicta exactamente 2 materias
-- Prof. Carlos Mendoza  → Matemáticas (1), Estadística (2)
-- Prof. Ana Rodríguez   → Física (3), Química (4)
-- Prof. Luis Herrera    → Programación (5), Estructuras de Datos (6)
-- Prof. María Torres    → Historia (7), Geografía (8)
-- Prof. Jorge Ramírez   → Inglés (9), Comunicación (10)
INSERT INTO professor_subjects (id, professor_id, subject_id, created_at, updated_at) VALUES
    ( 1, 1,  1, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 2, 1,  2, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 3, 2,  3, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 4, 2,  4, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 5, 3,  5, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 6, 3,  6, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 7, 4,  7, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 8, 4,  8, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    ( 9, 5,  9, '2026-05-26 00:00:00', '2026-05-26 00:00:00'),
    (10, 5, 10, '2026-05-26 00:00:00', '2026-05-26 00:00:00');
