CREATE DATABASE IF NOT EXISTS foundation_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_hungarian_ci;

USE foundation_db;

-- Felhasználók (Jatekos és Admin közös tábla, szerepkörrel megkülönböztetve)
CREATE TABLE felhasznalok (
    azonosito INT AUTO_INCREMENT PRIMARY KEY,
    felhasznalonev VARCHAR(64) NOT NULL UNIQUE,
    email VARCHAR(128) NOT NULL UNIQUE,
    jelszo_hash VARCHAR(255) NOT NULL,
    szerepkor ENUM('Jatekos', 'Admin') NOT NULL DEFAULT 'Jatekos',
    allapot ENUM('Aktiv', 'IdeiglenesenZarolt', 'Inaktiv', 'Torolt') NOT NULL DEFAULT 'Aktiv',
    sikertelen_kiserletek INT NOT NULL DEFAULT 0,
    zarolas_vege DATETIME NULL,
    letrehozas_ideje DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    -- Jatekos specifikus mezők
    lejatszott_meccsek INT NOT NULL DEFAULT 0,
    megnyert_meccsek INT NOT NULL DEFAULT 0,
    felulet_beallitasok_json JSON NULL,
    -- Admin specifikus mező
    admin_szint INT NULL
) ENGINE=InnoDB;

-- Aktív munkamenet (session) tokenek
CREATE TABLE munkamenet_tokenek (
    token_ertek VARCHAR(128) PRIMARY KEY,
    felhasznalo_id INT NOT NULL,
    kiadas_ideje DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    lejarat_ideje DATETIME NOT NULL,
    ervenyes BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_token_felhasznalo FOREIGN KEY (felhasznalo_id)
        REFERENCES felhasznalok(azonosito) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Jelszó-visszaállítási kérelmek
CREATE TABLE jelszo_visszaallito_kerelmek (
    reset_token VARCHAR(128) PRIMARY KEY,
    felhasznalo_id INT NOT NULL,
    lejarat_ideje DATETIME NOT NULL,
    felhasznalt BOOLEAN NOT NULL DEFAULT FALSE,
    CONSTRAINT fk_reset_felhasznalo FOREIGN KEY (felhasznalo_id)
        REFERENCES felhasznalok(azonosito) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Szerveroldali játékállapot-mentések
CREATE TABLE mentesek (
    mentes_id INT AUTO_INCREMENT PRIMARY KEY,
    jatekos_id INT NOT NULL,
    mentes_nev VARCHAR(128) NOT NULL,
    mentes_datuma DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    meret_bajtban INT NOT NULL DEFAULT 0,
    jatek_allapot_json LONGTEXT NOT NULL,
    serult BOOLEAN NOT NULL DEFAULT FALSE,
    CONSTRAINT fk_mentes_jatekos FOREIGN KEY (jatekos_id)
        REFERENCES felhasznalok(azonosito) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Globális játékegyensúlyi (balance) paraméterek
CREATE TABLE balance_konfiguraciok (
    parameter_kulcs VARCHAR(100) PRIMARY KEY,
    kategoria VARCHAR(64) NOT NULL,
    ertek FLOAT NOT NULL,
    min_ertek FLOAT NOT NULL,
    max_ertek FLOAT NOT NULL,
    modositva DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Adminisztrátori audit- és hibanapló
CREATE TABLE naplo_bejegyzesek (
    bejegyzes_id INT AUTO_INCREMENT PRIMARY KEY,
    admin_id INT NOT NULL,
    idopont DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    muvelet_tipus VARCHAR(64) NOT NULL,
    reszletek TEXT NOT NULL,
    CONSTRAINT fk_naplo_admin FOREIGN KEY (admin_id)
        REFERENCES felhasznalok(azonosito) ON DELETE RESTRICT
) ENGINE=InnoDB;