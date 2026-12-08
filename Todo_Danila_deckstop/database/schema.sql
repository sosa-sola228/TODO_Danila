-- Схема базы данных taskmanagerdb (Todo List, Desktop-версия).
-- Приложение создаёт базу и таблицы автоматически при первом запуске (DbInitializer),
-- этот файл нужен для ручной установки или просмотра структуры.

CREATE DATABASE IF NOT EXISTS `taskmanagerdb`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE `taskmanagerdb`;

CREATE TABLE IF NOT EXISTS `users` (
    `user_id` INT NOT NULL AUTO_INCREMENT,
    `login` VARCHAR(50) NOT NULL,
    `pass_hash` VARCHAR(255) NOT NULL,
    `is_admin` TINYINT(1) DEFAULT '0',
    `created_at` DATETIME DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (`user_id`),
    UNIQUE KEY `login` (`login`)
) ENGINE=InnoDB;

-- is_done добавлен к исходной схеме из дампа: без него не работает
-- галочка «выполнено» из задания. Для уже созданной базы колонку
-- добавляет DbInitializer при запуске приложения.
CREATE TABLE IF NOT EXISTS `tasks` (
    `task_id` INT NOT NULL AUTO_INCREMENT,
    `header` VARCHAR(100) NOT NULL,
    `body_text` TEXT,
    `is_done` TINYINT(1) NOT NULL DEFAULT '0',
    `created_date` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `owner_id` INT NOT NULL,
    PRIMARY KEY (`task_id`),
    KEY `fk_user_task` (`owner_id`),
    CONSTRAINT `fk_user_task` FOREIGN KEY (`owner_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Стартовый пользователь: логин demo, пароль demo123.
-- В базе хранится только PBKDF2-хеш (100000 итераций, SHA-256, случайная соль).
-- Хеш ниже уже посчитан для demo123 — приложение проверяет его при входе.
INSERT IGNORE INTO `users` (`login`, `pass_hash`, `is_admin`, `created_at`) VALUES
    ('demo', '100000.dE5ET3Z60LDxyvihCld6PA==.RU8fPOlw1g53wCmg0NXGX/2KfmjWQl7GFOYhyI20b8w=', 0, NOW());
