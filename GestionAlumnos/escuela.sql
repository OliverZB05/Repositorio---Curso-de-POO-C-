-- Script SQL para el Sistema de Gestión de Alumnos
-- Base de datos: escuela | Tabla: Alumnos

CREATE DATABASE IF NOT EXISTS escuela
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE escuela;

CREATE TABLE IF NOT EXISTS Alumnos (
    legajo INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    nota FLOAT NOT NULL
);
