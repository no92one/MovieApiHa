-- Movie API: database installation script
-- Creates the database, tables and seed data. Safe to run more than once.
--
--   mysql -u root -p < database/init.sql
--
-- The MySQL Docker image (database/Dockerfile) runs this automatically
-- the first time the container starts with an empty data volume.

CREATE DATABASE IF NOT EXISTS movie_api
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE movie_api;

CREATE TABLE IF NOT EXISTS movies
(
    id           INT AUTO_INCREMENT PRIMARY KEY,
    title        VARCHAR(200) NOT NULL,
    director     VARCHAR(150) NOT NULL,
    release_year INT          NOT NULL,
    CONSTRAINT chk_release_year CHECK (release_year >= 1888)
);

CREATE TABLE IF NOT EXISTS users
(
    id            INT AUTO_INCREMENT PRIMARY KEY,
    username      VARCHAR(50)                         NOT NULL,
    password_hash VARCHAR(512)                        NOT NULL,
    created_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
    CONSTRAINT username UNIQUE (username)
);

-- Seed data, only added when the movies table is empty
INSERT INTO movies (title, director, release_year)
SELECT seed.title, seed.director, seed.release_year
FROM (
    SELECT 'Interstellar' AS title, 'Christopher Nolan' AS director, 2014 AS release_year
    UNION ALL SELECT 'The Matrix', 'The Wachowskis', 1999
    UNION ALL SELECT 'Inception', 'Christopher Nolan', 2010
    UNION ALL SELECT 'The last samurai', 'Edward Zwick', 2003
) AS seed
WHERE NOT EXISTS (SELECT 1 FROM movies);
